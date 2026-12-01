using System.Collections.Generic;

namespace Cowain.Framework.Infrastructure
{
    /// <summary>
    /// 空 MES 实现。
    ///
    /// 用途：框架联调阶段让工位可以正常运行，不真正访问 MES。
    /// 行为：
    /// - Action 什么也不做；
    /// - IsIdle 永远返回 true；
    /// - GetResult 永远返回成功。
    /// </summary>
    public sealed class NullMesClient : IMesClient
    {
        /// <summary>忽略启动请求。</summary>
        public void Action(string stage, Dictionary<string, string> parameters)
        {
        }

        /// <summary>永远视为流程已完成。</summary>
        public bool IsIdle(string stage)
        {
            return true;
        }

        /// <summary>永远返回成功结果。</summary>
        public MesResult GetResult(string stage, int timeoutMs)
        {
            return MesResult.Ok();
        }
    }
}
