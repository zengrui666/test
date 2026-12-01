using System.Collections.Generic;

namespace Cowain.Framework.Infrastructure
{
    /// <summary>
    /// 空 MES 实现，用于框架联调。真实站点实现后续接入。
    /// </summary>
    public sealed class NullMesClient : IMesClient
    {
        public void Action(string stage, Dictionary<string, string> parameters)
        {
        }

        public bool IsIdle(string stage)
        {
            return true;
        }

        public MesResult GetResult(string stage, int timeoutMs)
        {
            return MesResult.Ok();
        }
    }
}
