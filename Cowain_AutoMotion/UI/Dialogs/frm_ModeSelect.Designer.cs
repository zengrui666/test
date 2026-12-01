using Cowain_AutoMotion.UI;
using Cowain_AutoMotion.Machine;
using Cowain_AutoMotion.Mes;
using Cowain_AutoMotion.Infrastructure;
using Cowain_AutoMotion.Shared;
namespace Cowain_AutoMotion.UI
{
    partial class frm_ModeSelect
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
            this.labManually = new System.Windows.Forms.Label();
            this.labPlanned = new System.Windows.Forms.Label();
            this.labEngineering = new System.Windows.Forms.Label();
            this.labRunning = new System.Windows.Forms.Label();
            this.labIdle = new System.Windows.Forms.Label();
            this.separatorControl1 = new System.Windows.Forms.Panel();
            this.separatorControl2 = new System.Windows.Forms.Panel();
            this.labelControl1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // labManually
            //
            this.labManually.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(205)))), ((int)(((byte)(205)))), ((int)(((byte)(205)))));
            this.labManually.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labManually.ForeColor = System.Drawing.Color.Black;
            this.labManually.Location = new System.Drawing.Point(24, 90);
            this.labManually.Name = "labManually";
            this.labManually.Size = new System.Drawing.Size(323, 51);
            this.labManually.TabIndex = 1;
            this.labManually.Text = "Manually Downtime";
            this.labManually.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labManually.Click += new System.EventHandler(this.labManually_Click);
            //
            // labPlanned
            //
            this.labPlanned.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(205)))), ((int)(((byte)(205)))), ((int)(((byte)(205)))));
            this.labPlanned.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labPlanned.ForeColor = System.Drawing.Color.Black;
            this.labPlanned.Location = new System.Drawing.Point(24, 173);
            this.labPlanned.Name = "labPlanned";
            this.labPlanned.Size = new System.Drawing.Size(323, 51);
            this.labPlanned.TabIndex = 2;
            this.labPlanned.Text = "Planned Downtime";
            this.labPlanned.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labPlanned.Click += new System.EventHandler(this.labPlanned_Click);
            //
            // labEngineering
            //
            this.labEngineering.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(205)))), ((int)(((byte)(205)))), ((int)(((byte)(205)))));
            this.labEngineering.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labEngineering.ForeColor = System.Drawing.Color.Black;
            this.labEngineering.Location = new System.Drawing.Point(24, 313);
            this.labEngineering.Name = "labEngineering";
            this.labEngineering.Size = new System.Drawing.Size(323, 51);
            this.labEngineering.TabIndex = 3;
            this.labEngineering.Text = "Engineering";
            this.labEngineering.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labEngineering.Visible = false;
            this.labEngineering.Click += new System.EventHandler(this.labEngineering_Click);
            //
            // labRunning
            //
            this.labRunning.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(205)))), ((int)(((byte)(205)))), ((int)(((byte)(205)))));
            this.labRunning.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labRunning.ForeColor = System.Drawing.Color.Black;
            this.labRunning.Location = new System.Drawing.Point(24, 33);
            this.labRunning.Name = "labRunning";
            this.labRunning.Size = new System.Drawing.Size(323, 51);
            this.labRunning.TabIndex = 4;
            this.labRunning.Text = "Running";
            this.labRunning.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labRunning.Click += new System.EventHandler(this.labRunning_Click);
            //
            // labIdle
            //
            this.labIdle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(205)))), ((int)(((byte)(205)))), ((int)(((byte)(205)))));
            this.labIdle.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labIdle.ForeColor = System.Drawing.Color.Black;
            this.labIdle.Location = new System.Drawing.Point(24, 256);
            this.labIdle.Name = "labIdle";
            this.labIdle.Size = new System.Drawing.Size(323, 51);
            this.labIdle.TabIndex = 3;
            this.labIdle.Text = "Idle";
            this.labIdle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labIdle.Click += new System.EventHandler(this.labIdle_Click);
            //
            // separatorControl1
            //
            this.separatorControl1.BackColor = System.Drawing.SystemColors.ControlDark;
            this.separatorControl1.Location = new System.Drawing.Point(24, 157);
            this.separatorControl1.Name = "separatorControl1";
            this.separatorControl1.Size = new System.Drawing.Size(323, 1);
            this.separatorControl1.TabIndex = 5;
            //
            // separatorControl2
            //
            this.separatorControl2.BackColor = System.Drawing.SystemColors.ControlDark;
            this.separatorControl2.Location = new System.Drawing.Point(24, 239);
            this.separatorControl2.Name = "separatorControl2";
            this.separatorControl2.Size = new System.Drawing.Size(323, 1);
            this.separatorControl2.TabIndex = 5;
            //
            // labelControl1
            //
            this.labelControl1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(205)))), ((int)(((byte)(205)))), ((int)(((byte)(205)))));
            this.labelControl1.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl1.ForeColor = System.Drawing.Color.Black;
            this.labelControl1.Location = new System.Drawing.Point(24, 370);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(323, 51);
            this.labelControl1.TabIndex = 6;
            this.labelControl1.Text = "UC Dry Run";
            this.labelControl1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelControl1.Click += new System.EventHandler(this.labelControl1_Click);
            //
            // frm_ModeSelect
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(371, 433);
            this.Controls.Add(this.labelControl1);
            this.Controls.Add(this.separatorControl2);
            this.Controls.Add(this.separatorControl1);
            this.Controls.Add(this.labManually);
            this.Controls.Add(this.labPlanned);
            this.Controls.Add(this.labIdle);
            this.Controls.Add(this.labEngineering);
            this.Controls.Add(this.labRunning);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_ModeSelect";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "ModeSelect";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frm_ModeSelect_FormClosed);
            this.Load += new System.EventHandler(this.frm_ModeSelect_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label labManually;
        private System.Windows.Forms.Label labPlanned;
        private System.Windows.Forms.Label labEngineering;
        private System.Windows.Forms.Label labRunning;
        private System.Windows.Forms.Label labIdle;
        private System.Windows.Forms.Panel separatorControl1;
        private System.Windows.Forms.Panel separatorControl2;
        private System.Windows.Forms.Label labelControl1;
    }
}
