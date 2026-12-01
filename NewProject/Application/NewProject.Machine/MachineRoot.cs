using System;
using System.Threading;
using Cowain.Framework;
using MotionBase;

namespace NewProject.Machine
{
    /// <summary>
    /// 新项目的机器根节点（骨架版）。
    ///
    /// 职责：
    /// - 创建并装配工位（当前只有 EmptyStation）；
    /// - 提供 Initialize / Home / StartAuto / Pause / Resume / Stop 生命周期；
    /// - 用自己的 FlowScheduler 驱动整棵流程树。
    ///
    /// 为什么不用 Base.StartInitial：
    /// - StartInitial 会立即创建 EtherCAT 卡、读取 Machine.mdb，需要真实硬件；
    /// - 骨架阶段使用自有调度器，可以在没有运动卡的电脑上运行；
    /// - 接入真机后，可替换为 MotionHardwareService + StartInitial/StartStepCycle，
    ///   或保留自有调度器并单独初始化硬件。
    /// </summary>
    public sealed class MachineRoot : Base
    {
        /// <summary>流程上下文。</summary>
        private readonly MachineContext _ctx;

        /// <summary>仿真硬件。</summary>
        private readonly SimulationHardwareService _sim;

        /// <summary>当前唯一的工位。</summary>
        private readonly EmptyStation _station;

        /// <summary>保护调度线程创建/停止的锁。</summary>
        private readonly object _schedulerGate = new object();

        /// <summary>流程调度线程。</summary>
        private Thread _scheduler;

        /// <summary>调度线程是否继续运行。</summary>
        private volatile bool _running;

        /// <summary>是否处于暂停状态。暂停时调度线程不推进流程。</summary>
        private volatile bool _paused;

        /// <summary>上一次调度时间，用于计算 dt。</summary>
        private DateTime _lastTick = DateTime.Now;

        /// <summary>
        /// 创建机器根节点。
        /// </summary>
        /// <param name="ctx">流程上下文。</param>
        /// <param name="sim">仿真硬件。</param>
        public MachineRoot(MachineContext ctx, SimulationHardwareService sim)
            : base()
        {
            _ctx = ctx;
            _sim = sim;

            // 创建工位并挂到根节点的 ChildList。
            _station = new EmptyStation(this, ctx, sim);
            AddBase(ref _station.m_NowAddress);
        }

        /// <summary>当前工位，供界面显示统计信息。</summary>
        public EmptyStation Station
        {
            get { return _station; }
        }

        /// <summary>当前是否暂停。</summary>
        public bool IsPaused
        {
            get { return _paused; }
        }

        /// <summary>
        /// 初始化机器。
        /// Base.Init() 会把根节点和所有子节点状态置为“待命”，不涉及硬件初始化。
        /// </summary>
        public void Initialize()
        {
            _paused = false;
            Init();
            _ctx.Ui.SetMachineState("待命");
            _ctx.Ui.Log("机器初始化完成（仿真模式）");
        }

        /// <summary>
        /// 启动流程调度线程。重复调用不会创建第二个线程。
        /// </summary>
        public void Start()
        {
            lock (_schedulerGate)
            {
                if (_scheduler != null)
                {
                    return;
                }

                _running = true;
                _scheduler = new Thread(SchedulerLoop);
                _scheduler.IsBackground = true;
                _scheduler.Name = "NewProject.FlowScheduler";
                _scheduler.Start();
            }
        }

        /// <summary>
        /// 开始自动运行。
        /// 前提：已经 Initialize，根节点和工位都在“待命”。
        /// </summary>
        public void StartAuto()
        {
            if (_paused)
            {
                Resume();
            }

            // 仿真：置位“允许启动”，让 EmptyStation 可以进入动作。
            _sim.SetInput("允许启动", true);

            // DoStep 只有在“待命/准备动作中”才返回 true。
            if (!DoStep(0))
            {
                _ctx.Ui.Log("启动失败：机器不在待命状态");
                return;
            }

            _station.DoStep(0);
            _ctx.Ui.SetMachineState("自动运行");
            _ctx.Ui.Log("自动运行开始");
        }

        /// <summary>
        /// 回 HOME。
        /// 先 Stop 让根节点回到待命，再分别触发根节点和工位的 DoHomeStep。
        /// </summary>
        public void DoHome()
        {
            Stop();
            _station.m_bHomeCompleted = false;
            DoHomeStep(0);
            _station.DoHomeStep(0);
            _ctx.Ui.SetMachineState("回HOME中");
            _ctx.Ui.Log("开始回 HOME");
        }

        /// <summary>
        /// 暂停流程。只停止调度推进，不改变节点状态。
        /// </summary>
        public void Pause()
        {
            if (_paused)
            {
                return;
            }

            _paused = true;
            _ctx.Ui.SetMachineState("暂停");
            _ctx.Ui.Log("流程已暂停");
        }

        /// <summary>
        /// 继续流程。
        /// </summary>
        public void Resume()
        {
            if (!_paused)
            {
                return;
            }

            _paused = false;
            _ctx.Ui.SetMachineState("自动运行");
            _ctx.Ui.Log("流程继续");
        }

        /// <summary>
        /// 停止自动运行，根节点和工位都回到待命。
        /// </summary>
        public override void Stop()
        {
            _sim.SetInput("允许启动", false);
            base.Stop();
            _station.Stop();
            _paused = false;
            _ctx.Ui.SetMachineState("待命");
        }

        /// <summary>
        /// 关闭调度线程。通常在窗体关闭时调用。
        /// 线程是后台线程，会在下一轮循环退出。
        /// </summary>
        public void Shutdown()
        {
            _running = false;
            _sim.SetInput("允许启动", false);
        }

        /// <summary>
        /// 根节点的自动步骤。骨架阶段不处理系统级逻辑。
        /// 后续可在这里加入按钮、安全门、急停、灯塔等系统逻辑。
        /// </summary>
        public override void StepCycle(ref double dbTime)
        {
        }

        /// <summary>
        /// 根节点的回 Home 步骤。
        /// 等工位回 Home 完成后，根节点自己才结束回 Home。
        /// </summary>
        public override void HomeCycle(ref double dbTime)
        {
            if (_station.GetStatus() == 狀態.待命 && _station.m_bHomeCompleted)
            {
                m_bHomeCompleted = true;
                m_Status = 狀態.待命;
                _ctx.Ui.SetMachineState("回HOME完成");
                _ctx.Ui.Log("回 HOME 完成");
            }
        }

        /// <summary>
        /// 调度线程主循环：约 10ms 调用一次 Tick。
        /// 暂停时跳过 Tick；异常写入日志并通过 UI 提示。
        /// </summary>
        private void SchedulerLoop()
        {
            while (_running)
            {
                DateTime now = DateTime.Now;
                double dt = (now - _lastTick).TotalMilliseconds;
                _lastTick = now;

                if (!_paused)
                {
                    try
                    {
                        Tick(this, ref dt);
                    }
                    catch (Exception ex)
                    {
                        _ctx.Log.Error(ex.ToString());
                        _ctx.Ui.ShowError(ex.Message);
                    }
                }

                Thread.Sleep(10);
            }
        }

        /// <summary>
        /// 递归驱动整棵流程树。
        /// Base.Cycle 只处理当前节点，不会自动遍历子节点，所以这里显式递归。
        /// </summary>
        private void Tick(Base node, ref double dt)
        {
            node.Cycle(ref dt);

            foreach (Base child in node.ChildList.Values)
            {
                Tick(child, ref dt);
            }
        }
    }
}
