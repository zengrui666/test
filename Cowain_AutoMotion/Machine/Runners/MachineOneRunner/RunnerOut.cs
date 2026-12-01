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
using static Cowain_AutoMotion.Machine.MErrorDefine;

namespace Cowain_AutoMotion.Machine
{
    public class RunnerOut : Base
    {
        public RunnerOut_HomeStep currentHomeStep;
        private RunnerOut_WorkStep currentWorkStep;
        /// <summary>
        /// 允许出料放料信号
        /// </summary>
        public static bool outputDownProduct = true;
        /// <summary>
        ///     启动第一次作料
        /// </summary>
        public static bool first = true;
        /// <summary>
        /// sensor之间的超时管控
        /// </summary>
        private DateTime overTime = DateTime.MinValue;
        private DateTime overTime2 = DateTime.MinValue;
        /// <summary>
        /// 报警
        /// </summary>
        public static event Action<string> ShowshowHealth;
        public RunnerOut(Base parent) : base(parent, false)
        {

        }
        public enum RunnerOut_HomeStep
        {
            Start = 0,
            气缸复位,
            出料口位后顶升气缸复位,
            等待气缸复位完成,
            Completed
        }
        public enum RunnerOut_WorkStep
        {
            Start = 0,
            等待允许放料信号为false,
            出料口位气缸下降,
            出料口位阻挡气缸回,
            等待气缸下降完成,
            等待光电感应到物料,
            出料口位阻挡气缸出,
            出料口位前顶升气缸上,
            气缸2顶升,
            机械手取料,
            等待机械手取料完成,
            切手动
        }
        public override void HomeCycle(ref double dbTime)
        {
            currentHomeStep = (RunnerOut_HomeStep)m_nHomeStep;
            switch (currentHomeStep)
            {
                case RunnerOut_HomeStep.Start:
                    first = true;
                    m_bHomeCompleted = false;
                    HardWareControl.getOutputIO(EnumParam_OutputIO.一号机询问流道下料).SetIO(false);
                    m_nHomeStep = (int)RunnerOut_HomeStep.气缸复位;
                    break;
                case RunnerOut_HomeStep.气缸复位:
                    HardWareControl.getValve(EnumParam_Valve.一号机出料前顶升气缸上).Open();                
                    m_nHomeStep = (int)RunnerOut_HomeStep.出料口位后顶升气缸复位;
                    break;
                case RunnerOut_HomeStep.出料口位后顶升气缸复位:               
                    if (HardWareControl.getValve(EnumParam_Valve.一号机出料前顶升气缸上).isIDLE())
                    {                     
                        m_nHomeStep = (int)RunnerOut_HomeStep.Completed;
                    }
                    break;
                case RunnerOut_HomeStep.Completed:
                    m_bHomeCompleted = true;
                    LogAuto.Notify("流道出料工位复位完成！", (int)MachineStation.主监控, LogLevel.Info);
                    m_Status = 狀態.待命;
                    break;
            }
        }
        public override void StepCycle(ref double dbTime)
        {
            currentWorkStep = (RunnerOut_WorkStep)m_nStep;
            if (MachineDataDefine.pause)
            {
                switch (currentWorkStep)
                {
                    case RunnerOut_WorkStep.Start:
                        if (HardWareControl.getInputIO(EnumParam_InputIO.一号机出料阻挡感应信号).GetValue() && first == true)
                        {
                            LogAuto.Notify("启动时，出料口位阻挡气缸回！", (int)MachineStation.主监控, LogLevel.Info);
                            m_nStep = (int)RunnerOut_WorkStep.出料口位阻挡气缸回;

                        }
                        else
                        {
                            m_nStep = (int)RunnerOut_WorkStep.等待允许放料信号为false;
                        }
                        first = false;
                        break;
                    case RunnerOut_WorkStep.等待允许放料信号为false:
                        if ((RunnerOut.outputDownProduct == false && MachineDataDefine.machineState.b_UseStation1) ||
                            (OutRunnerOut.outputDownProduct == false && MachineDataDefine.machineState.b_UseStation2))
                        {
                            LogAuto.Notify("后龙门放料完成，出料前顶升气缸准备下降！", (int)MachineStation.主监控, LogLevel.Info);
                            overTime = DateTime.Now;
                            overTime2 = DateTime.Now;
                            timerDelay.Enabled = false;
                            timerDelay.Interval = 3000;
                            timerDelay.Start();
                            m_nStep = (int)RunnerOut_WorkStep.出料口位气缸下降;
                        }
                        break;
                    case RunnerOut_WorkStep.出料口位气缸下降:
                        if (RunnerOutBuffer.outputProduct && !HardWareControl.getInputIO(EnumParam_InputIO.一号机出料缓存到位信号).GetValue() || MachineDataDefine.machineState.b_SignalMode)
                        {
                            //当设备是单机模式时，此处开始向外部流道要料
                            if (MachineDataDefine.machineState.b_SignalMode)
                            {
                                //这里增加向外部流道询问下料的流程
                                if (!MachineDataDefine.machineState.b_UseNullRun)
                                {
                                    HardWareControl.getOutputIO(EnumParam_OutputIO.一号机询问流道下料).SetIO(true);
                                }
                                if (HardWareControl.getInputIO(EnumParam_InputIO.一号机出料后到位信号).GetValue()
                                    && HardWareControl.getInputIO(EnumParam_InputIO.一号机PLC要料信号).GetValue()
                                    || !MachineDataDefine.machineState.isConnectPLC
                                    || MachineDataDefine.machineState.b_UseNullRun)
                                {
                                    HardWareControl.getValve(EnumParam_Valve.一号机出料前顶升气缸上).Close();
                                    overTime = DateTime.Now;
                                    overTime2 = DateTime.Now;
                                    m_nStep = (int)RunnerOut_WorkStep.出料口位阻挡气缸回;
                                }
                            }
                            else
                            {
                                if ((!HardWareControl.getInputIO(EnumParam_InputIO.一号机出料阻挡感应信号).GetValue() || MachineDataDefine.machineState.b_UseNullRun))
                                {
                                    LogAuto.Notify("收到出料信号，出料前顶升气缸下降！", (int)MachineStation.主监控, LogLevel.Info);
                                    HardWareControl.getValve(EnumParam_Valve.一号机出料前顶升气缸上).Close();
                                    overTime = DateTime.Now;
                                    overTime2 = DateTime.Now;
                                    m_nStep = (int)RunnerOut_WorkStep.出料口位阻挡气缸回;
                                }
                                else if (timerDelay.Enabled == false)
                                {
                                    timerDelay.Enabled = false;
                                    timerDelay.Interval = 3000;
                                    timerDelay.Start();
                                    ShowshowHealth("一号机出料阻挡感应信号感应器，异常遮挡！");
                                }
                            }
                        }
                        break;
                    case RunnerOut_WorkStep.出料口位阻挡气缸回:
                        if (!HardWareControl.getValve(EnumParam_Valve.一号机出料前顶升气缸上).isIDLE())
                        {
                            break;
                        }
                        if ((HardWareControl.getInputIO(EnumParam_InputIO.一号机出料阻挡感应信号).GetValue()) || MachineDataDefine.machineState.b_UseNullRun)
                        {
                            LogAuto.Notify("出料口位前顶升气缸上&&出料口位阻挡气缸下！", (int)MachineStation.主监控, LogLevel.Info);

                            //单机模式
                            if (MachineDataDefine.machineState.b_SignalMode)
                            {
                                HardWareControl.getOutputIO(EnumParam_OutputIO.一号机询问流道下料).SetIO(false);
                            }

                            HardWareControl.getValve(EnumParam_Valve.一号机出料前顶升气缸上).Open();
                            m_nStep = (int)RunnerOut_WorkStep.等待气缸下降完成;
                        }
                        else if (HardWareControl.getInputIO(EnumParam_InputIO.一号机出料缓存到位信号).GetValue())
                        {
                            LogAuto.Notify("出料载具感应失败，出料缓存到位信号有料，默认出料口位前顶升气缸上", (int)MachineStation.主监控, LogLevel.Info);
                            LogAuto.Notify("出料口位前顶升气缸上&&出料口位阻挡气缸下！", (int)MachineStation.主监控, LogLevel.Info);
                            HardWareControl.getValve(EnumParam_Valve.一号机出料前顶升气缸上).Open();
                            m_nStep = (int)RunnerOut_WorkStep.等待气缸下降完成;
                        }
                        else if ((overTime.AddSeconds(10) < DateTime.Now && MachineDataDefine.machineState.b_UseStation1) ||
                            (overTime2.AddSeconds(10) < DateTime.Now && MachineDataDefine.machineState.b_UseStation2))
                        {
                            overTime = DateTime.Now;
                            overTime2 = DateTime.Now;
                            ShowshowHealth("出料前顶升气缸到出料载具感应器，物料超时报警");
                        }
                        break;
                    case RunnerOut_WorkStep.等待气缸下降完成:
                        if (HardWareControl.getValve(EnumParam_Valve.一号机出料前顶升气缸上).isIDLE())
                        {
                            overTime = DateTime.MinValue;
                            overTime2 = DateTime.MinValue;
                            RunnerOutBuffer.overTime2 = DateTime.Now;
                            LogAuto.Notify("后龙门可放料！", (int)MachineStation.主监控, LogLevel.Info);
                            RunnerOutBuffer.outputProduct = false;
                            RunnerOut.outputDownProduct = true;
                            m_nStep = (int)RunnerOut_WorkStep.Start;
                        }
                        break;
                }
            }
        }
    }
}
