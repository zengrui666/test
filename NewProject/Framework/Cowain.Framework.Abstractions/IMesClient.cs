using System.Collections.Generic;

namespace Cowain.Framework
{
    /// <summary>
    /// MES 流程客户端抽象。
    ///
    /// 保留旧项目 Action / IsIdle / GetResult 的调用风格，
    /// 但把站点差异（GTK/ICT）、URL、请求模板隐藏到具体实现里。
    ///
    /// 典型用法：
    /// 1. Action(stage, parameters) 启动一个 MES 请求；
    /// 2. 在流程步骤中轮询 IsIdle(stage)；
    /// 3. 空闲后用 GetResult(stage, timeoutMs) 获取结果。
    /// </summary>
    public interface IMesClient
    {
        /// <summary>启动一个 MES 阶段/请求。stage 由具体实现解释。</summary>
        void Action(string stage, Dictionary<string, string> parameters);

        /// <summary>判断该阶段是否已执行完成（true 表示空闲）。</summary>
        bool IsIdle(string stage);

        /// <summary>
        /// 获取阶段结果；阻塞等待直到成功、失败或超时。
        /// </summary>
        MesResult GetResult(string stage, int timeoutMs);
    }
}
