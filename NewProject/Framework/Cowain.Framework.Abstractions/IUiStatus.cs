namespace Cowain.Framework
{
    /// <summary>
    /// UI 状态输出抽象。
    ///
    /// 后台流程线程不直接操作控件，而是调用该接口；
    /// 具体实现（如 MainForm）负责用 Invoke/BeginInvoke 切回 UI 线程。
    /// </summary>
    public interface IUiStatus
    {
        /// <summary>追加一条界面日志。</summary>
        void Log(string message);

        /// <summary>更新机器状态文本（如“待命”“自动运行”“回HOME中”）。</summary>
        void SetMachineState(string state);

        /// <summary>显示错误信息（弹窗或报警栏）。</summary>
        void ShowError(string message);
    }
}
