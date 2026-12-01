namespace Cowain.Framework
{
    /// <summary>
    /// 流程运行上下文：所有新工位只依赖这个接口，不直接访问窗体、静态类或旧项目代码。
    /// </summary>
    public interface IFlowContext
    {
        IHardwareService Hardware { get; }
        ILogService Log { get; }
        IConfigStore Config { get; }
        IMesClient Mes { get; }
        IHiveClient Hive { get; }
        IUiStatus Ui { get; }
    }
}
