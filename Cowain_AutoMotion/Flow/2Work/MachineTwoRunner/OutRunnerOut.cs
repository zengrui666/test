using Cowain_AutoMotion.Flow;
using Cowain_AutoMotion.FormView._4弹窗;
using Cowain_Form.FormView;
using Cowain_Machine;
using MotionBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Cowain_AutoMotion.PopUpFroms;
using static Cowain_AutoMotion.RunnerIn;
using static Cowain_Machine.Flow.MErrorDefine;

namespace Cowain_AutoMotion
{
    public class OutRunnerOut : Base
    {
        public OutRunnerOut_HomeStep currentHomeStep;
        private OutRunnerOut_WorkStep currentWorkStep;
        /// <summary>
        /// 二号机允许出料放料信号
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
        /// <summary>
        /// 报警
        /// </summary>
        public static event Action<string> ShowshowHealth;

        public OutRunnerOut(Base parent) : base(parent, false)
        {
        }
        public enum OutRunnerOut_HomeStep
        {
            Start = 0,
            气缸复位,
            出料口位后顶升气缸复位,
            等待气缸复位完成,
            Completed
        }
        public enum OutRunnerOut_WorkStep
        {
            Start = 0,
            等待允许放料信号为false,
            出料口位气缸下降,
            出料口位阻挡气缸回,
            等待气缸下降完成,
            等待PLC出料完成,
            等待光电感应到物料,
            询问出料流道PLC信号,
            流道异常进行手动提料,
            出料口位阻挡气缸出,
            出料口位前顶升气缸上,
            气缸2顶升,
            机械手取料,
            等待机械手取料完成,
            切手动,
            再次询问出料流道PLC信号,
        }
        public override void HomeCycle(ref double dbTime)
        {
            currentHomeStep = (OutRunnerOut_HomeStep)m_nHomeStep;
            switch (currentHomeStep)
            {
                case OutRunnerOut_HomeStep.Start:
                    first = true;
                    m_bHomeCompleted = false;
                    //MachineDataDefine.machineState.isConnectPLC = true;
                    HardWareControl.getOutputIO(EnumParam_OutputIO.二号机询问流道下料).SetIO(false);
                    m_nHomeStep = (int)OutRunnerOut_HomeStep.气缸复位;
                    break;
                case OutRunnerOut_HomeStep.气缸复位:
                    HardWareControl.getValve(EnumParam_Valve.二号机出料前顶升气缸上).Open();
                    //HardWareControl.getValve(EnumParam_Valve.外侧出料口位阻挡气缸).Open();
                    //HardWareControl.getValve(EnumParam_Valve.出料口位后顶升气缸上).Close();
                    //HardWareControl.getValve(EnumParam_Valve.出料口位上下阻挡气缸).Open();
                    m_nHomeStep = (int)OutRunnerOut_HomeStep.出料口位后顶升气缸复位;
                    break;
                case OutRunnerOut_HomeStep.出料口位后顶升气缸复位:
                    //HardWareControl.getValve(EnumParam_Valve.出料口位前顶升气缸上).Open();
                    //HardWareControl.getValve(EnumParam_Valve.出料口位阻挡气缸).Open();
                    if (/*HardWareControl.getValve(EnumParam_Valve.外侧出料口位阻挡气缸).isIDLE()*/
                        HardWareControl.getValve(EnumParam_Valve.二号机出料前顶升气缸上).isIDLE())
                    {
                        //HardWareControl.getValve(EnumParam_Valve.外侧出料口位后顶升气缸上).Close();
                        //HardWareControl.getValve(EnumParam_Valve.外侧出料口位后顶升气缸上).Open();
                        m_nHomeStep = (int)OutRunnerOut_HomeStep.等待气缸复位完成;
                    }
                    //HardWareControl.getValve(EnumParam_Valve.出料口位上下阻挡气缸).Open();
                    break;
                case OutRunnerOut_HomeStep.等待气缸复位完成:
                    if (HardWareControl.getValve(EnumParam_Valve.二号机出料前顶升气缸上).isIDLE()
                       /*&& HardWareControl.getValve(EnumParam_Valve.外侧出料口位阻挡气缸).isIDLE()
                       && HardWareControl.getValve(EnumParam_Valve.外侧出料口位后顶升气缸上).isIDLE()
                       && HardWareControl.getValve(EnumParam_Valve.外侧出料口位后顶升气缸上).isIDLE()*/
                       )
                    {
                        m_nHomeStep = (int)OutRunnerOut_HomeStep.Completed;
                    }
                    break;
                case OutRunnerOut_HomeStep.Completed:
                    m_bHomeCompleted = true;
                    LogAuto.Notify("流道出料工位复位完成！", (int)MachineStation.主监控, LogLevel.Info);
                    m_Status = 狀態.待命;
                    break;
            }
        }
        public override void StepCycle(ref double dbTime)
        {
            currentWorkStep = (OutRunnerOut_WorkStep)m_nStep;
            if (MachineDataDefine.pause)
            {
                switch (currentWorkStep)
                {
                    case OutRunnerOut_WorkStep.Start:
                        if (HardWareControl.getInputIO(EnumParam_InputIO.二号机出料阻挡感应信号).GetValue() && first == true)
                        {
                            LogAuto.Notify("启动时，出料口位阻挡气缸回！", (int)MachineStation.主监控, LogLevel.Info);
                            m_nStep = (int)OutRunnerOut_WorkStep.出料口位阻挡气缸回;

                        }
                        else
                        {
                            LogAuto.Notify("等待允许放料信号为false！", (int)MachineStation.主监控, LogLevel.Info);
                            m_nStep = (int)OutRunnerOut_WorkStep.等待允许放料信号为false;
                        }
                        first = false;
                        break;
                    case OutRunnerOut_WorkStep.等待允许放料信号为false:
                        if (OutRunnerOut.outputDownProduct == false)
                        {
                            LogAuto.Notify("询问流道下料，开始往流道出料！", (int)MachineStation.主监控, LogLevel.Info);
                            overTime = DateTime.Now;
                            m_nStep = (int)OutRunnerOut_WorkStep.询问出料流道PLC信号;
                        }
                        break;
                    case OutRunnerOut_WorkStep.询问出料流道PLC信号:
                        HardWareControl.getOutputIO(EnumParam_OutputIO.二号机询问流道下料).SetIO(true);
                        bool P = HardWareControl.getInputIO(EnumParam_InputIO.二号机PLC要料信号).GetValue();
                        if (HardWareControl.getInputIO(EnumParam_InputIO.二号机PLC要料信号).GetValue()||!MachineDataDefine.machineState.isConnectPLC)
                        {
                            LogAuto.Notify("外侧PLC要料信号！" + P, (int)MachineStation.主监控, LogLevel.Info);
                            //if (!MachineDataDefine.machineState.isConnectPLC)
                            //{
                            //    LogAuto.Notify($"外部流道信号{P}！,自动启用外部流道，退出手动提料出料模式", (int)MachineStation.主监控, LogLevel.Info);
                            //    MachineDataDefine.machineState.isConnectPLC = true;
                            //}
                            m_nStep = (int)OutRunnerOut_WorkStep.出料口位气缸下降;
                        }
                        else if (MachineDataDefine.machineState.b_UseNullRun)
                        {
                            LogAuto.Notify("空跑模式，出料口位前顶升气缸下！", (int)MachineStation.主监控, LogLevel.Info);
                            m_nStep = (int)OutRunnerOut_WorkStep.出料口位气缸下降;
                        }
                        else if (overTime.AddSeconds(45) < DateTime.Now)
                        {
                            LogAuto.Notify("等待PLC出料信号超时！", (int)MachineStation.主监控, LogLevel.Info);
                            HardWareControl.getOutputIO(EnumParam_OutputIO.二号机询问流道下料).SetIO(false);
                            Error pError = new Error(ref this.m_NowAddress, "等待PLC出料信号超时！", "", (int)MErrorCode.外部流道报警信号异常);
                            pError.AddErrSloution("再试一次,流道继续出料！", (int)OutRunnerOut_WorkStep.再次询问出料流道PLC信号);
                            pError.AddErrSloution("屏蔽流道，开启手动提料！", (int)OutRunnerOut_WorkStep.流道异常进行手动提料);
                            pError.ErrorHappen(ref pError, Error.ErrorType.錯誤);
                        }
                        else if (!MachineDataDefine.machineState.isConnectPLC && overTime.AddSeconds(1) < DateTime.Now)
                        {
                            LogAuto.Notify("强制后站流道下料！", (int)MachineStation.主监控, LogLevel.Info);
                            formInfors.details = "出料流道已屏蔽，请手动提取物料！";
                            frm_Main.upFroms.FormShowAction(formInfors);
                            m_nStep = (int)OutRunnerOut_WorkStep.出料口位气缸下降;
                        }
                        break;
                    case OutRunnerOut_WorkStep.再次询问出料流道PLC信号:
                        LogAuto.Notify("再次询问流道下料，开始往流道出料！", (int)MachineStation.主监控, LogLevel.Info);
                        overTime = DateTime.Now.AddSeconds(-35);
                        m_nStep = (int)OutRunnerOut_WorkStep.询问出料流道PLC信号;
                        break;
                    case OutRunnerOut_WorkStep.流道异常进行手动提料:
                        LogAuto.Notify("开始强制后站流道下料，进行手动提料！", (int)MachineStation.主监控, LogLevel.Info);
                        //MachineDataDefine.machineState.isConnectPLC = false;
                        m_nStep = (int)OutRunnerOut_WorkStep.出料口位气缸下降;
                        break;
                    case OutRunnerOut_WorkStep.出料口位气缸下降:
                        if (!HardWareControl.getInputIO(EnumParam_InputIO.二号机出料阻挡感应信号).GetValue() || MachineDataDefine.machineState.b_UseNullRun)
                        {
                            LogAuto.Notify("出料口位前顶升气缸下！", (int)MachineStation.主监控, LogLevel.Info);
                            HardWareControl.getValve(EnumParam_Valve.二号机出料前顶升气缸上).Close();
                            overTime = DateTime.Now;
                            m_nStep = (int)OutRunnerOut_WorkStep.出料口位阻挡气缸回;
                        }
                        else if (HardWareControl.getInputIO(EnumParam_InputIO.二号机出料阻挡感应信号).GetValue() && timerDelay.Enabled == false)
                        {
                            ShowshowHealth("出料阻挡感应器，异常遮挡，无法出料！");
                            timerDelay.Enabled = false;
                            timerDelay.Interval = 3000;
                            timerDelay.Start();
                        }
                        break;
                    case OutRunnerOut_WorkStep.出料口位阻挡气缸回:
                        bool a = HardWareControl.getValve(EnumParam_Valve.二号机出料前顶升气缸上).isIDLE();
                        if (a != true)
                        {
                            break;
                        }
                        if ((HardWareControl.getInputIO(EnumParam_InputIO.二号机出料阻挡感应信号).GetValue()) || MachineDataDefine.machineState.b_UseNullRun)
                        {
                            LogAuto.Notify("出料口位前顶升气缸上！", (int)MachineStation.主监控, LogLevel.Info);
                            HardWareControl.getValve(EnumParam_Valve.二号机出料前顶升气缸上).Open();
                            HardWareControl.getOutputIO(EnumParam_OutputIO.二号机询问流道下料).SetIO(false);
                            m_nStep = (int)OutRunnerOut_WorkStep.等待气缸下降完成;
                        }
                        else if (overTime.AddSeconds(6) < DateTime.Now)
                        {
                            overTime = DateTime.Now;
                            ShowshowHealth("出料前顶升气缸到出料载具感应器，物料超时报警");
                        }
                        break;
                    case OutRunnerOut_WorkStep.等待气缸下降完成:
                        if (HardWareControl.getValve(EnumParam_Valve.二号机出料前顶升气缸上).isIDLE())
                        {
                            overTime = DateTime.MinValue;
                            LogAuto.Notify("后龙门可放料！", (int)MachineStation.主监控, LogLevel.Info);
                            OutRunnerOut.outputDownProduct = true;
                            timerDelay.Enabled = false;
                            timerDelay.Interval = 8000;
                            timerDelay.Start();
                            m_nStep = (int)OutRunnerOut_WorkStep.等待PLC出料完成;
                        }
                        break;
                    case OutRunnerOut_WorkStep.等待PLC出料完成:
                        if (!HardWareControl.getInputIO(EnumParam_InputIO.二号机PLC要料信号).GetValue())
                        {
                            LogAuto.Notify("PLC出料完成！", (int)MachineStation.主监控, LogLevel.Info);
                            m_nStep = (int)OutRunnerOut_WorkStep.Start;
                        }
                        else if ((timerDelay.Enabled == false && HardWareControl.getInputIO(EnumParam_InputIO.二号机PLC要料信号).GetValue())
                            || !MachineDataDefine.machineState.isConnectPLC)
                        {
                            timerDelay.Enabled = false;
                            timerDelay.Interval = 5000;
                            timerDelay.Start();
                            ShowshowHealth("外部流道出料超时，检查流道连接处是否卡料");
                        }
                        break;
                    #region 取消
                    case OutRunnerOut_WorkStep.等待光电感应到物料:
                        {
                            timerDelay.Enabled = false;
                            timerDelay.Interval = 500;
                            timerDelay.Start();
                            m_nStep = (int)OutRunnerOut_WorkStep.出料口位阻挡气缸出;
                        }
                        break;
                    case OutRunnerOut_WorkStep.出料口位阻挡气缸出:
                        {
                            LogAuto.Notify("出料口位阻挡气缸上、出料口位上下阻挡气缸下！", (int)MachineStation.主监控, LogLevel.Info);
                            m_nStep = (int)OutRunnerOut_WorkStep.气缸2顶升;
                        }
                        break;
                    case OutRunnerOut_WorkStep.气缸2顶升:
                        if (timerDelay.Enabled == false/*&& !HardWareControl.getInputIO(EnumParam_InputIO.外侧出料口位后到位信号).GetValue()*/)
                        {
                            timerDelay.Enabled = false;
                            timerDelay.Interval = 1500;
                            timerDelay.Start();
                            m_nStep = (int)OutRunnerOut_WorkStep.机械手取料;
                        }
                        break;
                    case OutRunnerOut_WorkStep.机械手取料:
                        if (timerDelay.Enabled == false)
                        {
                            //HardWareControl.getValve(EnumParam_Valve.外侧出料口位后顶升气缸上).Open();
                            m_nStep = (int)OutRunnerOut_WorkStep.Start;
                            // }
                        }
                        break;
                    case OutRunnerOut_WorkStep.等待机械手取料完成:

                        if (MachineDataDefine.machineState.isConnectPLC)
                        {
                            // if (HardWareControl.getInputIO(EnumParam_InputIO.出料口位后到位信号).GetValue() != true && HardWareControl.getInputIO(EnumParam_InputIO.机械手取料完成信号).GetValue())

                            //{
                            //    //  LogAuto.Notify("机械手取料信号关闭！" + bb, (int)MachineStation.主监控, LogLevel.Info);
                            //    LogAuto.Notify("机械手取料信号关闭&&出料口位后顶升气缸下！", (int)MachineStation.主监控, LogLevel.Info);
                            //    //取料完成后，把气缸下降
                            //    HardWareControl.getOutputIO(EnumParam_OutputIO.机械手取料信号).SetIO(false);
                            //    HardWareControl.getValve(EnumParam_Valve.出料口位后顶升气缸上).Close();
                            //    m_nStep = (int)OutRunnerOut_WorkStep.Start;
                            //    break;
                            //}
                            if (MachineDataDefine.RobotDownError)
                            {
                                //HardWareControl.getOutputIO(EnumParam_OutputIO.机械手取料信号).SetIO(false);
                                //Error pError = new Error(ref this.m_NowAddress, "机械手宕机", "", (int)MErrorCode.后站机械手宕机);
                                //pError.AddErrSloution("Retry", (int)OutRunnerOut_WorkStep.机械手取料);
                                //pError.AddErrSloution("手动取料", (int)OutRunnerOut_WorkStep.切手动);
                                //pError.ErrorHappen(ref pError, Error.ErrorType.錯誤);
                                //break;
                            }

                        }
                        else
                        {
                            //  LogAuto.Notify("未启用机械手！", (int)MachineStation.主监控, LogLevel.Info);
                            //if (HardWareControl.getInputIO(EnumParam_InputIO.二号机出料口位后到位信号).GetValue() != true)
                            {
                                LogAuto.Notify("未启用机械手，出料口位后顶升气缸下！", (int)MachineStation.主监控, LogLevel.Info);
                                //HardWareControl.getValve(EnumParam_Valve.外侧出料口位后顶升气缸上).Close();

                                //OutRunnerOut.outputDownProduct = true;
                                m_nStep = (int)OutRunnerOut_WorkStep.Start;
                            }
                        }
                        break;

                    case OutRunnerOut_WorkStep.切手动:
                        //MachineDataDefine.machineState.isConnectPLC = false;
                        //HardWareControl.getOutputIO(EnumParam_OutputIO.机械手取料信号).SetIO(false);
                        //MachineDataDefine.RobotDownForm = false;
                        m_nStep = (int)OutRunnerOut_WorkStep.等待机械手取料完成;
                        break;

                        #endregion
                }
            }
        }
        public override bool DoStep(int iStep)
        {
            return base.DoStep(iStep);
        }

        PopUpFroms.FormInfors formInfors;

    }
}
