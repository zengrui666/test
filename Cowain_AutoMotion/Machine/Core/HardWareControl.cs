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
using static Cowain_AutoMotion.Infrastructure.SQLSugarHelper;

namespace Cowain_AutoMotion.Machine
{
    public class HardWareControl
    {
        public static DrvIO getInputIO(EnumParam_InputIO inputIO)
        {
            Dictionary<string, DrvIO> ioList = Base.GetInputsIOList();
            foreach (var item in ioList)
            {
                if (item.Key == inputIO.ToString())
                {
                    return item.Value;
                }
            }
            return null;
        }
        public static DrvIO getOutputIO(EnumParam_OutputIO outputIO)
        {
            Dictionary<string, DrvIO> ioList = Base.GetOutputsIOList();
            foreach (var item in ioList)
            {
                if (item.Key == outputIO.ToString())
                {
                    return item.Value;
                }
            }
            return null;
        }
        public static DrvMotor getMotor(EnumParam_Axis axis)
        {
            Dictionary<string, DrvMotor> axisList = Base.GetMotorList();
            foreach (var item in axisList)
            {
                if (item.Key == axis.ToString())
                {
                    return item.Value;
                }
            }
            return null;
        }
        public static DrvValve getValve(EnumParam_Valve valve)
        {
            Dictionary<string, DrvValve> axisList = Base.GetValveList();
            foreach (var item in axisList)
            {
                if (item.Key == valve.ToString())
                {
                    return item.Value;
                }
            }
            return null;
        }
        /// <summary>
        /// 气缸停止
        /// </summary>
        /// <param name="valve"></param>
        /// <returns></returns>
        public static DrvValve stopGetValve()
        {
            Dictionary<string, DrvValve> axisList = Base.GetValveList();
            foreach (var item in axisList)
            {
               
                   item.Value.Stop();
                
            }
            return null;
        }
        public static MachineData getPoint(EnumParam_Point pointName)
        {
            foreach (var item11 in MachineDataDefine.machineDatas)
            {
                if (item11.CName == pointName.ToString())
                {
                    return item11;
                }
            }
            return null;
        }
        public static void movePoint(EnumParam_Point pointName)
        {
            MachineDataDefine.pMachine.clsPointsMoveManage.movePoint(pointName);
        }
        public static bool getPointIdel(EnumParam_Point pointName)
        {
            return MachineDataDefine.pMachine.clsPointsMoveManage.getPointIdel(pointName);
        }
    }
}
