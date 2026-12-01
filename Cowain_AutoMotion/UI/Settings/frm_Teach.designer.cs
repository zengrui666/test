using Cowain_AutoMotion.UI;
using Cowain_AutoMotion.Machine;
using Cowain_AutoMotion.Mes;
using Cowain_AutoMotion.Infrastructure;
using Cowain_AutoMotion.Shared;
namespace Cowain_AutoMotion.UI
{
    partial class frm_Teach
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPageIO = new System.Windows.Forms.TabPage();
            this.tabPage气缸 = new System.Windows.Forms.TabPage();
            this.tabPage轴 = new System.Windows.Forms.TabPage();
            this.tabPage设备重要参数 = new System.Windows.Forms.TabPage();
            this.tabControl1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPageIO);
            this.tabControl1.Controls.Add(this.tabPage气缸);
            this.tabControl1.Controls.Add(this.tabPage轴);
            this.tabControl1.Controls.Add(this.tabPage设备重要参数);
            this.tabControl1.Font = new System.Drawing.Font("微軟正黑體", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.ItemSize = new System.Drawing.Size(100, 50);
            this.tabControl1.Location = new System.Drawing.Point(6, 9);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1332, 591);
            this.tabControl1.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabControl1.TabIndex = 18;
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            // 
            // tabPageIO
            // 
            this.tabPageIO.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.tabPageIO.Location = new System.Drawing.Point(4, 54);
            this.tabPageIO.Name = "tabPageIO";
            this.tabPageIO.Size = new System.Drawing.Size(1324, 533);
            this.tabPageIO.TabIndex = 5;
            this.tabPageIO.Text = "IO";
            this.tabPageIO.UseVisualStyleBackColor = true;
            // 
            // tabPage气缸
            // 
            this.tabPage气缸.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.tabPage气缸.Location = new System.Drawing.Point(4, 54);
            this.tabPage气缸.Name = "tabPage气缸";
            this.tabPage气缸.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage气缸.Size = new System.Drawing.Size(1324, 533);
            this.tabPage气缸.TabIndex = 1;
            this.tabPage气缸.Text = "气缸";
            this.tabPage气缸.UseVisualStyleBackColor = true;
            // 
            // tabPage轴
            // 
            this.tabPage轴.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.tabPage轴.Location = new System.Drawing.Point(4, 54);
            this.tabPage轴.Name = "tabPage轴";
            this.tabPage轴.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage轴.Size = new System.Drawing.Size(1324, 533);
            this.tabPage轴.TabIndex = 3;
            this.tabPage轴.Text = "轴";
            this.tabPage轴.UseVisualStyleBackColor = true;
            // 
            // tabPage设备重要参数
            // 
            this.tabPage设备重要参数.Location = new System.Drawing.Point(4, 54);
            this.tabPage设备重要参数.Name = "tabPage设备重要参数";
            this.tabPage设备重要参数.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage设备重要参数.Size = new System.Drawing.Size(1324, 533);
            this.tabPage设备重要参数.TabIndex = 6;
            this.tabPage设备重要参数.Text = "设备重要参数";
            this.tabPage设备重要参数.UseVisualStyleBackColor = true;
            // 
            // frm_Teach
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1350, 641);
            this.Controls.Add(this.tabControl1);
            this.Name = "frm_Teach";
            this.Text = "frm_Teach";
            this.Load += new System.EventHandler(this.frm_Teach_Load);
            this.VisibleChanged += new System.EventHandler(this.frm_Teach_VisibleChanged);
            this.tabControl1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage气缸;
        private System.Windows.Forms.TabPage tabPage轴;
        private System.Windows.Forms.TabPage tabPageIO;
        private System.Windows.Forms.TabPage tabPage设备重要参数;
    }
}