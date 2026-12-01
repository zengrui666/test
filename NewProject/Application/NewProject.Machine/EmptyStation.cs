using System;
using Cowain.Framework;
using MotionBase;

namespace NewProject.Machine
{
    /// <summary>
    /// 空工位示例：演示新的流程写法。
    /// 它只依赖 IFlowContext，不访问窗体、静态配置或旧项目代码。
    /// </summary>
    public sealed class EmptyStation : Base
    {
        private enum Step
        {
            Start = 0,
            等待允许启动,
            动作中,
            完成,
        }

        private readonly IFlowContext _ctx;
        private readonly SimulationHardwareService _sim;
        private DateTime _actionStartedAt;

        public EmptyStation(Base parent, IFlowContext ctx, SimulationHardwareService sim)
            : base(parent, 0, "EmptyStation", "空工位", 0)
        {
            _ctx = ctx;
            _sim = sim;
        }

        public int CycleCount { get; private set; }

        public override void StepCycle(ref double dbTime)
        {
            switch ((Step)m_nStep)
            {
                case Step.Start:
                    if (!_sim.GetInput("允许启动"))
                    {
                        return;
                    }

                    _ctx.Ui.Log("空工位：开始动作");
                    _sim.SetOutput("动作输出", true);
                    _actionStartedAt = DateTime.Now;
                    m_nStep = (int)Step.动作中;
                    break;

                case Step.动作中:
                    if ((DateTime.Now - _actionStartedAt).TotalMilliseconds < 500)
                    {
                        return;
                    }

                    _sim.SetOutput("动作输出", false);
                    CycleCount++;
                    _ctx.Ui.Log("空工位：完成第 " + CycleCount + " 次动作");
                    m_nStep = (int)Step.完成;
                    break;

                case Step.完成:
                    m_nStep = (int)Step.Start;
                    break;
            }
        }

        public override void HomeCycle(ref double dbTime)
        {
            _sim.SetOutput("动作输出", false);
            m_nStep = (int)Step.等待允许启动;
            m_bHomeCompleted = true;
            m_Status = 狀態.待命;
            _ctx.Ui.Log("空工位：回 Home 完成");
        }
    }
}
