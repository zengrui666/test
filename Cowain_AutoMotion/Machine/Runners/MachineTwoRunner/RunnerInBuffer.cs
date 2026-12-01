using Cowain_AutoMotion.UI;
using Cowain_AutoMotion.Machine;
using Cowain_AutoMotion.Mes;
using Cowain_AutoMotion.Infrastructure;
using Cowain_AutoMotion.Shared;
using MotionBase;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Cowain_AutoMotion.Machine.Alignment;
using static Cowain_AutoMotion.Machine.OutPlcRunnerIn;
using static Cowain_AutoMotion.Machine.MErrorDefine;

namespace Cowain_AutoMotion.Machine
{
    public class RunnerInBuffer : Base
    {
        public RunnerInBuffer_HomeStep currentHomeStep;
        private RunnerInBuffer_WorkStep currentWorkStep;

        private bool RunnerInend=false;

        public static DateTime overTime = DateTime.MinValue;//二号机中间流到超时计时
        public RunnerInBuffer(Base parent) : base(parent, false)
        {
        }
        public enum RunnerInBuffer_HomeStep
        {
            Start = 0,
            气缸回原点,
            等待气缸回原点完成,
            Completed
        }
        public enum RunnerInBuffer_WorkStep
        {
            Start = 0,
            等有待料进来,
            PLC要料,
            入料缓存流道要料结束,
            等待允许入料,
            缓存气缸缩回,
            缓存气缸伸出,
            等待进料完成,
        }
        public override void Cycle(ref double dbTime)
        {
            //if(m_Status == 狀態.動作中&& !HardWareControl.getInputIO(EnumParam_InputIO.二号机中间流道打开).GetValue())
            //{
            //    HardWareControl.getOutputIO(EnumParam_OutputIO.二号机流道入料要料信号).SetIO(false);
            //    HardWareControl.getOutputIO(EnumParam_OutputIO.二号机入料流道步进运行).SetIO(false);
            //    HardWareControl.getOutputIO(EnumParam_OutputIO.二号机中间流道步进运行).SetIO(false);
            //    Error pError = new Error(ref this.m_NowAddress, "二号机的中间流道被打开！", "", (int)MErrorCode.中间流道异常);
            //    pError.AddErrSloution("Retry", (int)RunnerInBuffer_HomeStep.Start);
            //    pError.ErrorHappen(ref pError, Error.ErrorType.錯誤);
            //}
            base.Cycle(ref dbTime);
        }
        public override void HomeCycle(ref double dbTime)
        {
            currentHomeStep = (RunnerInBuffer_HomeStep)m_nHomeStep;
            switch (currentHomeStep)
            {
                case RunnerInBuffer_HomeStep.Start:
                    m_bHomeCompleted = false;
                    MachineDataDefine.是否感应 = false;
                    HardWareControl.getOutputIO(EnumParam_OutputIO.二号机流道入料要料信号).SetIO(false);
                    m_nHomeStep = (int)RunnerInBuffer_HomeStep.气缸回原点;
                    break;
                case RunnerInBuffer_HomeStep.气缸回原点:
                    HardWareControl.getValve(EnumParam_Valve.二号机入料缓存阻挡气缸).Open();
                    m_nHomeStep = (int)RunnerInBuffer_HomeStep.Completed;
                    break;
                case RunnerInBuffer_HomeStep.Completed:
                    if(HardWareControl.getValve(EnumParam_Valve.二号机入料缓存阻挡气缸).isIDLE())
                    {
                        m_bHomeCompleted = true;
                        m_Status = 狀態.待命;
                    }
                    break;
            }
        }
        public override void StepCycle(ref double dbTime)
        {
            currentWorkStep = (RunnerInBuffer_WorkStep)m_nStep;
            if (MachineDataDefine.pause)
            {
                switch (currentWorkStep)
                {
                    case RunnerInBuffer_WorkStep.Start:
                        HardWareControl.getOutputIO(EnumParam_OutputIO.二号机入料流道步进运行).SetIO(true);
                        HardWareControl.getOutputIO(EnumParam_OutputIO.二号机中间流道步进运行).SetIO(true);
                        m_nStep = (int)RunnerInBuffer_WorkStep.等有待料进来;
                        break;
                    case RunnerInBuffer_WorkStep.等有待料进来:
                        if (!HardWareControl.getInputIO(EnumParam_InputIO.二号机入料缓存位到位信号).GetValue())
                        {
                            LogAuto.Notify("等待料进来！", (int)MachineStation.主监控, LogLevel.Info);
                            HardWareControl.getOutputIO(EnumParam_OutputIO.三色灯_绿灯).SetIO(true);
                            HardWareControl.getOutputIO(EnumParam_OutputIO.启动灯).SetIO(true);
                            //HardWareControl.getOutputIO(EnumParam_OutputIO.备用流道入料要料信号).SetIO(true);
                            //HardWareControl.getOutputIO(EnumParam_OutputIO.B流道步进运行).SetIO(true);
                            m_nStep = (int)RunnerInBuffer_WorkStep.PLC要料;
                        }
                        else
                        {
                            LogAuto.Notify("已经感应到来料！", (int)MachineStation.主监控, LogLevel.Info);
                            m_nStep = (int)RunnerInBuffer_WorkStep.入料缓存流道要料结束;
                        }
                        break;
                    case RunnerInBuffer_WorkStep.PLC要料:
                        if (!MachineDataDefine.machineState.b_UseNullRun)
                        {
                            LogAuto.Notify("触发PLC要料信号！", (int)MachineStation.主监控, LogLevel.Info);
                            HardWareControl.getOutputIO(EnumParam_OutputIO.二号机流道入料要料信号).SetIO(true);
                        }
                        m_nStep = (int)RunnerInBuffer_WorkStep.入料缓存流道要料结束;
                        break;
                    case RunnerInBuffer_WorkStep.入料缓存流道要料结束:
                        if (HardWareControl.getInputIO(EnumParam_InputIO.二号机入料缓存位到位信号).GetValue() || MachineDataDefine.machineState.b_UseNullRun)
                        {
                            LogAuto.Notify("入料缓存感应有料！", (int)MachineStation.主监控, LogLevel.Info);
                            timerDelay.Enabled = false;
                            timerDelay.Interval = 500;
                            timerDelay.Start();
                            HardWareControl.getOutputIO(EnumParam_OutputIO.二号机流道入料要料信号).SetIO(false);
                            m_nStep = (int)RunnerInBuffer_WorkStep.等待允许入料;
                        }
                        break;
                    case RunnerInBuffer_WorkStep.等待允许入料:
                        if(OutPlcRunnerIn.RunnerInProduct&& timerDelay.Enabled == false)
                        {
                            LogAuto.Notify("等待允许缓存位放料！", (int)MachineStation.主监控, LogLevel.Info);
                            //if (!HardWareControl.getInputIO(EnumParam_InputIO.二号机中间流道打开).GetValue())
                            //{
                            //    //Error pError = new Error(ref this.m_NowAddress, "二号机的中间流道被打开,不允许下料！", "", (int)MErrorCode.中间流道异常);
                            //    //pError.ErrorHappen(ref pError, Error.ErrorType.錯誤);
                            //    break;
                            //}
                            m_nStep = (int)RunnerInBuffer_WorkStep.缓存气缸缩回;
                        }
                        break;
                    case RunnerInBuffer_WorkStep.缓存气缸缩回:
                        LogAuto.Notify("二号机入料缓存位阻挡气缸回！", (int)MachineStation.主监控, LogLevel.Info);
                        HardWareControl.getValve(EnumParam_Valve.二号机入料缓存阻挡气缸).Close();
                        OutPlcRunnerIn.RunnerInProduct = false;
                        RunnerInend = false;
                        overTime=DateTime.Now;
                        timerDelay.Enabled = false;
                        timerDelay.Interval = 2500;
                        timerDelay.Start();
                        m_nStep = (int)RunnerInBuffer_WorkStep.缓存气缸伸出;
                        break;
                    case RunnerInBuffer_WorkStep.缓存气缸伸出:
                        if(timerDelay.Enabled == false&&HardWareControl.getValve(EnumParam_Valve.二号机入料缓存阻挡气缸).isIDLE())
                        {
                            LogAuto.Notify("缓存位气缸伸出！", (int)MachineStation.主监控, LogLevel.Info);
                            HardWareControl.getValve(EnumParam_Valve.二号机入料缓存阻挡气缸).Open();
                            m_nStep = (int)RunnerInBuffer_WorkStep.等待进料完成;
                        }
                        break;
                    case RunnerInBuffer_WorkStep.等待进料完成:
                        if(HardWareControl.getValve(EnumParam_Valve.二号机入料缓存阻挡气缸).isIDLE())
                        {
                            LogAuto.Notify("缓存位进料结束！", (int)MachineStation.主监控, LogLevel.Info);
                            m_nStep = (int)RunnerInBuffer_WorkStep.Start;
                        }
                        break;
                }
            }
        }
        public override void Stop()
        {
            //流道停止
            HardWareControl.getOutputIO(EnumParam_OutputIO.二号机入料流道步进运行).SetIO(false);
            HardWareControl.getOutputIO(EnumParam_OutputIO.二号机中间流道步进运行).SetIO(false);
            //停止要料
            HardWareControl.getOutputIO(EnumParam_OutputIO.二号机流道入料要料信号).SetIO(false);
            RunnerInBuffer.overTime = DateTime.MinValue;
            base.Stop();
        }
        public override bool DoStep(int iStep)
        {
            return base.DoStep(iStep);
        }
    }
}
