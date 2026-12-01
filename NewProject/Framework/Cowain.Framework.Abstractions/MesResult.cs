using System.Collections.Generic;

namespace Cowain.Framework
{
    /// <summary>
    /// MES 阶段执行结果。
    ///
    /// 只保留流程需要的最小信息：
    /// - 是否成功；
    /// - 失败原因；
    /// - 返回参数（如产品码、令牌等）。
    /// </summary>
    public sealed class MesResult
    {
        /// <summary>true 表示 MES 流程成功。</summary>
        public bool Success { get; set; }

        /// <summary>失败时的错误说明；成功时可为空。</summary>
        public string Message { get; set; } = "";

        /// <summary>MES 返回的输出参数。调用方只读使用。</summary>
        public Dictionary<string, string> Output { get; } = new Dictionary<string, string>();

        /// <summary>构造一个成功结果。</summary>
        public static MesResult Ok()
        {
            return new MesResult { Success = true };
        }

        /// <summary>构造一个失败结果。</summary>
        public static MesResult Fail(string message)
        {
            return new MesResult { Success = false, Message = message };
        }
    }
}
