namespace Cowain_Form.FormView
{
    partial class VisionForm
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
            this.picOpen = new System.Windows.Forms.PictureBox();
            this.SuspendLayout();
            //
            // picOpen
            //
            this.picOpen.Image = global::Cowain_AutoMotion.Properties.Resources.文件夹;
            this.picOpen.Location = new System.Drawing.Point(1651, 722);
            this.picOpen.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.picOpen.Name = "picOpen";
            this.picOpen.Size = new System.Drawing.Size(39, 34);
            this.picOpen.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picOpen.TabIndex = 11;
            this.picOpen.Visible = false;
            this.picOpen.Click += new System.EventHandler(this.picOpen_Click);
            // 
            // VisionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1559, 779);
            this.Controls.Add(this.picOpen);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "VisionForm";
            this.Text = "VisionForm";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox picOpen;
    }
}