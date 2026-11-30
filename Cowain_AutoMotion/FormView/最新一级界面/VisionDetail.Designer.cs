namespace Cowain_Form.FormView
{
    partial class VisionDetail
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
            this.pictureEdit = new System.Windows.Forms.PictureBox();
            this.panelControl1 = new System.Windows.Forms.Panel();
            this.memoInfo = new System.Windows.Forms.TextBox();
            this.labelControl1 = new System.Windows.Forms.Label();
            this.panelControl1.SuspendLayout();
            this.SuspendLayout();
            //
            // pictureEdit
            //
            this.pictureEdit.Location = new System.Drawing.Point(442, 6);
            this.pictureEdit.Name = "pictureEdit";
            this.pictureEdit.Size = new System.Drawing.Size(915, 595);
            this.pictureEdit.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureEdit.TabIndex = 9;
            //
            // panelControl1
            //
            this.panelControl1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(237)))));
            this.panelControl1.Controls.Add(this.memoInfo);
            this.panelControl1.Controls.Add(this.labelControl1);
            this.panelControl1.Location = new System.Drawing.Point(8, 6);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(428, 595);
            this.panelControl1.TabIndex = 8;
            //
            // memoInfo
            //
            this.memoInfo.Location = new System.Drawing.Point(34, 55);
            this.memoInfo.Multiline = true;
            this.memoInfo.Name = "memoInfo";
            this.memoInfo.ReadOnly = true;
            this.memoInfo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.memoInfo.Size = new System.Drawing.Size(365, 520);
            this.memoInfo.TabIndex = 4;
            //
            // labelControl1
            //
            this.labelControl1.AutoSize = true;
            this.labelControl1.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl1.Location = new System.Drawing.Point(34, 26);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(115, 23);
            this.labelControl1.TabIndex = 3;
            this.labelControl1.Text = "Information";
            //
            // VisionDetail
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1364, 606);
            this.Controls.Add(this.pictureEdit);
            this.Controls.Add(this.panelControl1);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "VisionDetail";
            this.Text = "VisionDetail";
            this.Load += new System.EventHandler(this.VisionDetail_Load);
            this.panelControl1.ResumeLayout(false);
            this.panelControl1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureEdit;
        private System.Windows.Forms.Panel panelControl1;
        private System.Windows.Forms.Label labelControl1;
        private System.Windows.Forms.TextBox memoInfo;
    }
}
