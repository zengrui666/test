namespace Cowain.Framework
{
    /// <summary>
    /// UI 状态输出抽象。后台线程通过实现类安全地更新界面，不直接访问窗体控件。
    /// </summary>
    public interface IUiStatus
    {
        void Log(string message);
        void SetMachineState(string state);
        void ShowError(string message);
    }
}
