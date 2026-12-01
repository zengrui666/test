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
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Cowain_AutoMotion.Machine.Alignment;
using static Cowain_AutoMotion.Machine.MErrorDefine;

namespace Cowain_AutoMotion.Machine
{
    public class AxisTakeIn : Base
    {
        private AxisTakeIn_HomeStep currentHomeStep;
        private AxisTakeIn_WorkStep currentWorkStep;
        public static ProductPoint product = new ProductPoint();
        public static ProductPoint product1 = new ProductPoint();
       // public static string holderSN = "";
       // public static string holderSN1 = "";
       // public static string SN = "";
       // public static string SN1 = "";
        /// <summary>
        /// 流道MES NG抛料
        /// </summary>
        public static bool runnerNG1 = false;

        public static bool runnerNG = false;

        //public static bool gross_COF_result1 = true;

        // public static bool gross_COF_result = true;
        /// <summary>
        /// 前龙门有料信号
        /// </summary>
        public static bool AxisTakeInHaveProduct = false;
        public static string TestModeInputTime = string.Empty;

        /// <summary>
        /// 确认载具OK
        /// </summary>
        public static bool 人工确认载具OK;

        public AxisTakeIn(Base parent) : base(parent, false)
        {

        }
        public enum AxisTakeIn_HomeStep
        {
            Start = 0,
            Z轴回原点,
            Y轴回原点,
            Completed
        }
        public enum AxisTakeIn_WorkStep
        {
            Start = 0,
            运动到待命位,
            等待有料信号,
            轴运动到取料位,
            夹爪气缸打开延时,
            气缸打开,
            运动到待命位2,
            等待到达待命位,
            等待调整位要料信号,
            运动到放料位,
            气缸关闭,
            运动到Z轴安全高度,
            运动到待命位3,
            人工确认载具OK,
            结束,
            Completed
        }
        public override void HomeCycle(ref double dbTime)
        {
            currentHomeStep = (AxisTakeIn_HomeStep)m_nHomeStep;
            switch (currentHomeStep)
            {
                case AxisTakeIn_HomeStep.Start:
                    m_bHomeCompleted = false;
                    HardWareControl.getMotor(EnumParam_Axis.Z1).DoHome();
                    //AxisTakeIn.holderSN = "";
                    //AxisTakeIn.SN = "";
                    //AxisTakeIn.holderSN1 = "";
                    //AxisTakeIn.SN1 = "";
                    product = new ProductPoint();
                    product1 = new ProductPoint();
                    runnerNG = false;
                    runnerNG1 = false;
                    m_nHomeStep = (int)AxisTakeIn_HomeStep.Y轴回原点;
                    break;
                case AxisTakeIn_HomeStep.Y轴回原点:
                    if (HardWareControl.getMotor(EnumParam_Axis.Z1).isHomeCompleted())
                    {
                        HardWareControl.getMotor(EnumParam_Axis.Y1).DoHome();
                        m_nHomeStep = (int)AxisTakeIn_HomeStep.Completed;
                    }
                    break;
                case AxisTakeIn_HomeStep.Completed:
                    if (HardWareControl.getMotor(EnumParam_Axis.Y1).isHomeCompleted())
                    {
                        m_bHomeCompleted = true;
                        m_Status = 狀態.待命;
                    }
                    break;
            }
            base.HomeCycle(ref dbTime);
        }
        public override void StepCycle(ref double dbTime)
        {
            currentWorkStep = (AxisTakeIn_WorkStep)m_nStep;
            if (MachineDataDefine.pause)
            {
                switch (currentWorkStep)
                {
                    case AxisTakeIn_WorkStep.Start:
                        if (HardWareControl.getPointIdel(EnumParam_Point.前龙门取料位))
                        {
                            m_nStep = (int)AxisTakeIn_WorkStep.运动到待命位;
                        }
                        break;
                    case AxisTakeIn_WorkStep.运动到待命位:
                        LogAuto.Notify("入料龙门位取料夹爪气缸关闭&&前龙门移动到待命位！", (int)MachineStation.主监控, LogLevel.Info);
                        HardWareControl.getValve(EnumParam_Valve.入料龙门取料夹爪气缸).Close();
                        m_nStep = (int)AxisTakeIn_WorkStep.等待有料信号;
                        break;
                    case AxisTakeIn_WorkStep.等待有料信号:
                        if (RunnerIn.runInHiveProduct && HardWareControl.getPointIdel(EnumParam_Point.前龙门取料位))
                        {
                            LogAuto.Notify("接收到进料流道取料信号&&前龙门移动到取料位！", (int)MachineStation.主监控, LogLevel.Info);
                            AxisTakeIn.product1 = RunnerIn.product;
                            //将流道check uopNG抛料变量在前龙门将要取料时传给前龙门变量--runnerNG1存储
                            AxisTakeIn.runnerNG1 = RunnerIn.b_OutProduct;
                            //AxisTakeIn.gross_COF_result1 = RunnerIn.gross_COF_result;
                            if (RunnerIn.b_OutProduct)
                            {
                                RunnerIn.b_OutProduct = false;
                            }
                            //if (RunnerIn.gross_COF_result)
                            //{
                            //    RunnerIn.gross_COF_result = false;
                            //}
                            m_nStep = (int)AxisTakeIn_WorkStep.轴运动到取料位;
                        }
                        break;
                    case AxisTakeIn_WorkStep.轴运动到取料位:
                        if (HardWareControl.getValve(EnumParam_Valve.入料龙门取料夹爪气缸).isIDLE())
                        {
                            LogAuto.Notify("入料龙门位取料夹爪气缸夹！", (int)MachineStation.主监控, LogLevel.Info);
                            HardWareControl.getValve(EnumParam_Valve.入料龙门取料夹爪气缸).Open();
                            m_nStep = (int)AxisTakeIn_WorkStep.气缸打开;
                        }
                        break;
                    case AxisTakeIn_WorkStep.夹爪气缸打开延时:
                        timerDelay.Enabled = false;
                        timerDelay.Interval = 800;
                        timerDelay.Start();
                        LogAuto.Notify("入料龙门位取料夹爪气缸夹到位！", (int)MachineStation.主监控, LogLevel.Info);
                        m_nStep = (int)AxisTakeIn_WorkStep.气缸打开;
                        break;
                    case AxisTakeIn_WorkStep.气缸打开:
                        if (HardWareControl.getValve(EnumParam_Valve.入料龙门取料夹爪气缸).isIDLE())
                        {
                            LogAuto.Notify("入料龙门位取料夹爪气缸夹到位！", (int)MachineStation.主监控, LogLevel.Info);
                            timerDelay.Enabled = false;
                            timerDelay.Interval = 500;
                            timerDelay.Start();
                            m_nStep = (int)AxisTakeIn_WorkStep.运动到待命位2;
                        }
                        break;
                    case AxisTakeIn_WorkStep.运动到待命位2:
                        if (timerDelay.Enabled == false)
                        {
                            if (Alignment.调整要料信号 == 调整位要料信号.要料 && HardWareControl.getPointIdel(EnumParam_Point.横移X轴待待命位))
                            {
                                LogAuto.Notify("前龙门取料完成，直接移动到放料位！", (int)MachineStation.主监控, LogLevel.Info);
                                RunnerIn.runInHiveProduct = false;
                                TestModeInputTime = RunnerIn.TestModeInputTime;//空跑载具，入料开始时间传递
                                HardWareControl.movePoint(EnumParam_Point.前龙门放料位);
                                m_nStep = (int)AxisTakeIn_WorkStep.运动到放料位;
                                break;
                            }
                            LogAuto.Notify("前龙门移动到待命位！", (int)MachineStation.主监控, LogLevel.Info);
                            HardWareControl.movePoint(EnumParam_Point.前龙门待命位);
                            m_nStep = (int)AxisTakeIn_WorkStep.等待到达待命位;
                        }
                        break;
                    case AxisTakeIn_WorkStep.等待到达待命位:
                        if (HardWareControl.getPointIdel(EnumParam_Point.前龙门待命位))
                        {
                            LogAuto.Notify("前龙门取料完成移动到待命位到位！", (int)MachineStation.主监控, LogLevel.Info);
                            RunnerIn.runInHiveProduct = false;
                            TestModeInputTime = RunnerIn.TestModeInputTime;//空跑载具，入料开始时间传递
                            m_nStep = (int)AxisTakeIn_WorkStep.等待调整位要料信号;
                        }
                        break;
                    case AxisTakeIn_WorkStep.等待调整位要料信号:
                        if (Alignment.调整要料信号 == 调整位要料信号.要料 && HardWareControl.getPointIdel(EnumParam_Point.横移X轴待待命位))
                        {
                            LogAuto.Notify("前龙门取料完成移动到待命位到位！", (int)MachineStation.主监控, LogLevel.Info);
                            HardWareControl.movePoint(EnumParam_Point.前龙门放料位);
                            m_nStep = (int)AxisTakeIn_WorkStep.运动到放料位;
                        }
                        break;
                    case AxisTakeIn_WorkStep.运动到放料位:
                        if (HardWareControl.getPointIdel(EnumParam_Point.前龙门放料位))
                        {
                            LogAuto.Notify("入料龙门位取料夹爪气缸关闭！", (int)MachineStation.主监控, LogLevel.Info);
                            HardWareControl.getValve(EnumParam_Valve.入料龙门取料夹爪气缸).Close();
                            m_nStep = (int)AxisTakeIn_WorkStep.气缸关闭;
                        }
                        break;
                    case AxisTakeIn_WorkStep.气缸关闭:
                        if (HardWareControl.getValve(EnumParam_Valve.入料龙门取料夹爪气缸).isIDLE())
                        {
                            HardWareControl.movePoint(EnumParam_Point.前龙门放料后安全位);
                            m_nStep = (int)AxisTakeIn_WorkStep.运动到Z轴安全高度;
                        }
                        break;
                    case AxisTakeIn_WorkStep.运动到Z轴安全高度:
                        if (HardWareControl.getPointIdel(EnumParam_Point.前龙门放料后安全位))
                        {
                            timerDelay.Enabled = false;
                            timerDelay.Interval = 100;
                            timerDelay.Start();
                            m_nStep = (int)AxisTakeIn_WorkStep.运动到待命位3;
                        }
                        break;
                    case AxisTakeIn_WorkStep.运动到待命位3:
                        if (timerDelay.Enabled == false)
                        {
                            if (HardWareControl.getInputIO(EnumParam_InputIO.载具偏移信号).GetValue() && !人工确认载具OK)
                            {
                                Error pError = new Error(ref this.m_NowAddress, "载具偏移", "", (int)MErrorCode.载具放置不到位);
                                pError.AddErrSloution("Retry", (int)AxisTakeIn_WorkStep.人工确认载具OK);
                                pError.ErrorHappen(ref pError, Error.ErrorType.錯誤);
                            }
                            else
                            {
                                HardWareControl.movePoint(EnumParam_Point.前龙门取料位);
                                m_nStep = (int)AxisTakeIn_WorkStep.结束;
                            }
                        }
                        break;
                    case AxisTakeIn_WorkStep.结束:
                        if (timerDelay.Enabled == false)
                        {
                            人工确认载具OK = false;
                            Alignment.调整要料信号 = 调整位要料信号.不要料;
                            AxisTakeIn.product = AxisTakeIn.product1;
                            //在前龙门放料完成后将前龙门变量：runnerNG1传给runnerNG存储
                            AxisTakeIn.runnerNG = AxisTakeIn.runnerNG1;
                            // AxisTakeIn.gross_COF_result= AxisTakeIn.gross_COF_result1;
                            if (runnerNG1)
                            {
                                AxisTakeIn.runnerNG1 = false;
                            }
                            //if (gross_COF_result1)
                            //{
                            //    gross_COF_result1 = false;
                            //}
                            HardWareControl.movePoint(EnumParam_Point.前龙门取料位);
                            m_nStep = (int)AxisTakeIn_WorkStep.Start;
                        }
                        break;
                    case AxisTakeIn_WorkStep.人工确认载具OK:
                        DialogResult dr = MessageBox.Show("可能会有撞机风险，请确保载具OK", "警告", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning,
                                                             MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly | MessageBoxOptions.ServiceNotification);
                        if (dr == DialogResult.OK)
                        {
                            人工确认载具OK = true;
                        }
                        timerDelay.Enabled = false;
                        timerDelay.Interval = 1000;
                        timerDelay.Start();
                        m_nStep = (int)AxisTakeIn_WorkStep.运动到待命位3;
                        break;
                }
            }
        }
    }
}
