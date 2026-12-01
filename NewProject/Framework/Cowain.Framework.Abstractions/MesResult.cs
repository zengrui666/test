using System.Collections.Generic;

namespace Cowain.Framework
{
    public sealed class MesResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public Dictionary<string, string> Output { get; } = new Dictionary<string, string>();

        public static MesResult Ok()
        {
            return new MesResult { Success = true };
        }

        public static MesResult Fail(string message)
        {
            return new MesResult { Success = false, Message = message };
        }
    }
}
