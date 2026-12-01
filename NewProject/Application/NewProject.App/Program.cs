using System;
using System.Windows.Forms;

namespace NewProject.App
{
    /// <summary>
    /// 程序入口。
    ///
    /// 只做 WinForms 启动，不在这里初始化硬件或业务。
    /// 服务组装在 MainForm 构造函数中完成（Composition Root）。
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// 应用程序主入口。
        /// [STAThread] 是 WinForms 和部分 COM 组件（含运动卡 SDK）所必需的。
        /// </summary>
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
