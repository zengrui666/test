using Cowain_AutoMotion.UI;
using Cowain_AutoMotion.Machine;
using Cowain_AutoMotion.Mes;
using Cowain_AutoMotion.Infrastructure;
using Cowain_AutoMotion.Shared;
namespace Cowain_AutoMotion.UI
{
    partial class frm_Recipe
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
            this.btn_Add = new System.Windows.Forms.Button();
            this.btn_Load = new System.Windows.Forms.Button();
            this.btn_Save = new System.Windows.Forms.Button();
            this.listView_Recipe = new System.Windows.Forms.ListView();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage0 = new System.Windows.Forms.TabPage();
            this.groupBox25 = new System.Windows.Forms.GroupBox();
            this.textBox_RemoveTime = new System.Windows.Forms.TextBox();
            this.textBox_BackupTime = new System.Windows.Forms.TextBox();
            this.textBox_BackupPath = new System.Windows.Forms.TextBox();
            this.label94 = new System.Windows.Forms.Label();
            this.label93 = new System.Windows.Forms.Label();
            this.label92 = new System.Windows.Forms.Label();
            this.checkBox_AutoBackup = new System.Windows.Forms.CheckBox();
            this.label10 = new System.Windows.Forms.Label();
            this.labelR = new System.Windows.Forms.Label();
            this.TBR = new System.Windows.Forms.TextBox();
            this.labelY = new System.Windows.Forms.Label();
            this.TBY = new System.Windows.Forms.TextBox();
            this.button12 = new System.Windows.Forms.Button();
            this.labelX = new System.Windows.Forms.Label();
            this.textBox_UC = new System.Windows.Forms.TextBox();
            this.TBX = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.bnt_Manually = new System.Windows.Forms.Button();
            this.gpbSation = new System.Windows.Forms.GroupBox();
            this.label11 = new System.Windows.Forms.Label();
            this.rbSignalMode = new System.Windows.Forms.CheckBox();
            this.radiobtn2 = new System.Windows.Forms.RadioButton();
            this.radiobtn1 = new System.Windows.Forms.RadioButton();
            this.groupBox64 = new System.Windows.Forms.GroupBox();
            this.label151 = new System.Windows.Forms.Label();
            this.label150 = new System.Windows.Forms.Label();
            this.label148 = new System.Windows.Forms.Label();
            this.label149 = new System.Windows.Forms.Label();
            this.label147 = new System.Windows.Forms.Label();
            this.txt_NGintime = new System.Windows.Forms.TextBox();
            this.txt_NGnumintime = new System.Windows.Forms.TextBox();
            this.txt_Continuousnum = new System.Windows.Forms.TextBox();
            this.cBox_LoadMesErr = new System.Windows.Forms.CheckBox();
            this.label6 = new System.Windows.Forms.Label();
            this.dataGridView_Qiu = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridView_Step = new System.Windows.Forms.DataGridView();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox9 = new System.Windows.Forms.GroupBox();
            this.button6 = new System.Windows.Forms.Button();
            this.button8 = new System.Windows.Forms.Button();
            this.btnProduct = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.cBoxforwardModel = new System.Windows.Forms.CheckBox();
            this.cBoxRecheck = new System.Windows.Forms.CheckBox();
            this.group_TestParm = new System.Windows.Forms.GroupBox();
            this.label9 = new System.Windows.Forms.Label();
            this.tbWip2 = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.tbWip1 = new System.Windows.Forms.TextBox();
            this.外部流道 = new System.Windows.Forms.GroupBox();
            this.ChbIsConnectPLC = new System.Windows.Forms.CheckBox();
            this.txtPLCPort = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox17 = new System.Windows.Forms.GroupBox();
            this.checkBox3 = new System.Windows.Forms.CheckBox();
            this.cBox_Useimage = new System.Windows.Forms.CheckBox();
            this.checkBox_UseIO = new System.Windows.Forms.CheckBox();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.checkBox1_hummer = new System.Windows.Forms.CheckBox();
            this.checkBox_UseRobot = new System.Windows.Forms.CheckBox();
            this.checkBox_UseHive = new System.Windows.Forms.CheckBox();
            this.cBox_UsePDCA = new System.Windows.Forms.CheckBox();
            this.cBoxUseCCD = new System.Windows.Forms.CheckBox();
            this.checkBox_CheckDoorSR = new System.Windows.Forms.CheckBox();
            this.checkBox_UseScan = new System.Windows.Forms.CheckBox();
            this.checkBox_UseMES = new System.Windows.Forms.CheckBox();
            this.groupBox16 = new System.Windows.Forms.GroupBox();
            this.cBoxNullRun = new System.Windows.Forms.CheckBox();
            this.label39 = new System.Windows.Forms.Label();
            this.numericUpDown_AutoSpeed = new System.Windows.Forms.NumericUpDown();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.btnSave1 = new System.Windows.Forms.Button();
            this.propertyGrid1 = new System.Windows.Forms.PropertyGrid();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.button1 = new System.Windows.Forms.Button();
            this.propertyGrid_hash = new System.Windows.Forms.PropertyGrid();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cbUpLoadOffset = new System.Windows.Forms.CheckBox();
            this.txtUploadYOffset = new System.Windows.Forms.TextBox();
            this.txtUploadXOffset = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.cbTakePhoto2 = new System.Windows.Forms.CheckBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtPerTime = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtTimeTotal = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.cbTakePhoto1 = new System.Windows.Forms.CheckBox();
            this.txtOffset_X = new System.Windows.Forms.Label();
            this.txtOffset_Y = new System.Windows.Forms.Label();
            this.chkOffset = new System.Windows.Forms.CheckBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.propertyGrid_Config = new System.Windows.Forms.PropertyGrid();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.button3 = new System.Windows.Forms.Button();
            this.propertyGrid_Connection = new System.Windows.Forms.PropertyGrid();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.button13 = new System.Windows.Forms.Button();
            this.label160 = new System.Windows.Forms.Label();
            this.tbNextCT = new System.Windows.Forms.TextBox();
            this.label156 = new System.Windows.Forms.Label();
            this.tbUnitCT = new System.Windows.Forms.TextBox();
            this.button_UpdateHive = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.txtBarcodeSN = new System.Windows.Forms.TextBox();
            this.button10 = new System.Windows.Forms.Button();
            this.button9 = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.cBoxConnetType = new System.Windows.Forms.ComboBox();
            this.btnSend = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.dataGridView_CMD = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.panel13 = new System.Windows.Forms.Panel();
            this.timer_ScalesData = new System.Windows.Forms.Timer(this.components);
            this.button11 = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage0.SuspendLayout();
            this.groupBox25.SuspendLayout();
            this.gpbSation.SuspendLayout();
            this.groupBox64.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Qiu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Step)).BeginInit();
            this.groupBox9.SuspendLayout();
            this.group_TestParm.SuspendLayout();
            this.外部流道.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtPLCPort)).BeginInit();
            this.groupBox17.SuspendLayout();
            this.groupBox16.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_AutoSpeed)).BeginInit();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.tabPage5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_CMD)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_Add
            // 
            this.btn_Add.BackColor = System.Drawing.SystemColors.Window;
            this.btn_Add.Font = new System.Drawing.Font("微軟正黑體", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btn_Add.Image = global::Cowain_AutoMotion.Properties.Resources.file_add;
            this.btn_Add.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_Add.Location = new System.Drawing.Point(7, 30);
            this.btn_Add.Name = "btn_Add";
            this.btn_Add.Size = new System.Drawing.Size(73, 75);
            this.btn_Add.TabIndex = 234;
            this.btn_Add.Text = "Add File";
            this.btn_Add.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Add.UseVisualStyleBackColor = false;
            this.btn_Add.Visible = false;
            // 
            // btn_Load
            // 
            this.btn_Load.BackColor = System.Drawing.SystemColors.Window;
            this.btn_Load.Font = new System.Drawing.Font("微軟正黑體", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btn_Load.Image = global::Cowain_AutoMotion.Properties.Resources.file_load;
            this.btn_Load.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_Load.Location = new System.Drawing.Point(85, 30);
            this.btn_Load.Name = "btn_Load";
            this.btn_Load.Size = new System.Drawing.Size(74, 75);
            this.btn_Load.TabIndex = 235;
            this.btn_Load.Text = "Load File";
            this.btn_Load.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Load.UseVisualStyleBackColor = false;
            this.btn_Load.Visible = false;
            // 
            // btn_Save
            // 
            this.btn_Save.BackColor = System.Drawing.SystemColors.Window;
            this.btn_Save.Font = new System.Drawing.Font("微軟正黑體", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btn_Save.Image = global::Cowain_AutoMotion.Properties.Resources.file_Save;
            this.btn_Save.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_Save.Location = new System.Drawing.Point(1183, 499);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(92, 75);
            this.btn_Save.TabIndex = 236;
            this.btn_Save.Text = "Save File";
            this.btn_Save.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Save.UseVisualStyleBackColor = false;
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // listView_Recipe
            // 
            this.listView_Recipe.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.listView_Recipe.HideSelection = false;
            this.listView_Recipe.Location = new System.Drawing.Point(6, 11);
            this.listView_Recipe.Name = "listView_Recipe";
            this.listView_Recipe.Size = new System.Drawing.Size(153, 13);
            this.listView_Recipe.TabIndex = 237;
            this.listView_Recipe.UseCompatibleStateImageBehavior = false;
            this.listView_Recipe.View = System.Windows.Forms.View.List;
            this.listView_Recipe.Visible = false;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage0);
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Controls.Add(this.tabPage5);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.tabControl1.ItemSize = new System.Drawing.Size(155, 30);
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1284, 632);
            this.tabControl1.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabControl1.TabIndex = 238;
            // 
            // tabPage0
            // 
            this.tabPage0.AutoScroll = true;
            this.tabPage0.Controls.Add(this.groupBox25);
            this.tabPage0.Controls.Add(this.label10);
            this.tabPage0.Controls.Add(this.labelR);
            this.tabPage0.Controls.Add(this.TBR);
            this.tabPage0.Controls.Add(this.labelY);
            this.tabPage0.Controls.Add(this.TBY);
            this.tabPage0.Controls.Add(this.button12);
            this.tabPage0.Controls.Add(this.labelX);
            this.tabPage0.Controls.Add(this.textBox_UC);
            this.tabPage0.Controls.Add(this.TBX);
            this.tabPage0.Controls.Add(this.label8);
            this.tabPage0.Controls.Add(this.bnt_Manually);
            this.tabPage0.Controls.Add(this.gpbSation);
            this.tabPage0.Controls.Add(this.groupBox64);
            this.tabPage0.Controls.Add(this.label6);
            this.tabPage0.Controls.Add(this.dataGridView_Qiu);
            this.tabPage0.Controls.Add(this.label1);
            this.tabPage0.Controls.Add(this.dataGridView_Step);
            this.tabPage0.Controls.Add(this.groupBox9);
            this.tabPage0.Controls.Add(this.btn_Save);
            this.tabPage0.Controls.Add(this.group_TestParm);
            this.tabPage0.Location = new System.Drawing.Point(4, 34);
            this.tabPage0.Name = "tabPage0";
            this.tabPage0.Size = new System.Drawing.Size(1276, 594);
            this.tabPage0.TabIndex = 4;
            this.tabPage0.Text = "基本参数";
            this.tabPage0.UseVisualStyleBackColor = true;
            // 
            // groupBox25
            // 
            this.groupBox25.Controls.Add(this.textBox_RemoveTime);
            this.groupBox25.Controls.Add(this.textBox_BackupTime);
            this.groupBox25.Controls.Add(this.textBox_BackupPath);
            this.groupBox25.Controls.Add(this.label94);
            this.groupBox25.Controls.Add(this.label93);
            this.groupBox25.Controls.Add(this.label92);
            this.groupBox25.Controls.Add(this.checkBox_AutoBackup);
            this.groupBox25.Location = new System.Drawing.Point(696, 416);
            this.groupBox25.Name = "groupBox25";
            this.groupBox25.Size = new System.Drawing.Size(220, 152);
            this.groupBox25.TabIndex = 515;
            this.groupBox25.TabStop = false;
            this.groupBox25.Text = "自动备份";
            // 
            // textBox_RemoveTime
            // 
            this.textBox_RemoveTime.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textBox_RemoveTime.Location = new System.Drawing.Point(111, 103);
            this.textBox_RemoveTime.Name = "textBox_RemoveTime";
            this.textBox_RemoveTime.Size = new System.Drawing.Size(87, 21);
            this.textBox_RemoveTime.TabIndex = 352;
            this.textBox_RemoveTime.Text = "168";
            // 
            // textBox_BackupTime
            // 
            this.textBox_BackupTime.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textBox_BackupTime.Location = new System.Drawing.Point(111, 76);
            this.textBox_BackupTime.Name = "textBox_BackupTime";
            this.textBox_BackupTime.Size = new System.Drawing.Size(87, 21);
            this.textBox_BackupTime.TabIndex = 351;
            this.textBox_BackupTime.Text = "24";
            // 
            // textBox_BackupPath
            // 
            this.textBox_BackupPath.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textBox_BackupPath.Location = new System.Drawing.Point(111, 50);
            this.textBox_BackupPath.Name = "textBox_BackupPath";
            this.textBox_BackupPath.Size = new System.Drawing.Size(87, 21);
            this.textBox_BackupPath.TabIndex = 348;
            this.textBox_BackupPath.Text = "E:/备份/";
            // 
            // label94
            // 
            this.label94.AutoSize = true;
            this.label94.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label94.Location = new System.Drawing.Point(28, 107);
            this.label94.Name = "label94";
            this.label94.Size = new System.Drawing.Size(83, 12);
            this.label94.TabIndex = 350;
            this.label94.Text = "保留时间（H）";
            // 
            // label93
            // 
            this.label93.AutoSize = true;
            this.label93.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label93.Location = new System.Drawing.Point(28, 79);
            this.label93.Name = "label93";
            this.label93.Size = new System.Drawing.Size(83, 12);
            this.label93.TabIndex = 349;
            this.label93.Text = "备份间隔（H）";
            // 
            // label92
            // 
            this.label92.AutoSize = true;
            this.label92.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label92.Location = new System.Drawing.Point(28, 55);
            this.label92.Name = "label92";
            this.label92.Size = new System.Drawing.Size(77, 12);
            this.label92.TabIndex = 348;
            this.label92.Text = "备份文件路径";
            // 
            // checkBox_AutoBackup
            // 
            this.checkBox_AutoBackup.AutoSize = true;
            this.checkBox_AutoBackup.Enabled = false;
            this.checkBox_AutoBackup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.checkBox_AutoBackup.Location = new System.Drawing.Point(30, 27);
            this.checkBox_AutoBackup.Name = "checkBox_AutoBackup";
            this.checkBox_AutoBackup.Size = new System.Drawing.Size(98, 19);
            this.checkBox_AutoBackup.TabIndex = 305;
            this.checkBox_AutoBackup.Text = "启用自动备份";
            this.checkBox_AutoBackup.UseVisualStyleBackColor = true;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label10.Location = new System.Drawing.Point(871, 23);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(52, 17);
            this.label10.TabIndex = 514;
            this.label10.Text = "           ";
            this.label10.Click += new System.EventHandler(this.label10_Click);
            // 
            // labelR
            // 
            this.labelR.AutoSize = true;
            this.labelR.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.labelR.Location = new System.Drawing.Point(1181, 79);
            this.labelR.Name = "labelR";
            this.labelR.Size = new System.Drawing.Size(22, 17);
            this.labelR.TabIndex = 513;
            this.labelR.Text = "R:";
            this.labelR.Visible = false;
            // 
            // TBR
            // 
            this.TBR.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TBR.Location = new System.Drawing.Point(1209, 75);
            this.TBR.Multiline = true;
            this.TBR.Name = "TBR";
            this.TBR.Size = new System.Drawing.Size(45, 22);
            this.TBR.TabIndex = 512;
            this.TBR.Visible = false;
            // 
            // labelY
            // 
            this.labelY.AutoSize = true;
            this.labelY.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.labelY.Location = new System.Drawing.Point(1181, 51);
            this.labelY.Name = "labelY";
            this.labelY.Size = new System.Drawing.Size(21, 17);
            this.labelY.TabIndex = 474;
            this.labelY.Text = "Y:";
            this.labelY.Visible = false;
            // 
            // TBY
            // 
            this.TBY.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TBY.Location = new System.Drawing.Point(1209, 47);
            this.TBY.Multiline = true;
            this.TBY.Name = "TBY";
            this.TBY.Size = new System.Drawing.Size(45, 22);
            this.TBY.TabIndex = 471;
            this.TBY.Visible = false;
            // 
            // button12
            // 
            this.button12.Font = new System.Drawing.Font("宋体", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button12.Location = new System.Drawing.Point(324, 514);
            this.button12.Name = "button12";
            this.button12.Size = new System.Drawing.Size(170, 50);
            this.button12.TabIndex = 511;
            this.button12.Text = "更换膨胀环";
            this.button12.UseVisualStyleBackColor = true;
            this.button12.Visible = false;
            this.button12.Click += new System.EventHandler(this.button12_Click);
            // 
            // labelX
            // 
            this.labelX.AutoSize = true;
            this.labelX.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.labelX.Location = new System.Drawing.Point(1182, 24);
            this.labelX.Name = "labelX";
            this.labelX.Size = new System.Drawing.Size(21, 17);
            this.labelX.TabIndex = 473;
            this.labelX.Text = "X:";
            this.labelX.Visible = false;
            // 
            // textBox_UC
            // 
            this.textBox_UC.Font = new System.Drawing.Font("宋体", 7.5F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_UC.Location = new System.Drawing.Point(378, 411);
            this.textBox_UC.Name = "textBox_UC";
            this.textBox_UC.Size = new System.Drawing.Size(239, 19);
            this.textBox_UC.TabIndex = 509;
            this.textBox_UC.Visible = false;
            // 
            // TBX
            // 
            this.TBX.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TBX.Location = new System.Drawing.Point(1209, 19);
            this.TBX.Multiline = true;
            this.TBX.Name = "TBX";
            this.TBX.Size = new System.Drawing.Size(46, 22);
            this.TBX.TabIndex = 472;
            this.TBX.Visible = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("宋体", 10.5F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label8.Location = new System.Drawing.Point(321, 416);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(53, 14);
            this.label8.TabIndex = 508;
            this.label8.Text = "UC码：";
            this.label8.Visible = false;
            // 
            // bnt_Manually
            // 
            this.bnt_Manually.Font = new System.Drawing.Font("宋体", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bnt_Manually.Location = new System.Drawing.Point(324, 449);
            this.bnt_Manually.Name = "bnt_Manually";
            this.bnt_Manually.Size = new System.Drawing.Size(170, 50);
            this.bnt_Manually.TabIndex = 507;
            this.bnt_Manually.Text = "手动做料过站";
            this.bnt_Manually.UseVisualStyleBackColor = true;
            this.bnt_Manually.Visible = false;
            this.bnt_Manually.Click += new System.EventHandler(this.bnt_Manually_Click);
            // 
            // gpbSation
            // 
            this.gpbSation.Controls.Add(this.label11);
            this.gpbSation.Controls.Add(this.rbSignalMode);
            this.gpbSation.Controls.Add(this.radiobtn2);
            this.gpbSation.Controls.Add(this.radiobtn1);
            this.gpbSation.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gpbSation.Location = new System.Drawing.Point(943, 430);
            this.gpbSation.Name = "gpbSation";
            this.gpbSation.Size = new System.Drawing.Size(213, 105);
            this.gpbSation.TabIndex = 495;
            this.gpbSation.TabStop = false;
            this.gpbSation.Text = "工站选择";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("宋体", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.label11.Location = new System.Drawing.Point(6, 86);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(155, 10);
            this.label11.TabIndex = 353;
            this.label11.Text = "勾选单机模式，请选择第一台设备";
            // 
            // rbSignalMode
            // 
            this.rbSignalMode.AutoSize = true;
            this.rbSignalMode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.rbSignalMode.Location = new System.Drawing.Point(6, 61);
            this.rbSignalMode.Name = "rbSignalMode";
            this.rbSignalMode.Size = new System.Drawing.Size(74, 19);
            this.rbSignalMode.TabIndex = 469;
            this.rbSignalMode.Text = "单机模式";
            this.rbSignalMode.UseVisualStyleBackColor = true;
            // 
            // radiobtn2
            // 
            this.radiobtn2.AutoSize = true;
            this.radiobtn2.Location = new System.Drawing.Point(6, 39);
            this.radiobtn2.Name = "radiobtn2";
            this.radiobtn2.Size = new System.Drawing.Size(88, 16);
            this.radiobtn2.TabIndex = 468;
            this.radiobtn2.Text = "第二台设备";
            this.radiobtn2.UseVisualStyleBackColor = true;
            // 
            // radiobtn1
            // 
            this.radiobtn1.AutoSize = true;
            this.radiobtn1.Location = new System.Drawing.Point(6, 19);
            this.radiobtn1.Name = "radiobtn1";
            this.radiobtn1.Size = new System.Drawing.Size(88, 16);
            this.radiobtn1.TabIndex = 467;
            this.radiobtn1.Text = "第一台设备";
            this.radiobtn1.UseVisualStyleBackColor = true;
            // 
            // groupBox64
            // 
            this.groupBox64.Controls.Add(this.label151);
            this.groupBox64.Controls.Add(this.label150);
            this.groupBox64.Controls.Add(this.label148);
            this.groupBox64.Controls.Add(this.label149);
            this.groupBox64.Controls.Add(this.label147);
            this.groupBox64.Controls.Add(this.txt_NGintime);
            this.groupBox64.Controls.Add(this.txt_NGnumintime);
            this.groupBox64.Controls.Add(this.txt_Continuousnum);
            this.groupBox64.Controls.Add(this.cBox_LoadMesErr);
            this.groupBox64.Location = new System.Drawing.Point(22, 411);
            this.groupBox64.Name = "groupBox64";
            this.groupBox64.Size = new System.Drawing.Size(279, 152);
            this.groupBox64.TabIndex = 491;
            this.groupBox64.TabStop = false;
            this.groupBox64.Text = "连三不连五报警";
            // 
            // label151
            // 
            this.label151.AutoSize = true;
            this.label151.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label151.Location = new System.Drawing.Point(131, 105);
            this.label151.Name = "label151";
            this.label151.Size = new System.Drawing.Size(29, 12);
            this.label151.TabIndex = 352;
            this.label151.Text = "分钟";
            // 
            // label150
            // 
            this.label150.AutoSize = true;
            this.label150.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label150.Location = new System.Drawing.Point(231, 105);
            this.label150.Name = "label150";
            this.label150.Size = new System.Drawing.Size(17, 12);
            this.label150.TabIndex = 352;
            this.label150.Text = "片";
            // 
            // label148
            // 
            this.label148.AutoSize = true;
            this.label148.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label148.Location = new System.Drawing.Point(131, 71);
            this.label148.Name = "label148";
            this.label148.Size = new System.Drawing.Size(17, 12);
            this.label148.TabIndex = 352;
            this.label148.Text = "片";
            // 
            // label149
            // 
            this.label149.AutoSize = true;
            this.label149.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label149.Location = new System.Drawing.Point(7, 105);
            this.label149.Name = "label149";
            this.label149.Size = new System.Drawing.Size(41, 12);
            this.label149.TabIndex = 352;
            this.label149.Text = "不连续";
            // 
            // label147
            // 
            this.label147.AutoSize = true;
            this.label147.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label147.Location = new System.Drawing.Point(9, 71);
            this.label147.Name = "label147";
            this.label147.Size = new System.Drawing.Size(29, 12);
            this.label147.TabIndex = 352;
            this.label147.Text = "连续";
            // 
            // txt_NGintime
            // 
            this.txt_NGintime.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txt_NGintime.Location = new System.Drawing.Point(72, 99);
            this.txt_NGintime.Name = "txt_NGintime";
            this.txt_NGintime.Size = new System.Drawing.Size(53, 21);
            this.txt_NGintime.TabIndex = 351;
            this.txt_NGintime.Text = " 30";
            this.txt_NGintime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_NGnumintime
            // 
            this.txt_NGnumintime.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txt_NGnumintime.Location = new System.Drawing.Point(172, 99);
            this.txt_NGnumintime.Name = "txt_NGnumintime";
            this.txt_NGnumintime.Size = new System.Drawing.Size(53, 21);
            this.txt_NGnumintime.TabIndex = 351;
            this.txt_NGnumintime.Text = "5";
            this.txt_NGnumintime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Continuousnum
            // 
            this.txt_Continuousnum.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txt_Continuousnum.Location = new System.Drawing.Point(72, 65);
            this.txt_Continuousnum.Name = "txt_Continuousnum";
            this.txt_Continuousnum.Size = new System.Drawing.Size(53, 21);
            this.txt_Continuousnum.TabIndex = 351;
            this.txt_Continuousnum.Text = "3";
            this.txt_Continuousnum.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // cBox_LoadMesErr
            // 
            this.cBox_LoadMesErr.AutoSize = true;
            this.cBox_LoadMesErr.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cBox_LoadMesErr.Location = new System.Drawing.Point(6, 40);
            this.cBox_LoadMesErr.Name = "cBox_LoadMesErr";
            this.cBox_LoadMesErr.Size = new System.Drawing.Size(132, 16);
            this.cBox_LoadMesErr.TabIndex = 338;
            this.cBox_LoadMesErr.Text = "启用连三不连五报警";
            this.cBox_LoadMesErr.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(542, 19);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(67, 24);
            this.label6.TabIndex = 489;
            this.label6.Text = "球标定";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // dataGridView_Qiu
            // 
            this.dataGridView_Qiu.AllowUserToAddRows = false;
            this.dataGridView_Qiu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_Qiu.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn5});
            this.dataGridView_Qiu.Location = new System.Drawing.Point(474, 59);
            this.dataGridView_Qiu.Name = "dataGridView_Qiu";
            this.dataGridView_Qiu.RowHeadersWidth = 4;
            this.dataGridView_Qiu.RowTemplate.Height = 23;
            this.dataGridView_Qiu.Size = new System.Drawing.Size(210, 322);
            this.dataGridView_Qiu.TabIndex = 488;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.HeaderText = "ID";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.Width = 50;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.HeaderText = "X";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.Width = 50;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.HeaderText = "Y";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.Width = 50;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.HeaderText = "R";
            this.dataGridViewTextBoxColumn5.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.Width = 50;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(766, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(84, 24);
            this.label1.TabIndex = 336;
            this.label1.Text = "AxisStep";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // dataGridView_Step
            // 
            this.dataGridView_Step.AllowUserToAddRows = false;
            this.dataGridView_Step.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_Step.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column4,
            this.Column1,
            this.Column2,
            this.Column3});
            this.dataGridView_Step.Location = new System.Drawing.Point(706, 59);
            this.dataGridView_Step.Name = "dataGridView_Step";
            this.dataGridView_Step.RowHeadersWidth = 4;
            this.dataGridView_Step.RowTemplate.Height = 23;
            this.dataGridView_Step.Size = new System.Drawing.Size(210, 322);
            this.dataGridView_Step.TabIndex = 335;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "ID";
            this.Column4.MinimumWidth = 6;
            this.Column4.Name = "Column4";
            this.Column4.Width = 50;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "X";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.Width = 50;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Y";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.Width = 50;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "R";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            this.Column3.Width = 50;
            // 
            // groupBox9
            // 
            this.groupBox9.Controls.Add(this.button11);
            this.groupBox9.Controls.Add(this.button6);
            this.groupBox9.Controls.Add(this.button8);
            this.groupBox9.Controls.Add(this.btnProduct);
            this.groupBox9.Controls.Add(this.button7);
            this.groupBox9.Controls.Add(this.button5);
            this.groupBox9.Controls.Add(this.button4);
            this.groupBox9.Controls.Add(this.cBoxforwardModel);
            this.groupBox9.Controls.Add(this.cBoxRecheck);
            this.groupBox9.Location = new System.Drawing.Point(943, 14);
            this.groupBox9.Name = "groupBox9";
            this.groupBox9.Size = new System.Drawing.Size(213, 410);
            this.groupBox9.TabIndex = 334;
            this.groupBox9.TabStop = false;
            this.groupBox9.Text = "辅助功能";
            // 
            // button6
            // 
            this.button6.Location = new System.Drawing.Point(28, 265);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(134, 36);
            this.button6.TabIndex = 483;
            this.button6.Text = "插拔测试";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // button8
            // 
            this.button8.Location = new System.Drawing.Point(28, 310);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(134, 36);
            this.button8.TabIndex = 484;
            this.button8.Text = "数据测试";
            this.button8.UseVisualStyleBackColor = true;
            this.button8.Click += new System.EventHandler(this.button8_Click);
            // 
            // btnProduct
            // 
            this.btnProduct.Location = new System.Drawing.Point(28, 223);
            this.btnProduct.Name = "btnProduct";
            this.btnProduct.Size = new System.Drawing.Size(134, 32);
            this.btnProduct.TabIndex = 485;
            this.btnProduct.Text = "物料进给测试";
            this.btnProduct.UseVisualStyleBackColor = true;
            this.btnProduct.Click += new System.EventHandler(this.btnProduct_Click);
            // 
            // button7
            // 
            this.button7.Location = new System.Drawing.Point(28, 183);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(134, 32);
            this.button7.TabIndex = 484;
            this.button7.Text = "球进给测试";
            this.button7.UseVisualStyleBackColor = true;
            this.button7.Click += new System.EventHandler(this.button7_Click);
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(28, 143);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(134, 32);
            this.button5.TabIndex = 482;
            this.button5.Text = "轴标定";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(28, 102);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(134, 32);
            this.button4.TabIndex = 481;
            this.button4.Text = "球标定";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // cBoxforwardModel
            // 
            this.cBoxforwardModel.AutoSize = true;
            this.cBoxforwardModel.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cBoxforwardModel.ForeColor = System.Drawing.Color.Red;
            this.cBoxforwardModel.Location = new System.Drawing.Point(6, 67);
            this.cBoxforwardModel.Name = "cBoxforwardModel";
            this.cBoxforwardModel.Size = new System.Drawing.Size(148, 23);
            this.cBoxforwardModel.TabIndex = 480;
            this.cBoxforwardModel.Text = "启用进给模式";
            this.cBoxforwardModel.UseVisualStyleBackColor = true;
            this.cBoxforwardModel.CheckedChanged += new System.EventHandler(this.model_CheckedChanged);
            // 
            // cBoxRecheck
            // 
            this.cBoxRecheck.AutoSize = true;
            this.cBoxRecheck.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cBoxRecheck.ForeColor = System.Drawing.Color.Red;
            this.cBoxRecheck.Location = new System.Drawing.Point(6, 33);
            this.cBoxRecheck.Name = "cBoxRecheck";
            this.cBoxRecheck.Size = new System.Drawing.Size(148, 23);
            this.cBoxRecheck.TabIndex = 479;
            this.cBoxRecheck.Text = "启用复检模式";
            this.cBoxRecheck.UseVisualStyleBackColor = true;
            this.cBoxRecheck.CheckedChanged += new System.EventHandler(this.model_CheckedChanged);
            // 
            // group_TestParm
            // 
            this.group_TestParm.Controls.Add(this.label9);
            this.group_TestParm.Controls.Add(this.tbWip2);
            this.group_TestParm.Controls.Add(this.label7);
            this.group_TestParm.Controls.Add(this.tbWip1);
            this.group_TestParm.Controls.Add(this.外部流道);
            this.group_TestParm.Controls.Add(this.groupBox17);
            this.group_TestParm.Controls.Add(this.groupBox16);
            this.group_TestParm.Location = new System.Drawing.Point(22, 16);
            this.group_TestParm.Name = "group_TestParm";
            this.group_TestParm.Size = new System.Drawing.Size(426, 381);
            this.group_TestParm.TabIndex = 291;
            this.group_TestParm.TabStop = false;
            this.group_TestParm.Text = "设备运行参数";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label9.Location = new System.Drawing.Point(13, 347);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(54, 17);
            this.label9.TabIndex = 470;
            this.label9.Text = "Wip2：";
            // 
            // tbWip2
            // 
            this.tbWip2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbWip2.Location = new System.Drawing.Point(67, 345);
            this.tbWip2.Multiline = true;
            this.tbWip2.Name = "tbWip2";
            this.tbWip2.Size = new System.Drawing.Size(71, 22);
            this.tbWip2.TabIndex = 46;
            this.tbWip2.Text = "72";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label7.Location = new System.Drawing.Point(14, 319);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(54, 17);
            this.label7.TabIndex = 468;
            this.label7.Text = "Wip1：";
            // 
            // tbWip1
            // 
            this.tbWip1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbWip1.Location = new System.Drawing.Point(68, 317);
            this.tbWip1.Multiline = true;
            this.tbWip1.Name = "tbWip1";
            this.tbWip1.Size = new System.Drawing.Size(71, 22);
            this.tbWip1.TabIndex = 46;
            this.tbWip1.Text = "36";
            // 
            // 外部流道
            // 
            this.外部流道.Controls.Add(this.ChbIsConnectPLC);
            this.外部流道.Controls.Add(this.txtPLCPort);
            this.外部流道.Controls.Add(this.label5);
            this.外部流道.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.外部流道.Location = new System.Drawing.Point(13, 223);
            this.外部流道.Name = "外部流道";
            this.外部流道.Size = new System.Drawing.Size(183, 92);
            this.外部流道.TabIndex = 466;
            this.外部流道.TabStop = false;
            this.外部流道.Text = "外部流道";
            // 
            // ChbIsConnectPLC
            // 
            this.ChbIsConnectPLC.AutoSize = true;
            this.ChbIsConnectPLC.Enabled = false;
            this.ChbIsConnectPLC.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ChbIsConnectPLC.Location = new System.Drawing.Point(29, 58);
            this.ChbIsConnectPLC.Name = "ChbIsConnectPLC";
            this.ChbIsConnectPLC.Size = new System.Drawing.Size(96, 16);
            this.ChbIsConnectPLC.TabIndex = 494;
            this.ChbIsConnectPLC.Text = "启用外部流道";
            this.ChbIsConnectPLC.UseVisualStyleBackColor = true;
            // 
            // txtPLCPort
            // 
            this.txtPLCPort.Font = new System.Drawing.Font("宋体", 9F);
            this.txtPLCPort.Location = new System.Drawing.Point(75, 27);
            this.txtPLCPort.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.txtPLCPort.Name = "txtPLCPort";
            this.txtPLCPort.Size = new System.Drawing.Size(72, 21);
            this.txtPLCPort.TabIndex = 493;
            this.txtPLCPort.Value = new decimal(new int[] {
            8080,
            0,
            0,
            0});
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("宋体", 9F);
            this.label5.Location = new System.Drawing.Point(21, 31);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(47, 12);
            this.label5.TabIndex = 492;
            this.label5.Text = "端口号:";
            // 
            // groupBox17
            // 
            this.groupBox17.Controls.Add(this.checkBox3);
            this.groupBox17.Controls.Add(this.cBox_Useimage);
            this.groupBox17.Controls.Add(this.checkBox_UseIO);
            this.groupBox17.Controls.Add(this.radioButton2);
            this.groupBox17.Controls.Add(this.radioButton1);
            this.groupBox17.Controls.Add(this.checkBox1_hummer);
            this.groupBox17.Controls.Add(this.checkBox_UseRobot);
            this.groupBox17.Controls.Add(this.checkBox_UseHive);
            this.groupBox17.Controls.Add(this.cBox_UsePDCA);
            this.groupBox17.Controls.Add(this.cBoxUseCCD);
            this.groupBox17.Controls.Add(this.checkBox_CheckDoorSR);
            this.groupBox17.Controls.Add(this.checkBox_UseScan);
            this.groupBox17.Controls.Add(this.checkBox_UseMES);
            this.groupBox17.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupBox17.Location = new System.Drawing.Point(217, 37);
            this.groupBox17.Name = "groupBox17";
            this.groupBox17.Size = new System.Drawing.Size(193, 328);
            this.groupBox17.TabIndex = 465;
            this.groupBox17.TabStop = false;
            this.groupBox17.Text = "功能设置";
            // 
            // checkBox3
            // 
            this.checkBox3.AutoSize = true;
            this.checkBox3.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.checkBox3.Location = new System.Drawing.Point(18, 263);
            this.checkBox3.Name = "checkBox3";
            this.checkBox3.Size = new System.Drawing.Size(102, 16);
            this.checkBox3.TabIndex = 498;
            this.checkBox3.Text = "启用CCDIO监控";
            this.checkBox3.UseVisualStyleBackColor = true;
            this.checkBox3.Visible = false;
            // 
            // cBox_Useimage
            // 
            this.cBox_Useimage.AutoSize = true;
            this.cBox_Useimage.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cBox_Useimage.Location = new System.Drawing.Point(18, 160);
            this.cBox_Useimage.Name = "cBox_Useimage";
            this.cBox_Useimage.Size = new System.Drawing.Size(114, 16);
            this.cBox_Useimage.TabIndex = 496;
            this.cBox_Useimage.Text = "启用MES上传图片";
            this.cBox_Useimage.UseVisualStyleBackColor = true;
            // 
            // checkBox_UseIO
            // 
            this.checkBox_UseIO.AutoSize = true;
            this.checkBox_UseIO.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.checkBox_UseIO.Location = new System.Drawing.Point(18, 209);
            this.checkBox_UseIO.Name = "checkBox_UseIO";
            this.checkBox_UseIO.Size = new System.Drawing.Size(108, 16);
            this.checkBox_UseIO.TabIndex = 469;
            this.checkBox_UseIO.Text = "启用IO触发相机";
            this.checkBox_UseIO.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Location = new System.Drawing.Point(99, 295);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(65, 16);
            this.radioButton2.TabIndex = 467;
            this.radioButton2.TabStop = true;
            this.radioButton2.Text = "Luster";
            this.radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Location = new System.Drawing.Point(18, 295);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(44, 16);
            this.radioButton1.TabIndex = 466;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "LMI";
            this.radioButton1.UseVisualStyleBackColor = true;
            // 
            // checkBox1_hummer
            // 
            this.checkBox1_hummer.AutoSize = true;
            this.checkBox1_hummer.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.checkBox1_hummer.Location = new System.Drawing.Point(18, 236);
            this.checkBox1_hummer.Name = "checkBox1_hummer";
            this.checkBox1_hummer.Size = new System.Drawing.Size(84, 16);
            this.checkBox1_hummer.TabIndex = 311;
            this.checkBox1_hummer.Text = "禁用蜂鸣器";
            this.checkBox1_hummer.UseVisualStyleBackColor = true;
            // 
            // checkBox_UseRobot
            // 
            this.checkBox_UseRobot.AutoSize = true;
            this.checkBox_UseRobot.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.checkBox_UseRobot.Location = new System.Drawing.Point(18, 184);
            this.checkBox_UseRobot.Name = "checkBox_UseRobot";
            this.checkBox_UseRobot.Size = new System.Drawing.Size(144, 16);
            this.checkBox_UseRobot.TabIndex = 309;
            this.checkBox_UseRobot.Text = "启用外部流道出料管控";
            this.checkBox_UseRobot.UseVisualStyleBackColor = true;
            this.checkBox_UseRobot.CheckedChanged += new System.EventHandler(this.checkBox_UseRobot_CheckedChanged);
            // 
            // checkBox_UseHive
            // 
            this.checkBox_UseHive.AutoSize = true;
            this.checkBox_UseHive.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.checkBox_UseHive.Location = new System.Drawing.Point(18, 135);
            this.checkBox_UseHive.Name = "checkBox_UseHive";
            this.checkBox_UseHive.Size = new System.Drawing.Size(72, 16);
            this.checkBox_UseHive.TabIndex = 309;
            this.checkBox_UseHive.Text = "启用Hive";
            this.checkBox_UseHive.UseVisualStyleBackColor = true;
            // 
            // cBox_UsePDCA
            // 
            this.cBox_UsePDCA.AutoSize = true;
            this.cBox_UsePDCA.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cBox_UsePDCA.Location = new System.Drawing.Point(18, 111);
            this.cBox_UsePDCA.Name = "cBox_UsePDCA";
            this.cBox_UsePDCA.Size = new System.Drawing.Size(72, 16);
            this.cBox_UsePDCA.TabIndex = 298;
            this.cBox_UsePDCA.Text = "启用PDCA";
            this.cBox_UsePDCA.UseVisualStyleBackColor = true;
            this.cBox_UsePDCA.Visible = false;
            // 
            // cBoxUseCCD
            // 
            this.cBoxUseCCD.AutoSize = true;
            this.cBoxUseCCD.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cBoxUseCCD.Location = new System.Drawing.Point(18, 20);
            this.cBoxUseCCD.Name = "cBoxUseCCD";
            this.cBoxUseCCD.Size = new System.Drawing.Size(66, 16);
            this.cBoxUseCCD.TabIndex = 251;
            this.cBoxUseCCD.Text = "启用CCD";
            this.cBoxUseCCD.UseVisualStyleBackColor = true;
            // 
            // checkBox_CheckDoorSR
            // 
            this.checkBox_CheckDoorSR.AutoSize = true;
            this.checkBox_CheckDoorSR.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.checkBox_CheckDoorSR.Location = new System.Drawing.Point(18, 86);
            this.checkBox_CheckDoorSR.Name = "checkBox_CheckDoorSR";
            this.checkBox_CheckDoorSR.Size = new System.Drawing.Size(96, 16);
            this.checkBox_CheckDoorSR.TabIndex = 292;
            this.checkBox_CheckDoorSR.Text = "门检检查功能";
            this.checkBox_CheckDoorSR.UseVisualStyleBackColor = true;
            this.checkBox_CheckDoorSR.CheckedChanged += new System.EventHandler(this.checkBox_CheckDoorSR_CheckedChanged);
            // 
            // checkBox_UseScan
            // 
            this.checkBox_UseScan.AutoSize = true;
            this.checkBox_UseScan.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.checkBox_UseScan.Location = new System.Drawing.Point(18, 42);
            this.checkBox_UseScan.Name = "checkBox_UseScan";
            this.checkBox_UseScan.Size = new System.Drawing.Size(84, 16);
            this.checkBox_UseScan.TabIndex = 293;
            this.checkBox_UseScan.Text = "启用扫码枪";
            this.checkBox_UseScan.UseVisualStyleBackColor = true;
            // 
            // checkBox_UseMES
            // 
            this.checkBox_UseMES.AutoSize = true;
            this.checkBox_UseMES.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.checkBox_UseMES.Location = new System.Drawing.Point(18, 64);
            this.checkBox_UseMES.Name = "checkBox_UseMES";
            this.checkBox_UseMES.Size = new System.Drawing.Size(66, 16);
            this.checkBox_UseMES.TabIndex = 295;
            this.checkBox_UseMES.Text = "启用MES";
            this.checkBox_UseMES.UseVisualStyleBackColor = true;
            // 
            // groupBox16
            // 
            this.groupBox16.Controls.Add(this.cBoxNullRun);
            this.groupBox16.Controls.Add(this.label39);
            this.groupBox16.Controls.Add(this.numericUpDown_AutoSpeed);
            this.groupBox16.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupBox16.Location = new System.Drawing.Point(13, 36);
            this.groupBox16.Name = "groupBox16";
            this.groupBox16.Size = new System.Drawing.Size(183, 174);
            this.groupBox16.TabIndex = 464;
            this.groupBox16.TabStop = false;
            this.groupBox16.Text = "模式设置";
            // 
            // cBoxNullRun
            // 
            this.cBoxNullRun.AutoSize = true;
            this.cBoxNullRun.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cBoxNullRun.Location = new System.Drawing.Point(23, 87);
            this.cBoxNullRun.Name = "cBoxNullRun";
            this.cBoxNullRun.Size = new System.Drawing.Size(72, 16);
            this.cBoxNullRun.TabIndex = 297;
            this.cBoxNullRun.Text = "空跑模式";
            this.cBoxNullRun.UseVisualStyleBackColor = true;
            this.cBoxNullRun.CheckedChanged += new System.EventHandler(this.cBoxNullRun_CheckedChanged);
            // 
            // label39
            // 
            this.label39.AutoSize = true;
            this.label39.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label39.Location = new System.Drawing.Point(21, 23);
            this.label39.Name = "label39";
            this.label39.Size = new System.Drawing.Size(95, 12);
            this.label39.TabIndex = 250;
            this.label39.Text = "运行Speed  (%):";
            // 
            // numericUpDown_AutoSpeed
            // 
            this.numericUpDown_AutoSpeed.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.numericUpDown_AutoSpeed.Location = new System.Drawing.Point(100, 47);
            this.numericUpDown_AutoSpeed.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown_AutoSpeed.Name = "numericUpDown_AutoSpeed";
            this.numericUpDown_AutoSpeed.Size = new System.Drawing.Size(73, 21);
            this.numericUpDown_AutoSpeed.TabIndex = 249;
            this.numericUpDown_AutoSpeed.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.btnSave1);
            this.tabPage1.Controls.Add(this.propertyGrid1);
            this.tabPage1.Location = new System.Drawing.Point(4, 34);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1276, 594);
            this.tabPage1.TabIndex = 5;
            this.tabPage1.Text = "MES和HIVE参数";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // btnSave1
            // 
            this.btnSave1.BackColor = System.Drawing.SystemColors.Window;
            this.btnSave1.Font = new System.Drawing.Font("微軟正黑體", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnSave1.Image = global::Cowain_AutoMotion.Properties.Resources.file_Save;
            this.btnSave1.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnSave1.Location = new System.Drawing.Point(1217, 513);
            this.btnSave1.Name = "btnSave1";
            this.btnSave1.Size = new System.Drawing.Size(74, 75);
            this.btnSave1.TabIndex = 337;
            this.btnSave1.Text = "Save File";
            this.btnSave1.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnSave1.UseVisualStyleBackColor = false;
            this.btnSave1.Click += new System.EventHandler(this.btnSave1_Click);
            // 
            // propertyGrid1
            // 
            this.propertyGrid1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.propertyGrid1.CategorySplitterColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.propertyGrid1.CommandsBackColor = System.Drawing.SystemColors.ButtonShadow;
            this.propertyGrid1.CommandsDisabledLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.propertyGrid1.HelpBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.propertyGrid1.LineColor = System.Drawing.SystemColors.ControlDarkDark;
            this.propertyGrid1.Location = new System.Drawing.Point(8, 19);
            this.propertyGrid1.Name = "propertyGrid1";
            this.propertyGrid1.Size = new System.Drawing.Size(1193, 567);
            this.propertyGrid1.TabIndex = 336;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.button1);
            this.tabPage2.Controls.Add(this.propertyGrid_hash);
            this.tabPage2.Location = new System.Drawing.Point(4, 34);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1276, 594);
            this.tabPage2.TabIndex = 6;
            this.tabPage2.Text = "哈希值参数";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.Window;
            this.button1.Font = new System.Drawing.Font("微軟正黑體", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.button1.Image = global::Cowain_AutoMotion.Properties.Resources.file_Save;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button1.Location = new System.Drawing.Point(1214, 511);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(74, 75);
            this.button1.TabIndex = 339;
            this.button1.Text = "Save File";
            this.button1.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // propertyGrid_hash
            // 
            this.propertyGrid_hash.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.propertyGrid_hash.CategorySplitterColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.propertyGrid_hash.CommandsBackColor = System.Drawing.SystemColors.ButtonShadow;
            this.propertyGrid_hash.CommandsDisabledLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.propertyGrid_hash.HelpBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.propertyGrid_hash.LineColor = System.Drawing.SystemColors.ControlDarkDark;
            this.propertyGrid_hash.Location = new System.Drawing.Point(8, 19);
            this.propertyGrid_hash.Name = "propertyGrid_hash";
            this.propertyGrid_hash.Size = new System.Drawing.Size(1191, 567);
            this.propertyGrid_hash.TabIndex = 338;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.groupBox1);
            this.tabPage3.Controls.Add(this.button2);
            this.tabPage3.Controls.Add(this.propertyGrid_Config);
            this.tabPage3.Location = new System.Drawing.Point(4, 34);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(1276, 594);
            this.tabPage3.TabIndex = 7;
            this.tabPage3.Text = "设备参数信息";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cbUpLoadOffset);
            this.groupBox1.Controls.Add(this.txtUploadYOffset);
            this.groupBox1.Controls.Add(this.txtUploadXOffset);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.label15);
            this.groupBox1.Controls.Add(this.cbTakePhoto2);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.txtPerTime);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.txtTimeTotal);
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Controls.Add(this.cbTakePhoto1);
            this.groupBox1.Controls.Add(this.txtOffset_X);
            this.groupBox1.Controls.Add(this.txtOffset_Y);
            this.groupBox1.Controls.Add(this.chkOffset);
            this.groupBox1.Controls.Add(this.textBox2);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.groupBox1.Location = new System.Drawing.Point(989, 14);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(264, 486);
            this.groupBox1.TabIndex = 530;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "相关功能";
            // 
            // cbUpLoadOffset
            // 
            this.cbUpLoadOffset.AutoSize = true;
            this.cbUpLoadOffset.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbUpLoadOffset.Location = new System.Drawing.Point(49, 174);
            this.cbUpLoadOffset.Name = "cbUpLoadOffset";
            this.cbUpLoadOffset.Size = new System.Drawing.Size(130, 24);
            this.cbUpLoadOffset.TabIndex = 539;
            this.cbUpLoadOffset.Text = "启用应力释放";
            this.cbUpLoadOffset.UseVisualStyleBackColor = true;
            this.cbUpLoadOffset.Visible = false;
            // 
            // txtUploadYOffset
            // 
            this.txtUploadYOffset.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtUploadYOffset.Location = new System.Drawing.Point(139, 246);
            this.txtUploadYOffset.Name = "txtUploadYOffset";
            this.txtUploadYOffset.Size = new System.Drawing.Size(75, 26);
            this.txtUploadYOffset.TabIndex = 538;
            this.txtUploadYOffset.Text = "0.00";
            this.txtUploadYOffset.Visible = false;
            // 
            // txtUploadXOffset
            // 
            this.txtUploadXOffset.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtUploadXOffset.Location = new System.Drawing.Point(139, 211);
            this.txtUploadXOffset.Name = "txtUploadXOffset";
            this.txtUploadXOffset.Size = new System.Drawing.Size(75, 26);
            this.txtUploadXOffset.TabIndex = 537;
            this.txtUploadXOffset.Text = "0.00";
            this.txtUploadXOffset.Visible = false;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label14.Location = new System.Drawing.Point(60, 249);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(73, 20);
            this.label14.TabIndex = 536;
            this.label14.Text = "Offset_Y";
            this.label14.Visible = false;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label15.Location = new System.Drawing.Point(60, 214);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(73, 20);
            this.label15.TabIndex = 535;
            this.label15.Text = "Offset_X";
            this.label15.Visible = false;
            // 
            // cbTakePhoto2
            // 
            this.cbTakePhoto2.AutoSize = true;
            this.cbTakePhoto2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbTakePhoto2.Location = new System.Drawing.Point(47, 324);
            this.cbTakePhoto2.Name = "cbTakePhoto2";
            this.cbTakePhoto2.Size = new System.Drawing.Size(181, 24);
            this.cbTakePhoto2.TabIndex = 534;
            this.cbTakePhoto2.Text = "启用不调整静置拍照";
            this.cbTakePhoto2.UseVisualStyleBackColor = true;
            this.cbTakePhoto2.Visible = false;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label13.Location = new System.Drawing.Point(28, 404);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(105, 20);
            this.label13.TabIndex = 533;
            this.label13.Text = "拍照间隔时间";
            this.label13.Visible = false;
            // 
            // txtPerTime
            // 
            this.txtPerTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtPerTime.Location = new System.Drawing.Point(139, 401);
            this.txtPerTime.Name = "txtPerTime";
            this.txtPerTime.Size = new System.Drawing.Size(72, 26);
            this.txtPerTime.TabIndex = 532;
            this.txtPerTime.Text = "0";
            this.txtPerTime.Visible = false;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label12.Location = new System.Drawing.Point(60, 369);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(73, 20);
            this.label12.TabIndex = 531;
            this.label12.Text = "静置时间";
            this.label12.Visible = false;
            // 
            // txtTimeTotal
            // 
            this.txtTimeTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtTimeTotal.Location = new System.Drawing.Point(139, 366);
            this.txtTimeTotal.Name = "txtTimeTotal";
            this.txtTimeTotal.Size = new System.Drawing.Size(72, 26);
            this.txtTimeTotal.TabIndex = 530;
            this.txtTimeTotal.Text = "0";
            this.txtTimeTotal.Visible = false;
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.textBox1.Location = new System.Drawing.Point(139, 78);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(72, 26);
            this.textBox1.TabIndex = 525;
            this.textBox1.Text = "0.00";
            this.textBox1.Visible = false;
            // 
            // cbTakePhoto1
            // 
            this.cbTakePhoto1.AutoSize = true;
            this.cbTakePhoto1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbTakePhoto1.Location = new System.Drawing.Point(47, 294);
            this.cbTakePhoto1.Name = "cbTakePhoto1";
            this.cbTakePhoto1.Size = new System.Drawing.Size(181, 24);
            this.cbTakePhoto1.TabIndex = 528;
            this.cbTakePhoto1.Text = "启用调整后静置拍照";
            this.cbTakePhoto1.UseVisualStyleBackColor = true;
            this.cbTakePhoto1.Visible = false;
            // 
            // txtOffset_X
            // 
            this.txtOffset_X.AutoSize = true;
            this.txtOffset_X.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtOffset_X.Location = new System.Drawing.Point(60, 84);
            this.txtOffset_X.Name = "txtOffset_X";
            this.txtOffset_X.Size = new System.Drawing.Size(73, 20);
            this.txtOffset_X.TabIndex = 523;
            this.txtOffset_X.Text = "Offset_X";
            this.txtOffset_X.Visible = false;
            // 
            // txtOffset_Y
            // 
            this.txtOffset_Y.AutoSize = true;
            this.txtOffset_Y.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtOffset_Y.Location = new System.Drawing.Point(60, 119);
            this.txtOffset_Y.Name = "txtOffset_Y";
            this.txtOffset_Y.Size = new System.Drawing.Size(73, 20);
            this.txtOffset_Y.TabIndex = 524;
            this.txtOffset_Y.Text = "Offset_Y";
            this.txtOffset_Y.Visible = false;
            // 
            // chkOffset
            // 
            this.chkOffset.AutoSize = true;
            this.chkOffset.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkOffset.Location = new System.Drawing.Point(47, 44);
            this.chkOffset.Name = "chkOffset";
            this.chkOffset.Size = new System.Drawing.Size(147, 24);
            this.chkOffset.TabIndex = 527;
            this.chkOffset.Text = "启用间隙补偿值";
            this.chkOffset.UseVisualStyleBackColor = true;
            this.chkOffset.Visible = false;
            // 
            // textBox2
            // 
            this.textBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.textBox2.Location = new System.Drawing.Point(139, 113);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(72, 26);
            this.textBox2.TabIndex = 526;
            this.textBox2.Text = "0.00";
            this.textBox2.Visible = false;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.SystemColors.Window;
            this.button2.Font = new System.Drawing.Font("微軟正黑體", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.button2.Image = global::Cowain_AutoMotion.Properties.Resources.file_Save;
            this.button2.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button2.Location = new System.Drawing.Point(1215, 506);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(74, 75);
            this.button2.TabIndex = 341;
            this.button2.Text = "Save File";
            this.button2.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // propertyGrid_Config
            // 
            this.propertyGrid_Config.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.propertyGrid_Config.CategorySplitterColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.propertyGrid_Config.CommandsBackColor = System.Drawing.SystemColors.ButtonShadow;
            this.propertyGrid_Config.CommandsDisabledLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.propertyGrid_Config.HelpBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.propertyGrid_Config.LineColor = System.Drawing.SystemColors.ControlDarkDark;
            this.propertyGrid_Config.Location = new System.Drawing.Point(9, 14);
            this.propertyGrid_Config.Name = "propertyGrid_Config";
            this.propertyGrid_Config.Size = new System.Drawing.Size(960, 567);
            this.propertyGrid_Config.TabIndex = 340;
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.button3);
            this.tabPage4.Controls.Add(this.propertyGrid_Connection);
            this.tabPage4.Location = new System.Drawing.Point(4, 34);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage4.Size = new System.Drawing.Size(1276, 594);
            this.tabPage4.TabIndex = 8;
            this.tabPage4.Text = "通讯相关设置";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.SystemColors.Window;
            this.button3.Font = new System.Drawing.Font("微軟正黑體", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.button3.Image = global::Cowain_AutoMotion.Properties.Resources.file_Save;
            this.button3.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button3.Location = new System.Drawing.Point(1215, 506);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(74, 75);
            this.button3.TabIndex = 343;
            this.button3.Text = "Save File";
            this.button3.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // propertyGrid_Connection
            // 
            this.propertyGrid_Connection.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.propertyGrid_Connection.CategorySplitterColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.propertyGrid_Connection.CommandsBackColor = System.Drawing.SystemColors.ButtonShadow;
            this.propertyGrid_Connection.CommandsDisabledLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.propertyGrid_Connection.HelpBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.propertyGrid_Connection.LineColor = System.Drawing.SystemColors.ControlDarkDark;
            this.propertyGrid_Connection.Location = new System.Drawing.Point(9, 14);
            this.propertyGrid_Connection.Name = "propertyGrid_Connection";
            this.propertyGrid_Connection.Size = new System.Drawing.Size(1191, 567);
            this.propertyGrid_Connection.TabIndex = 342;
            // 
            // tabPage5
            // 
            this.tabPage5.Controls.Add(this.button13);
            this.tabPage5.Controls.Add(this.label160);
            this.tabPage5.Controls.Add(this.tbNextCT);
            this.tabPage5.Controls.Add(this.label156);
            this.tabPage5.Controls.Add(this.tbUnitCT);
            this.tabPage5.Controls.Add(this.button_UpdateHive);
            this.tabPage5.Controls.Add(this.label4);
            this.tabPage5.Controls.Add(this.txtBarcodeSN);
            this.tabPage5.Controls.Add(this.button10);
            this.tabPage5.Controls.Add(this.button9);
            this.tabPage5.Controls.Add(this.label3);
            this.tabPage5.Controls.Add(this.cBoxConnetType);
            this.tabPage5.Controls.Add(this.btnSend);
            this.tabPage5.Controls.Add(this.label2);
            this.tabPage5.Controls.Add(this.dataGridView_CMD);
            this.tabPage5.Location = new System.Drawing.Point(4, 34);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage5.Size = new System.Drawing.Size(1276, 594);
            this.tabPage5.TabIndex = 9;
            this.tabPage5.Text = "测试";
            this.tabPage5.UseVisualStyleBackColor = true;
            // 
            // button13
            // 
            this.button13.Location = new System.Drawing.Point(1042, 437);
            this.button13.Name = "button13";
            this.button13.Size = new System.Drawing.Size(133, 43);
            this.button13.TabIndex = 521;
            this.button13.Text = "开始";
            this.button13.UseVisualStyleBackColor = true;
            // 
            // label160
            // 
            this.label160.AutoSize = true;
            this.label160.Location = new System.Drawing.Point(628, 470);
            this.label160.Name = "label160";
            this.label160.Size = new System.Drawing.Size(237, 24);
            this.label160.TabIndex = 520;
            this.label160.Text = "下料后再入料基础CT(毫秒)";
            // 
            // tbNextCT
            // 
            this.tbNextCT.Location = new System.Drawing.Point(866, 468);
            this.tbNextCT.Name = "tbNextCT";
            this.tbNextCT.Size = new System.Drawing.Size(153, 29);
            this.tbNextCT.TabIndex = 519;
            // 
            // label156
            // 
            this.label156.AutoSize = true;
            this.label156.Location = new System.Drawing.Point(709, 436);
            this.label156.Name = "label156";
            this.label156.Size = new System.Drawing.Size(155, 24);
            this.label156.TabIndex = 518;
            this.label156.Text = "基础UnitCT(毫秒)";
            // 
            // tbUnitCT
            // 
            this.tbUnitCT.Location = new System.Drawing.Point(866, 433);
            this.tbUnitCT.Name = "tbUnitCT";
            this.tbUnitCT.Size = new System.Drawing.Size(153, 29);
            this.tbUnitCT.TabIndex = 517;
            // 
            // button_UpdateHive
            // 
            this.button_UpdateHive.Font = new System.Drawing.Font("宋体", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button_UpdateHive.ForeColor = System.Drawing.Color.Black;
            this.button_UpdateHive.Location = new System.Drawing.Point(702, 344);
            this.button_UpdateHive.Name = "button_UpdateHive";
            this.button_UpdateHive.Size = new System.Drawing.Size(170, 50);
            this.button_UpdateHive.TabIndex = 511;
            this.button_UpdateHive.Text = "HIVE状态上传";
            this.button_UpdateHive.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(933, 241);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(86, 24);
            this.label4.TabIndex = 345;
            this.label4.Text = "返回值：";
            // 
            // txtBarcodeSN
            // 
            this.txtBarcodeSN.Location = new System.Drawing.Point(1048, 238);
            this.txtBarcodeSN.Name = "txtBarcodeSN";
            this.txtBarcodeSN.Size = new System.Drawing.Size(206, 29);
            this.txtBarcodeSN.TabIndex = 344;
            // 
            // button10
            // 
            this.button10.Location = new System.Drawing.Point(786, 237);
            this.button10.Name = "button10";
            this.button10.Size = new System.Drawing.Size(127, 36);
            this.button10.TabIndex = 343;
            this.button10.Text = "扫码枪测试";
            this.button10.UseVisualStyleBackColor = true;
            this.button10.Click += new System.EventHandler(this.button10_Click);
            // 
            // button9
            // 
            this.button9.Location = new System.Drawing.Point(786, 156);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(127, 36);
            this.button9.TabIndex = 342;
            this.button9.Text = "发送";
            this.button9.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(698, 92);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(86, 24);
            this.label3.TabIndex = 341;
            this.label3.Text = "通讯类型";
            // 
            // cBoxConnetType
            // 
            this.cBoxConnetType.FormattingEnabled = true;
            this.cBoxConnetType.Location = new System.Drawing.Point(813, 89);
            this.cBoxConnetType.Name = "cBoxConnetType";
            this.cBoxConnetType.Size = new System.Drawing.Size(182, 32);
            this.cBoxConnetType.TabIndex = 340;
            // 
            // btnSend
            // 
            this.btnSend.Location = new System.Drawing.Point(228, 395);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(127, 36);
            this.btnSend.TabIndex = 339;
            this.btnSend.Text = "发送";
            this.btnSend.UseVisualStyleBackColor = true;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(233, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(86, 24);
            this.label2.TabIndex = 338;
            this.label2.Text = "指令集合";
            // 
            // dataGridView_CMD
            // 
            this.dataGridView_CMD.AllowUserToAddRows = false;
            this.dataGridView_CMD.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_CMD.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn4,
            this.Column5});
            this.dataGridView_CMD.Location = new System.Drawing.Point(19, 58);
            this.dataGridView_CMD.Name = "dataGridView_CMD";
            this.dataGridView_CMD.RowHeadersWidth = 4;
            this.dataGridView_CMD.RowTemplate.Height = 23;
            this.dataGridView_CMD.Size = new System.Drawing.Size(509, 322);
            this.dataGridView_CMD.TabIndex = 337;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.HeaderText = "类型";
            this.dataGridViewTextBoxColumn4.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.Width = 125;
            // 
            // Column5
            // 
            this.Column5.HeaderText = "指令";
            this.Column5.MinimumWidth = 6;
            this.Column5.Name = "Column5";
            this.Column5.Width = 400;
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // timer2
            // 
            this.timer2.Enabled = true;
            this.timer2.Interval = 15000;
            // 
            // panel13
            // 
            this.panel13.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel13.Location = new System.Drawing.Point(0, 0);
            this.panel13.Name = "panel13";
            this.panel13.Size = new System.Drawing.Size(1284, 632);
            this.panel13.TabIndex = 239;
            // 
            // button11
            // 
            this.button11.Location = new System.Drawing.Point(28, 352);
            this.button11.Name = "button11";
            this.button11.Size = new System.Drawing.Size(134, 36);
            this.button11.TabIndex = 486;
            this.button11.Text = "触发拍照";
            this.button11.UseVisualStyleBackColor = true;
            this.button11.Click += new System.EventHandler(this.button11_Click);
            // 
            // frm_Recipe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 11F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1284, 632);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.listView_Recipe);
            this.Controls.Add(this.btn_Load);
            this.Controls.Add(this.btn_Add);
            this.Controls.Add(this.panel13);
            this.Font = new System.Drawing.Font("新宋体", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Name = "frm_Recipe";
            this.Text = "frm_Recipe";
            this.Load += new System.EventHandler(this.frm_Recipe_Load);
            this.VisibleChanged += new System.EventHandler(this.frm_Recipe_VisibleChanged);
            this.tabControl1.ResumeLayout(false);
            this.tabPage0.ResumeLayout(false);
            this.tabPage0.PerformLayout();
            this.groupBox25.ResumeLayout(false);
            this.groupBox25.PerformLayout();
            this.gpbSation.ResumeLayout(false);
            this.gpbSation.PerformLayout();
            this.groupBox64.ResumeLayout(false);
            this.groupBox64.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Qiu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Step)).EndInit();
            this.groupBox9.ResumeLayout(false);
            this.groupBox9.PerformLayout();
            this.group_TestParm.ResumeLayout(false);
            this.group_TestParm.PerformLayout();
            this.外部流道.ResumeLayout(false);
            this.外部流道.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtPLCPort)).EndInit();
            this.groupBox17.ResumeLayout(false);
            this.groupBox17.PerformLayout();
            this.groupBox16.ResumeLayout(false);
            this.groupBox16.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_AutoSpeed)).EndInit();
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.tabPage4.ResumeLayout(false);
            this.tabPage5.ResumeLayout(false);
            this.tabPage5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_CMD)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btn_Add;
        private System.Windows.Forms.Button btn_Load;
        private System.Windows.Forms.Button btn_Save;
        private System.Windows.Forms.ListView listView_Recipe;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage0;
        private System.Windows.Forms.GroupBox group_TestParm;
        private System.Windows.Forms.NumericUpDown numericUpDown_AutoSpeed;
        private System.Windows.Forms.Label label39;
        private System.Windows.Forms.CheckBox checkBox_CheckDoorSR;
        private System.Windows.Forms.CheckBox cBoxUseCCD;
        private System.Windows.Forms.CheckBox checkBox_UseScan;
        private System.Windows.Forms.CheckBox checkBox_UseMES;
        private System.Windows.Forms.CheckBox cBoxNullRun;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.GroupBox groupBox9;
        private System.Windows.Forms.GroupBox groupBox17;
        private System.Windows.Forms.GroupBox groupBox16;
        private System.Windows.Forms.CheckBox cBox_UsePDCA;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.CheckBox checkBox_UseHive;
        private System.Windows.Forms.Panel panel13;
        private System.Windows.Forms.Timer timer_ScalesData;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Button btnSave1;
        private System.Windows.Forms.PropertyGrid propertyGrid1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.PropertyGrid propertyGrid_hash;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridView_Step;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.PropertyGrid propertyGrid_Config;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.PropertyGrid propertyGrid_Connection;
        private System.Windows.Forms.CheckBox cBoxRecheck;
        private System.Windows.Forms.CheckBox cBoxforwardModel;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dataGridView_CMD;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.Button button9;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cBoxConnetType;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtBarcodeSN;
        private System.Windows.Forms.Button button10;
        private System.Windows.Forms.CheckBox checkBox_UseRobot;
        private System.Windows.Forms.Button btnProduct;
        private System.Windows.Forms.CheckBox checkBox1_hummer;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DataGridView dataGridView_Qiu;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.GroupBox groupBox64;
        private System.Windows.Forms.Label label151;
        private System.Windows.Forms.Label label150;
        private System.Windows.Forms.Label label148;
        private System.Windows.Forms.Label label149;
        private System.Windows.Forms.Label label147;
        private System.Windows.Forms.TextBox txt_NGintime;
        private System.Windows.Forms.TextBox txt_NGnumintime;
        private System.Windows.Forms.TextBox txt_Continuousnum;
        private System.Windows.Forms.CheckBox cBox_LoadMesErr;
        private System.Windows.Forms.CheckBox checkBox_UseIO;
        private System.Windows.Forms.GroupBox 外部流道;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.CheckBox ChbIsConnectPLC;
        private System.Windows.Forms.NumericUpDown txtPLCPort;
        private System.Windows.Forms.GroupBox gpbSation;
        private System.Windows.Forms.RadioButton radiobtn2;
        private System.Windows.Forms.RadioButton radiobtn1;
        private System.Windows.Forms.CheckBox cBox_Useimage;
        private System.Windows.Forms.Button button12;
        public System.Windows.Forms.TextBox textBox_UC;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button bnt_Manually;
        private System.Windows.Forms.Button button13;
        private System.Windows.Forms.Label label160;
        private System.Windows.Forms.TextBox tbNextCT;
        private System.Windows.Forms.Label label156;
        private System.Windows.Forms.TextBox tbUnitCT;
        private System.Windows.Forms.Button button_UpdateHive;
        private System.Windows.Forms.CheckBox chkOffset;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label txtOffset_Y;
        private System.Windows.Forms.Label txtOffset_X;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox tbWip2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox tbWip1;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label labelR;
        private System.Windows.Forms.TextBox TBR;
        private System.Windows.Forms.Label labelY;
        private System.Windows.Forms.TextBox TBY;
        private System.Windows.Forms.Label labelX;
        private System.Windows.Forms.TextBox TBX;
        private System.Windows.Forms.CheckBox checkBox3;
        private System.Windows.Forms.GroupBox groupBox25;
        private System.Windows.Forms.TextBox textBox_RemoveTime;
        private System.Windows.Forms.TextBox textBox_BackupTime;
        private System.Windows.Forms.TextBox textBox_BackupPath;
        private System.Windows.Forms.Label label94;
        private System.Windows.Forms.Label label93;
        private System.Windows.Forms.Label label92;
        private System.Windows.Forms.CheckBox checkBox_AutoBackup;
        private System.Windows.Forms.CheckBox rbSignalMode;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox cbTakePhoto1;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtPerTime;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtTimeTotal;
        private System.Windows.Forms.CheckBox cbTakePhoto2;
        private System.Windows.Forms.CheckBox cbUpLoadOffset;
        private System.Windows.Forms.TextBox txtUploadYOffset;
        private System.Windows.Forms.TextBox txtUploadXOffset;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Button button11;
    }
}