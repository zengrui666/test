namespace Cowain.Framework.Infrastructure
{
    /// <summary>
    /// 空 HIVE 实现，用于框架联调。真实 HIVE 通道后续接入。
    /// </summary>
    public sealed class NullHiveClient : IHiveClient
    {
        public void SendMachineState(int state, string code, string message, string type, string badge = "")
        {
        }
    }
}
