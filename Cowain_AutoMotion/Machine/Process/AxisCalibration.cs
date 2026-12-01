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
    public class AxisCalibration : Base
    {
        public AxisCalibration(Base parent) : base(parent, false)
        {

        }
        private AxisCalibration_WorkStep currentWorkStep;
        int index = 0;
        double speed = 30;
        /// <summary>
        /// 球进给模式
        /// </summary>
        public bool b_StepModel = false;
        public double lastOffsetX = 0;
        public double lastOffsetY = 0;
        public bool qiu = false;

        public bool zhou = false;
        /// <summary>
        /// 物料进给模式
        /// </summary>
        public bool Productb_StepModel = false;
        public enum AxisCalibration_WorkStep
        {
            Start = 0,
            运动到Home位,
            等待Home位完成,
            运动标定点位,
            等待标定点位运动完成,
            触发相机拍照,
            等待相机反馈,
            Completed
        }
        public override void StepCycle(ref double dbTime)
        {
            currentWorkStep = (AxisCalibration_WorkStep)m_nStep;
            if (MachineDataDefine.pause)
            {
                switch (currentWorkStep)
                {
                    case AxisCalibration_WorkStep.Start:

                        m_nStep = (int)AxisCalibration_WorkStep.运动到Home位;
                        break;
                    case AxisCalibration_WorkStep.运动到Home位:
                        HardWareControl.movePoint(EnumParam_Point.调整原点);
                        m_nStep = (int)AxisCalibration_WorkStep.等待Home位完成;
                        break;
                    case AxisCalibration_WorkStep.等待Home位完成:
                        if (HardWareControl.getPointIdel(EnumParam_Point.调整原点))
                        {
                            m_nStep = (int)AxisCalibration_WorkStep.运动标定点位;
                        }
                        break;
                    case AxisCalibration_WorkStep.运动标定点位:
                        if (qiu)
                        {
                            HardWareControl.getMotor(EnumParam_Axis.X2).RevMove(MachineDataDefine.MachineCfgS.QiuMovePoints[index].X, speed);
                            HardWareControl.getMotor(EnumParam_Axis.Y3).RevMove(MachineDataDefine.MachineCfgS.QiuMovePoints[index].Y, speed);
                            HardWareControl.getMotor(EnumParam_Axis.R).RevMove(MachineDataDefine.MachineCfgS.QiuMovePoints[index].R, speed);
                        }
                        else
                        {
                            if (MachineDataDefine.machineState.b_UseOffsetXY)
                            {
                                //当前X,Y偏移值与上次X,Y偏移值进行+，-比较
                                if ((lastOffsetX < 0 && MachineDataDefine.MachineCfgS.RelMovePoints[index].X > 0) || (lastOffsetX > 0 && MachineDataDefine.MachineCfgS.RelMovePoints[index].X < 0))
                                {
                                    if ((lastOffsetX < 0 && MachineDataDefine.MachineCfgS.RelMovePoints[index].X > 0))
                                    {
                                        LogAuto.SaveCDDOffsetLog($"第{index + 1}次调整,X调整偏移值：{MachineDataDefine.MachineCfgS.RelMovePoints[index].X}");
                                        HardWareControl.getMotor(EnumParam_Axis.X2).RevMove(MachineDataDefine.MachineCfgS.RelMovePoints[index].X + MachineDataDefine.machineState.Offset_X, speed);
                                    }
                                    else
                                    {
                                        LogAuto.SaveCDDOffsetLog($"第{index + 1}次调整,X调整偏移值：{MachineDataDefine.machineState.Offset_X}");
                                        HardWareControl.getMotor(EnumParam_Axis.X2).RevMove(MachineDataDefine.MachineCfgS.RelMovePoints[index].X - MachineDataDefine.machineState.Offset_X, speed);
                                    }
                                }
                                else
                                {
                                    HardWareControl.getMotor(EnumParam_Axis.X2).RevMove(MachineDataDefine.MachineCfgS.RelMovePoints[index].X, speed);

                                }

                                if ((lastOffsetY < 0 && MachineDataDefine.MachineCfgS.RelMovePoints[index].Y > 0) || (lastOffsetY > 0 && MachineDataDefine.MachineCfgS.RelMovePoints[index].Y < 0))
                                {
                                    if ((lastOffsetY < 0 && MachineDataDefine.MachineCfgS.RelMovePoints[index].Y > 0))
                                    {
                                        LogAuto.SaveCDDOffsetLog($"第{index + 1}次调整,Y调整偏移值：{MachineDataDefine.MachineCfgS.RelMovePoints[index].Y}");
                                        HardWareControl.getMotor(EnumParam_Axis.Y3).RevMove(MachineDataDefine.MachineCfgS.RelMovePoints[index].Y + MachineDataDefine.machineState.Offset_Y, speed);

                                    }
                                    else
                                    {
                                        LogAuto.SaveCDDOffsetLog($"第{index + 1}次调整,Y调整偏移值：{MachineDataDefine.MachineCfgS.RelMovePoints[index].Y}");
                                        HardWareControl.getMotor(EnumParam_Axis.Y3).RevMove(MachineDataDefine.MachineCfgS.RelMovePoints[index].Y - MachineDataDefine.machineState.Offset_Y, speed);

                                    }
                                }
                                else
                                {
                                    HardWareControl.getMotor(EnumParam_Axis.Y3).RevMove(MachineDataDefine.MachineCfgS.RelMovePoints[index].Y, speed);
                                }
                                //更新上次X,Y偏移值
                                lastOffsetX = MachineDataDefine.MachineCfgS.RelMovePoints[index].X;
                                lastOffsetY = MachineDataDefine.MachineCfgS.RelMovePoints[index].Y;
                            }
                            HardWareControl.getMotor(EnumParam_Axis.R).RevMove(MachineDataDefine.MachineCfgS.RelMovePoints[index].R, speed);
                        }
                        timerDelay.Enabled = false;
                        timerDelay.Interval = 2000;
                        timerDelay.Start();
                        m_nStep = (int)AxisCalibration_WorkStep.等待标定点位运动完成;
                        break;
                    case AxisCalibration_WorkStep.等待标定点位运动完成:
                        if (HardWareControl.getMotor(EnumParam_Axis.X2).isIDLE() && HardWareControl.getMotor(EnumParam_Axis.Y3).isIDLE()
                            && HardWareControl.getMotor(EnumParam_Axis.R).isIDLE() && timerDelay.Enabled == false)
                        {
                            m_nStep = (int)AxisCalibration_WorkStep.触发相机拍照;
                        }
                        break;
                    case AxisCalibration_WorkStep.触发相机拍照:
                        timerDelay.Enabled = false;
                        timerDelay.Interval = 10000;
                        timerDelay.Start();
                        ConnectionControl.getSocketControl(EnumParam_ConnectionName.CCD).StrBack = "";
                        string model = "Cylindercalib";
                        if (b_StepModel)
                        {
                            model = "Test";
                        }
                        if (Productb_StepModel)
                        {
                            model = "Adjustment";
                        }
                        if (qiu)
                        {
                            model = "Camcalib";
                        }
                        ConnectionControl.getSocketControl(EnumParam_ConnectionName.CCD).SendMsg("@,start," + model + ",1234567890," + index.ToString() + ",#");
                        LogAuto.Notify("向CCD发送指令:" + "@,start," + model + ",1234567890," + index.ToString() + ",#", (int)MachineStation.主监控, LogLevel.Info);
                        m_nStep = (int)AxisCalibration_WorkStep.等待相机反馈;
                        break;
                    case AxisCalibration_WorkStep.等待相机反馈:
                        if (ConnectionControl.getSocketControl(EnumParam_ConnectionName.CCD).StrBack != "")
                        {
                            string getStr = ConnectionControl.getSocketControl(EnumParam_ConnectionName.CCD).StrBack;
                            LogAuto.Notify(getStr, (int)MachineStation.主监控, LogLevel.Info);
                            if (b_StepModel || Productb_StepModel)
                            {
                                LogAuto.SaveCCDData(getStr, CCDDataType.进给数据);
                            }
                            else
                            {
                                LogAuto.SaveCCDData(getStr, CCDDataType.标定数据);
                            }

                            if (qiu)
                            {
                                if (index == 0 && MachineDataDefine.machineState.b_UseLMI)
                                {
                                    //index = 0;
                                    HardWareControl.movePoint(EnumParam_Point.调整原点);
                                    m_nStep = (int)AxisCalibration_WorkStep.Completed;
                                    break;
                                }
                                else if (index == MachineDataDefine.MachineCfgS.QiuMovePoints.Count - 1)
                                {
                                    // index = 0;
                                    HardWareControl.movePoint(EnumParam_Point.调整原点);
                                    m_nStep = (int)AxisCalibration_WorkStep.Completed;
                                    break;
                                }
                            }
                            else if (zhou)
                            {
                                if (index == 6 && MachineDataDefine.machineState.b_UseLMI)
                                {
                                    index = 0;
                                    HardWareControl.movePoint(EnumParam_Point.调整原点);
                                    m_nStep = (int)AxisCalibration_WorkStep.Completed;
                                    break;
                                }
                                else if (index == 7 && MachineDataDefine.machineState.b_UseLYG)
                                {
                                    index = 0;
                                    HardWareControl.movePoint(EnumParam_Point.调整原点);
                                    m_nStep = (int)AxisCalibration_WorkStep.Completed;
                                    break;
                                }
                            }
                            else if (index == MachineDataDefine.MachineCfgS.RelMovePoints.Count - 7)
                            {
                                index++;
                                // HardWareControl.movePoint(EnumParam_Point.调整原点);
                                m_nStep = (int)AxisCalibration_WorkStep.Start;
                                break;
                            }
                            else if (index == MachineDataDefine.MachineCfgS.RelMovePoints.Count - 1)
                            {
                                index = 0;
                                HardWareControl.movePoint(EnumParam_Point.调整原点);
                                m_nStep = (int)AxisCalibration_WorkStep.Completed;
                                break;
                            }

                            index++;
                            if (b_StepModel || Productb_StepModel)
                            {
                                m_nStep = (int)AxisCalibration_WorkStep.运动标定点位;
                            }
                            else
                            {
                                m_nStep = (int)AxisCalibration_WorkStep.运动到Home位;
                            }
                        }
                        else if (timerDelay.Enabled == false)
                        {
                            Error pError = new Error(ref this.m_NowAddress, "CCD未返回数据", "", (int)MErrorCode.CCD获取数据异常);
                            pError.AddErrSloution("Retry", (int)AxisCalibration_WorkStep.触发相机拍照);
                            pError.ErrorHappen(ref pError, Error.ErrorType.錯誤);
                        }
                        break;
                    case AxisCalibration_WorkStep.Completed:
                        if (HardWareControl.getPointIdel(EnumParam_Point.调整原点))
                        {
                            b_StepModel = false;
                            qiu = false;
                            zhou = false;
                            Productb_StepModel = false;
                            m_Status = 狀態.待命;
                        }
                        break;
                }
                base.StepCycle(ref dbTime);
            }
        }
        public bool Action()
        {
            m_Status = 狀態.動作中;
            m_nStep = (int)AxisCalibration_WorkStep.Start;
            return base.DoStep(m_nStep);
        }
        public override void Stop()
        {
            b_StepModel = false;
            Productb_StepModel = false;
            index = 0;
            qiu = false;
            zhou = false;
            HardWareControl.getMotor(EnumParam_Axis.X2).Stop();
            HardWareControl.getMotor(EnumParam_Axis.Y3).Stop();
            HardWareControl.getMotor(EnumParam_Axis.R).Stop();
            base.Stop();
        }
    }
}
