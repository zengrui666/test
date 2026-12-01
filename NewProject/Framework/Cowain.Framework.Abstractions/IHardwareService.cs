namespace Cowain.Framework
{
    /// <summary>
    /// 硬件访问抽象。
    ///
    /// 第一版只包含 IO，便于用 SimulationHardwareService 在没有运动卡时联调。
    /// 接入真机时可扩展 IMotor、IValve、IPoint，或再增加一个更细的接口。
    ///
    /// 约定：
    /// - 名称使用业务可读的字符串（如“允许启动”“动作输出”）；
    /// - 真实实现应在启动时校验名称与 Machine.mdb 是否一致；
    /// - 本接口的调用方不关心底层是 EtherCAT、PLC 还是仿真。
    /// </summary>
    public interface IHardwareService
    {
        /// <summary>读取输入信号。名称不存在或为 false 时返回 false。</summary>
        bool GetInput(string name);

        /// <summary>读取输出信号当前值。</summary>
        bool GetOutput(string name);

        /// <summary>设置输出信号。真实实现应保证重复设置幂等。</summary>
        void SetOutput(string name, bool value);
    }
}
