using System;
using System.Collections.Generic;
using System.Linq;
using Cowain.Framework;
using MotionBase;

namespace NewProject.Machine
{
    /// <summary>
    /// 基于 MotionBase 的硬件访问实现。
    ///
    /// 使用前提：
    /// - HardwareMachineRoot.InitializeHardware() 已完成；
    /// - Base.StartInitial() 已把 Machine.mdb 里的 IO 加载到
    ///   Base.GetInputsIOList() / GetOutputsIOList()。
    ///
    /// 名称约定：
    /// - name 必须与 Machine.mdb 中的 IO 名称完全一致；
    /// - 建议使用 EnumParam_InputIO / EnumParam_OutputIO 的 ToString()，
    ///   避免手写字符串拼错。
    /// </summary>
    public sealed class MotionHardwareService : IMotionHardwareService
    {
        /// <summary>读取输入 IO 的值。</summary>
        public bool GetInput(string name)
        {
            return GetInputDrv(name).GetValue();
        }

        /// <summary>读取输出 IO 的当前值。</summary>
        public bool GetOutput(string name)
        {
            return GetOutputDrv(name).GetValue();
        }

        /// <summary>设置输出 IO。</summary>
        public void SetOutput(string name, bool value)
        {
            GetOutputDrv(name).SetIO(value);
        }

        /// <summary>硬件是否已经加载了 IO。未初始化时返回 false。</summary>
        public bool IsReady
        {
            get
            {
                return Base.GetInputsIOList().Count > 0 || Base.GetOutputsIOList().Count > 0;
            }
        }

        /// <summary>返回所有输入 IO 名称，供手动测试页面显示。</summary>
        public string[] GetInputNames()
        {
            return Base.GetInputsIOList().Keys.OrderBy(x => x).ToArray();
        }

        /// <summary>返回所有输出 IO 名称，供手动测试页面显示。</summary>
        public string[] GetOutputNames()
        {
            return Base.GetOutputsIOList().Keys.OrderBy(x => x).ToArray();
        }

        /// <summary>返回所有电机名称。</summary>
        public string[] GetMotorNames()
        {
            return Base.GetMotorList().Keys.OrderBy(x => x).ToArray();
        }

        /// <summary>返回所有气缸/阀名称。</summary>
        public string[] GetValveNames()
        {
            return Base.GetValveList().Keys.OrderBy(x => x).ToArray();
        }

        /// <summary>绝对定位。</summary>
        public bool MoveMotorAbsolute(string name, double position, double speed = 100)
        {
            return GetMotorDrv(name).AbsMove(position, speed);
        }

        /// <summary>相对移动。</summary>
        public bool MoveMotorRelative(string name, double distance, double speed = 100)
        {
            return GetMotorDrv(name).RevMove(distance, speed);
        }

        /// <summary>执行回原点。</summary>
        public bool HomeMotor(string name)
        {
            return GetMotorDrv(name).DoHome();
        }

        /// <summary>电机是否空闲。</summary>
        public bool IsMotorIdle(string name)
        {
            return GetMotorDrv(name).isIDLE();
        }

        /// <summary>读取电机当前位置。</summary>
        public double GetMotorPosition(string name)
        {
            return GetMotorDrv(name).GetPosition();
        }

        /// <summary>打开气缸/阀。</summary>
        public bool OpenValve(string name)
        {
            return GetValveDrv(name).Open();
        }

        /// <summary>关闭气缸/阀。</summary>
        public bool CloseValve(string name)
        {
            return GetValveDrv(name).Close();
        }

        /// <summary>气缸/阀是否空闲。</summary>
        public bool IsValveIdle(string name)
        {
            return GetValveDrv(name).isIDLE();
        }

        /// <summary>按名称查找电机；不存在时给出明确错误。</summary>
        private static DrvMotor GetMotorDrv(string name)
        {
            Dictionary<string, DrvMotor> list = Base.GetMotorList();
            EnsureLoaded(list.Count, "电机");
            DrvMotor motor;
            if (!list.TryGetValue(name, out motor))
            {
                throw new KeyNotFoundException("电机不存在: " + name);
            }
            return motor;
        }

        /// <summary>按名称查找气缸/阀；不存在时给出明确错误。</summary>
        private static DrvValve GetValveDrv(string name)
        {
            Dictionary<string, DrvValve> list = Base.GetValveList();
            EnsureLoaded(list.Count, "气缸/阀");
            DrvValve valve;
            if (!list.TryGetValue(name, out valve))
            {
                throw new KeyNotFoundException("气缸/阀不存在: " + name);
            }
            return valve;
        }

        /// <summary>按名称查找输入 DrvIO；不存在时给出明确错误。</summary>
        private static DrvIO GetInputDrv(string name)
        {
            Dictionary<string, DrvIO> list = Base.GetInputsIOList();
            EnsureLoaded(list.Count, "输入");
            DrvIO io;
            if (!list.TryGetValue(name, out io))
            {
                throw new KeyNotFoundException("输入 IO 不存在: " + name);
            }
            return io;
        }

        /// <summary>按名称查找输出 DrvIO；不存在时给出明确错误。</summary>
        private static DrvIO GetOutputDrv(string name)
        {
            Dictionary<string, DrvIO> list = Base.GetOutputsIOList();
            EnsureLoaded(list.Count, "输出");
            DrvIO io;
            if (!list.TryGetValue(name, out io))
            {
                throw new KeyNotFoundException("输出 IO 不存在: " + name);
            }
            return io;
        }

        /// <summary>未初始化时直接报错，避免在流程中拿到空对象。</summary>
        private static void EnsureLoaded(int count, string kind)
        {
            if (count == 0)
            {
                throw new InvalidOperationException(
                    "硬件尚未初始化，未加载任何" + kind + " IO。请先调用 HardwareMachineRoot.InitializeHardware()。");
            }
        }
    }
}
