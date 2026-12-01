using System.Collections.Generic;
using Cowain.Framework;

namespace NewProject.Machine
{
    /// <summary>
    /// IO 仿真实现。
    ///
    /// 用途：
    /// - 没有运动卡/PLC 时也能跑通流程树；
    /// - 输入默认全为 false，输出保存在内存字典中；
    /// - SetInput 是仿真专用方法，真实硬件实现中不存在。
    ///
    /// 真实项目应新增 MotionHardwareService，基于 MotionBase.Drv* 实现 IHardwareService。
    /// </summary>
    public sealed class SimulationHardwareService : IHardwareService
    {
        /// <summary>仿真输入信号：名称 -> 值。</summary>
        private readonly Dictionary<string, bool> _inputs = new Dictionary<string, bool>();

        /// <summary>仿真输出信号：名称 -> 值。</summary>
        private readonly Dictionary<string, bool> _outputs = new Dictionary<string, bool>();

        /// <summary>保护两个字典的锁，流程线程和 UI 线程都可能访问。</summary>
        private readonly object _gate = new object();

        /// <summary>读取输入；不存在时按 false 处理。</summary>
        public bool GetInput(string name)
        {
            lock (_gate)
            {
                bool value;
                return _inputs.TryGetValue(name, out value) && value;
            }
        }

        /// <summary>读取输出当前值；不存在时按 false 处理。</summary>
        public bool GetOutput(string name)
        {
            lock (_gate)
            {
                bool value;
                return _outputs.TryGetValue(name, out value) && value;
            }
        }

        /// <summary>设置输出值，重复设置同一值没有副作用。</summary>
        public void SetOutput(string name, bool value)
        {
            lock (_gate)
            {
                _outputs[name] = value;
            }
        }

        /// <summary>
        /// 仿真专用：模拟一个输入信号。
        /// 例如 StartAuto 会把“允许启动”置为 true。
        /// </summary>
        public void SetInput(string name, bool value)
        {
            lock (_gate)
            {
                _inputs[name] = value;
            }
        }
    }
}
