using Cowain_AutoMotion.UI;
using Cowain_AutoMotion.Machine;
using Cowain_AutoMotion.Mes;
using Cowain_AutoMotion.Infrastructure;
using Cowain_AutoMotion.Shared;
namespace Cowain_AutoMotion.UI
{
    partial class frm_HardWare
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
            this.groupRemote = new System.Windows.Forms.GroupBox();
            this.radioRemoteOn = new System.Windows.Forms.RadioButton();
            this.radioRemoteOff = new System.Windows.Forms.RadioButton();
            this.groupAxis = new System.Windows.Forms.GroupBox();
            this.radioAxisInovance = new System.Windows.Forms.RadioButton();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.groupRemote.SuspendLayout();
            this.groupAxis.SuspendLayout();
            this.SuspendLayout();
            //
            // groupRemote
            //
            this.groupRemote.Controls.Add(this.radioRemoteOn);
            this.groupRemote.Controls.Add(this.radioRemoteOff);
            this.groupRemote.Location = new System.Drawing.Point(12, 12);
            this.groupRemote.Name = "groupRemote";
            this.groupRemote.Size = new System.Drawing.Size(400, 60);
            this.groupRemote.TabIndex = 0;
            this.groupRemote.TabStop = false;
            this.groupRemote.Text = "Remote Qualification";
            //
            // radioRemoteOn
            //
            this.radioRemoteOn.AutoSize = true;
            this.radioRemoteOn.Location = new System.Drawing.Point(20, 26);
            this.radioRemoteOn.Name = "radioRemoteOn";
            this.radioRemoteOn.Size = new System.Drawing.Size(41, 21);
            this.radioRemoteOn.TabIndex = 0;
            this.radioRemoteOn.Text = "ON";
            this.radioRemoteOn.UseVisualStyleBackColor = true;
            //
            // radioRemoteOff
            //
            this.radioRemoteOff.AutoSize = true;
            this.radioRemoteOff.Checked = true;
            this.radioRemoteOff.Location = new System.Drawing.Point(120, 26);
            this.radioRemoteOff.Name = "radioRemoteOff";
            this.radioRemoteOff.Size = new System.Drawing.Size(49, 21);
            this.radioRemoteOff.TabIndex = 1;
            this.radioRemoteOff.TabStop = true;
            this.radioRemoteOff.Text = "OFF";
            this.radioRemoteOff.UseVisualStyleBackColor = true;
            //
            // groupAxis
            //
            this.groupAxis.Controls.Add(this.radioAxisInovance);
            this.groupAxis.Location = new System.Drawing.Point(12, 85);
            this.groupAxis.Name = "groupAxis";
            this.groupAxis.Size = new System.Drawing.Size(400, 60);
            this.groupAxis.TabIndex = 1;
            this.groupAxis.TabStop = false;
            this.groupAxis.Text = "HardWare Setting / 轴卡";
            //
            // radioAxisInovance
            //
            this.radioAxisInovance.AutoSize = true;
            this.radioAxisInovance.Checked = true;
            this.radioAxisInovance.Location = new System.Drawing.Point(20, 26);
            this.radioAxisInovance.Name = "radioAxisInovance";
            this.radioAxisInovance.Size = new System.Drawing.Size(53, 21);
            this.radioAxisInovance.TabIndex = 0;
            this.radioAxisInovance.TabStop = true;
            this.radioAxisInovance.Text = "汇川";
            this.radioAxisInovance.UseVisualStyleBackColor = true;
            //
            // btnOK
            //
            this.btnOK.Location = new System.Drawing.Point(230, 160);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(86, 30);
            this.btnOK.TabIndex = 2;
            this.btnOK.Text = "确认";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.BtnOK_Click);
            //
            // btnCancel
            //
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(326, 160);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(86, 30);
            this.btnCancel.TabIndex = 3;
            this.btnCancel.Text = "取消";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.BtnCancel_Click);
            //
            // frm_HardWare
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(424, 205);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.groupAxis);
            this.Controls.Add(this.groupRemote);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_HardWare";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HardWare";
            this.Load += new System.EventHandler(this.frm_HardWare_Load);
            this.groupRemote.ResumeLayout(false);
            this.groupRemote.PerformLayout();
            this.groupAxis.ResumeLayout(false);
            this.groupAxis.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupRemote;
        private System.Windows.Forms.RadioButton radioRemoteOn;
        private System.Windows.Forms.RadioButton radioRemoteOff;
        private System.Windows.Forms.GroupBox groupAxis;
        private System.Windows.Forms.RadioButton radioAxisInovance;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
    }
}
