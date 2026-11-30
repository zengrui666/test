using Cowain_AutoMotion.Flow;
using Cowain_Form.FormView;
using Cowain_Machine;
using MotionBase;
using System;
using static Cowain_Machine.Flow.MErrorDefine;
using Cowain_AutoMotion.FormView._4弹窗;
using System.Windows.Forms;

namespace Cowain_AutoMotion
{
    public class RunnerOutBuffer : Base
    {
        public RunnerOutBuffer_HomeStep currentHomeStep;
        private RunnerOutBuffer_WorkStep currentWorkStep;

        private bool first;
        /// <summary>
        /// 允许出料放料信号
        /// </summary>
        public static bool outputProduct = true;

        public static bool 中间流道打开 = false;
        /// <summary>
        /// sensor之间的超时管控
        /// </summary>
        private DateTime overTime = DateTime.MinValue;

        /// <summary>
        /// 中间流道的超时管控
        /// </summary>
        public static DateTime overTime2 = DateTime.MinValue;
        /// <summary>
        /// 报警
        /// </summary>
        public static event Action<string> ShowshowHealth;
        public RunnerOutBuffer(Base parent) : base(parent, false)
        {
        }
        public enum RunnerOutBuffer_HomeStep
        {
            Start = 0,
            气缸复位,
            等待气缸复位完成,
            Completed
        }
        public enum RunnerOutBuffer_WorkStep
        {
            Start = 0,
            等待出料缓存到位信号,
            出料缓存阻挡气缸下降,
            出料缓存阻挡气缸上升,
            等待气缸上升完成,
            等待PLC出料完成,
            等待感应是有料,
            出料流道信号异常直接出料,
            询问出料流道PLC信号,
            再次询问出料流道PLC信号,
            流道异常进行手动提料,
        }
        public override void Cycle(ref double dbTime)
        {
            //if (m_Status == 狀態.動作中 && !HardWareControl.getInputIO(EnumParam_InputIO.一号机中间流道打开).GetValue())
            //{
            //    中间流道打开 = true;
            //    HardWareControl.getOutputIO(EnumParam_OutputIO.一号机中间流道步进运行).SetIO(false);
            //    LogAuto.Notify("一号机的中间流道被打开！", (int)MachineStation.主监控, LogLevel.Info);
            //    Error pError = new Error(ref this.m_NowAddress, "一号机的中间流道被打开！", "", (int)MErrorCode.中间流道异常);
            //    pError.AddErrSloution("Retry", (int)RunnerOutBuffer_WorkStep.Start);
            //    pError.ErrorHappen(ref pError, Error.ErrorType.錯誤);
            //}
            base.Cycle(ref dbTime);
        }
        public override void HomeCycle(ref double dbTime)
        {
            currentHomeStep = (RunnerOutBuffer_HomeStep)m_nHomeStep;
            switch (currentHomeStep)
            {
                case RunnerOutBuffer_HomeStep.Start:
                    m_nHomeStep = (int)RunnerOutBuffer_HomeStep.气缸复位;
                    break;
                case RunnerOutBuffer_HomeStep.气缸复位:
                    HardWareControl.getValve(EnumParam_Valve.一号机出料缓存阻挡气缸).Open();
                    m_nHomeStep = (int)RunnerOutBuffer_HomeStep.等待气缸复位完成;
                    break;
                case RunnerOutBuffer_HomeStep.等待气缸复位完成:
                    if (HardWareControl.getValve(EnumParam_Valve.一号机出料缓存阻挡气缸).isIDLE())
                    {
                        m_nHomeStep = (int)RunnerOutBuffer_HomeStep.Completed;
                    }
                    break;
                case RunnerOutBuffer_HomeStep.Completed:
                    m_bHomeCompleted = true;
                    LogAuto.Notify("流道出料工位复位完成！", (int)MachineStation.主监控, LogLevel.Info);
                    m_Status = 狀態.待命;
                    break;
            }
        }
        public override void StepCycle(ref double dbTime)
        {
            currentWorkStep = (RunnerOutBuffer_WorkStep)m_nStep;
            if (MachineDataDefine.pause)
            {
                switch (currentWorkStep)
                {
                    case RunnerOutBuffer_WorkStep.Start:
                        中间流道打开 = false;
                        HardWareControl.getOutputIO(EnumParam_OutputIO.一号机中间流道步进运行).SetIO(true);
                        HardWareControl.getOutputIO(EnumParam_OutputIO.一号机出料流道步进运行).SetIO(true);
                        if (!HardWareControl.getInputIO(EnumParam_InputIO.一号机出料缓存到位信号).GetValue() && first == true)
                        {
                            outputProduct = true;
                            m_nStep = (int)RunnerOutBuffer_WorkStep.出料缓存阻挡气缸上升;
                        }
                        else
                        {
                            m_nStep = (int)RunnerOutBuffer_WorkStep.等待感应是有料;
                        }
                        first = false;
                        break;
                    case RunnerOutBuffer_WorkStep.等待感应是有料:
                        if (HardWareControl.getInputIO(EnumParam_InputIO.一号机出料缓存到位信号).GetValue() || MachineDataDefine.machineState.b_UseNullRun)
                        {
                            timerDelay.Enabled = false;
                            timerDelay.Interval = 600;
                            timerDelay.Start();
                            LogAuto.Notify("出料缓存位感应有料信号！", (int)MachineStation.主监控, LogLevel.Info);
                            m_nStep = (int)RunnerOutBuffer_WorkStep.等待出料缓存到位信号;
                        }
                        else if (RunnerOutBuffer.outputProduct == false)
                        {
                            if (RunnerOutBuffer.overTime2.AddSeconds(15) < DateTime.Now)
                            {
                                RunnerOutBuffer.overTime2 = DateTime.Now;
                                ShowshowHealth("一号机中间流道，物料到位超时报警");
                            }
                        }
                        break;
                    case RunnerOutBuffer_WorkStep.等待出料缓存到位信号:
                        if (/*!outputProduct && */HardWareControl.getInputIO(EnumParam_InputIO.一号机出料缓存到位信号).GetValue()
                            && timerDelay.Enabled == false || MachineDataDefine.machineState.b_UseNullRun)
                        {
                            overTime = DateTime.Now;
                            RunnerOutBuffer.overTime2 = DateTime.MinValue;
                            LogAuto.Notify("出料缓存到位！", (int)MachineStation.主监控, LogLevel.Info);
                            m_nStep = (int)RunnerOutBuffer_WorkStep.询问出料流道PLC信号;
                        }
                        else if (!HardWareControl.getInputIO(EnumParam_InputIO.一号机出料缓存到位信号).GetValue())
                        {
                            LogAuto.Notify("出料缓存到位异常！", (int)MachineStation.主监控, LogLevel.Info);
                            m_nStep = (int)RunnerOutBuffer_WorkStep.等待感应是有料;
                        }
                        break;
                    case RunnerOutBuffer_WorkStep.询问出料流道PLC信号:
                        HardWareControl.getOutputIO(EnumParam_OutputIO.一号机询问流道下料).SetIO(true);
                        bool P = HardWareControl.getInputIO(EnumParam_InputIO.一号机PLC要料信号).GetValue();
                        if (HardWareControl.getInputIO(EnumParam_InputIO.一号机PLC要料信号).GetValue() || !MachineDataDefine.machineState.isConnectPLC)
                        {
                            LogAuto.Notify("出料流道PLC要料信号！" + P, (int)MachineStation.主监控, LogLevel.Info);
                            //if (!MachineDataDefine.machineState.isConnectPLC)
                            //{
                            //    LogAuto.Notify($"外部流道信号{P}！,自动启用外部流道，退出手动提料出料模式", (int)MachineStation.主监控, LogLevel.Info);
                            //    MachineDataDefine.machineState.isConnectPLC = true;
                            //}
                            m_nStep = (int)RunnerOutBuffer_WorkStep.出料缓存阻挡气缸下降;
                        }
                        else if (MachineDataDefine.machineState.b_UseNullRun)
                        {
                            LogAuto.Notify("空跑模式，出料缓存阻挡气缸下！", (int)MachineStation.主监控, LogLevel.Info);
                            m_nStep = (int)RunnerOutBuffer_WorkStep.出料缓存阻挡气缸下降;
                        }
                        else if (overTime.AddSeconds(45) < DateTime.Now)
                        {
                            LogAuto.Notify("等待PLC出料信号超时！", (int)MachineStation.主监控, LogLevel.Info);
                            HardWareControl.getOutputIO(EnumParam_OutputIO.一号机询问流道下料).SetIO(false);
                            Error pError = new Error(ref this.m_NowAddress, "等待PLC出料信号超时！", "", (int)MErrorCode.外部流道报警信号异常);
                            pError.AddErrSloution("再试一次,流道继续出料！", (int)RunnerOutBuffer_WorkStep.再次询问出料流道PLC信号);
                            pError.AddErrSloution("屏蔽流道，开启手动提料！", (int)RunnerOutBuffer_WorkStep.流道异常进行手动提料);
                            pError.ErrorHappen(ref pError, Error.ErrorType.錯誤);
                        }
                        else if (!MachineDataDefine.machineState.isConnectPLC && overTime.AddSeconds(1.5) < DateTime.Now)
                        {
                            LogAuto.Notify("强制后站流道下料！", (int)MachineStation.主监控, LogLevel.Info);
                            formInfors.details = "出料流道已屏蔽，请手动提取物料！";
                            frm_Main.upFroms.FormShowAction(formInfors);
                            m_nStep = (int)RunnerOutBuffer_WorkStep.出料缓存阻挡气缸下降;
                        }
                        break;
                    case RunnerOutBuffer_WorkStep.流道异常进行手动提料:
                        LogAuto.Notify("开始强制后站流道下料，进行手动提料！", (int)MachineStation.主监控, LogLevel.Info);
                        //MachineDataDefine.machineState.isConnectPLC = false;
                        m_nStep = (int)RunnerOutBuffer_WorkStep.出料缓存阻挡气缸下降;
                        break;
                    case RunnerOutBuffer_WorkStep.再次询问出料流道PLC信号:
                        LogAuto.Notify("再次询问流道下料，开始往流道出料！", (int)MachineStation.主监控, LogLevel.Info);
                        overTime = DateTime.Now.AddSeconds(-35);
                        m_nStep = (int)RunnerOutBuffer_WorkStep.询问出料流道PLC信号;
                        break;
                    case RunnerOutBuffer_WorkStep.出料缓存阻挡气缸下降:
                        LogAuto.Notify("一号机出料缓存阻挡气缸下！", (int)MachineStation.主监控, LogLevel.Info);
                        HardWareControl.getValve(EnumParam_Valve.一号机出料缓存阻挡气缸).Close();
                        RunnerOutBuffer.outputProduct = true;
                        timerDelay.Enabled = false;
                        timerDelay.Interval = 2500;
                        timerDelay.Start();
                        m_nStep = (int)RunnerOutBuffer_WorkStep.出料缓存阻挡气缸上升;
                        break;
                    case RunnerOutBuffer_WorkStep.出料缓存阻挡气缸上升:
                        if (timerDelay.Enabled == false && HardWareControl.getValve(EnumParam_Valve.一号机出料缓存阻挡气缸).isIDLE()
                            && (!HardWareControl.getInputIO(EnumParam_InputIO.一号机出料缓存到位信号).GetValue() || MachineDataDefine.machineState.b_UseNullRun))
                        {
                            LogAuto.Notify("一号机出料缓存阻挡气缸上！", (int)MachineStation.主监控, LogLevel.Info);
                            HardWareControl.getValve(EnumParam_Valve.一号机出料缓存阻挡气缸).Open();
                            HardWareControl.getOutputIO(EnumParam_OutputIO.一号机询问流道下料).SetIO(false);
                            m_nStep = (int)RunnerOutBuffer_WorkStep.等待气缸上升完成;
                        }
                        else if (timerDelay.Enabled == false && HardWareControl.getValve(EnumParam_Valve.一号机出料缓存阻挡气缸).isIDLE()
                               && HardWareControl.getInputIO(EnumParam_InputIO.一号机出料缓存到位信号).GetValue())
                        {
                            ShowshowHealth("一号机出料缓存到位信号感应器，异常遮挡！");
                            timerDelay.Enabled = false;
                            timerDelay.Interval = 3000;
                            timerDelay.Start();
                        }
                        break;
                    case RunnerOutBuffer_WorkStep.等待气缸上升完成:
                        if (HardWareControl.getValve(EnumParam_Valve.一号机出料缓存阻挡气缸).isIDLE())
                        {
                            LogAuto.Notify("一号机出料缓存阻挡气缸上到位！", (int)MachineStation.主监控, LogLevel.Info);
                            timerDelay.Enabled = false;
                            timerDelay.Interval = 15000;
                            timerDelay.Start();
                            m_nStep = (int)RunnerOutBuffer_WorkStep.等待PLC出料完成;
                        }
                        break;
                    case RunnerOutBuffer_WorkStep.等待PLC出料完成:
                        if (!HardWareControl.getInputIO(EnumParam_InputIO.一号机PLC要料信号).GetValue())
                        {
                            m_nStep = (int)RunnerOutBuffer_WorkStep.Start;
                        }
                        else if ((timerDelay.Enabled == false && HardWareControl.getInputIO(EnumParam_InputIO.一号机PLC要料信号).GetValue())
                            || !MachineDataDefine.machineState.isConnectPLC)
                        {
                            timerDelay.Enabled = false;
                            timerDelay.Interval = 5000;
                            timerDelay.Start();
                            ShowshowHealth("外部流道出料超时，检查流道连接处是否卡料");
                        }
                        break;
                }
            }
        }
        public override void Stop()
        {
            HardWareControl.getOutputIO(EnumParam_OutputIO.一号机中间流道步进运行).SetIO(false);
            HardWareControl.getOutputIO(EnumParam_OutputIO.一号机出料流道步进运行).SetIO(false);
            //停止要料
            HardWareControl.getOutputIO(EnumParam_OutputIO.一号机询问流道下料).SetIO(false);
            base.Stop();
        }
        public override bool DoStep(int iStep)
        {
            first = true;
            overTime = DateTime.Now;
            return base.DoStep(iStep);
        }
        PopUpFroms.FormInfors formInfors;
    }
}
