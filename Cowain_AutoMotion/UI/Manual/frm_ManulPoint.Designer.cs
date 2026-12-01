using Cowain_AutoMotion.UI;
using Cowain_AutoMotion.Machine;
using Cowain_AutoMotion.Mes;
using Cowain_AutoMotion.Infrastructure;
using Cowain_AutoMotion.Shared;
namespace Cowain_AutoMotion.UI
{
    partial class frm_ManulPoint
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.listView_Pos = new System.Windows.Forms.ListView();
            this.btn_Home = new System.Windows.Forms.Button();
            this.btn_Stop = new System.Windows.Forms.Button();
            this.btn_Save = new System.Windows.Forms.Button();
            this.btn_Move = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox_M5 = new System.Windows.Forms.GroupBox();
            this.lbMotorName5 = new System.Windows.Forms.Label();
            this.label_M5Pos = new System.Windows.Forms.Label();
            this.label_StageZ = new System.Windows.Forms.Label();
            this.btn_AddM5 = new System.Windows.Forms.Button();
            this.btn_SubM5 = new System.Windows.Forms.Button();
            this.groupBox_M4 = new System.Windows.Forms.GroupBox();
            this.lbMotorName4 = new System.Windows.Forms.Label();
            this.label_M4Pos = new System.Windows.Forms.Label();
            this.label_StageX = new System.Windows.Forms.Label();
            this.btn_AddM4 = new System.Windows.Forms.Button();
            this.btn_SubM4 = new System.Windows.Forms.Button();
            this.groupBox_M3 = new System.Windows.Forms.GroupBox();
            this.lbMotorName3 = new System.Windows.Forms.Label();
            this.label_M3Pos = new System.Windows.Forms.Label();
            this.label_TrayX = new System.Windows.Forms.Label();
            this.btn_AddM3 = new System.Windows.Forms.Button();
            this.btn_SubM3 = new System.Windows.Forms.Button();
            this.groupBox_M2 = new System.Windows.Forms.GroupBox();
            this.lbMotorName2 = new System.Windows.Forms.Label();
            this.label_M2Pos = new System.Windows.Forms.Label();
            this.label_PickZ = new System.Windows.Forms.Label();
            this.btn_AddM2 = new System.Windows.Forms.Button();
            this.btn_SubM2 = new System.Windows.Forms.Button();
            this.groupBox_M1 = new System.Windows.Forms.GroupBox();
            this.lbMotorName1 = new System.Windows.Forms.Label();
            this.label_M1Pos = new System.Windows.Forms.Label();
            this.label_PickY = new System.Windows.Forms.Label();
            this.btn_AddM1 = new System.Windows.Forms.Button();
            this.btn_SubM1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.comboBox_Pitch = new System.Windows.Forms.ComboBox();
            this.timer_ReFlash = new System.Windows.Forms.Timer(this.components);
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.comboBox_StationSelect = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.timer_LaserData = new System.Windows.Forms.Timer(this.components);
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox_M5.SuspendLayout();
            this.groupBox_M4.SuspendLayout();
            this.groupBox_M3.SuspendLayout();
            this.groupBox_M2.SuspendLayout();
            this.groupBox_M1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.listView_Pos);
            this.groupBox1.Font = new System.Drawing.Font("微軟正黑體", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.groupBox1.Location = new System.Drawing.Point(381, 11);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(450, 201);
            this.groupBox1.TabIndex = 233;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Machine Pos";
            // 
            // listView_Pos
            // 
            this.listView_Pos.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.listView_Pos.HideSelection = false;
            this.listView_Pos.Location = new System.Drawing.Point(14, 19);
            this.listView_Pos.Name = "listView_Pos";
            this.listView_Pos.Size = new System.Drawing.Size(417, 171);
            this.listView_Pos.TabIndex = 231;
            this.listView_Pos.UseCompatibleStateImageBehavior = false;
            this.listView_Pos.View = System.Windows.Forms.View.List;
            this.listView_Pos.SelectedIndexChanged += new System.EventHandler(this.listView_Pos_SelectedIndexChanged);
            // 
            // btn_Home
            // 
            this.btn_Home.BackColor = System.Drawing.SystemColors.Window;
            this.btn_Home.Font = new System.Drawing.Font("微軟正黑體", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btn_Home.Image = global::Cowain_AutoMotion.Properties.Resources.Motor_Home;
            this.btn_Home.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Home.Location = new System.Drawing.Point(504, 24);
            this.btn_Home.Name = "btn_Home";
            this.btn_Home.Size = new System.Drawing.Size(87, 45);
            this.btn_Home.TabIndex = 235;
            this.btn_Home.Text = "         Home";
            this.btn_Home.UseVisualStyleBackColor = false;
            this.btn_Home.Visible = false;
            this.btn_Home.Click += new System.EventHandler(this.btn_Home_Click);
            // 
            // btn_Stop
            // 
            this.btn_Stop.BackColor = System.Drawing.SystemColors.Window;
            this.btn_Stop.Font = new System.Drawing.Font("微軟正黑體", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btn_Stop.Image = global::Cowain_AutoMotion.Properties.Resources.Motor_Stop;
            this.btn_Stop.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Stop.Location = new System.Drawing.Point(690, 24);
            this.btn_Stop.Name = "btn_Stop";
            this.btn_Stop.Size = new System.Drawing.Size(87, 45);
            this.btn_Stop.TabIndex = 234;
            this.btn_Stop.Text = "         Stop";
            this.btn_Stop.UseVisualStyleBackColor = false;
            this.btn_Stop.Click += new System.EventHandler(this.btn_Stop_Click);
            // 
            // btn_Save
            // 
            this.btn_Save.BackColor = System.Drawing.SystemColors.Window;
            this.btn_Save.Font = new System.Drawing.Font("微軟正黑體", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btn_Save.Image = global::Cowain_AutoMotion.Properties.Resources.Motor_DataSave;
            this.btn_Save.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Save.Location = new System.Drawing.Point(377, 23);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(109, 45);
            this.btn_Save.TabIndex = 233;
            this.btn_Save.Text = "         位置储存";
            this.btn_Save.UseVisualStyleBackColor = false;
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // btn_Move
            // 
            this.btn_Move.BackColor = System.Drawing.SystemColors.Window;
            this.btn_Move.Font = new System.Drawing.Font("微軟正黑體", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btn_Move.Image = global::Cowain_AutoMotion.Properties.Resources.leftArm;
            this.btn_Move.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Move.Location = new System.Drawing.Point(597, 24);
            this.btn_Move.Name = "btn_Move";
            this.btn_Move.Size = new System.Drawing.Size(87, 45);
            this.btn_Move.TabIndex = 232;
            this.btn_Move.Text = "         Move";
            this.btn_Move.UseVisualStyleBackColor = false;
            this.btn_Move.Click += new System.EventHandler(this.btn_Move_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btn_Home);
            this.groupBox2.Controls.Add(this.groupBox_M5);
            this.groupBox2.Controls.Add(this.btn_Stop);
            this.groupBox2.Controls.Add(this.groupBox_M4);
            this.groupBox2.Controls.Add(this.groupBox_M3);
            this.groupBox2.Controls.Add(this.btn_Save);
            this.groupBox2.Controls.Add(this.groupBox_M2);
            this.groupBox2.Controls.Add(this.btn_Move);
            this.groupBox2.Controls.Add(this.groupBox_M1);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.comboBox_Pitch);
            this.groupBox2.Enabled = false;
            this.groupBox2.Font = new System.Drawing.Font("微軟正黑體", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.groupBox2.Location = new System.Drawing.Point(22, 218);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(809, 258);
            this.groupBox2.TabIndex = 234;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Motor";
            // 
            // groupBox_M5
            // 
            this.groupBox_M5.Controls.Add(this.lbMotorName5);
            this.groupBox_M5.Controls.Add(this.label_M5Pos);
            this.groupBox_M5.Controls.Add(this.label_StageZ);
            this.groupBox_M5.Controls.Add(this.btn_AddM5);
            this.groupBox_M5.Controls.Add(this.btn_SubM5);
            this.groupBox_M5.Location = new System.Drawing.Point(650, 93);
            this.groupBox_M5.Name = "groupBox_M5";
            this.groupBox_M5.Size = new System.Drawing.Size(131, 119);
            this.groupBox_M5.TabIndex = 243;
            this.groupBox_M5.TabStop = false;
            // 
            // lbMotorName5
            // 
            this.lbMotorName5.AutoSize = true;
            this.lbMotorName5.Font = new System.Drawing.Font("微軟正黑體", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lbMotorName5.Location = new System.Drawing.Point(6, 21);
            this.lbMotorName5.Name = "lbMotorName5";
            this.lbMotorName5.Size = new System.Drawing.Size(41, 22);
            this.lbMotorName5.TabIndex = 242;
            this.lbMotorName5.Text = "轴--";
            // 
            // label_M5Pos
            // 
            this.label_M5Pos.BackColor = System.Drawing.SystemColors.Control;
            this.label_M5Pos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_M5Pos.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_M5Pos.Location = new System.Drawing.Point(61, 49);
            this.label_M5Pos.Name = "label_M5Pos";
            this.label_M5Pos.Size = new System.Drawing.Size(60, 18);
            this.label_M5Pos.TabIndex = 238;
            this.label_M5Pos.Text = "0.0";
            this.label_M5Pos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_StageZ
            // 
            this.label_StageZ.AutoSize = true;
            this.label_StageZ.Font = new System.Drawing.Font("微軟正黑體", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label_StageZ.Location = new System.Drawing.Point(8, 49);
            this.label_StageZ.Name = "label_StageZ";
            this.label_StageZ.Size = new System.Drawing.Size(34, 22);
            this.label_StageZ.TabIndex = 239;
            this.label_StageZ.Text = "A : ";
            // 
            // btn_AddM5
            // 
            this.btn_AddM5.BackColor = System.Drawing.SystemColors.Window;
            this.btn_AddM5.Image = global::Cowain_AutoMotion.Properties.Resources.Add;
            this.btn_AddM5.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_AddM5.Location = new System.Drawing.Point(10, 76);
            this.btn_AddM5.Name = "btn_AddM5";
            this.btn_AddM5.Size = new System.Drawing.Size(42, 28);
            this.btn_AddM5.TabIndex = 229;
            this.btn_AddM5.UseVisualStyleBackColor = false;
            this.btn_AddM5.Click += new System.EventHandler(this.btn_AddM1_Click);
            // 
            // btn_SubM5
            // 
            this.btn_SubM5.BackColor = System.Drawing.SystemColors.Window;
            this.btn_SubM5.Image = global::Cowain_AutoMotion.Properties.Resources.sub;
            this.btn_SubM5.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_SubM5.Location = new System.Drawing.Point(70, 78);
            this.btn_SubM5.Name = "btn_SubM5";
            this.btn_SubM5.Size = new System.Drawing.Size(42, 28);
            this.btn_SubM5.TabIndex = 230;
            this.btn_SubM5.UseVisualStyleBackColor = false;
            this.btn_SubM5.Click += new System.EventHandler(this.btn_AddM1_Click);
            // 
            // groupBox_M4
            // 
            this.groupBox_M4.Controls.Add(this.lbMotorName4);
            this.groupBox_M4.Controls.Add(this.label_M4Pos);
            this.groupBox_M4.Controls.Add(this.label_StageX);
            this.groupBox_M4.Controls.Add(this.btn_AddM4);
            this.groupBox_M4.Controls.Add(this.btn_SubM4);
            this.groupBox_M4.Location = new System.Drawing.Point(510, 93);
            this.groupBox_M4.Name = "groupBox_M4";
            this.groupBox_M4.Size = new System.Drawing.Size(131, 119);
            this.groupBox_M4.TabIndex = 242;
            this.groupBox_M4.TabStop = false;
            // 
            // lbMotorName4
            // 
            this.lbMotorName4.AutoSize = true;
            this.lbMotorName4.Font = new System.Drawing.Font("微軟正黑體", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lbMotorName4.Location = new System.Drawing.Point(7, 21);
            this.lbMotorName4.Name = "lbMotorName4";
            this.lbMotorName4.Size = new System.Drawing.Size(41, 22);
            this.lbMotorName4.TabIndex = 241;
            this.lbMotorName4.Text = "轴--";
            // 
            // label_M4Pos
            // 
            this.label_M4Pos.BackColor = System.Drawing.SystemColors.Control;
            this.label_M4Pos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_M4Pos.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_M4Pos.Location = new System.Drawing.Point(62, 49);
            this.label_M4Pos.Name = "label_M4Pos";
            this.label_M4Pos.Size = new System.Drawing.Size(60, 18);
            this.label_M4Pos.TabIndex = 238;
            this.label_M4Pos.Text = "0.0";
            this.label_M4Pos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_StageX
            // 
            this.label_StageX.AutoSize = true;
            this.label_StageX.Font = new System.Drawing.Font("微軟正黑體", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label_StageX.Location = new System.Drawing.Point(7, 49);
            this.label_StageX.Name = "label_StageX";
            this.label_StageX.Size = new System.Drawing.Size(33, 22);
            this.label_StageX.TabIndex = 239;
            this.label_StageX.Text = "R : ";
            // 
            // btn_AddM4
            // 
            this.btn_AddM4.BackColor = System.Drawing.SystemColors.Window;
            this.btn_AddM4.Image = global::Cowain_AutoMotion.Properties.Resources.Add;
            this.btn_AddM4.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_AddM4.Location = new System.Drawing.Point(10, 76);
            this.btn_AddM4.Name = "btn_AddM4";
            this.btn_AddM4.Size = new System.Drawing.Size(42, 28);
            this.btn_AddM4.TabIndex = 229;
            this.btn_AddM4.UseVisualStyleBackColor = false;
            this.btn_AddM4.Click += new System.EventHandler(this.btn_AddM1_Click);
            // 
            // btn_SubM4
            // 
            this.btn_SubM4.BackColor = System.Drawing.SystemColors.Window;
            this.btn_SubM4.Image = global::Cowain_AutoMotion.Properties.Resources.sub;
            this.btn_SubM4.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_SubM4.Location = new System.Drawing.Point(70, 78);
            this.btn_SubM4.Name = "btn_SubM4";
            this.btn_SubM4.Size = new System.Drawing.Size(42, 28);
            this.btn_SubM4.TabIndex = 230;
            this.btn_SubM4.UseVisualStyleBackColor = false;
            this.btn_SubM4.Click += new System.EventHandler(this.btn_AddM1_Click);
            // 
            // groupBox_M3
            // 
            this.groupBox_M3.Controls.Add(this.lbMotorName3);
            this.groupBox_M3.Controls.Add(this.label_M3Pos);
            this.groupBox_M3.Controls.Add(this.label_TrayX);
            this.groupBox_M3.Controls.Add(this.btn_AddM3);
            this.groupBox_M3.Controls.Add(this.btn_SubM3);
            this.groupBox_M3.Location = new System.Drawing.Point(369, 93);
            this.groupBox_M3.Name = "groupBox_M3";
            this.groupBox_M3.Size = new System.Drawing.Size(131, 119);
            this.groupBox_M3.TabIndex = 241;
            this.groupBox_M3.TabStop = false;
            // 
            // lbMotorName3
            // 
            this.lbMotorName3.AutoSize = true;
            this.lbMotorName3.Font = new System.Drawing.Font("微軟正黑體", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lbMotorName3.Location = new System.Drawing.Point(12, 18);
            this.lbMotorName3.Name = "lbMotorName3";
            this.lbMotorName3.Size = new System.Drawing.Size(41, 22);
            this.lbMotorName3.TabIndex = 244;
            this.lbMotorName3.Text = "轴--";
            // 
            // label_M3Pos
            // 
            this.label_M3Pos.BackColor = System.Drawing.SystemColors.Control;
            this.label_M3Pos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_M3Pos.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_M3Pos.Location = new System.Drawing.Point(62, 49);
            this.label_M3Pos.Name = "label_M3Pos";
            this.label_M3Pos.Size = new System.Drawing.Size(60, 18);
            this.label_M3Pos.TabIndex = 238;
            this.label_M3Pos.Text = "0.0";
            this.label_M3Pos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_TrayX
            // 
            this.label_TrayX.AutoSize = true;
            this.label_TrayX.Font = new System.Drawing.Font("微軟正黑體", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label_TrayX.Location = new System.Drawing.Point(12, 49);
            this.label_TrayX.Name = "label_TrayX";
            this.label_TrayX.Size = new System.Drawing.Size(28, 22);
            this.label_TrayX.TabIndex = 239;
            this.label_TrayX.Text = "Z: ";
            // 
            // btn_AddM3
            // 
            this.btn_AddM3.BackColor = System.Drawing.SystemColors.Window;
            this.btn_AddM3.Image = global::Cowain_AutoMotion.Properties.Resources.Add;
            this.btn_AddM3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_AddM3.Location = new System.Drawing.Point(8, 76);
            this.btn_AddM3.Name = "btn_AddM3";
            this.btn_AddM3.Size = new System.Drawing.Size(42, 28);
            this.btn_AddM3.TabIndex = 229;
            this.btn_AddM3.UseVisualStyleBackColor = false;
            this.btn_AddM3.Click += new System.EventHandler(this.btn_AddM1_Click);
            // 
            // btn_SubM3
            // 
            this.btn_SubM3.BackColor = System.Drawing.SystemColors.Window;
            this.btn_SubM3.Image = global::Cowain_AutoMotion.Properties.Resources.sub;
            this.btn_SubM3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_SubM3.Location = new System.Drawing.Point(68, 78);
            this.btn_SubM3.Name = "btn_SubM3";
            this.btn_SubM3.Size = new System.Drawing.Size(42, 28);
            this.btn_SubM3.TabIndex = 230;
            this.btn_SubM3.UseVisualStyleBackColor = false;
            this.btn_SubM3.Click += new System.EventHandler(this.btn_AddM1_Click);
            // 
            // groupBox_M2
            // 
            this.groupBox_M2.Controls.Add(this.lbMotorName2);
            this.groupBox_M2.Controls.Add(this.label_M2Pos);
            this.groupBox_M2.Controls.Add(this.label_PickZ);
            this.groupBox_M2.Controls.Add(this.btn_AddM2);
            this.groupBox_M2.Controls.Add(this.btn_SubM2);
            this.groupBox_M2.Location = new System.Drawing.Point(228, 93);
            this.groupBox_M2.Name = "groupBox_M2";
            this.groupBox_M2.Size = new System.Drawing.Size(131, 119);
            this.groupBox_M2.TabIndex = 240;
            this.groupBox_M2.TabStop = false;
            // 
            // lbMotorName2
            // 
            this.lbMotorName2.AutoSize = true;
            this.lbMotorName2.Font = new System.Drawing.Font("微軟正黑體", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lbMotorName2.Location = new System.Drawing.Point(8, 18);
            this.lbMotorName2.Name = "lbMotorName2";
            this.lbMotorName2.Size = new System.Drawing.Size(41, 22);
            this.lbMotorName2.TabIndex = 241;
            this.lbMotorName2.Text = "轴--";
            // 
            // label_M2Pos
            // 
            this.label_M2Pos.BackColor = System.Drawing.SystemColors.Control;
            this.label_M2Pos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_M2Pos.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_M2Pos.Location = new System.Drawing.Point(61, 50);
            this.label_M2Pos.Name = "label_M2Pos";
            this.label_M2Pos.Size = new System.Drawing.Size(60, 18);
            this.label_M2Pos.TabIndex = 238;
            this.label_M2Pos.Text = "0.0";
            this.label_M2Pos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_PickZ
            // 
            this.label_PickZ.AutoSize = true;
            this.label_PickZ.Font = new System.Drawing.Font("微軟正黑體", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label_PickZ.Location = new System.Drawing.Point(8, 50);
            this.label_PickZ.Name = "label_PickZ";
            this.label_PickZ.Size = new System.Drawing.Size(28, 22);
            this.label_PickZ.TabIndex = 239;
            this.label_PickZ.Text = "Y: ";
            // 
            // btn_AddM2
            // 
            this.btn_AddM2.BackColor = System.Drawing.SystemColors.Window;
            this.btn_AddM2.Image = global::Cowain_AutoMotion.Properties.Resources.Add;
            this.btn_AddM2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_AddM2.Location = new System.Drawing.Point(11, 76);
            this.btn_AddM2.Name = "btn_AddM2";
            this.btn_AddM2.Size = new System.Drawing.Size(42, 28);
            this.btn_AddM2.TabIndex = 229;
            this.btn_AddM2.UseVisualStyleBackColor = false;
            this.btn_AddM2.Click += new System.EventHandler(this.btn_AddM1_Click);
            // 
            // btn_SubM2
            // 
            this.btn_SubM2.BackColor = System.Drawing.SystemColors.Window;
            this.btn_SubM2.Image = global::Cowain_AutoMotion.Properties.Resources.sub;
            this.btn_SubM2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_SubM2.Location = new System.Drawing.Point(71, 78);
            this.btn_SubM2.Name = "btn_SubM2";
            this.btn_SubM2.Size = new System.Drawing.Size(42, 28);
            this.btn_SubM2.TabIndex = 230;
            this.btn_SubM2.UseVisualStyleBackColor = false;
            this.btn_SubM2.Click += new System.EventHandler(this.btn_AddM1_Click);
            // 
            // groupBox_M1
            // 
            this.groupBox_M1.Controls.Add(this.lbMotorName1);
            this.groupBox_M1.Controls.Add(this.label_M1Pos);
            this.groupBox_M1.Controls.Add(this.label_PickY);
            this.groupBox_M1.Controls.Add(this.btn_AddM1);
            this.groupBox_M1.Controls.Add(this.btn_SubM1);
            this.groupBox_M1.Location = new System.Drawing.Point(83, 93);
            this.groupBox_M1.Name = "groupBox_M1";
            this.groupBox_M1.Size = new System.Drawing.Size(131, 119);
            this.groupBox_M1.TabIndex = 237;
            this.groupBox_M1.TabStop = false;
            // 
            // lbMotorName1
            // 
            this.lbMotorName1.AutoSize = true;
            this.lbMotorName1.Font = new System.Drawing.Font("微軟正黑體", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lbMotorName1.Location = new System.Drawing.Point(10, 18);
            this.lbMotorName1.Name = "lbMotorName1";
            this.lbMotorName1.Size = new System.Drawing.Size(41, 22);
            this.lbMotorName1.TabIndex = 240;
            this.lbMotorName1.Text = "轴--";
            // 
            // label_M1Pos
            // 
            this.label_M1Pos.BackColor = System.Drawing.SystemColors.Control;
            this.label_M1Pos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_M1Pos.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_M1Pos.Location = new System.Drawing.Point(60, 50);
            this.label_M1Pos.Name = "label_M1Pos";
            this.label_M1Pos.Size = new System.Drawing.Size(60, 18);
            this.label_M1Pos.TabIndex = 238;
            this.label_M1Pos.Text = "0.0";
            this.label_M1Pos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_PickY
            // 
            this.label_PickY.AutoSize = true;
            this.label_PickY.Font = new System.Drawing.Font("微軟正黑體", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label_PickY.Location = new System.Drawing.Point(8, 50);
            this.label_PickY.Name = "label_PickY";
            this.label_PickY.Size = new System.Drawing.Size(25, 22);
            this.label_PickY.TabIndex = 239;
            this.label_PickY.Text = "X:";
            // 
            // btn_AddM1
            // 
            this.btn_AddM1.BackColor = System.Drawing.SystemColors.Window;
            this.btn_AddM1.Image = global::Cowain_AutoMotion.Properties.Resources.Add;
            this.btn_AddM1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_AddM1.Location = new System.Drawing.Point(11, 78);
            this.btn_AddM1.Name = "btn_AddM1";
            this.btn_AddM1.Size = new System.Drawing.Size(42, 28);
            this.btn_AddM1.TabIndex = 229;
            this.btn_AddM1.UseVisualStyleBackColor = false;
            this.btn_AddM1.Click += new System.EventHandler(this.btn_AddM1_Click);
            // 
            // btn_SubM1
            // 
            this.btn_SubM1.BackColor = System.Drawing.SystemColors.Window;
            this.btn_SubM1.Image = global::Cowain_AutoMotion.Properties.Resources.sub;
            this.btn_SubM1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_SubM1.Location = new System.Drawing.Point(71, 78);
            this.btn_SubM1.Name = "btn_SubM1";
            this.btn_SubM1.Size = new System.Drawing.Size(42, 28);
            this.btn_SubM1.TabIndex = 230;
            this.btn_SubM1.UseVisualStyleBackColor = false;
            this.btn_SubM1.Click += new System.EventHandler(this.btn_AddM1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label1.Location = new System.Drawing.Point(114, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(97, 25);
            this.label1.TabIndex = 231;
            this.label1.Text = "寸动距离:";
            // 
            // comboBox_Pitch
            // 
            this.comboBox_Pitch.BackColor = System.Drawing.Color.Thistle;
            this.comboBox_Pitch.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.comboBox_Pitch.FormattingEnabled = true;
            this.comboBox_Pitch.Items.AddRange(new object[] {
            "0.0001",
            "0.001",
            "0.01",
            "0.1",
            "1",
            "10",
            "50",
            "100"});
            this.comboBox_Pitch.Location = new System.Drawing.Point(196, 37);
            this.comboBox_Pitch.Name = "comboBox_Pitch";
            this.comboBox_Pitch.Size = new System.Drawing.Size(132, 33);
            this.comboBox_Pitch.TabIndex = 232;
            // 
            // timer_ReFlash
            // 
            this.timer_ReFlash.Tick += new System.EventHandler(this.timer_ReFlash_Tick);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.comboBox_StationSelect);
            this.groupBox3.Controls.Add(this.label3);
            this.groupBox3.Location = new System.Drawing.Point(12, 11);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(351, 46);
            this.groupBox3.TabIndex = 236;
            this.groupBox3.TabStop = false;
            // 
            // comboBox_StationSelect
            // 
            this.comboBox_StationSelect.BackColor = System.Drawing.Color.Thistle;
            this.comboBox_StationSelect.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_StationSelect.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.comboBox_StationSelect.FormattingEnabled = true;
            this.comboBox_StationSelect.Location = new System.Drawing.Point(128, 17);
            this.comboBox_StationSelect.Name = "comboBox_StationSelect";
            this.comboBox_StationSelect.Size = new System.Drawing.Size(217, 33);
            this.comboBox_StationSelect.TabIndex = 229;
            this.comboBox_StationSelect.SelectedIndexChanged += new System.EventHandler(this.comboBox_StationSelect_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("微軟正黑體", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label3.Location = new System.Drawing.Point(6, 16);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(148, 30);
            this.label3.TabIndex = 225;
            this.label3.Text = "Station选择:";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(22, 160);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(86, 36);
            this.button1.TabIndex = 237;
            this.button1.Text = "添加点位";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // frm_ManulPoint
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1188, 484);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("新宋体", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_ManulPoint";
            this.Text = "frm_ManulStage";
            this.Load += new System.EventHandler(this.frm_ManulPoint_Load);
            this.VisibleChanged += new System.EventHandler(this.frm_ManulPoint_VisibleChanged);
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox_M5.ResumeLayout(false);
            this.groupBox_M5.PerformLayout();
            this.groupBox_M4.ResumeLayout(false);
            this.groupBox_M4.PerformLayout();
            this.groupBox_M3.ResumeLayout(false);
            this.groupBox_M3.PerformLayout();
            this.groupBox_M2.ResumeLayout(false);
            this.groupBox_M2.PerformLayout();
            this.groupBox_M1.ResumeLayout(false);
            this.groupBox_M1.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btn_Home;
        private System.Windows.Forms.Button btn_Stop;
        private System.Windows.Forms.Button btn_Save;
        private System.Windows.Forms.Button btn_Move;
        private System.Windows.Forms.ListView listView_Pos;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox_M5;
        private System.Windows.Forms.Label label_M5Pos;
        private System.Windows.Forms.Label label_StageZ;
        private System.Windows.Forms.Button btn_AddM5;
        private System.Windows.Forms.Button btn_SubM5;
        private System.Windows.Forms.GroupBox groupBox_M4;
        private System.Windows.Forms.Label label_M4Pos;
        private System.Windows.Forms.Label label_StageX;
        private System.Windows.Forms.Button btn_AddM4;
        private System.Windows.Forms.Button btn_SubM4;
        private System.Windows.Forms.GroupBox groupBox_M3;
        private System.Windows.Forms.Label label_M3Pos;
        private System.Windows.Forms.Label label_TrayX;
        private System.Windows.Forms.Button btn_AddM3;
        private System.Windows.Forms.Button btn_SubM3;
        private System.Windows.Forms.GroupBox groupBox_M2;
        private System.Windows.Forms.Label label_M2Pos;
        private System.Windows.Forms.Label label_PickZ;
        private System.Windows.Forms.Button btn_AddM2;
        private System.Windows.Forms.Button btn_SubM2;
        private System.Windows.Forms.GroupBox groupBox_M1;
        private System.Windows.Forms.Label label_M1Pos;
        private System.Windows.Forms.Label label_PickY;
        private System.Windows.Forms.Button btn_AddM1;
        private System.Windows.Forms.Button btn_SubM1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboBox_Pitch;
        private System.Windows.Forms.Timer timer_ReFlash;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.ComboBox comboBox_StationSelect;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Timer timer_LaserData;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label lbMotorName5;
        private System.Windows.Forms.Label lbMotorName4;
        private System.Windows.Forms.Label lbMotorName3;
        private System.Windows.Forms.Label lbMotorName2;
        private System.Windows.Forms.Label lbMotorName1;
    }
}