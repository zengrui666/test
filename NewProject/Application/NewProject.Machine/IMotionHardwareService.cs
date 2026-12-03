using Cowain.Framework;

namespace NewProject.Machine
{
    /// <summary>
    /// 运动/气缸扩展接口。
    ///
    /// 工位通过该接口操作轴和气缸，不直接依赖 DrvMotor / DrvValve。
    /// 实现方（MotionHardwareService）负责按名称查找 MotionBase 静态列表。
    /// </summary>
    public interface IMotionHardwareService : IHardwareService
    {
        /// <summary>所有电机名称（与 Machine.mdb 的 CName 一致）。</summary>
        string[] GetMotorNames();

        /// <summary>所有气缸/阀名称（与 Machine.mdb 的 CName 一致）。</summary>
        string[] GetValveNames();

        /// <summary>绝对定位。</summary>
        bool MoveMotorAbsolute(string name, double position, double speed = 100);

        /// <summary>相对移动。</summary>
        bool MoveMotorRelative(string name, double distance, double speed = 100);

        /// <summary>执行回原点。</summary>
        bool HomeMotor(string name);

        /// <summary>电机是否空闲。</summary>
        bool IsMotorIdle(string name);

        /// <summary>读取电机当前位置。</summary>
        double GetMotorPosition(string name);

        /// <summary>打开气缸/阀。</summary>
        bool OpenValve(string name);

        /// <summary>关闭气缸/阀。</summary>
        bool CloseValve(string name);

        /// <summary>气缸/阀是否空闲。</summary>
        bool IsValveIdle(string name);
    }
}
