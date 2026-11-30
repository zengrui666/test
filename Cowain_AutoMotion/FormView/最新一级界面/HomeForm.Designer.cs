namespace Cowain_Form.FormView
{
    partial class HomeForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.xtraTabControl1 = new System.Windows.Forms.TabControl();
            this.TabPageMain = new System.Windows.Forms.TabPage();
            this.dateEditE = new System.Windows.Forms.DateTimePicker();
            this.dateEditS = new System.Windows.Forms.DateTimePicker();
            this.hScrollBar = new System.Windows.Forms.HScrollBar();
            this.panelState = new System.Windows.Forms.Panel();
            this.btnHiveLog = new System.Windows.Forms.Button();
            this.btnMachineLog = new System.Windows.Forms.Button();
            this.labPath = new System.Windows.Forms.Label();
            this.labMSHash = new System.Windows.Forms.Label();
            this.labVersion = new System.Windows.Forms.Label();
            this.labPDCA = new System.Windows.Forms.Label();
            this.labMES = new System.Windows.Forms.Label();
            this.labHIVE = new System.Windows.Forms.Label();
            this.labStationID = new System.Windows.Forms.Label();
            this.labelControl5 = new System.Windows.Forms.Label();
            this.labelControl26 = new System.Windows.Forms.Label();
            this.labelControl16 = new System.Windows.Forms.Label();
            this.labelControl15 = new System.Windows.Forms.Label();
            this.labelControl23 = new System.Windows.Forms.Label();
            this.labelControl25 = new System.Windows.Forms.Label();
            this.labMachineID = new System.Windows.Forms.Label();
            this.chartError = new Cowain_Charts.CowainChart();
            this.chartState = new Cowain_Charts.CowainChart();
            this.panelControl2 = new System.Windows.Forms.Panel();
            this.gridControl = new System.Windows.Forms.DataGridView();
            this.labelControl9 = new System.Windows.Forms.Label();
            this.panelIO = new System.Windows.Forms.Panel();
            this.labelControl8 = new System.Windows.Forms.Label();
            this.labCylinder = new System.Windows.Forms.Label();
            this.labSN = new System.Windows.Forms.Label();
            this.labelControl7 = new System.Windows.Forms.Label();
            this.labelControl6 = new System.Windows.Forms.Label();
            this.labelControl4 = new System.Windows.Forms.Label();
            this.labelControl3 = new System.Windows.Forms.Label();
            this.labCT = new System.Windows.Forms.Label();
            this.labUPH = new System.Windows.Forms.Label();
            this.labPass = new System.Windows.Forms.Label();
            this.labYield = new System.Windows.Forms.Label();
            this.labInput = new System.Windows.Forms.Label();
            this.labelControl2 = new System.Windows.Forms.Label();
            this.labelControl1 = new System.Windows.Forms.Label();
            this.labSensor = new System.Windows.Forms.Label();
            this.TabPageVender = new System.Windows.Forms.TabPage();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnUseLiuDao = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.button2 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.xtraTabControl1.SuspendLayout();
            this.TabPageMain.SuspendLayout();
            this.panelState.SuspendLayout();
            this.panelControl2.SuspendLayout();
            this.panelIO.SuspendLayout();
            this.TabPageVender.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // xtraTabControl1
            // 
            this.xtraTabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.xtraTabControl1.Location = new System.Drawing.Point(0, 0);
            this.xtraTabControl1.Name = "xtraTabControl1";
            this.xtraTabControl1.SelectedTab = this.TabPageMain;
            this.xtraTabControl1.Size = new System.Drawing.Size(1364, 606);
            this.xtraTabControl1.TabIndex = 404;
            this.xtraTabControl1.TabPages.AddRange(new System.Windows.Forms.TabPage[] {
            this.TabPageMain,
            this.TabPageVender});
            // 
            // TabPageMain
            // 
            this.TabPageMain.Controls.Add(this.dateEditE);
            this.TabPageMain.Controls.Add(this.dateEditS);
            this.TabPageMain.Controls.Add(this.hScrollBar);
            this.TabPageMain.Controls.Add(this.panelState);
            this.TabPageMain.Controls.Add(this.chartError);
            this.TabPageMain.Controls.Add(this.chartState);
            this.TabPageMain.Controls.Add(this.panelControl2);
            this.TabPageMain.Controls.Add(this.panelIO);
            this.TabPageMain.Controls.Add(this.labSensor);
            this.TabPageMain.Name = "TabPageMain";
            this.TabPageMain.Size = new System.Drawing.Size(1362, 580);
            this.TabPageMain.Text = "Main";
            // 
            // dateEditE
            // 
            this.dateEditE.Value = System.DateTime.Now;
            this.dateEditE.Location = new System.Drawing.Point(761, 292);
            this.dateEditE.Name = "dateEditE";
            this.dateEditE.Size = new System.Drawing.Size(130, 20);
            this.dateEditE.TabIndex = 421;
            // 
            // dateEditS
            // 
            this.dateEditS.Value = System.DateTime.Now;
            this.dateEditS.Location = new System.Drawing.Point(621, 292);
            this.dateEditS.Name = "dateEditS";
            this.dateEditS.Size = new System.Drawing.Size(130, 20);
            this.dateEditS.TabIndex = 421;
            this.dateEditS.ValueChanged += new System.EventHandler(this.dateEditS_EditValueChanged);
            // 
            // hScrollBar
            // 
            this.hScrollBar.LargeChange = 1;
            this.hScrollBar.Location = new System.Drawing.Point(621, 314);
            this.hScrollBar.Maximum = 6;
            this.hScrollBar.Name = "hScrollBar";
            this.hScrollBar.Size = new System.Drawing.Size(270, 17);
            this.hScrollBar.TabIndex = 409;
            this.hScrollBar.ValueChanged += new System.EventHandler(this.hScrollBar_ValueChanged);
            // 
            // panelState
            // 
            this.panelState.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(237)))));
            this.panelState.Controls.Add(this.btnHiveLog);
            this.panelState.Controls.Add(this.btnMachineLog);
            this.panelState.Controls.Add(this.labPath);
            this.panelState.Controls.Add(this.labMSHash);
            this.panelState.Controls.Add(this.labVersion);
            this.panelState.Controls.Add(this.labPDCA);
            this.panelState.Controls.Add(this.labMES);
            this.panelState.Controls.Add(this.labHIVE);
            this.panelState.Controls.Add(this.labStationID);
            this.panelState.Controls.Add(this.labelControl5);
            this.panelState.Controls.Add(this.labelControl26);
            this.panelState.Controls.Add(this.labelControl16);
            this.panelState.Controls.Add(this.labelControl15);
            this.panelState.Controls.Add(this.labelControl23);
            this.panelState.Controls.Add(this.labelControl25);
            this.panelState.Controls.Add(this.labMachineID);
            this.panelState.Location = new System.Drawing.Point(909, 388);
            this.panelState.Name = "panelState";
            this.panelState.Size = new System.Drawing.Size(442, 168);
            this.panelState.TabIndex = 409;
            // 
            // btnHiveLog
            // 
            this.btnHiveLog.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHiveLog.Location = new System.Drawing.Point(288, 129);
            this.btnHiveLog.Name = "btnHiveLog";
            this.btnHiveLog.Size = new System.Drawing.Size(129, 30);
            this.btnHiveLog.TabIndex = 2;
            this.btnHiveLog.Text = "HIVE Log";
            this.btnHiveLog.Click += new System.EventHandler(this.btnHiveLog_Click);
            // 
            // btnMachineLog
            // 
            this.btnMachineLog.Location = new System.Drawing.Point(25, 129);
            this.btnMachineLog.Name = "btnMachineLog";
            this.btnMachineLog.Size = new System.Drawing.Size(129, 30);
            this.btnMachineLog.TabIndex = 2;
            this.btnMachineLog.Text = "Machine Log";
            this.btnMachineLog.Click += new System.EventHandler(this.btnMachineLog_Click);
            // 
            // labPath
            // 
            this.labPath.Location = new System.Drawing.Point(105, 69);
            this.labPath.Name = "labPath";
            this.labPath.Size = new System.Drawing.Size(12, 14);
            this.labPath.TabIndex = 1;
            this.labPath.Text = "D:";
            this.labPath.Click += new System.EventHandler(this.labPath_Click);
            // 
            // labMSHash
            // 
            this.labMSHash.Location = new System.Drawing.Point(68, 89);
            this.labMSHash.Name = "labMSHash";
            this.labMSHash.Size = new System.Drawing.Size(223, 14);
            this.labMSHash.TabIndex = 1;
            this.labMSHash.Text = "123df87gf8rd1f54g21fgtrf54gfd1658bvf";
            // 
            // labVersion
            // 
            this.labVersion.Location = new System.Drawing.Point(88, 49);
            this.labVersion.Name = "labVersion";
            this.labVersion.Size = new System.Drawing.Size(153, 14);
            this.labVersion.TabIndex = 1;
            this.labVersion.Text = "CWN_9.2.0.1_220901_PRO";
            // 
            // labPDCA
            // 
            this.labPDCA.ForeColor = System.Drawing.Color.Red;
            this.labPDCA.Location = new System.Drawing.Point(309, 109);
            this.labPDCA.Name = "labPDCA";
            this.labPDCA.Size = new System.Drawing.Size(108, 14);
            this.labPDCA.TabIndex = 1;
            this.labPDCA.Text = "PDCA Disconnected";
            this.labPDCA.DoubleClick += new System.EventHandler(this.labPDCA_DoubleClick);
            // 
            // labMES
            // 
            this.labMES.ForeColor = System.Drawing.Color.Red;
            this.labMES.Location = new System.Drawing.Point(164, 109);
            this.labMES.Name = "labMES";
            this.labMES.Size = new System.Drawing.Size(101, 14);
            this.labMES.TabIndex = 1;
            this.labMES.Text = "MES Disconnected";
            // 
            // labHIVE
            // 
            this.labHIVE.ForeColor = System.Drawing.Color.Red;
            this.labHIVE.Location = new System.Drawing.Point(9, 109);
            this.labHIVE.Name = "labHIVE";
            this.labHIVE.Size = new System.Drawing.Size(105, 14);
            this.labHIVE.TabIndex = 1;
            this.labHIVE.Text = "HIVE Disconnected";
            // 
            // labStationID
            // 
            this.labStationID.Location = new System.Drawing.Point(43, 29);
            this.labStationID.Name = "labStationID";
            this.labStationID.Size = new System.Drawing.Size(28, 14);
            this.labStationID.TabIndex = 1;
            this.labStationID.Text = "XXXX";
            // 
            // labelControl5
            // 
            this.labelControl5.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl5.Location = new System.Drawing.Point(9, 69);
            this.labelControl5.Name = "labelControl5";
            this.labelControl5.Size = new System.Drawing.Size(90, 14);
            this.labelControl5.TabIndex = 0;
            this.labelControl5.Text = "Main SW Path:";
            // 
            // labelControl26
            // 
            this.labelControl26.Location = new System.Drawing.Point(186, 29);
            this.labelControl26.Name = "labelControl26";
            this.labelControl26.Size = new System.Drawing.Size(39, 14);
            this.labelControl26.TabIndex = 1;
            this.labelControl26.Text = "Cowain";
            // 
            // labelControl16
            // 
            this.labelControl16.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl16.Location = new System.Drawing.Point(9, 89);
            this.labelControl16.Name = "labelControl16";
            this.labelControl16.Size = new System.Drawing.Size(61, 14);
            this.labelControl16.TabIndex = 0;
            this.labelControl16.Text = "MS_Hash:";
            // 
            // labelControl15
            // 
            this.labelControl15.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl15.Location = new System.Drawing.Point(9, 49);
            this.labelControl15.Name = "labelControl15";
            this.labelControl15.Size = new System.Drawing.Size(73, 14);
            this.labelControl15.TabIndex = 0;
            this.labelControl15.Text = "SW Version:";
            // 
            // labelControl23
            // 
            this.labelControl23.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl23.Location = new System.Drawing.Point(9, 29);
            this.labelControl23.Name = "labelControl23";
            this.labelControl23.Size = new System.Drawing.Size(28, 14);
            this.labelControl23.TabIndex = 0;
            this.labelControl23.Text = "Site:";
            // 
            // labelControl25
            // 
            this.labelControl25.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl25.Location = new System.Drawing.Point(130, 29);
            this.labelControl25.Name = "labelControl25";
            this.labelControl25.Size = new System.Drawing.Size(48, 14);
            this.labelControl25.TabIndex = 0;
            this.labelControl25.Text = "Vendor:";
            // 
            // labMachineID
            // 
            this.labMachineID.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labMachineID.Location = new System.Drawing.Point(164, 3);
            this.labMachineID.Name = "labMachineID";
            this.labMachineID.Size = new System.Drawing.Size(97, 23);
            this.labMachineID.TabIndex = 0;
            this.labMachineID.Text = "STN01 #1";
            // 
                        // 
            // chartError
            // 
            this.chartError.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(237)))));
            this.chartError.Location = new System.Drawing.Point(4, 290);
            this.chartError.Name = "chartError";
            this.chartError.Size = new System.Drawing.Size(901, 279);
            this.chartError.TabIndex = 408;
            this.chartError.DoubleClick += new System.EventHandler(this.chartError_DoubleClick);
            // 
            // chartState
            // 
            this.chartState.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(237)))));
            this.chartState.Location = new System.Drawing.Point(4, 3);
            this.chartState.Name = "chartState";
            this.chartState.Size = new System.Drawing.Size(901, 283);
            this.chartState.TabIndex = 407;
            // 
            // panelControl2
            // 
            this.panelControl2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(237)))));
            this.panelControl2.Controls.Add(this.gridControl);
            this.panelControl2.Controls.Add(this.labelControl9);
            this.panelControl2.Location = new System.Drawing.Point(909, 220);
            this.panelControl2.Name = "panelControl2";
            this.panelControl2.Size = new System.Drawing.Size(441, 165);
            this.panelControl2.TabIndex = 405;
            // 
                        // 
            // gridControl
            // 
            this.gridControl.AllowUserToAddRows = false;
            this.gridControl.AllowUserToDeleteRows = false;
            this.gridControl.AllowUserToResizeRows = false;
            this.gridControl.AutoGenerateColumns = true;
            this.gridControl.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridControl.BackgroundColor = System.Drawing.SystemColors.Window;
            this.gridControl.ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.gridControl.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.gridControl.Location = new System.Drawing.Point(4, 33);
            this.gridControl.MultiSelect = false;
            this.gridControl.Name = "gridControl";
            this.gridControl.ReadOnly = true;
            this.gridControl.RowHeadersVisible = false;
            this.gridControl.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridControl.Size = new System.Drawing.Size(432, 145);
            this.gridControl.TabIndex = 0;
            // 
            // labelControl9
            // 
            this.labelControl9.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl9.Location = new System.Drawing.Point(114, 4);
            this.labelControl9.Name = "labelControl9";
            this.labelControl9.Size = new System.Drawing.Size(211, 23);
            this.labelControl9.TabIndex = 1;
            this.labelControl9.Text = "Critical Param Dashboard";
            // 
            // panelIO
            // 
            this.panelIO.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(237)))));
            this.panelIO.Controls.Add(this.labelControl8);
            this.panelIO.Controls.Add(this.labCylinder);
            this.panelIO.Controls.Add(this.labSN);
            this.panelIO.Controls.Add(this.labelControl7);
            this.panelIO.Controls.Add(this.labelControl6);
            this.panelIO.Controls.Add(this.labelControl4);
            this.panelIO.Controls.Add(this.labelControl3);
            this.panelIO.Controls.Add(this.labCT);
            this.panelIO.Controls.Add(this.labUPH);
            this.panelIO.Controls.Add(this.labPass);
            this.panelIO.Controls.Add(this.labYield);
            this.panelIO.Controls.Add(this.labInput);
            this.panelIO.Controls.Add(this.labelControl2);
            this.panelIO.Controls.Add(this.labelControl1);
            this.panelIO.Location = new System.Drawing.Point(909, 3);
            this.panelIO.Name = "panelIO";
            this.panelIO.Size = new System.Drawing.Size(441, 228);
            this.panelIO.TabIndex = 406;
            this.panelIO.DoubleClick += new System.EventHandler(this.panelIO_DoubleClick);
            // 
            // labelControl8
            // 
            this.labelControl8.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl8.Location = new System.Drawing.Point(140, 194);
            this.labelControl8.Name = "labelControl8";
            this.labelControl8.Size = new System.Drawing.Size(70, 17);
            this.labelControl8.TabIndex = 4;
            this.labelControl8.Text = "膨胀环次数";
            // 
            // labCylinder
            // 
            this.labCylinder.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labCylinder.Location = new System.Drawing.Point(262, 194);
            this.labCylinder.Name = "labCylinder";
            this.labCylinder.Size = new System.Drawing.Size(8, 17);
            this.labCylinder.TabIndex = 5;
            this.labCylinder.Text = "0";
            // 
            // labSN
            // 
            this.labSN.BackColor = System.Drawing.Color.Lime;
            this.labSN.Font = new System.Drawing.Font("Tahoma", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labSN.Location = new System.Drawing.Point(17, 8);
            this.labSN.Name = "labSN";
            this.labSN.Size = new System.Drawing.Size(406, 57);
            this.labSN.TabIndex = 3;
            this.labSN.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelControl7
            // 
            this.labelControl7.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl7.Location = new System.Drawing.Point(140, 174);
            this.labelControl7.Name = "labelControl7";
            this.labelControl7.Size = new System.Drawing.Size(22, 17);
            this.labelControl7.TabIndex = 2;
            this.labelControl7.Text = "CT:";
            // 
            // labelControl6
            // 
            this.labelControl6.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl6.Location = new System.Drawing.Point(140, 154);
            this.labelControl6.Name = "labelControl6";
            this.labelControl6.Size = new System.Drawing.Size(31, 17);
            this.labelControl6.TabIndex = 2;
            this.labelControl6.Text = "UPH:";
            // 
            // labelControl4
            // 
            this.labelControl4.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl4.Location = new System.Drawing.Point(140, 131);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(55, 17);
            this.labelControl4.TabIndex = 2;
            this.labelControl4.Text = "Pass/Fail:";
            // 
            // labelControl3
            // 
            this.labelControl3.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl3.Location = new System.Drawing.Point(140, 111);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(32, 17);
            this.labelControl3.TabIndex = 2;
            this.labelControl3.Text = "Yield:";
            // 
            // labCT
            // 
            this.labCT.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labCT.Location = new System.Drawing.Point(262, 174);
            this.labCT.Name = "labCT";
            this.labCT.Size = new System.Drawing.Size(8, 17);
            this.labCT.TabIndex = 2;
            this.labCT.Text = "0";
            // 
            // labUPH
            // 
            this.labUPH.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labUPH.Location = new System.Drawing.Point(262, 154);
            this.labUPH.Name = "labUPH";
            this.labUPH.Size = new System.Drawing.Size(8, 17);
            this.labUPH.TabIndex = 2;
            this.labUPH.Text = "0";
            // 
            // labPass
            // 
            this.labPass.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labPass.Location = new System.Drawing.Point(262, 131);
            this.labPass.Name = "labPass";
            this.labPass.Size = new System.Drawing.Size(21, 17);
            this.labPass.TabIndex = 2;
            this.labPass.Text = "0/0";
            // 
            // labYield
            // 
            this.labYield.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labYield.Location = new System.Drawing.Point(262, 111);
            this.labYield.Name = "labYield";
            this.labYield.Size = new System.Drawing.Size(22, 17);
            this.labYield.TabIndex = 2;
            this.labYield.Text = "0%";
            // 
            // labInput
            // 
            this.labInput.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labInput.Location = new System.Drawing.Point(262, 91);
            this.labInput.Name = "labInput";
            this.labInput.Size = new System.Drawing.Size(21, 17);
            this.labInput.TabIndex = 2;
            this.labInput.Text = "0/0";
            // 
            // labelControl2
            // 
            this.labelControl2.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl2.Location = new System.Drawing.Point(140, 91);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(87, 17);
            this.labelControl2.TabIndex = 2;
            this.labelControl2.Text = "Input/Output:";
            // 
            // labelControl1
            // 
            this.labelControl1.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl1.Location = new System.Drawing.Point(161, 67);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(113, 23);
            this.labelControl1.TabIndex = 1;
            this.labelControl1.Text = "I/O Summary";
            // 
            // labSensor
            // 
            this.labSensor.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labSensor.Location = new System.Drawing.Point(911, 556);
            this.labSensor.Name = "labSensor";
            this.labSensor.Size = new System.Drawing.Size(134, 17);
            this.labSensor.TabIndex = 404;
            this.labSensor.Text = "Sensor Connection ►";
            this.labSensor.Click += new System.EventHandler(this.labSensor_Click);
            // 
            // TabPageVender
            // 
            this.TabPageVender.Controls.Add(this.textBox3);
            this.TabPageVender.Controls.Add(this.label3);
            this.TabPageVender.Controls.Add(this.btnUseLiuDao);
            this.TabPageVender.Controls.Add(this.groupBox4);
            this.TabPageVender.Name = "TabPageVender";
            this.TabPageVender.Size = new System.Drawing.Size(1362, 580);
            this.TabPageVender.Text = "Vendor";
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(419, 30);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(64, 22);
            this.textBox3.TabIndex = 467;
            // 
            // label3
            // 
            this.label3.AutoEllipsis = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(316, 27);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(97, 27);
            this.label3.TabIndex = 466;
            this.label3.Text = "WIP数量:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnUseLiuDao
            // 
            this.btnUseLiuDao.BackColor = System.Drawing.Color.Green;
            this.btnUseLiuDao.Location = new System.Drawing.Point(319, 83);
            this.btnUseLiuDao.Name = "btnUseLiuDao";
            this.btnUseLiuDao.Size = new System.Drawing.Size(216, 98);
            this.btnUseLiuDao.TabIndex = 465;
            this.btnUseLiuDao.Text = "一键启用外部流道";
            this.btnUseLiuDao.UseVisualStyleBackColor = false;
            this.btnUseLiuDao.Click += new System.EventHandler(this.btnUseLiuDao_Click);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.button2);
            this.groupBox4.Controls.Add(this.label2);
            this.groupBox4.Controls.Add(this.label1);
            this.groupBox4.Controls.Add(this.textBox2);
            this.groupBox4.Controls.Add(this.textBox1);
            this.groupBox4.Location = new System.Drawing.Point(11, 17);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(227, 164);
            this.groupBox4.TabIndex = 464;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "MES登录";
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(57, 112);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(110, 23);
            this.button2.TabIndex = 27;
            this.button2.Text = "OP登录";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(8, 75);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(31, 14);
            this.label2.TabIndex = 26;
            this.label2.Text = "密码";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(8, 42);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(43, 14);
            this.label1.TabIndex = 25;
            this.label1.Text = "操作员";
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(57, 72);
            this.textBox2.Name = "textBox2";
            this.textBox2.PasswordChar = '*';
            this.textBox2.Size = new System.Drawing.Size(164, 22);
            this.textBox2.TabIndex = 24;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(57, 37);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(164, 22);
            this.textBox1.TabIndex = 23;
            // 
            // gridColumn1
            // 
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // HomeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1364, 606);
            this.Controls.Add(this.xtraTabControl1);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "HomeForm";
            this.Text = "HomeForm";
            this.Load += new System.EventHandler(this.HomeForm_Load);
            this.VisibleChanged += new System.EventHandler(this.HomeForm_VisibleChanged);
            this.xtraTabControl1.ResumeLayout(false);
            this.TabPageMain.ResumeLayout(false);
            this.TabPageMain.PerformLayout();
            this.panelState.ResumeLayout(false);
            this.panelState.PerformLayout();
            this.panelControl2.ResumeLayout(false);
            this.panelControl2.PerformLayout();
            this.panelIO.ResumeLayout(false);
            this.panelIO.PerformLayout();
            this.TabPageVender.ResumeLayout(false);
            this.TabPageVender.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl xtraTabControl1;
        private System.Windows.Forms.TabPage TabPageMain;
        private System.Windows.Forms.Panel panelState;
        private System.Windows.Forms.Button btnHiveLog;
        private System.Windows.Forms.Button btnMachineLog;
        private System.Windows.Forms.Label labPath;
        private System.Windows.Forms.Label labMSHash;
        private System.Windows.Forms.Label labVersion;
        private System.Windows.Forms.Label labPDCA;
        private System.Windows.Forms.Label labMES;
        private System.Windows.Forms.Label labHIVE;
        private System.Windows.Forms.Label labStationID;
        private System.Windows.Forms.Label labelControl5;
        private System.Windows.Forms.Label labelControl26;
        private System.Windows.Forms.Label labelControl16;
        private System.Windows.Forms.Label labelControl15;
        private System.Windows.Forms.Label labelControl23;
        private System.Windows.Forms.Label labelControl25;
        private System.Windows.Forms.Label labMachineID;
        private Cowain_Charts.CowainChart chartError;
        private Cowain_Charts.CowainChart chartState;
        private System.Windows.Forms.Panel panelControl2;
        private System.Windows.Forms.DataGridView gridControl;
        private System.Windows.Forms.Label labelControl9;
        private System.Windows.Forms.Panel panelIO;
        private System.Windows.Forms.Label labSN;
        private System.Windows.Forms.Label labelControl7;
        private System.Windows.Forms.Label labelControl6;
        private System.Windows.Forms.Label labelControl4;
        private System.Windows.Forms.Label labelControl3;
        private System.Windows.Forms.Label labCT;
        private System.Windows.Forms.Label labUPH;
        private System.Windows.Forms.Label labPass;
        private System.Windows.Forms.Label labYield;
        private System.Windows.Forms.Label labInput;
        private System.Windows.Forms.Label labelControl2;
        private System.Windows.Forms.Label labelControl1;
        private System.Windows.Forms.Label labSensor;
        private System.Windows.Forms.TabPage TabPageVender;
        private System.Windows.Forms.HScrollBar hScrollBar;
        private System.Windows.Forms.DateTimePicker dateEditE;
        private System.Windows.Forms.DateTimePicker dateEditS;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label labelControl8;
        private System.Windows.Forms.Label labCylinder;
        private System.Windows.Forms.Button btnUseLiuDao;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Timer timer1;
    }
}