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
    public class IOConvert
    {
        public static DrvIO getInputIO(EnumParam_InputIO inputIO)
        {
            if (MachineDataDefine.machineState.b_UseStation2)
            {
                if (inputIO == EnumParam_InputIO.一号机入料载具感应信号)
                {
                    inputIO = EnumParam_InputIO.二号机入料载具感应信号;
                }
                if (inputIO == EnumParam_InputIO.一号机入料载具顶升感应信号)
                {
                    inputIO = EnumParam_InputIO.二号机入料载具顶升感应信号;
                }
                if (inputIO == EnumParam_InputIO.一号机入料载具顶升气缸原点)
                {
                    inputIO = EnumParam_InputIO.二号机入料载具顶升气缸原点;
                }
                if (inputIO == EnumParam_InputIO.一号机扫码到位信号)
                {
                    inputIO = EnumParam_InputIO.二号机扫码到位信号;
                }
            }
            return HardWareControl.getInputIO(inputIO);
        }
        public static DrvIO getOutputIO(EnumParam_OutputIO outputIO)
        {
            if (MachineDataDefine.machineState.b_UseStation2)
            {
                if (outputIO == EnumParam_OutputIO.一号机入料流道步进运行)
                {
                    outputIO = EnumParam_OutputIO.二号机出料流道步进运行;
                }
                if (outputIO == EnumParam_OutputIO.一号机出料流道步进运行)
                {
                    outputIO = EnumParam_OutputIO.二号机入料流道步进运行;
                }
                if (outputIO == EnumParam_OutputIO.一号机中间流道步进运行)
                {
                    outputIO = EnumParam_OutputIO.二号机中间流道步进运行;
                }
            }
            return HardWareControl.getOutputIO(outputIO);
        }

        public static DrvValve getValve(EnumParam_Valve valve)
        {
            if (MachineDataDefine.machineState.b_UseStation2)
            {
                if (valve == EnumParam_Valve.一号机入料载具阻挡气缸)
                {
                    valve = EnumParam_Valve.二号机入料载具阻挡气缸;
                }
                if (valve==EnumParam_Valve.一号机流道阻挡气缸)
                {
                    valve= EnumParam_Valve.二号机流道阻挡气缸;
                }
                if (valve == EnumParam_Valve.一号机入料载具顶升气缸上)
                {
                    valve = EnumParam_Valve.二号机入料载具顶升气缸上;
                }
                if (valve == EnumParam_Valve.一号机出料前顶升气缸上)
                {
                    valve = EnumParam_Valve.二号机出料前顶升气缸上;
                }
                if (valve == EnumParam_Valve.一号机出料缓存阻挡气缸)
                {
                    valve = EnumParam_Valve.二号机入料缓存阻挡气缸;
                }
            }
            return HardWareControl.getValve(valve);
        }
    }
}
