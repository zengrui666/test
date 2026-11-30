namespace Cowain_Form.FormView
{
    partial class SettingForm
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
            this.xtraTabControlMain = new DevExpress.XtraTab.XtraTabControl();
            this.xtraTabPage信息配置 = new DevExpress.XtraTab.XtraTabPage();
            this.panel_configContain = new System.Windows.Forms.Panel();
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.labShow = new DevExpress.XtraEditors.LabelControl();
            this.groupControl1 = new DevExpress.XtraEditors.GroupControl();
            this.btn_Config = new DevExpress.XtraEditors.SimpleButton();
            this.lb_splitLine = new System.Windows.Forms.Label();
            this.groupControl_general = new DevExpress.XtraEditors.GroupControl();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.cmb_Style = new DevExpress.XtraEditors.ComboBoxEdit();
            this.labStyle = new DevExpress.XtraEditors.LabelControl();
            this.labSite = new DevExpress.XtraEditors.LabelControl();
            this.labStation = new DevExpress.XtraEditors.LabelControl();
            this.labMachine = new DevExpress.XtraEditors.LabelControl();
            this.lab语言 = new DevExpress.XtraEditors.LabelControl();
            this.cmb_site = new DevExpress.XtraEditors.ComboBoxEdit();
            this.cmb_station = new DevExpress.XtraEditors.ComboBoxEdit();
            this.cmb_language = new DevExpress.XtraEditors.ComboBoxEdit();
            this.btn_saveGeneral = new DevExpress.XtraEditors.SimpleButton();
            this.labLine = new DevExpress.XtraEditors.LabelControl();
            this.spinEdit_qpl = new DevExpress.XtraEditors.ComboBoxEdit();
            this.cmb_line = new DevExpress.XtraEditors.TextEdit();
            this.check_NoUseMesLogin = new DevExpress.XtraEditors.CheckEdit();
            this.TabPage胶路参数 = new DevExpress.XtraTab.XtraTabPage();
            this.TabPage设备参数 = new DevExpress.XtraTab.XtraTabPage();
            this.TabPage手动 = new DevExpress.XtraTab.XtraTabPage();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControlMain)).BeginInit();
            this.xtraTabControlMain.SuspendLayout();
            this.xtraTabPage信息配置.SuspendLayout();
            this.panel_configContain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).BeginInit();
            this.groupControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl_general)).BeginInit();
            this.groupControl_general.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmb_Style.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmb_site.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmb_station.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmb_language.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinEdit_qpl.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmb_line.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.check_NoUseMesLogin.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // xtraTabControlMain
            // 
            this.xtraTabControlMain.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.xtraTabControlMain.Appearance.Options.UseBackColor = true;
            this.xtraTabControlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.xtraTabControlMain.Location = new System.Drawing.Point(0, 0);
            this.xtraTabControlMain.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.xtraTabControlMain.Name = "xtraTabControlMain";
            this.xtraTabControlMain.SelectedTabPage = this.xtraTabPage信息配置;
            this.xtraTabControlMain.Size = new System.Drawing.Size(1559, 779);
            this.xtraTabControlMain.TabIndex = 0;
            this.xtraTabControlMain.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] {
            this.xtraTabPage信息配置,
            this.TabPage胶路参数,
            this.TabPage设备参数,
            this.TabPage手动});
            this.xtraTabControlMain.SelectedPageChanged += new DevExpress.XtraTab.TabPageChangedEventHandler(this.xtraTabControlMain_SelectedPageChanged);
            // 
            // xtraTabPage信息配置
            // 
            this.xtraTabPage信息配置.Controls.Add(this.panel_configContain);
            this.xtraTabPage信息配置.Margin = new System.Windows.Forms.Padding(5);
            this.xtraTabPage信息配置.Name = "xtraTabPage信息配置";
            this.xtraTabPage信息配置.Size = new System.Drawing.Size(1557, 747);
            this.xtraTabPage信息配置.Text = "信息配置";
            // 
            // panel_configContain
            // 
            this.panel_configContain.BackColor = System.Drawing.Color.Gainsboro;
            this.panel_configContain.Controls.Add(this.panelControl1);
            this.panel_configContain.Controls.Add(this.groupControl1);
            this.panel_configContain.Controls.Add(this.lb_splitLine);
            this.panel_configContain.Controls.Add(this.groupControl_general);
            this.panel_configContain.Location = new System.Drawing.Point(0, 0);
            this.panel_configContain.Margin = new System.Windows.Forms.Padding(11, 4, 5, 4);
            this.panel_configContain.Name = "panel_configContain";
            this.panel_configContain.Size = new System.Drawing.Size(1698, 721);
            this.panel_configContain.TabIndex = 0;
            // 
            // panelControl1
            // 
            this.panelControl1.Controls.Add(this.labShow);
            this.panelControl1.Location = new System.Drawing.Point(415, 15);
            this.panelControl1.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(1256, 681);
            this.panelControl1.TabIndex = 4;
            // 
            // labShow
            // 
            this.labShow.Location = new System.Drawing.Point(32, 26);
            this.labShow.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.labShow.Name = "labShow";
            this.labShow.Size = new System.Drawing.Size(0, 18);
            this.labShow.TabIndex = 0;
            // 
            // groupControl1
            // 
            this.groupControl1.Controls.Add(this.btn_Config);
            this.groupControl1.GroupStyle = DevExpress.Utils.GroupStyle.Light;
            this.groupControl1.Location = new System.Drawing.Point(30, 455);
            this.groupControl1.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.groupControl1.Name = "groupControl1";
            this.groupControl1.Size = new System.Drawing.Size(325, 220);
            this.groupControl1.TabIndex = 2;
            this.groupControl1.Text = "Hardware Setting";
            // 
            // btn_Config
            // 
            this.btn_Config.Appearance.ForeColor = System.Drawing.Color.Black;
            this.btn_Config.Appearance.Options.UseForeColor = true;
            this.btn_Config.Location = new System.Drawing.Point(71, 66);
            this.btn_Config.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btn_Config.Name = "btn_Config";
            this.btn_Config.Size = new System.Drawing.Size(185, 105);
            this.btn_Config.TabIndex = 3;
            this.btn_Config.Text = "Change Config";
            this.btn_Config.Click += new System.EventHandler(this.btn_Config_Click);
            this.btn_Config.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btn_Config_MouseDown);
            this.btn_Config.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btn_Config_MouseUp);
            // 
            // lb_splitLine
            // 
            this.lb_splitLine.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.lb_splitLine.BackColor = System.Drawing.Color.Black;
            this.lb_splitLine.Font = new System.Drawing.Font("Tahoma", 5.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_splitLine.Location = new System.Drawing.Point(384, 15);
            this.lb_splitLine.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lb_splitLine.Name = "lb_splitLine";
            this.lb_splitLine.Size = new System.Drawing.Size(2, 694);
            this.lb_splitLine.TabIndex = 1;
            // 
            // groupControl_general
            // 
            this.groupControl_general.Controls.Add(this.tableLayoutPanel1);
            this.groupControl_general.GroupStyle = DevExpress.Utils.GroupStyle.Light;
            this.groupControl_general.Location = new System.Drawing.Point(27, 15);
            this.groupControl_general.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.groupControl_general.Name = "groupControl_general";
            this.groupControl_general.Size = new System.Drawing.Size(326, 432);
            this.groupControl_general.TabIndex = 0;
            this.groupControl_general.Text = "General";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.tableLayoutPanel1.Controls.Add(this.cmb_Style, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.labStyle, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.labSite, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.labStation, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.labMachine, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.lab语言, 0, 5);
            this.tableLayoutPanel1.Controls.Add(this.cmb_site, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.cmb_station, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.cmb_language, 1, 5);
            this.tableLayoutPanel1.Controls.Add(this.btn_saveGeneral, 1, 6);
            this.tableLayoutPanel1.Controls.Add(this.labLine, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.spinEdit_qpl, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this.cmb_line, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.check_NoUseMesLogin, 0, 6);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(2, 28);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 7;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 13.38205F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 13.38206F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.05117F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 13.38206F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 13.38206F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 13.38206F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 19.03852F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(322, 384);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // cmb_Style
            // 
            this.cmb_Style.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.cmb_Style.EditValue = "E_SKU";
            this.cmb_Style.Location = new System.Drawing.Point(117, 62);
            this.cmb_Style.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.cmb_Style.Name = "cmb_Style";
            this.cmb_Style.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Style.Properties.Appearance.Options.UseFont = true;
            this.cmb_Style.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmb_Style.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cmb_Style.Size = new System.Drawing.Size(168, 28);
            this.cmb_Style.TabIndex = 12;
            // 
            // labStyle
            // 
            this.labStyle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.labStyle.Appearance.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labStyle.Appearance.Options.UseFont = true;
            this.labStyle.Location = new System.Drawing.Point(14, 66);
            this.labStyle.Margin = new System.Windows.Forms.Padding(14, 5, 5, 5);
            this.labStyle.Name = "labStyle";
            this.labStyle.Size = new System.Drawing.Size(80, 21);
            this.labStyle.TabIndex = 4;
            this.labStyle.Text = "Prod Type:";
            // 
            // labSite
            // 
            this.labSite.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.labSite.Appearance.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labSite.Appearance.Options.UseFont = true;
            this.labSite.Location = new System.Drawing.Point(14, 15);
            this.labSite.Margin = new System.Windows.Forms.Padding(14, 5, 5, 5);
            this.labSite.Name = "labSite";
            this.labSite.Size = new System.Drawing.Size(34, 21);
            this.labSite.TabIndex = 3;
            this.labSite.Text = "Site:";
            // 
            // labStation
            // 
            this.labStation.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.labStation.Appearance.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labStation.Appearance.Options.UseFont = true;
            this.labStation.Location = new System.Drawing.Point(14, 170);
            this.labStation.Margin = new System.Windows.Forms.Padding(14, 5, 5, 5);
            this.labStation.Name = "labStation";
            this.labStation.Size = new System.Drawing.Size(58, 21);
            this.labStation.TabIndex = 7;
            this.labStation.Text = "Station:";
            // 
            // labMachine
            // 
            this.labMachine.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.labMachine.Appearance.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labMachine.Appearance.Options.UseFont = true;
            this.labMachine.Location = new System.Drawing.Point(14, 221);
            this.labMachine.Margin = new System.Windows.Forms.Padding(14, 5, 5, 5);
            this.labMachine.Name = "labMachine";
            this.labMachine.Size = new System.Drawing.Size(79, 21);
            this.labMachine.TabIndex = 8;
            this.labMachine.Text = "Machine#:";
            // 
            // lab语言
            // 
            this.lab语言.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lab语言.Appearance.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lab语言.Appearance.Options.UseFont = true;
            this.lab语言.Location = new System.Drawing.Point(14, 272);
            this.lab语言.Margin = new System.Windows.Forms.Padding(14, 5, 5, 5);
            this.lab语言.Name = "lab语言";
            this.lab语言.Size = new System.Drawing.Size(77, 21);
            this.lab语言.TabIndex = 9;
            this.lab语言.Text = "Language:";
            // 
            // cmb_site
            // 
            this.cmb_site.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.cmb_site.EditValue = "ITKS";
            this.cmb_site.Location = new System.Drawing.Point(117, 11);
            this.cmb_site.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.cmb_site.Name = "cmb_site";
            this.cmb_site.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_site.Properties.Appearance.Options.UseFont = true;
            this.cmb_site.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmb_site.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cmb_site.Size = new System.Drawing.Size(168, 28);
            this.cmb_site.TabIndex = 10;
            this.cmb_site.SelectedIndexChanged += new System.EventHandler(this.cmb_site_SelectedIndexChanged);
            // 
            // cmb_station
            // 
            this.cmb_station.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.cmb_station.EditValue = "FT850";
            this.cmb_station.Location = new System.Drawing.Point(117, 166);
            this.cmb_station.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.cmb_station.Name = "cmb_station";
            this.cmb_station.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_station.Properties.Appearance.Options.UseFont = true;
            this.cmb_station.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmb_station.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cmb_station.Size = new System.Drawing.Size(168, 28);
            this.cmb_station.TabIndex = 12;
            // 
            // cmb_language
            // 
            this.cmb_language.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.cmb_language.EditValue = "简体中文";
            this.cmb_language.Location = new System.Drawing.Point(117, 268);
            this.cmb_language.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.cmb_language.Name = "cmb_language";
            this.cmb_language.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_language.Properties.Appearance.Options.UseFont = true;
            this.cmb_language.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmb_language.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cmb_language.Size = new System.Drawing.Size(168, 28);
            this.cmb_language.TabIndex = 13;
            this.cmb_language.SelectedIndexChanged += new System.EventHandler(this.cmb_language_SelectedIndexChanged);
            // 
            // btn_saveGeneral
            // 
            this.btn_saveGeneral.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btn_saveGeneral.Appearance.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_saveGeneral.Appearance.Options.UseFont = true;
            this.btn_saveGeneral.Location = new System.Drawing.Point(167, 340);
            this.btn_saveGeneral.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btn_saveGeneral.Name = "btn_saveGeneral";
            this.btn_saveGeneral.Size = new System.Drawing.Size(99, 40);
            this.btn_saveGeneral.TabIndex = 4;
            this.btn_saveGeneral.Text = "保存";
            this.btn_saveGeneral.Click += new System.EventHandler(this.btn_saveGeneral_Click);
            // 
            // labLine
            // 
            this.labLine.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.labLine.Appearance.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labLine.Appearance.Options.UseFont = true;
            this.labLine.Location = new System.Drawing.Point(14, 118);
            this.labLine.Margin = new System.Windows.Forms.Padding(14, 5, 5, 5);
            this.labLine.Name = "labLine";
            this.labLine.Size = new System.Drawing.Size(36, 21);
            this.labLine.TabIndex = 4;
            this.labLine.Text = "Line:";
            // 
            // spinEdit_qpl
            // 
            this.spinEdit_qpl.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.spinEdit_qpl.EditValue = "Line 1";
            this.spinEdit_qpl.Location = new System.Drawing.Point(117, 217);
            this.spinEdit_qpl.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.spinEdit_qpl.Name = "spinEdit_qpl";
            this.spinEdit_qpl.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.spinEdit_qpl.Properties.Appearance.Options.UseFont = true;
            this.spinEdit_qpl.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.spinEdit_qpl.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.spinEdit_qpl.Size = new System.Drawing.Size(168, 28);
            this.spinEdit_qpl.TabIndex = 14;
            // 
            // cmb_line
            // 
            this.cmb_line.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.cmb_line.EditValue = "Line 1";
            this.cmb_line.Location = new System.Drawing.Point(117, 114);
            this.cmb_line.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.cmb_line.Name = "cmb_line";
            this.cmb_line.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_line.Properties.Appearance.Options.UseFont = true;
            this.cmb_line.Size = new System.Drawing.Size(168, 28);
            this.cmb_line.TabIndex = 11;
            // 
            // check_NoUseMesLogin
            // 
            this.check_NoUseMesLogin.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.check_NoUseMesLogin.Enabled = false;
            this.check_NoUseMesLogin.Location = new System.Drawing.Point(8, 334);
            this.check_NoUseMesLogin.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.check_NoUseMesLogin.Name = "check_NoUseMesLogin";
            this.check_NoUseMesLogin.Properties.Caption = "本地登陆";
            this.check_NoUseMesLogin.Properties.ContentAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.check_NoUseMesLogin.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.Default;
            this.check_NoUseMesLogin.Size = new System.Drawing.Size(95, 24);
            this.check_NoUseMesLogin.TabIndex = 15;
            // 
            // TabPage胶路参数
            // 
            this.TabPage胶路参数.Margin = new System.Windows.Forms.Padding(5);
            this.TabPage胶路参数.Name = "TabPage胶路参数";
            this.TabPage胶路参数.Size = new System.Drawing.Size(1557, 747);
            this.TabPage胶路参数.Text = "功能设置";
            // 
            // TabPage设备参数
            // 
            this.TabPage设备参数.Margin = new System.Windows.Forms.Padding(5);
            this.TabPage设备参数.Name = "TabPage设备参数";
            this.TabPage设备参数.Size = new System.Drawing.Size(1557, 747);
            this.TabPage设备参数.Text = "设备参数";
            // 
            // TabPage手动
            // 
            this.TabPage手动.Margin = new System.Windows.Forms.Padding(5);
            this.TabPage手动.Name = "TabPage手动";
            this.TabPage手动.Size = new System.Drawing.Size(1557, 747);
            this.TabPage手动.Text = "手动";
            // 
            // SettingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1559, 779);
            this.Controls.Add(this.xtraTabControlMain);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "SettingForm";
            this.Text = "SettingForm";
            this.Load += new System.EventHandler(this.SettingForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControlMain)).EndInit();
            this.xtraTabControlMain.ResumeLayout(false);
            this.xtraTabPage信息配置.ResumeLayout(false);
            this.panel_configContain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            this.panelControl1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).EndInit();
            this.groupControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.groupControl_general)).EndInit();
            this.groupControl_general.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmb_Style.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmb_site.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmb_station.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmb_language.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinEdit_qpl.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmb_line.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.check_NoUseMesLogin.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraTab.XtraTabControl xtraTabControlMain;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage信息配置;
        private System.Windows.Forms.Panel panel_configContain;
        private DevExpress.XtraEditors.GroupControl groupControl_general;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private DevExpress.XtraEditors.LabelControl labSite;
        private DevExpress.XtraEditors.LabelControl labLine;
        private DevExpress.XtraEditors.LabelControl labStation;
        private DevExpress.XtraEditors.LabelControl labMachine;
        private DevExpress.XtraEditors.LabelControl lab语言;
        private DevExpress.XtraEditors.SimpleButton btn_saveGeneral;
        private DevExpress.XtraEditors.ComboBoxEdit cmb_site;
        private DevExpress.XtraEditors.ComboBoxEdit cmb_station;
        private DevExpress.XtraEditors.ComboBoxEdit cmb_language;
        private System.Windows.Forms.Label lb_splitLine;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraEditors.SimpleButton btn_Config;
        private DevExpress.XtraEditors.GroupControl groupControl1;
        private DevExpress.XtraTab.XtraTabPage TabPage胶路参数;
        private DevExpress.XtraTab.XtraTabPage TabPage设备参数;
        private DevExpress.XtraTab.XtraTabPage TabPage手动;
        private DevExpress.XtraEditors.LabelControl labShow;
        private DevExpress.XtraEditors.LabelControl labStyle;
        private DevExpress.XtraEditors.ComboBoxEdit cmb_Style;
        private System.Windows.Forms.Timer timer1;
        private DevExpress.XtraEditors.ComboBoxEdit spinEdit_qpl;
        private DevExpress.XtraEditors.TextEdit cmb_line;
        private DevExpress.XtraEditors.CheckEdit check_NoUseMesLogin;
        private System.Windows.Forms.Timer timer2;
    }
}