using System.Collections.Generic;
using Cowain.Framework;

namespace NewProject.Machine
{
    /// <summary>
    /// 无硬件联调用的 IO 仿真。真实项目替换为基于 MotionBase.Drv* 的实现。
    /// </summary>
    public sealed class SimulationHardwareService : IHardwareService
    {
        private readonly Dictionary<string, bool> _inputs = new Dictionary<string, bool>();
        private readonly Dictionary<string, bool> _outputs = new Dictionary<string, bool>();
        private readonly object _gate = new object();

        public bool GetInput(string name)
        {
            lock (_gate)
            {
                bool value;
                return _inputs.TryGetValue(name, out value) && value;
            }
        }

        public bool GetOutput(string name)
        {
            lock (_gate)
            {
                bool value;
                return _outputs.TryGetValue(name, out value) && value;
            }
        }

        public void SetOutput(string name, bool value)
        {
            lock (_gate)
            {
                _outputs[name] = value;
            }
        }

        /// <summary>
        /// 仿真专用：模拟输入信号。真实硬件实现中不存在此方法。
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
