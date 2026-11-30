namespace Cowain_AutoMotion.FormView._4弹窗
{
    partial class dia_LoginLocal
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
            this.txt_Badge = new System.Windows.Forms.TextBox();
            this.separatorControl1 = new System.Windows.Forms.Panel();
            this.btn_Login = new System.Windows.Forms.Button();
            this.btn_Cancel = new System.Windows.Forms.Button();
            this.labelControl4 = new System.Windows.Forms.Label();
            this.labLevel = new System.Windows.Forms.Label();
            this.labelControl3 = new System.Windows.Forms.Label();
            this.labelControl2 = new System.Windows.Forms.Label();
            this.labelControl1 = new System.Windows.Forms.Label();
            this.txt_Function = new System.Windows.Forms.TextBox();
            this.txt_User = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            //
            // txt_Badge
            //
            this.txt_Badge.Location = new System.Drawing.Point(114, 55);
            this.txt_Badge.Name = "txt_Badge";
            this.txt_Badge.ShortcutsEnabled = false;
            this.txt_Badge.Size = new System.Drawing.Size(117, 21);
            this.txt_Badge.TabIndex = 11;
            this.txt_Badge.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_Badge_KeyPress);
            //
            // separatorControl1
            //
            this.separatorControl1.BackColor = System.Drawing.SystemColors.ControlDark;
            this.separatorControl1.Location = new System.Drawing.Point(-4, 125);
            this.separatorControl1.Name = "separatorControl1";
            this.separatorControl1.Size = new System.Drawing.Size(293, 1);
            this.separatorControl1.TabIndex = 19;
            //
            // btn_Login
            //
            this.btn_Login.Location = new System.Drawing.Point(144, 192);
            this.btn_Login.Name = "btn_Login";
            this.btn_Login.Size = new System.Drawing.Size(62, 23);
            this.btn_Login.TabIndex = 17;
            this.btn_Login.Text = "Login";
            this.btn_Login.UseVisualStyleBackColor = true;
            //
            // btn_Cancel
            //
            this.btn_Cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btn_Cancel.Location = new System.Drawing.Point(69, 192);
            this.btn_Cancel.Name = "btn_Cancel";
            this.btn_Cancel.Size = new System.Drawing.Size(62, 23);
            this.btn_Cancel.TabIndex = 18;
            this.btn_Cancel.Text = "Cancel";
            this.btn_Cancel.UseVisualStyleBackColor = true;
            //
            // labelControl4
            //
            this.labelControl4.AutoSize = true;
            this.labelControl4.Location = new System.Drawing.Point(26, 139);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(104, 14);
            this.labelControl4.TabIndex = 12;
            this.labelControl4.Text = "Your access level is";
            //
            // labLevel
            //
            this.labLevel.AutoSize = true;
            this.labLevel.Location = new System.Drawing.Point(114, 168);
            this.labLevel.Name = "labLevel";
            this.labLevel.Size = new System.Drawing.Size(34, 14);
            this.labLevel.TabIndex = 13;
            this.labLevel.Text = "LEVEL";
            //
            // labelControl3
            //
            this.labelControl3.AutoSize = true;
            this.labelControl3.Location = new System.Drawing.Point(39, 94);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(51, 14);
            this.labelControl3.TabIndex = 14;
            this.labelControl3.Text = "Function:";
            //
            // labelControl2
            //
            this.labelControl2.AutoSize = true;
            this.labelControl2.Location = new System.Drawing.Point(39, 58);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(55, 14);
            this.labelControl2.TabIndex = 15;
            this.labelControl2.Text = "Card_UID:";
            //
            // labelControl1
            //
            this.labelControl1.AutoSize = true;
            this.labelControl1.Location = new System.Drawing.Point(39, 21);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(62, 14);
            this.labelControl1.TabIndex = 16;
            this.labelControl1.Text = "User name:";
            //
            // txt_Function
            //
            this.txt_Function.Location = new System.Drawing.Point(114, 91);
            this.txt_Function.Name = "txt_Function";
            this.txt_Function.ReadOnly = true;
            this.txt_Function.Size = new System.Drawing.Size(117, 21);
            this.txt_Function.TabIndex = 20;
            //
            // txt_User
            //
            this.txt_User.Location = new System.Drawing.Point(114, 18);
            this.txt_User.Name = "txt_User";
            this.txt_User.ReadOnly = true;
            this.txt_User.Size = new System.Drawing.Size(117, 21);
            this.txt_User.TabIndex = 21;
            //
            // dia_LoginLocal
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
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
            this.Name = "dia_LoginLocal";
            this.Text = "dia_LoginLocal";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txt_Badge;
        private System.Windows.Forms.Panel separatorControl1;
        private System.Windows.Forms.Button btn_Login;
        private System.Windows.Forms.Button btn_Cancel;
        private System.Windows.Forms.Label labelControl4;
        private System.Windows.Forms.Label labLevel;
        private System.Windows.Forms.Label labelControl3;
        private System.Windows.Forms.Label labelControl2;
        private System.Windows.Forms.Label labelControl1;
        private System.Windows.Forms.TextBox txt_Function;
        private System.Windows.Forms.TextBox txt_User;
    }
}
