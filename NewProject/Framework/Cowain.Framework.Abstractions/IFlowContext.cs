namespace Cowain.Framework
{
    /// <summary>
    /// 流程运行上下文。
    ///
    /// 作用：
    /// - 把工位需要的硬件、日志、配置、MES、HIVE、UI 统一注入；
    /// - 工位只依赖接口，不直接访问窗体、静态单例或旧项目代码；
    /// - 由 NewProject.App 在启动时组装，生命周期与机器一致。
    /// </summary>
    public interface IFlowContext
    {
        /// <summary>硬件访问（真实设备或仿真实现）。</summary>
        IHardwareService Hardware { get; }

        /// <summary>日志输出（文件、控制台、UI 等实现）。</summary>
        ILogService Log { get; }

        /// <summary>参数持久化（JSON、内存等实现）。</summary>
        IConfigStore Config { get; }

        /// <summary>MES 流程客户端。</summary>
        IMesClient Mes { get; }

        /// <summary>HIVE 状态上报客户端。</summary>
        IHiveClient Hive { get; }

        /// <summary>UI 状态输出。实现方负责把调用切回 UI 线程。</summary>
        IUiStatus Ui { get; }
    }
}
