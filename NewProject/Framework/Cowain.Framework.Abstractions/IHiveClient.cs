namespace Cowain.Framework
{
    /// <summary>
    /// HIVE 状态上报抽象。
    ///
    /// 新流程只通过该接口上报机台状态，不直接访问旧 HIVE 单例。
    /// </summary>
    public interface IHiveClient
    {
        /// <summary>
        /// 上报机台状态。
        /// </summary>
        /// <param name="state">状态值（1 running / 2 idle / 3 engineering / 4 planned downtime / 5 error）。</param>
        /// <param name="code">错误代码，状态 4/5 时使用。</param>
        /// <param name="message">错误/状态说明。</param>
        /// <param name="type">错误类型。</param>
        /// <param name="badge">操作卡号，可为空。</param>
        void SendMachineState(int state, string code, string message, string type, string badge = "");
    }
}
