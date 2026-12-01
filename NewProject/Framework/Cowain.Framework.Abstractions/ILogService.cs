namespace Cowain.Framework
{
    /// <summary>
    /// 日志抽象。
    ///
    /// 工位只负责调用 Info/Warn/Error，不关心日志是写文件、控制台还是 UI。
    /// 实现必须是线程安全的，因为流程调度器和 UI 线程都会写入。
    /// </summary>
    public interface ILogService
    {
        /// <summary>普通运行信息。</summary>
        void Info(string message);

        /// <summary>警告：流程可继续，但需要关注。</summary>
        void Warn(string message);

        /// <summary>错误：流程可能无法继续，应配合报警/上报。</summary>
        void Error(string message);
    }
}
