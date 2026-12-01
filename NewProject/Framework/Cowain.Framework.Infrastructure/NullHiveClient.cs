namespace Cowain.Framework.Infrastructure
{
    /// <summary>
    /// 空 HIVE 实现。
    ///
    /// 用途：框架联调阶段不真正上报 HIVE，避免依赖现场网络。
    /// </summary>
    public sealed class NullHiveClient : IHiveClient
    {
        /// <summary>忽略状态上报。</summary>
        public void SendMachineState(int state, string code, string message, string type, string badge = "")
        {
        }
    }
}
