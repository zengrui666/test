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

namespace Cowain_AutoMotion.Machine
{
    public class CheckDoors
    {
        /// <summary>
        /// 安全们被打开，为true
        /// </summary>
        /// <returns></returns>
        public static bool openDoor()
        {
            if (MachineDataDefine.machineState.b_UseDoorCheck)
            {
                if(!HardWareControl.getInputIO(EnumParam_InputIO.前门禁).GetValue()
                || !HardWareControl.getInputIO(EnumParam_InputIO.后门禁).GetValue())
                {
                    Thread.Sleep(150);
                }
                bool door1 = HardWareControl.getInputIO(EnumParam_InputIO.前门禁).GetValue();
                bool door2 = HardWareControl.getInputIO(EnumParam_InputIO.后门禁).GetValue();
                bool door3 = true;// HardWareControl.getInputIO(EnumParam_InputIO.底层电气柜门禁).GetValue();
                bool door4 = true;// HardWareControl.getInputIO(EnumParam_InputIO.门禁1).GetValue();
                bool door5 = true;//HardWareControl.getInputIO(EnumParam_InputIO.门禁2).GetValue();
                if ((door1 && door2 && door3 && door4 && door5) != true)
                {
                    return true;
                }
                Base.KnowDoorOpen = false;
                MachineDataDefine.IsFormOpen = false;
            }
            return false;
        }
    }
}
