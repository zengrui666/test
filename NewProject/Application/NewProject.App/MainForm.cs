using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Cowain.Framework;
using Cowain.Framework.Infrastructure;
using NewProject.Machine;

namespace NewProject.App
{
    /// <summary>
    /// 骨架主界面。
    ///
    /// 职责：
    /// - 作为 Composition Root 创建日志、配置、硬件和机器根节点；
    /// - 提供初始化 / 回 Home / 启动 / 暂停 / 停止按钮；
    /// - 实现 IUiStatus，把后台线程的输出安全地切回 UI 线程。
    ///
    /// 这里刻意使用代码创建控件，不依赖 Designer/resx，
    /// 方便作为新项目的干净起点。
    /// </summary>
    public sealed class MainForm : Form, IUiStatus
    {
        /// <summary>仿真硬件。真实项目替换为基于 MotionBase 的硬件实现。</summary>
        private readonly SimulationHardwareService _sim = new SimulationHardwareService();

        /// <summary>流程上下文，持有所有服务。</summary>
        private readonly MachineContext _ctx;

        /// <summary>机器根节点。</summary>
        private readonly MachineRoot _machine;

        /// <summary>日志显示区。</summary>
        private readonly TextBox _logBox;

        /// <summary>机器状态标签。</summary>
        private readonly Label _stateLabel;

        /// <summary>工位统计标签。</summary>
        private readonly Label _stationLabel;

        /// <summary>定时刷新工位统计，避免每个流程步骤都触碰 UI。</summary>
        private readonly Timer _uiTimer;

        /// <summary>
        /// 创建界面并完成服务组装。
        /// 组装顺序：日志/配置 -> MachineContext -> MachineRoot。
        /// </summary>
        public MainForm()
        {
            Text = "NewProject - Clean Framework Skeleton";
            Width = 900;
            Height = 600;
            StartPosition = FormStartPosition.CenterScreen;

            // 日志区
            _logBox = new TextBox
            {
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Dock = DockStyle.Fill,
                ReadOnly = true,
                Font = new Font("Consolas", 9F),
            };

            // 状态标签
            _stateLabel = new Label { AutoSize = true, Text = "状态：未初始化", Padding = new Padding(8) };
            _stationLabel = new Label { AutoSize = true, Text = "空工位：0 次", Padding = new Padding(8) };

            // 按钮栏
            var buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(8),
                WrapContents = false,
            };

            buttonPanel.Controls.Add(CreateButton("初始化", OnInitialize));
            buttonPanel.Controls.Add(CreateButton("回 Home", OnHome));
            buttonPanel.Controls.Add(CreateButton("启动", OnStart));
            buttonPanel.Controls.Add(CreateButton("暂停/继续", OnPause));
            buttonPanel.Controls.Add(CreateButton("停止", OnStop));
            buttonPanel.Controls.Add(CreateButton("硬件测试", OnHardwareTest));
            buttonPanel.Controls.Add(_stateLabel);
            buttonPanel.Controls.Add(_stationLabel);

            // 上按钮、下日志
            var rootLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 1,
            };
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            rootLayout.Controls.Add(buttonPanel, 0, 0);
            rootLayout.Controls.Add(_logBox, 0, 1);
            Controls.Add(rootLayout);

            // ---- Composition Root ----
            // 第一版：文件日志 + 内存配置 + 仿真 IO。
            var logService = new FileLogService(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs"));
            _ctx = new MachineContext(
                _sim,
                logService,
                new InMemoryConfigStore(),
                this);

            _machine = new MachineRoot(_ctx, _sim);

            // 每 200ms 刷新一次工位计数/状态。
            _uiTimer = new Timer { Interval = 200 };
            _uiTimer.Tick += (sender, args) => UpdateStationLabel();
            _uiTimer.Start();

            // 窗体关闭时停止调度线程。
            FormClosing += (sender, args) => _machine.Shutdown();
        }

        /// <summary>
        /// 创建统一风格的按钮并绑定点击事件。
        /// </summary>
        private static Button CreateButton(string text, EventHandler onClick)
        {
            var button = new Button
            {
                Text = text,
                Width = 100,
                Height = 40,
                Margin = new Padding(4),
            };
            button.Click += onClick;
            return button;
        }

        /// <summary>初始化机器并启动流程调度线程。</summary>
        private void OnInitialize(object sender, EventArgs e)
        {
            _machine.Initialize();
            _machine.Start();
        }

        /// <summary>执行回 Home。</summary>
        private void OnHome(object sender, EventArgs e)
        {
            _machine.DoHome();
        }

        /// <summary>开始自动运行。</summary>
        private void OnStart(object sender, EventArgs e)
        {
            _machine.StartAuto();
        }

        /// <summary>暂停/继续切换。</summary>
        private void OnPause(object sender, EventArgs e)
        {
            if (_machine.IsPaused)
            {
                _machine.Resume();
            }
            else
            {
                _machine.Pause();
            }
        }

        /// <summary>停止自动运行。</summary>
        private void OnStop(object sender, EventArgs e)
        {
            _machine.Stop();
        }

        /// <summary>
        /// 打开真机硬件测试页：初始化 EtherCAT/Machine.mdb，
        /// 读取输入、勾选输出。用于第一次接真机时验证硬件与 IO 名称。
        /// </summary>
        private void OnHardwareTest(object sender, EventArgs e)
        {
            try
            {
                MachinePaths paths = MachinePaths.Resolve();
                using (var form = new HardwareTestForm(paths))
                {
                    form.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "硬件测试", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>刷新工位计数与状态文本。</summary>
        private void UpdateStationLabel()
        {
            _stationLabel.Text = "空工位：" + _machine.Station.CycleCount + " 次，状态：" + _machine.Station.GetStatus();
        }

        /// <summary>IUiStatus：追加界面日志。</summary>
        public void Log(string message)
        {
            RunOnUi(() => _logBox.AppendText(
                DateTime.Now.ToString("HH:mm:ss.fff") + "  " + message + Environment.NewLine));
        }

        /// <summary>IUiStatus：更新机器状态标签。</summary>
        public void SetMachineState(string state)
        {
            RunOnUi(() => _stateLabel.Text = "状态：" + state);
        }

        /// <summary>IUiStatus：显示错误弹窗。</summary>
        public void ShowError(string message)
        {
            RunOnUi(() => MessageBox.Show(this, message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error));
        }

        /// <summary>
        /// 把操作切回 UI 线程。
        /// 后台调度线程直接改控件会引发跨线程异常，因此统一走这里。
        /// </summary>
        private void RunOnUi(Action action)
        {
            if (IsHandleCreated && InvokeRequired)
            {
                BeginInvoke(action);
            }
            else
            {
                action();
            }
        }
    }
}
