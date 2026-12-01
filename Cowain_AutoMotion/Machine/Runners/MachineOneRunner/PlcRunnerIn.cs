using Cowain_AutoMotion.UI;
using Cowain_AutoMotion.Machine;
using Cowain_AutoMotion.Mes;
using Cowain_AutoMotion.Infrastructure;
using Cowain_AutoMotion.Shared;
using MotionBase;
using System;
using System.Threading.Tasks;

namespace Cowain_AutoMotion.Machine
{
    public class PlcRunnerIn : Base
    {
        public PlcRunnerIn_HomeStep currentHomeStep;
        private PlcRunnerIn_WorkStep currentWorkStep;
        public static bool PlcInComplete = false;
        
        /// <summary>
        /// 进料流道有料
        /// </summary>
        public static bool runInHiveProduct = false;
        bool b_Once = true;

        //记录空跑载具进料开始时间
        public static string TestModeInputTime = string.Empty;

        public PlcRunnerIn(Base parent) : base(parent, false)
        {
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
            等待延时结束,
            PLC要料,
            流道要料结束,
            等待进料完成,
        }

        public override void HomeCycle(ref double dbTime)
        {
            currentHomeStep = (PlcRunnerIn_HomeStep)m_nHomeStep;
            switch (currentHomeStep)
            {
                case PlcRunnerIn_HomeStep.Start:
                    m_bHomeCompleted = false;
                    HardWareControl.getOutputIO(EnumParam_OutputIO.一号机流道入料要料信号).SetIO(false);
                    m_nHomeStep = (int)PlcRunnerIn_HomeStep.Completed;
                    break;
                case PlcRunnerIn_HomeStep.Completed:
                    m_bHomeCompleted = true;
                    m_Status = 狀態.待命;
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
                        IOConvert.getOutputIO(EnumParam_OutputIO.一号机入料流道步进运行).SetIO(true);
                        if (b_Once)
                        {
                            LogAuto.Notify("第一次作料！", (int)MachineStation.主监控, LogLevel.Info);
                            b_Once = false;
                            timerDelay.Enabled = false;
                            timerDelay.Interval = 1500;
                            timerDelay.Start();
                        }
                        m_nStep = (int)PlcRunnerIn_WorkStep.等待延时结束;
                        break;
                    case PlcRunnerIn_WorkStep.等待延时结束:
                        if (timerDelay.Enabled)
                        {
                            break;
                        }
                        if (!HardWareControl.getInputIO(EnumParam_InputIO.一号机入料载具感应信号).GetValue())
                        {
                            LogAuto.Notify("启动时，一号机入料口载具感应器无信号，等待料进来！", (int)MachineStation.主监控, LogLevel.Info);
                            HardWareControl.getOutputIO(EnumParam_OutputIO.三色灯_绿灯).SetIO(true);
                            HardWareControl.getOutputIO(EnumParam_OutputIO.启动灯).SetIO(true);
                            m_nStep = (int)PlcRunnerIn_WorkStep.PLC要料;
                        }
                        else
                        {
                            LogAuto.Notify("启动时，一号机入料口载具感应器有信号，已经感应到来料！", (int)MachineStation.主监控, LogLevel.Info);
                            m_nStep = (int)PlcRunnerIn_WorkStep.流道要料结束;
                        }
                        break;
                    case PlcRunnerIn_WorkStep.PLC要料:
                        //LogAuto.Notify("触发PLC要料信号！", (int)MachineStation.主监控, LogLevel.Info);
                        //HardWareControl.getOutputIO(EnumParam_OutputIO.一号机流道入料要料信号).SetIO(true);
                        m_nStep = (int)PlcRunnerIn_WorkStep.流道要料结束;
                        break;
                    case PlcRunnerIn_WorkStep.流道要料结束:
                        if (HardWareControl.getInputIO(EnumParam_InputIO.一号机入料载具感应信号).GetValue() || MachineDataDefine.machineState.b_UseNullRun)
                        {
                            LogAuto.Notify("一号机入料口载具感应器有信号，接收到放料完成信号！", (int)MachineStation.主监控, LogLevel.Info);
                            HIVE.HIVEInstance.HIVEStarttime[0] = DateTime.Now.ToString(TimeTool.GetHIVETimeFormat());
                            HIVE.HIVEInstance.hivestarttime[0] = DateTime.Now;
                            TestModeInputTime = DateTime.Now.ToString(TimeTool.GetHIVETimeFormat());
                            if (MachineDataDefine.b_UseLAD != true)
                            {
                                LogAuto.Notify("不是LAD模式下有料流入后再将状态设置为running！", (int)MachineStation.主监控, LogLevel.Info);
                            }
                            HardWareControl.getOutputIO(EnumParam_OutputIO.一号机流道入料要料信号).SetIO(false);
                            LogAuto.Notify("置位一号机流道入料要料信号！", (int)MachineStation.主监控, LogLevel.Info);
                            PlcRunnerIn.PlcInComplete = true;
                            RunnerIn.overTime = DateTime.Now;//一号机卡料计时器
                            PlcRunnerIn.PlcInComplete = true;
                            m_nStep = (int)PlcRunnerIn_WorkStep.等待进料完成;
                        }
                        break;
                    case PlcRunnerIn_WorkStep.等待进料完成:
                        if (PlcRunnerIn.PlcInComplete == false)
                        {
                            MachineDataDefine.是否感应 = false;
                            LogAuto.Notify("等待进料完成！", (int)MachineStation.主监控, LogLevel.Info);
                            m_nStep = (int)PlcRunnerIn_WorkStep.Start;
                        }
                        break;
                }
            }
        }
        public override void Stop()
        {
            //流道停止
            HardWareControl.getOutputIO(EnumParam_OutputIO.一号机流道入料要料信号).SetIO(false);
            IOConvert.getOutputIO(EnumParam_OutputIO.一号机入料流道步进运行).SetIO(false);
            base.Stop();
        }
        public override bool DoStep(int iStep)
        {
            b_Once = true;
            return base.DoStep(iStep);
        }
    }
}
