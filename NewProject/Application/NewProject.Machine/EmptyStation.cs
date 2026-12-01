using Cowain.Framework;
using MotionBase;

namespace NewProject.Machine
{
    /// <summary>
    /// 空工位示例，用来演示新流程的写法。
    ///
    /// 行为：
    /// - 等待仿真输入“允许启动”；
    /// - 置位“动作输出”500ms，然后复位；
    /// - 每完成一次动作，CycleCount 加 1；
    /// - 输入一直为 true 时会持续循环。
    ///
    /// 关键点：
    /// - 继承 MotionBase.Base，使用 StepCycle/HomeCycle 状态机；
    /// - 只通过 IFlowContext 访问硬件和 UI；
    /// - 不访问 frm_Main、MachineDataDefine、HIVE 单例等旧静态入口。
    /// </summary>
    public sealed class EmptyStation : Base
    {
        /// <summary>
        /// 工位步骤。
        /// 数值会被写入 Base.m_nStep，因此保持显式从 0 开始。
        /// </summary>
        private enum Step
        {
            /// <summary>等待允许启动。</summary>
            Start = 0,

            /// <summary>已收到启动信号，等待流程调度。</summary>
            等待允许启动,

            /// <summary>动作执行中，保持 500ms。</summary>
            动作中,

            /// <summary>本次动作完成，准备下一次循环。</summary>
            完成,
        }

        /// <summary>流程上下文（硬件、日志、MES、UI 等）。</summary>
        private readonly IFlowContext _ctx;

        /// <summary>仿真硬件；真实项目改为 IHardwareService 或更细的接口。</summary>
        private readonly SimulationHardwareService _sim;

        /// <summary>
        /// 非阻塞等待，替代旧项目的 timerDelay。
        /// 这里用它表达“动作保持 500ms”。
        /// </summary>
        private readonly FlowWait _wait = new FlowWait();

        /// <summary>
        /// 创建工位。
        /// </summary>
        /// <param name="parent">父节点（MachineRoot）。</param>
        /// <param name="ctx">流程上下文。</param>
        /// <param name="sim">仿真硬件。</param>
        public EmptyStation(Base parent, IFlowContext ctx, SimulationHardwareService sim)
            : base(parent, 0, "EmptyStation", "空工位", 0)
        {
            _ctx = ctx;
            _sim = sim;
        }

        /// <summary>已完成动作次数，供骨架界面显示。</summary>
        public int CycleCount { get; private set; }

        /// <summary>
        /// 自动流程状态机。Base.Cycle 在状态为“動作中”时会调用这里。
        /// </summary>
        public override void StepCycle(ref double dbTime)
        {
            switch ((Step)m_nStep)
            {
                case Step.Start:
                    // 没有“允许启动”信号时保持当前步骤，不动作。
                    if (!_sim.GetInput("允许启动"))
                    {
                        return;
                    }

                    _ctx.Ui.Log("空工位：开始动作");
                    _sim.SetOutput("动作输出", true);

                    // 开始 500ms 非阻塞等待；后续 tick 通过 IsWaiting 判断。
                    _wait.Start(500);
                    m_nStep = (int)Step.动作中;
                    break;

                case Step.动作中:
                    // 500ms 未到：本次 tick 直接结束，不阻塞调度线程。
                    if (_wait.IsWaiting)
                    {
                        return;
                    }

                    _sim.SetOutput("动作输出", false);
                    CycleCount++;
                    _ctx.Ui.Log("空工位：完成第 " + CycleCount + " 次动作");
                    m_nStep = (int)Step.完成;
                    break;

                case Step.完成:
                    // 回到 Start；StartAuto 已把“允许启动”保持为 true，因此会继续循环。
                    m_nStep = (int)Step.Start;
                    break;
            }
        }

        /// <summary>
        /// 回 Home 状态机。Base.Cycle 在状态为“回HOME中”时会调用这里。
        /// 骨架里只做：复位输出、标记完成、回到待命。
        /// </summary>
        public override void HomeCycle(ref double dbTime)
        {
            _wait.Cancel();
            _sim.SetOutput("动作输出", false);
            m_nStep = (int)Step.等待允许启动;
            m_bHomeCompleted = true;
            m_Status = 狀態.待命;
            _ctx.Ui.Log("空工位：回 Home 完成");
        }
    }
}
