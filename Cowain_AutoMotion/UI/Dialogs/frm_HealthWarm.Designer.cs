using Cowain_AutoMotion.UI;
using Cowain_AutoMotion.Machine;
using Cowain_AutoMotion.Mes;
using Cowain_AutoMotion.Infrastructure;
using Cowain_AutoMotion.Shared;
namespace Cowain_AutoMotion.UI
{
    partial class frm_HealthWarm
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
            this.labDetail = new System.Windows.Forms.TextBox();
            this.labelControl5 = new System.Windows.Forms.Label();
            this.labSTime = new System.Windows.Forms.Label();
            this.labelControl1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.listView_Sloution = new System.Windows.Forms.ListView();
            this.comboBox_Sloution = new System.Windows.Forms.ComboBox();
            this.btn_静音 = new System.Windows.Forms.Button();
            this.btn_OK = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.Reflesh_Message = new System.Windows.Forms.Timer(this.components);
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            //
            // labDetail
            //
            this.labDetail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(225)))), ((int)(((byte)(238)))));
            this.labDetail.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labDetail.Location = new System.Drawing.Point(141, 75);
            this.labDetail.Multiline = true;
            this.labDetail.Name = "labDetail";
            this.labDetail.ReadOnly = true;
            this.labDetail.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.labDetail.Size = new System.Drawing.Size(295, 96);
            this.labDetail.TabIndex = 231;
            //
            // labelControl5
            //
            this.labelControl5.AutoSize = true;
            this.labelControl5.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl5.Location = new System.Drawing.Point(31, 76);
            this.labelControl5.Name = "labelControl5";
            this.labelControl5.Size = new System.Drawing.Size(91, 24);
            this.labelControl5.TabIndex = 228;
            this.labelControl5.Text = "详细信息:";
            //
            // labSTime
            //
            this.labSTime.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(225)))), ((int)(((byte)(238)))));
            this.labSTime.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labSTime.Location = new System.Drawing.Point(140, 12);
            this.labSTime.Name = "labSTime";
            this.labSTime.Size = new System.Drawing.Size(295, 37);
            this.labSTime.TabIndex = 229;
            this.labSTime.Text = "2022/10/01 10:00:00";
            this.labSTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // labelControl1
            //
            this.labelControl1.AutoSize = true;
            this.labelControl1.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl1.Location = new System.Drawing.Point(31, 19);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(91, 24);
            this.labelControl1.TabIndex = 230;
            this.labelControl1.Text = "开始时间:";
            //
            // groupBox1
            //
            this.groupBox1.Controls.Add(this.listView_Sloution);
            this.groupBox1.Controls.Add(this.comboBox_Sloution);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.groupBox1.Location = new System.Drawing.Point(12, 210);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(423, 177);
            this.groupBox1.TabIndex = 232;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "选项卡";
            //
            // listView_Sloution
            //
            this.listView_Sloution.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.listView_Sloution.HideSelection = false;
            this.listView_Sloution.Location = new System.Drawing.Point(12, 54);
            this.listView_Sloution.Name = "listView_Sloution";
            this.listView_Sloution.Size = new System.Drawing.Size(405, 119);
            this.listView_Sloution.TabIndex = 201;
            this.listView_Sloution.UseCompatibleStateImageBehavior = false;
            this.listView_Sloution.View = System.Windows.Forms.View.List;
            //
            // comboBox_Sloution
            //
            this.comboBox_Sloution.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_Sloution.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.comboBox_Sloution.FormattingEnabled = true;
            this.comboBox_Sloution.Location = new System.Drawing.Point(12, 24);
            this.comboBox_Sloution.Name = "comboBox_Sloution";
            this.comboBox_Sloution.Size = new System.Drawing.Size(405, 28);
            this.comboBox_Sloution.TabIndex = 200;
            //
            // btn_静音
            //
            this.btn_静音.Location = new System.Drawing.Point(31, 407);
            this.btn_静音.Name = "btn_静音";
            this.btn_静音.Size = new System.Drawing.Size(75, 31);
            this.btn_静音.TabIndex = 233;
            this.btn_静音.Text = "静音";
            this.btn_静音.UseVisualStyleBackColor = true;
            this.btn_静音.Click += new System.EventHandler(this.btn_静音_Click);
            //
            // btn_OK
            //
            this.btn_OK.Location = new System.Drawing.Point(327, 407);
            this.btn_OK.Name = "btn_OK";
            this.btn_OK.Size = new System.Drawing.Size(75, 31);
            this.btn_OK.TabIndex = 233;
            this.btn_OK.Text = "确认";
            this.btn_OK.UseVisualStyleBackColor = true;
            this.btn_OK.Click += new System.EventHandler(this.btn_OK_Click);
            //
            // timer1
            //
            this.timer1.Interval = 30000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            //
            // Reflesh_Message
            //
            this.Reflesh_Message.Interval = 5;
            this.Reflesh_Message.Tick += new System.EventHandler(this.Reflesh_Message_Tick);
            //
            // frm_HealthWarm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gold;
            this.ClientSize = new System.Drawing.Size(448, 450);
            this.Controls.Add(this.btn_OK);
            this.Controls.Add(this.btn_静音);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.labDetail);
            this.Controls.Add(this.labelControl5);
            this.Controls.Add(this.labSTime);
            this.Controls.Add(this.labelControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_HealthWarm";
            this.Text = "NG下料报警";
            this.TopMost = true;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frm_HealthWarm_FormClosed);
            this.Load += new System.EventHandler(this.frm_HealthWarm_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox labDetail;
        private System.Windows.Forms.Label labelControl5;
        private System.Windows.Forms.Label labSTime;
        private System.Windows.Forms.Label labelControl1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ListView listView_Sloution;
        private System.Windows.Forms.ComboBox comboBox_Sloution;
        private System.Windows.Forms.Button btn_静音;
        private System.Windows.Forms.Button btn_OK;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer Reflesh_Message;
    }
}
