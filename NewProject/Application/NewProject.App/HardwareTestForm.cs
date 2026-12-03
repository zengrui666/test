using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using Cowain.Framework;
using Cowain.Framework.Infrastructure;
using NewProject.Machine;

namespace NewProject.App
{
    /// <summary>
    /// 真机硬件测试页。
    ///
    /// 功能：
    /// - 初始化 EtherCAT 卡并加载 Data\Machine.mdb；
    /// - 列出所有输入 IO 并周期刷新值；
    /// - 列出所有输出 IO，勾选即可切换。
    ///
    /// 这是一个最小闭环，用于确认硬件、MDB、EnumParam 名称是否一致。
    /// 轴/气缸点动、回 Home 等功能后续再扩展。
    /// </summary>
    public sealed class HardwareTestForm : Form, IUiStatus
    {
        private readonly MachinePaths _paths;
        private readonly MotionHardwareService _hardware = new MotionHardwareService();
        private readonly FileLogService _logService;
        private readonly InMemoryConfigStore _config = new InMemoryConfigStore();
        private readonly MachineContext _ctx;
        private readonly HardwareMachineRoot _root;

        private readonly Button _initButton;
        private readonly Label _stateLabel;
        private readonly ListView _inputList;
        private readonly ListView _outputList;
        private readonly TextBox _logBox;
        private readonly Timer _refreshTimer;

        /// <summary>输入名称 -> ListViewItem，用于刷新值。</summary>
        private readonly Dictionary<string, ListViewItem> _inputItems = new Dictionary<string, ListViewItem>();

        /// <summary>防止程序化刷新 Checked 时触发 ItemChecked 写输出。</summary>
        private bool _syncingOutputs;

        public HardwareTestForm(MachinePaths paths)
        {
            _paths = paths;

            Text = "硬件测试 (真机)";
            Width = 1000;
            Height = 700;
            StartPosition = FormStartPosition.CenterParent;

            _stateLabel = new Label { AutoSize = true, Text = "状态：未初始化", Padding = new Padding(8) };
            _initButton = new Button { Text = "初始化硬件", Width = 120, Height = 36, Margin = new Padding(4) };
            _initButton.Click += async (sender, args) => await InitializeHardwareAsync();

            var toolbar = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(8),
                WrapContents = false,
            };
            toolbar.Controls.Add(_initButton);
            toolbar.Controls.Add(_stateLabel);

            _inputList = CreateListView("名称", 380, "值", 90);
            _outputList = CreateListView("名称", 380, "值", 90);
            _outputList.CheckBoxes = true;
            _outputList.ItemChecked += OnOutputItemChecked;

            var inputPanel = new Panel { Dock = DockStyle.Fill };
            inputPanel.Controls.Add(_inputList);
            inputPanel.Controls.Add(new Label
            {
                Text = "输入 IO（只读）",
                Dock = DockStyle.Top,
                Height = 24,
                Padding = new Padding(4),
            });

            var outputPanel = new Panel { Dock = DockStyle.Fill };
            outputPanel.Controls.Add(_outputList);
            outputPanel.Controls.Add(new Label
            {
                Text = "输出 IO（勾选切换）",
                Dock = DockStyle.Top,
                Height = 24,
                Padding = new Padding(4),
            });

            var content = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
            }; 
            content.Panel1.Controls.Add(inputPanel);
            content.Panel2.Controls.Add(outputPanel);


