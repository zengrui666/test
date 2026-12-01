namespace Cowain.Framework
{
    public interface IHiveClient
    {
        void SendMachineState(int state, string code, string message, string type, string badge = "");
    }
}
