using System;
using System.Threading;
using Cowain.Framework;
using MotionBase;

namespace NewProject.Machine
{
    /// <summary>
    /// 新项目的机器根节点（骨架版）。
    /// 负责装配工位、管理 Home/自动/停止/暂停，并驱动整棵流程树。
    /// 当前使用 SimulationHardwareService，不依赖运动卡；接入真机时替换为 MotionBase 硬件实现。
    /// </summary>
    public sealed class MachineRoot : Base
    {
        private readonly MachineContext _ctx;
        private readonly SimulationHardwareService _sim;
        private readonly EmptyStation _station;
        private readonly object _schedulerGate = new object();

        private Thread _scheduler;
        private volatile bool _running;
        private volatile bool _paused;
        private DateTime _lastTick = DateTime.Now;

        public MachineRoot(MachineContext ctx, SimulationHardwareService sim)
            : base()
        {
            _ctx = ctx;
            _sim = sim;

            _station = new EmptyStation(this, ctx, sim);
            AddBase(ref _station.m_NowAddress);
        }

        public EmptyStation Station
        {
            get { return _station; }
        }

        public bool IsPaused
        {
            get { return _paused; }
        }

        public void Initialize()
        {
            _paused = false;
            Init();
            _ctx.Ui.SetMachineState("待命");
            _ctx.Ui.Log("机器初始化完成（仿真模式）");
        }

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

        public void StartAuto()
        {
            if (_paused)
            {
                Resume();
            }

            _sim.SetInput("允许启动", true);

            if (!DoStep(0))
            {
                _ctx.Ui.Log("启动失败：机器不在待命状态");
                return;
            }

            _station.DoStep(0);
            _ctx.Ui.SetMachineState("自动运行");
            _ctx.Ui.Log("自动运行开始");
        }

        public void DoHome()
        {
            Stop();
            _station.m_bHomeCompleted = false;
            DoHomeStep(0);
            _station.DoHomeStep(0);
            _ctx.Ui.SetMachineState("回HOME中");
            _ctx.Ui.Log("开始回 HOME");
        }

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

        public override void Stop()
        {
            _sim.SetInput("允许启动", false);
            base.Stop();
            _station.Stop();
            _paused = false;
            _ctx.Ui.SetMachineState("待命");
        }

        public void Shutdown()
        {
            _running = false;
            _sim.SetInput("允许启动", false);
        }

        public override void StepCycle(ref double dbTime)
        {
            // 根节点骨架：具体系统级逻辑（按钮、安全门、急停、灯塔）后续加入。
        }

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