            _logBox = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 9F),
            };

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1 };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 140));
            layout.Controls.Add(toolbar, 0, 0);
            layout.Controls.Add(content, 0, 1);
            layout.Controls.Add(_logBox, 0, 2);
            Controls.Add(layout);

            // 组装真机上下文：硬件服务换成 MotionHardwareService。
            _logService = new FileLogService(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs"));
            _ctx = new MachineContext(_hardware, _logService, _config, this);
            _root = new HardwareMachineRoot(_ctx, _paths);

            _refreshTimer = new Timer { Interval = 200 };
            _refreshTimer.Tick += (sender, args) => RefreshIoValues();

            FormClosing += (sender, args) =>
            {
                _refreshTimer.Stop();
                _root.Shutdown();
            };
        }

        /// <summary>创建统一风格的 ListView。</summary>
        private static ListView CreateListView(string column1, int width1, string column2, int width2)
        {
            var list = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
            };
            list.Columns.Add(column1, width1);
            list.Columns.Add(column2, width2);
            return list;
        }

        /// <summary>
        /// 后台初始化硬件，避免阻塞 UI。
        /// 初始化完成后在 UI 线程填充 IO 列表。
        /// </summary>
        private async Task InitializeHardwareAsync()
        {
            _initButton.Enabled = false;
            _initButton.Text = "初始化中...";

            try
            {
                bool ok = await Task.Run(() => _root.InitializeHardware());

                if (ok)
                {
                    PopulateLists();
                    _refreshTimer.Start();
                    _initButton.Text = "硬件已初始化";
                }
                else
                {
                    _initButton.Text = "初始化失败";
                    _initButton.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                _initButton.Text = "初始化失败";
                _initButton.Enabled = true;
                ShowError(ex.Message);
            }
        }

        /// <summary>从 MotionBase 的静态 IO 列表生成界面行。</summary>
        private void PopulateLists()
        {
            _inputList.Items.Clear();
            _inputItems.Clear();

            foreach (string name in _hardware.GetInputNames())
            {
                var item = new ListViewItem(name);
                item.SubItems.Add("?");
                _inputList.Items.Add(item);
                _inputItems[name] = item;
            }

            _syncingOutputs = true;
            try
            {
                _outputList.Items.Clear();

                foreach (string name in _hardware.GetOutputNames())
                {
                    var item = new ListViewItem(name);
                    item.SubItems.Add("?");
                    item.Checked = GetOutputSafe(name);
                    _outputList.Items.Add(item);
                }
            }
            finally
            {
                _syncingOutputs = false;
            }
        }

        /// <summary>周期刷新输入值和输出当前值。</summary>
        private void RefreshIoValues()
        {
            foreach (KeyValuePair<string, ListViewItem> pair in _inputItems)
            {
                try
                {
                    pair.Value.SubItems[1].Text = _hardware.GetInput(pair.Key) ? "ON" : "OFF";
                }
                catch
                {
                    pair.Value.SubItems[1].Text = "ERR";
                }
            }

            _syncingOutputs = true;
            try
            {
                foreach (ListViewItem item in _outputList.Items)
                {
                    try
                    {
                        bool value = _hardware.GetOutput(item.Text);
                        item.SubItems[1].Text = value ? "ON" : "OFF";
                        item.Checked = value;
                    }
                    catch
                    {
                        item.SubItems[1].Text = "ERR";
                    }
                }
            }
            finally
            {
                _syncingOutputs = false;
            }
        }

        /// <summary>输出勾选：写硬件。程序化刷新时由 _syncingOutputs 屏蔽。</summary>
        private void OnOutputItemChecked(object sender, ItemCheckedEventArgs e)
        {
            if (_syncingOutputs)
            {
                return;
            }

            string name = e.Item.Text;

            try
            {
                _hardware.SetOutput(name, e.Item.Checked);
                e.Item.SubItems[1].Text = e.Item.Checked ? "ON" : "OFF";
                _ctx.Ui.Log("输出 " + name + " = " + (e.Item.Checked ? "ON" : "OFF"));
            }
            catch (Exception ex)
            {
                // 写失败时恢复勾选状态。
                _syncingOutputs = true;
                e.Item.Checked = !e.Item.Checked;
                _syncingOutputs = false;
                _ctx.Ui.ShowError(ex.Message);
            }
        }

        /// <summary>读取输出时容忍未初始化/名称缺失，界面显示为 false。</summary>
        private bool GetOutputSafe(string name)
        {
            try
            {
                return _hardware.GetOutput(name);
            }
            catch
            {
                return false;
            }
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

        /// <summary>把后台线程的输出切回 UI 线程。</summary>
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

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // HardwareTestForm
            // 
            this.ClientSize = new System.Drawing.Size(282, 253);
            this.Name = "HardwareTestForm";
            this.ResumeLayout(false);

        }
    }
}
