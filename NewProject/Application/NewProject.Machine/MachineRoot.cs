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
        ///
        /// 当前只有一个工位，所以直接对根节点和 _station 调用 DoStep。
        /// 增加到多个工位时，不要在这里递归 ChildList 全部 DoStep：
        /// 应在 StepCycle 中按安全条件和工艺顺序逐个启动（见 StepCycle 注释）。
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
        ///
        /// 多工位时不要在这里递归所有子节点 DoHomeStep：
        /// 应在 HomeCycle 中按“先安全位、再缩回气缸、最后轴回原点”的顺序编排
        /// （见 HomeCycle 注释）。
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
        /// 停止自动运行。
        ///
        /// 安全原则：停止要尽快作用到整棵子树，因此这里递归停止所有子节点，
        /// 最后再停止根节点自身。
        ///
        /// 注意：StopSubtree 只对子节点调用 Stop，不对 this 调用，
        /// 避免再次进入本方法造成无限递归。
        /// </summary>
        public override void Stop()
        {
            _sim.SetInput("允许启动", false);

            // 先递归停止所有子节点（含孙节点），最后停根节点自身。
            StopSubtree(this);
            base.Stop();

            _paused = false;
            _ctx.Ui.SetMachineState("待命");
        }

        /// <summary>
        /// 递归停止 node 的所有子节点。
        /// 不调用 node.Stop()，由调用方决定是否停止 node 自身。
        /// 停止顺序：先停最深层子节点，再停上层节点。
        /// </summary>
        private static void StopSubtree(Base node)
        {
            foreach (Base child in node.ChildList.Values)
            {
                StopSubtree(child);
                child.Stop();
            }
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
        ///
        /// 多工位启动编排示例（示意，实际工位名按新项目替换）：
        ///
        /// private enum RootStep
        /// {
        ///     Start = 0,
        ///     等待安全条件,
        ///     启动入料,
        ///     启动取料,
        ///     启动对位,
        ///     启动出料,
        ///     运行,
        /// }
        ///
        /// switch ((RootStep)m_nStep)
        /// {
        ///     case RootStep.等待安全条件:
        ///         if (!IsSafe()) return;              // 安全门/气压/急停等
        ///         m_nStep = (int)RootStep.启动入料;
        ///         break;
        ///
        ///     case RootStep.启动入料:
        ///         if (_runnerIn.DoStep(0))            // 只在待命时成功
        ///             m_nStep = (int)RootStep.启动取料;
        ///         break;
        ///
        ///     case RootStep.启动取料:
        ///         if (_axisTakeIn.isIDLE() && _axisTakeIn.DoStep(0))
        ///             m_nStep = (int)RootStep.启动对位;
        ///         break;
        ///
        ///     // ... 对位、出料、流道管理依次启动
        /// }
        ///
        /// 关键原则：
        /// - 不要在这里递归调用所有子节点的 DoStep；
        /// - 每个子节点只在“待命且前置条件满足”时启动；
        /// - 启动顺序与工艺/安全相关，不要一次性全部启动。
        /// </summary>
        public override void StepCycle(ref double dbTime)
        {
        }

        /// <summary>
        /// 根节点的回 Home 步骤。
        /// 等工位回 Home 完成后，根节点自己才结束回 Home。
        ///
        /// 多工位回原建议顺序（示意）：
        /// 1. 判断安全位（夹爪松开、顶升下降、无载具）；
        /// 2. 缩回气缸/压板，避免轴运动时碰撞；
        /// 3. 按顺序调用子工位 DoHomeStep(0)：
        ///    - 入料/出料流道；
        ///    - 取料轴；
        ///    - 对位站；
        ///    - 流道管理；
        /// 4. 等待各子工位 GetStatus()==待命 或 isIDLE() 后，再进入下一步；
        /// 5. 全部完成后，根节点置待命并置 m_bHomeCompleted。
        ///
        /// 不要一次性递归所有子节点 DoHomeStep：回原顺序和碰撞风险强相关。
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
