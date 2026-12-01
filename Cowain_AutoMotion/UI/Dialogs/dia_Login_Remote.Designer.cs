using Cowain_AutoMotion.UI;
using Cowain_AutoMotion.Machine;
using Cowain_AutoMotion.Mes;
using Cowain_AutoMotion.Infrastructure;
using Cowain_AutoMotion.Shared;
namespace Cowain_AutoMotion.UI
{
    partial class dia_Login_Remote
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
            this.txt_User = new System.Windows.Forms.TextBox();
            this.labelControl1 = new System.Windows.Forms.Label();
            this.labelControl2 = new System.Windows.Forms.Label();
            this.txt_Function = new System.Windows.Forms.TextBox();
            this.labelControl3 = new System.Windows.Forms.Label();
            this.labelControl4 = new System.Windows.Forms.Label();
            this.labLevel = new System.Windows.Forms.Label();
            this.btn_Cancel = new System.Windows.Forms.Button();
            this.btn_Login = new System.Windows.Forms.Button();
            this.separatorControl1 = new System.Windows.Forms.Panel();
            this.txt_Badge = new System.Windows.Forms.TextBox();
            this.timer = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            //
            // txt_User
            //
            this.txt_User.Location = new System.Drawing.Point(114, 27);
            this.txt_User.Name = "txt_User";
            this.txt_User.ReadOnly = true;
            this.txt_User.Size = new System.Drawing.Size(117, 21);
            this.txt_User.TabIndex = 10;
            //
            // labelControl1
            //
            this.labelControl1.AutoSize = true;
            this.labelControl1.Location = new System.Drawing.Point(53, 30);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(40, 14);
            this.labelControl1.TabIndex = 1;
            this.labelControl1.Text = "用户名:";
            //
            // labelControl2
            //
            this.labelControl2.AutoSize = true;
            this.labelControl2.Location = new System.Drawing.Point(53, 67);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(28, 14);
            this.labelControl2.TabIndex = 1;
            this.labelControl2.Text = "卡号:";
            //
            // txt_Function
            //
            this.txt_Function.Location = new System.Drawing.Point(114, 100);
            this.txt_Function.Name = "txt_Function";
            this.txt_Function.ReadOnly = true;
            this.txt_Function.Size = new System.Drawing.Size(117, 21);
            this.txt_Function.TabIndex = 10;
            //
            // labelControl3
            //
            this.labelControl3.AutoSize = true;
            this.labelControl3.Location = new System.Drawing.Point(53, 103);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(28, 14);
            this.labelControl3.TabIndex = 1;
            this.labelControl3.Text = "职责:";
            //
            // labelControl4
            //
            this.labelControl4.AutoSize = true;
            this.labelControl4.Location = new System.Drawing.Point(26, 148);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(104, 14);
            this.labelControl4.TabIndex = 1;
            this.labelControl4.Text = "Your access level is";
            //
            // labLevel
            //
            this.labLevel.AutoSize = true;
            this.labLevel.Location = new System.Drawing.Point(114, 177);
            this.labLevel.Name = "labLevel";
            this.labLevel.Size = new System.Drawing.Size(34, 14);
            this.labLevel.TabIndex = 1;
            this.labLevel.Text = "LEVEL";
            //
            // btn_Cancel
            //
            this.btn_Cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btn_Cancel.Location = new System.Drawing.Point(69, 201);
            this.btn_Cancel.Name = "btn_Cancel";
            this.btn_Cancel.Size = new System.Drawing.Size(62, 23);
            this.btn_Cancel.TabIndex = 2;
            this.btn_Cancel.Text = "取消";
            this.btn_Cancel.UseVisualStyleBackColor = true;
            this.btn_Cancel.Click += new System.EventHandler(this.btn_Cancel_Click);
            //
            // btn_Login
            //
            this.btn_Login.Location = new System.Drawing.Point(144, 201);
            this.btn_Login.Name = "btn_Login";
            this.btn_Login.Size = new System.Drawing.Size(62, 23);
            this.btn_Login.TabIndex = 2;
            this.btn_Login.Text = "登录";
            this.btn_Login.UseVisualStyleBackColor = true;
            this.btn_Login.Click += new System.EventHandler(this.btn_Login_Click);
            this.btn_Login.MouseClick += new System.Windows.Forms.MouseEventHandler(this.btn_Login_MouseClick);
            this.btn_Login.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btn_Login_MouseDown);
            //
            // separatorControl1
            //
            this.separatorControl1.BackColor = System.Drawing.SystemColors.ControlDark;
            this.separatorControl1.Location = new System.Drawing.Point(-4, 133);
            this.separatorControl1.Name = "separatorControl1";
            this.separatorControl1.Size = new System.Drawing.Size(293, 1);
            this.separatorControl1.TabIndex = 3;
            //
            // txt_Badge
            //
            this.txt_Badge.Location = new System.Drawing.Point(114, 64);
            this.txt_Badge.Name = "txt_Badge";
            this.txt_Badge.ShortcutsEnabled = false;
            this.txt_Badge.Size = new System.Drawing.Size(117, 21);
            this.txt_Badge.TabIndex = 0;
            this.txt_Badge.TextChanged += new System.EventHandler(this.txt_Badge_TextChanged);
            this.txt_Badge.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_Badge_KeyDown);
            this.txt_Badge.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_Badge_KeyPress);
            //
            // timer
            //
            this.timer.Enabled = true;
            this.timer.Interval = 500;
            this.timer.Tick += new System.EventHandler(this.timer_Tick);
            //
            // dia_Login_Remote
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 233);
            this.Controls.Add(this.txt_Badge);
            this.Controls.Add(this.separatorControl1);
            this.Controls.Add(this.btn_Login);
            this.Controls.Add(this.btn_Cancel);
            this.Controls.Add(this.labelControl4);
            this.Controls.Add(this.labLevel);
            this.Controls.Add(this.labelControl3);
            this.Controls.Add(this.labelControl2);
            this.Controls.Add(this.labelControl1);
            this.Controls.Add(this.txt_Function);
            this.Controls.Add(this.txt_User);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "dia_Login_Remote";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "登录";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.dia_Login_Remote_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txt_User;
        private System.Windows.Forms.Label labelControl1;
        private System.Windows.Forms.Label labelControl2;
        private System.Windows.Forms.TextBox txt_Function;
        private System.Windows.Forms.Label labelControl3;
        private System.Windows.Forms.Label labelControl4;
        private System.Windows.Forms.Label labLevel;
        private System.Windows.Forms.Button btn_Cancel;
        private System.Windows.Forms.Button btn_Login;
        private System.Windows.Forms.Panel separatorControl1;
        private System.Windows.Forms.TextBox txt_Badge;
        private System.Windows.Forms.Timer timer;
    }
}
