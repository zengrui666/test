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
    public class AxisTakeOut : Base
    {
        private AxisTakeOut_HomeStep currentHomeStep;
        private AxisTakeOut_WorkStep currentWorkStep;
        public AxisTakeOut(Base parent) : base(parent, false)
        {

        }
        public enum AxisTakeOut_HomeStep
        {
            Start = 0,
            Z轴回原点,
            Y轴回原点,
            Completed
        }
        public enum AxisTakeOut_WorkStep
        {
            Start = 0,
            运动到待命位,
            等待做料完成信号,
            轴运动到取料位,
            气缸打开,
            运动到待命位2,
            等待到达待命位,
            等待允许放料信号,
            运动到放料位,
            气缸关闭,
            运动到待命位3,
            结束,
            Completed
        }
        public override void HomeCycle(ref double dbTime)
        {
            currentHomeStep = (AxisTakeOut_HomeStep)m_nHomeStep;
            switch (currentHomeStep)
            {
                case AxisTakeOut_HomeStep.Start:
                    m_bHomeCompleted = false;
                    HardWareControl.getMotor(EnumParam_Axis.Z2).DoHome();
                    m_nHomeStep = (int)AxisTakeOut_HomeStep.Y轴回原点;
                    break;
                case AxisTakeOut_HomeStep.Y轴回原点:
                    if (HardWareControl.getMotor(EnumParam_Axis.Z2).isHomeCompleted())
                    {
                        HardWareControl.getMotor(EnumParam_Axis.Y2).DoHome();
                        m_nHomeStep = (int)AxisTakeOut_HomeStep.Completed;
                    }
                    break;
                case AxisTakeOut_HomeStep.Completed:
                    if (HardWareControl.getMotor(EnumParam_Axis.Y2).isHomeCompleted())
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
            currentWorkStep = (AxisTakeOut_WorkStep)m_nStep;
            if (MachineDataDefine.pause)
            {
                switch (currentWorkStep)
                {
                    case AxisTakeOut_WorkStep.Start:
                        if (HardWareControl.getPointIdel(EnumParam_Point.后龙门取料位))
                        {
                            LogAuto.Notify("后龙门到达待命位！", (int)MachineStation.主监控, LogLevel.Info);
                            m_nStep = (int)AxisTakeOut_WorkStep.运动到待命位;
                        }
                        break;
                    case AxisTakeOut_WorkStep.运动到待命位:
                        LogAuto.Notify("出料龙门位夹爪气缸打开！", (int)MachineStation.主监控, LogLevel.Info);
                        HardWareControl.getValve(EnumParam_Valve.出料龙门夹爪气缸).Close();
                        //HardWareControl.movePoint(EnumParam_Point.后龙门待命位);
                        m_nStep = (int)AxisTakeOut_WorkStep.等待做料完成信号;
                        break;
                    case AxisTakeOut_WorkStep.等待做料完成信号:
                        if (Alignment.alignProductCompelet && HardWareControl.getPointIdel(EnumParam_Point.后龙门取料位))
                        {
                            LogAuto.Notify("后龙门移动到取料位！", (int)MachineStation.主监控, LogLevel.Info);
                            //HardWareControl.movePoint(EnumParam_Point.后龙门取料位);
                            m_nStep = (int)AxisTakeOut_WorkStep.轴运动到取料位;
                        }
                        break;
                    case AxisTakeOut_WorkStep.轴运动到取料位:
                        if (HardWareControl.getValve(EnumParam_Valve.出料龙门夹爪气缸).isIDLE() && HardWareControl.getPointIdel(EnumParam_Point.后龙门取料位))
                        {
                            LogAuto.Notify("出料龙门位夹爪气缸夹！", (int)MachineStation.主监控, LogLevel.Info);
                            HardWareControl.getValve(EnumParam_Valve.出料龙门夹爪气缸).Open();
                            HardWareControl.getValve(EnumParam_Valve.调整位压板限位气缸).Close();
                            m_nStep = (int)AxisTakeOut_WorkStep.气缸打开;
                        }
                        break;
                    case AxisTakeOut_WorkStep.气缸打开:
                        if (HardWareControl.getValve(EnumParam_Valve.出料龙门夹爪气缸).isIDLE() && HardWareControl.getValve(EnumParam_Valve.调整位压板限位气缸).isIDLE())
                        {
                            //timerDelay.Enabled = false;
                            //timerDelay.Interval = 500;
                            //timerDelay.Start();
                            LogAuto.Notify("出料龙门位夹爪气缸夹&&调整位压板限位气缸到位！", (int)MachineStation.主监控, LogLevel.Info);
                            m_nStep = (int)AxisTakeOut_WorkStep.运动到待命位2;
                        }
                        break;
                    case AxisTakeOut_WorkStep.运动到待命位2:
                        if (HardWareControl.getValve(EnumParam_Valve.调整位定位销固定顶升气缸上).isIDLE())
                        {
                            LogAuto.Notify("取料完成后龙门移动到待命位！", (int)MachineStation.主监控, LogLevel.Info);
                            HardWareControl.movePoint(EnumParam_Point.后龙门待命位);
                            m_nStep = (int)AxisTakeOut_WorkStep.等待到达待命位;
                        }
                        break;
                    case AxisTakeOut_WorkStep.等待到达待命位:
                        //if (HardWareControl.getPoint(EnumParam_Point.后龙门待命位).Data2 < HardWareControl.getPoint(EnumParam_Point.后龙门放料位).Data2)
                        //{
                        if (HardWareControl.getPointIdel(EnumParam_Point.后龙门待命位)/*(HardWareControl.getMotor(EnumParam_Axis.Y2).GetPosition() > (HardWareControl.getPoint(EnumParam_Point.后龙门待命位).Data2 - 2))*/)
                        {
                            if (!MachineDataDefine.machineState.b_RecheckModel && !Alignment.下料 && !Alignment.流道NG抛料 && MachineDataDefine.machineState.b_UseCCD && Alignment.product.AlignmentTimes != "")
                            {
                                LogAuto.Notify("将调整位可取料信号置掉！", (int)MachineStation.主监控, LogLevel.Info);
                                Alignment.product.CCDInfo = Alignment.product.SN + "," + Alignment.product.UC + "," + Alignment.product.startTime.ToString("yyyy-MM-dd HH:mm:ss") + "," + Alignment.product.endTime.ToString("yyyy-MM-dd HH:mm:ss") + "," + Alignment.product.AlignmentTimes + "," + Alignment.product.alignTimeOK + "," + ((DateTime.Now - Alignment.product.startTime).TotalSeconds) + "," + Alignment.product.CCDInfo;
                                LogAuto.SaveCCDData(Alignment.product.CCDInfo, CCDDataType.Alignment数据);
                                Alignment.alignProductCompelet = false;
                                HardWareControl.getValve(EnumParam_Valve.调整位压板限位气缸).Open();
                                m_nStep = (int)AxisTakeOut_WorkStep.等待允许放料信号;
                            }
                            else
                            {
                                LogAuto.Notify("将调整位可取料信号置掉！", (int)MachineStation.主监控, LogLevel.Info); 
                                Alignment.alignProductCompelet = false;
                                HardWareControl.getValve(EnumParam_Valve.调整位压板限位气缸).Open();
                                m_nStep = (int)AxisTakeOut_WorkStep.等待允许放料信号;
                            }

                        }
                        //}
                        //else
                        //{
                        //    if ((HardWareControl.getMotor(EnumParam_Axis.Y2).GetPosition() < (HardWareControl.getPoint(EnumParam_Point.后龙门待命位).Data2 + 2)))
                        //    {
                        //        if (HardWareControl.getPointIdel(EnumParam_Point.后龙门待命位))
                        //        {
                        //            LogAuto.Notify("将调整位可取料信号置掉！", (int)MachineStation.主监控, LogLevel.Info);
                        //            Alignment.alignProductCompelet = false;
                        //            HardWareControl.getValve(EnumParam_Valve.调整位压板限位气缸).Open();
                        //            m_nStep = (int)AxisTakeOut_WorkStep.等待允许放料信号;
                        //        }
                        //    }
                        //}
                        break;
                    case AxisTakeOut_WorkStep.等待允许放料信号:
                        if (HardWareControl.getPointIdel(EnumParam_Point.后龙门待命位) && 
                            ((RunnerOut.outputDownProduct && MachineDataDefine.machineState.b_UseStation1&& !HardWareControl.getInputIO(EnumParam_InputIO.一号机出料后到位信号).GetValue()) 
                            || (OutRunnerOut.outputDownProduct && MachineDataDefine.machineState.b_UseStation2&& !HardWareControl.getInputIO(EnumParam_InputIO.二号机出料载具感应信号).GetValue())))
                        {
                            LogAuto.Notify("后龙门移动到放料位！", (int)MachineStation.主监控, LogLevel.Info);
                            HardWareControl.movePoint(EnumParam_Point.后龙门放料位);
                            m_nStep = (int)AxisTakeOut_WorkStep.运动到放料位;
                        }
                        break;
                    case AxisTakeOut_WorkStep.运动到放料位:
                        if (HardWareControl.getPointIdel(EnumParam_Point.后龙门放料位))
                        {
                            LogAuto.Notify("出料龙门位夹爪气缸打开！", (int)MachineStation.主监控, LogLevel.Info);
                            HardWareControl.getValve(EnumParam_Valve.出料龙门夹爪气缸).Close();
                            m_nStep = (int)AxisTakeOut_WorkStep.气缸关闭;
                        }
                        break;
                    case AxisTakeOut_WorkStep.气缸关闭:
                        if (HardWareControl.getValve(EnumParam_Valve.出料龙门夹爪气缸).isIDLE())
                        {
                            HardWareControl.movePoint(EnumParam_Point.后龙门放料后安全位);
                            m_nStep = (int)AxisTakeOut_WorkStep.运动到待命位3;
                        }
                        break;
                    case AxisTakeOut_WorkStep.运动到待命位3:
                        if (HardWareControl.getPointIdel(EnumParam_Point.后龙门放料后安全位))
                        {
                            LogAuto.Notify("后龙门待命位移动到待命位！", (int)MachineStation.主监控, LogLevel.Info);
                            // RunnerOut.outputDownProduct = false;
                            HardWareControl.movePoint(EnumParam_Point.后龙门取料位);
                            timerDelay.Enabled = false;
                            timerDelay.Interval = 1000;
                            timerDelay.Start();
                            m_nStep = (int)AxisTakeOut_WorkStep.结束;
                        }
                        break;
                    case AxisTakeOut_WorkStep.结束:
                        if (timerDelay.Enabled == false)
                        {
                            LogAuto.Notify("将下料流道可放料信号置掉！", (int)MachineStation.主监控, LogLevel.Info);
                            if (MachineDataDefine.machineState.b_UseStation1)
                            {
                                RunnerOut.outputDownProduct = false;
                            }
                            else
                            {
                                OutRunnerOut.outputDownProduct = false;
                            }
                            //HardWareControl.movePoint(EnumParam_Point.后龙门取料位);
                            m_nStep = (int)AxisTakeOut_WorkStep.Start;
                        }
                        break;
                }
            }
        }
    }
}
