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
using static Cowain_AutoMotion.Machine.MErrorDefine;

namespace Cowain_AutoMotion.Machine
{
    public class OutPlcRunnerIn : Base
    {
        public OutPlcRunnerIn_HomeStep currentHomeStep;
        private OutPlcRunnerIn_WorkStep currentWorkStep;
        int ngTime = 0;
        public static string holderSN = "";
        public static string SN = "";
        public static bool PlcInComplete = false;
        
        /// <summary>
        /// 进料流道有料
        /// </summary>
        public static bool runInHiveProduct = false;
        bool b_Once = true;
        /// <summary>
        /// 入料缓存位允许放料
        /// </summary>
        public static bool RunnerInProduct = false;
        //记录空跑载具进料开始时间
        public static string TestModeInputTime = string.Empty;

        //卡料超时报警
        public static DateTime overTime=DateTime.MinValue;
        /// <summary>
        /// 报警
        /// </summary>
        public static event Action<string> ShowshowHealth;
        public OutPlcRunnerIn(Base parent) : base(parent, false)
        {
        }
        public enum OutPlcRunnerIn_HomeStep
        {
            Start = 0,
            气缸回原点,
            等待气缸回原点完成,
            Completed
        }
        public enum OutPlcRunnerIn_WorkStep
        {
            Start = 0,
            等待延时结束,
            流道要料,
            流道要料结束,
            等待进料完成,
        }

