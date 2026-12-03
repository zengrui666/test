using Cowain.Framework;

namespace NewProject.Machine
{
    /// <summary>
    /// IFlowContext 的组合实现。
    ///
    /// 它本身不包含业务逻辑，只负责把 App 组装好的服务传给工位。
    /// 使用 get/private set，避免工位在运行中替换依赖。
    /// </summary>
    public sealed class MachineContext : IFlowContext
    {
        /// <summary>
        /// 创建流程上下文。
        /// </summary>
        /// <param name="hardware">硬件访问（真实或仿真）。</param>
        /// <param name="log">日志服务。</param>
        /// <param name="config">配置存储。</param>
        /// <param name="ui">UI 状态输出。</param>
        public MachineContext(
            IHardwareService hardware,
            ILogService log,
            IConfigStore config,
            IUiStatus ui)
        {
            Hardware = hardware;
            Log = log;
            Config = config;
            Ui = ui;
        }

        /// <summary>硬件访问。</summary>
        public IHardwareService Hardware { get; private set; }

        /// <summary>日志。</summary>
        public ILogService Log { get; private set; }

        /// <summary>配置存储。</summary>
        public IConfigStore Config { get; private set; }

        /// <summary>UI 状态输出。</summary>
        public IUiStatus Ui { get; private set; }
    }
}
