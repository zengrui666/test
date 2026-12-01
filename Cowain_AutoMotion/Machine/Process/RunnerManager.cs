using Cowain_AutoMotion.UI;
using Cowain_AutoMotion.Machine;
using Cowain_AutoMotion.Mes;
using Cowain_AutoMotion.Infrastructure;
using Cowain_AutoMotion.Shared;
using MotionBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cowain_AutoMotion.Machine
{
    public class RunnerManager : Base
    {
        public PlcRunnerIn_HomeStep currentHomeStep;
        private PlcRunnerIn_WorkStep currentWorkStep;
        public string station = "1";
        public RunnerManager(Base parent, string station) : base(parent, false)
        {
            if (station == "1")
            {
                PlcRunnerIn workProcess_PlcRunnerIn;
                workProcess_PlcRunnerIn = new Cowain_AutoMotion.Machine.PlcRunnerIn(this);
                AddBase(ref workProcess_PlcRunnerIn.m_NowAddress);
                RunnerOut workProcess_RunnerOut;
                workProcess_RunnerOut = new Cowain_AutoMotion.Machine.RunnerOut(this);
                AddBase(ref workProcess_RunnerOut.m_NowAddress);

                //单机模式
                if (!MachineDataDefine.machineState.b_SignalMode)
                {
                    RunnerOutBuffer workProcess_RunnerOutBuffer;
                    workProcess_RunnerOutBuffer = new Cowain_AutoMotion.Machine.RunnerOutBuffer(this);
                    AddBase(ref workProcess_RunnerOutBuffer.m_NowAddress);
                }
            }
            else
            {
                OutPlcRunnerIn workProcess_OutPlcRunnerIn;
                workProcess_OutPlcRunnerIn = new OutPlcRunnerIn(this);
                AddBase(ref workProcess_OutPlcRunnerIn.m_NowAddress);
                OutRunnerOut workProcess_OutRunnerOut;
                workProcess_OutRunnerOut = new Cowain_AutoMotion.Machine.OutRunnerOut(this);
                AddBase(ref workProcess_OutRunnerOut.m_NowAddress);
                RunnerInBuffer workProcess_RunnerInBuffer;
                workProcess_RunnerInBuffer = new Cowain_AutoMotion.Machine.RunnerInBuffer(this);
                AddBase(ref workProcess_RunnerInBuffer.m_NowAddress);
            }
        }
        public enum PlcRunnerIn_HomeStep
        {
            Start = 0,
            气缸回原点,
            等待气缸回原点完成,
            Completed
        }
        public enum PlcRunnerIn_WorkStep
        {
            Start = 0,
            完成,
        }

        public override void HomeCycle(ref double dbTime)
        {
            currentHomeStep = (PlcRunnerIn_HomeStep)m_nHomeStep;
            switch (currentHomeStep)
            {
                case PlcRunnerIn_HomeStep.Start:
                    foreach (KeyValuePair<int, Base> item in ChildList)
                    {
                        item.Value.DoHomeStep(0);
                    }
                    m_nHomeStep = (int)PlcRunnerIn_HomeStep.Completed;
                    break;
                case PlcRunnerIn_HomeStep.Completed:
                    bool b_HomeCompleted = true;
                    foreach (KeyValuePair<int, Base> item in ChildList)
                    {
                        b_HomeCompleted= b_HomeCompleted&& item.Value.GetHomeCompleted();
                    }
                    if(b_HomeCompleted)
                    {
                        m_bHomeCompleted = true;
                        m_Status = 狀態.待命;
                    }
                    break;
            }
        }
        public override void StepCycle(ref double dbTime)
        {
            currentWorkStep = (PlcRunnerIn_WorkStep)m_nStep;
            if (MachineDataDefine.pause)
            {
                switch (currentWorkStep)
                {
                    case PlcRunnerIn_WorkStep.Start:
                        foreach (KeyValuePair<int, Base> item in ChildList)
                        {
                            item.Value.DoStep(0);
                        }
                        m_nStep = (int)PlcRunnerIn_WorkStep.完成;
                        break;
                    case PlcRunnerIn_WorkStep.完成:
                        break;
                }
            }
        }
        public override void Stop()
        {
            foreach (KeyValuePair<int,Base> item in ChildList)
            {
                item.Value.Stop();
            }
            base.Stop();
        }
        public override bool DoStep(int iStep)
        {
            return base.DoStep(iStep);
        }
    }
}
