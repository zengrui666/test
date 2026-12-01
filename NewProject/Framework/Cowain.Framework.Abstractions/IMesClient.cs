using System.Collections.Generic;

namespace Cowain.Framework
{
    /// <summary>
    /// MES 流程抽象，保留旧项目的 Action / IsIdle / GetResult 调用风格。
    /// 站点差异（GTK/ICT）由具体实现处理，流程代码不关心 URL 和模板。
    /// </summary>
    public interface IMesClient
    {
        void Action(string stage, Dictionary<string, string> parameters);
        bool IsIdle(string stage);
        MesResult GetResult(string stage, int timeoutMs);
    }
}
