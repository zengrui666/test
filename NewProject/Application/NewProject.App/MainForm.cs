using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Cowain.Framework;
using Cowain.Framework.Infrastructure;
using NewProject.Machine;

namespace NewProject.App
{
    public sealed class MainForm : Form, IUiStatus
    {
        private readonly SimulationHardwareService _sim = new SimulationHardwareService();
        private readonly MachineContext _ctx;
        private readonly MachineRoot _machine;
        private readonly TextBox _logBox;
        private readonly Label _stateLabel;
        private readonly Label _stationLabel;
        private readonly Timer _uiTimer;

        public MainForm()
        {
            Text = "NewProject - Clean Framework Skeleton";
            Width = 900;
            Height = 600;
            StartPosition = FormStartPosition.CenterScreen;

            _logBox = new TextBox
            {
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Dock = DockStyle.Fill,
                ReadOnly = true,
                Font = new Font("Consolas", 9F),
            };

            _stateLabel = new Label { AutoSize = true, Text = "状态：未初始化", Padding = new Padding(8) };
            _stationLabel = new Label { AutoSize = true, Text = "空工位：0 次", Padding = new Padding(8) };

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
            buttonPanel.Controls.Add(_stateLabel);
            buttonPanel.Controls.Add(_stationLabel);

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

            var logService = new FileLogService(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs"));
            _ctx = new MachineContext(
                _sim,
                logService,
                new InMemoryConfigStore(),
                new NullMesClient(),
                new NullHiveClient(),
                this);

            _machine = new MachineRoot(_ctx, _sim);

            _uiTimer = new Timer { Interval = 200 };
            _uiTimer.Tick += (sender, args) => UpdateStationLabel();
            _uiTimer.Start();

            FormClosing += (sender, args) => _machine.Shutdown();
        }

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

        private void OnInitialize(object sender, EventArgs e)
        {
            _machine.Initialize();
            _machine.Start();
        }

        private void OnHome(object sender, EventArgs e)
        {
            _machine.DoHome();
        }

        private void OnStart(object sender, EventArgs e)
        {
            _machine.StartAuto();
        }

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

        private void OnStop(object sender, EventArgs e)
        {
            _machine.Stop();
        }

        private void UpdateStationLabel()
        {
            _stationLabel.Text = "空工位：" + _machine.Station.CycleCount + " 次，状态：" + _machine.Station.GetStatus();
        }

        public void Log(string message)
        {
            RunOnUi(() => _logBox.AppendText(
                DateTime.Now.ToString("HH:mm:ss.fff") + "  " + message + Environment.NewLine));
        }

        public void SetMachineState(string state)
        {
            RunOnUi(() => _stateLabel.Text = "状态：" + state);
        }

        public void ShowError(string message)
        {
            RunOnUi(() => MessageBox.Show(this, message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error));
        }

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
