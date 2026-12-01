namespace Cowain.Framework
{
    /// <summary>
    /// 硬件访问抽象。第一版只保留 IO；后续可扩展 IMotor / IValve / IPoint。
    /// </summary>
    public interface IHardwareService
    {
        bool GetInput(string name);
        bool GetOutput(string name);
        void SetOutput(string name, bool value);
    }
}