        public override void HomeCycle(ref double dbTime)
        {
            currentHomeStep = (OutPlcRunnerIn_HomeStep)m_nHomeStep;
            switch (currentHomeStep)
            {
                case OutPlcRunnerIn_HomeStep.Start:
                    m_bHomeCompleted = false;
                    MachineDataDefine.是否感应 = false;
                    HardWareControl.getOutputIO(EnumParam_OutputIO.二号机流道入料要料信号).SetIO(false);
                    m_nHomeStep = (int)OutPlcRunnerIn_HomeStep.Completed;
                    break;
                case OutPlcRunnerIn_HomeStep.Completed:
                    m_bHomeCompleted = true;
                    m_Status = 狀態.待命;
                    break;
            }
        }
        public override void StepCycle(ref double dbTime)
        {
            currentWorkStep = (OutPlcRunnerIn_WorkStep)m_nStep;
            if (MachineDataDefine.pause)
            {
                switch (currentWorkStep)
                {
                    case OutPlcRunnerIn_WorkStep.Start:
                        IOConvert.getOutputIO(EnumParam_OutputIO.一号机入料流道步进运行).SetIO(true);
                        if (b_Once)
                        {
                            //OutPlcRunnerIn.RunnerInProduct = true;
                            LogAuto.Notify("第一次作料！", (int)MachineStation.主监控, LogLevel.Info);
                            b_Once = false;
                            timerDelay.Interval = 1500;
                            timerDelay.Start();
                        }
                        m_nStep = (int)OutPlcRunnerIn_WorkStep.等待延时结束;
                        break;
                    case OutPlcRunnerIn_WorkStep.等待延时结束:
                        if (timerDelay.Enabled)
                        {
                            break;
                        }
                        if (!HardWareControl.getInputIO(EnumParam_InputIO.二号机入料载具感应信号).GetValue())
                        {
                            LogAuto.Notify("等待料进来！", (int)MachineStation.主监控, LogLevel.Info);
                            ngTime = 0;
                            HardWareControl.getOutputIO(EnumParam_OutputIO.三色灯_绿灯).SetIO(true);
                            HardWareControl.getOutputIO(EnumParam_OutputIO.启动灯).SetIO(true);

                            //HardWareControl.getOutputIO(EnumParam_OutputIO.备用流道入料要料信号).SetIO(true);
                            //HardWareControl.getOutputIO(EnumParam_OutputIO.B流道步进运行).SetIO(true);
                            m_nStep = (int)OutPlcRunnerIn_WorkStep.流道要料;
                        }
                        else
                        {
                            LogAuto.Notify("已经感应到来料！", (int)MachineStation.主监控, LogLevel.Info);
                            m_nStep = (int)OutPlcRunnerIn_WorkStep.流道要料结束;
                        }
                        break;
                    case OutPlcRunnerIn_WorkStep.流道要料:
                        ////空跑模式下，不要料
                        //if (!MachineDataDefine.machineState.b_UseNullRun)
                        //{
                        OutPlcRunnerIn.RunnerInProduct = true;
                        LogAuto.Notify($"入料缓存位允许放料:{OutPlcRunnerIn.RunnerInProduct}！", (int)MachineStation.主监控, LogLevel.Info);

                        //HardWareControl.getOutputIO(EnumParam_OutputIO.二号机流道入料要料信号).SetIO(true);
                        //}
                        m_nStep = (int)OutPlcRunnerIn_WorkStep.流道要料结束;
                        break;
                    case OutPlcRunnerIn_WorkStep.流道要料结束:
                        if (HardWareControl.getInputIO(EnumParam_InputIO.二号机入料载具感应信号).GetValue() || MachineDataDefine.machineState.b_UseNullRun)
                        {
                            MachineDataDefine.是否感应 = true;
                            LogAuto.Notify("流道要料结束并已接收到放料完成信号！", (int)MachineStation.主监控, LogLevel.Info);
                            HIVE.HIVEInstance.HIVEStarttime[0] = DateTime.Now.ToString(TimeTool.GetHIVETimeFormat());
                            HIVE.HIVEInstance.hivestarttime[0] = DateTime.Now;
                            TestModeInputTime = DateTime.Now.ToString(TimeTool.GetHIVETimeFormat());
                            if (MachineDataDefine.b_UseLAD != true)
                            {
                                LogAuto.Notify("不是LAD模式下有料流入后再将状态设置为running！", (int)MachineStation.主监控, LogLevel.Info);
                            }

                            //HardWareControl.getOutputIO(EnumParam_OutputIO.二号机流道入料要料信号).SetIO(false);
                            LogAuto.Notify("流道入料要料信号完成信号！", (int)MachineStation.主监控, LogLevel.Info);
                            RunnerIn.overTime2 = DateTime.Now;//二号机卡料计时开始
                            OutPlcRunnerIn.PlcInComplete = true;
                            RunnerInBuffer.overTime = DateTime.MinValue;
                            m_nStep = (int)OutPlcRunnerIn_WorkStep.等待进料完成;
                        }
                        else if(OutPlcRunnerIn.RunnerInProduct==false&& !MachineDataDefine.machineState.b_UseNullRun)
                        {
                            if (RunnerInBuffer.overTime.AddSeconds(15) < DateTime.Now && RunnerInBuffer.overTime != DateTime.MinValue)
                            {
                                RunnerInBuffer.overTime = DateTime.Now;
                                ShowshowHealth("二号机中间流道，物料到位超时报警");
                            }
                        }
                        break;
                    case OutPlcRunnerIn_WorkStep.等待进料完成:
                        if (OutPlcRunnerIn.PlcInComplete == false)
                        {
                            MachineDataDefine.是否感应 = false;
                            LogAuto.Notify("等待进料完成！", (int)MachineStation.主监控, LogLevel.Info);
                            m_nStep = (int)OutPlcRunnerIn_WorkStep.Start;
                        }
                        break;
                }
            }
        }
        public override void Stop()
        {
            //流道停止
            IOConvert.getOutputIO(EnumParam_OutputIO.一号机入料流道步进运行).SetIO(false);
            //IOConvert.getOutputIO(EnumParam_OutputIO.一号机中间流道步进运行).SetIO(false);
            //IOConvert.getOutputIO(EnumParam_OutputIO.一号机出料流道步进运行).SetIO(false);
            base.Stop();
        }
        public override bool DoStep(int iStep)
        {
            b_Once = true;
            return base.DoStep(iStep);
        }
    }
}
