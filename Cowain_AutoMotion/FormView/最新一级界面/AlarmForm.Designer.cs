namespace Cowain_Form.FormView
{
    partial class AlarmForm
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.labelControl3 = new System.Windows.Forms.Label();
            this.labelControl1 = new System.Windows.Forms.Label();
            this.dateEditE = new System.Windows.Forms.DateTimePicker();
            this.dateEditS = new System.Windows.Forms.DateTimePicker();
            this.chartAlarm = new Cowain_Charts.CowainChart();
            this.gridControl = new System.Windows.Forms.DataGridView();
            this.chartDown = new Cowain_Charts.CowainChart();
            this.gridControlDT = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            //
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(237)))));
            this.panel1.Controls.Add(this.btnSave);
            this.panel1.Controls.Add(this.btnSearch);
            this.panel1.Controls.Add(this.labelControl3);
            this.panel1.Controls.Add(this.labelControl1);
            this.panel1.Controls.Add(this.dateEditE);
            this.panel1.Controls.Add(this.dateEditS);
            this.panel1.Location = new System.Drawing.Point(9, 6);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1346, 44);
            this.panel1.TabIndex = 5;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(506, 6);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(102, 32);
            this.btnSave.TabIndex = 2;
            this.btnSave.Text = "保存文件";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(423, 6);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(75, 32);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "查询";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // labelControl3
            // 
            this.labelControl3.Location = new System.Drawing.Point(221, 15);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(56, 14);
            this.labelControl3.TabIndex = 1;
            this.labelControl3.Text = "End Time:";
            // 
            // labelControl1
            // 
            this.labelControl1.Location = new System.Drawing.Point(12, 15);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(62, 14);
            this.labelControl1.TabIndex = 1;
            this.labelControl1.Text = "Start Time:";
            // 
            // dateEditE
            // 
            this.dateEditE.Value = System.DateTime.Now;
            this.dateEditE.Location = new System.Drawing.Point(297, 12);
            this.dateEditE.Name = "dateEditE";
            this.dateEditE.Size = new System.Drawing.Size(120, 20);
            this.dateEditE.TabIndex = 0;
            // 
            // dateEditS
            // 
            this.dateEditS.Value = System.DateTime.Now;
            this.dateEditS.Location = new System.Drawing.Point(88, 12);
            this.dateEditS.Name = "dateEditS";
            this.dateEditS.Size = new System.Drawing.Size(120, 20);
            this.dateEditS.TabIndex = 0;
            // 
                        // 
            // chartAlarm
            // 
            this.chartAlarm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(237)))));
            this.chartAlarm.Location = new System.Drawing.Point(685, 53);
            this.chartAlarm.Name = "chartAlarm";
            this.chartAlarm.Size = new System.Drawing.Size(670, 298);
            this.chartAlarm.TabIndex = 31;
            // 
                        // 
            // gridControl
            // 
            this.gridControl.AllowUserToAddRows = false;
            this.gridControl.AllowUserToDeleteRows = false;
            this.gridControl.AllowUserToResizeRows = false;
            this.gridControl.AutoGenerateColumns = true;
            this.gridControl.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridControl.BackgroundColor = System.Drawing.SystemColors.Window;
            this.gridControl.ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.gridControl.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.gridControl.Location = new System.Drawing.Point(9, 355);
            this.gridControl.MultiSelect = false;
            this.gridControl.Name = "gridControl";
            this.gridControl.ReadOnly = true;
            this.gridControl.RowHeadersVisible = false;
            this.gridControl.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridControl.Size = new System.Drawing.Size(1346, 248);
            this.gridControl.TabIndex = 32;
            // 
                        // 
            // chartDown
            // 
            this.chartDown.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(237)))));
            this.chartDown.Location = new System.Drawing.Point(9, 53);
            this.chartDown.Name = "chartDown";
            this.chartDown.Size = new System.Drawing.Size(670, 298);
            this.chartDown.TabIndex = 33;
            // 
                        // 
            // gridControlDT
            // 
            this.gridControlDT.AllowUserToAddRows = false;
            this.gridControlDT.AllowUserToDeleteRows = false;
            this.gridControlDT.AllowUserToResizeRows = false;
            this.gridControlDT.AutoGenerateColumns = true;
            this.gridControlDT.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridControlDT.BackgroundColor = System.Drawing.SystemColors.Window;
            this.gridControlDT.ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.gridControlDT.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.gridControlDT.Location = new System.Drawing.Point(12, 103);
            this.gridControlDT.MultiSelect = false;
            this.gridControlDT.Name = "gridControlDT";
            this.gridControlDT.ReadOnly = true;
            this.gridControlDT.RowHeadersVisible = false;
            this.gridControlDT.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridControlDT.Size = new System.Drawing.Size(319, 236);
            this.gridControlDT.TabIndex = 38;
            // 
            // AlarmForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1364, 606);
            this.Controls.Add(this.gridControlDT);
            this.Controls.Add(this.chartDown);
            this.Controls.Add(this.gridControl);
            this.Controls.Add(this.chartAlarm);
            this.Controls.Add(this.panel1);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "AlarmForm";
            this.Text = "AlarmForm";
            this.Load += new System.EventHandler(this.AlarmForm_Load);
            this.Shown += new System.EventHandler(this.AlarmForm_Shown);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label labelControl3;
        private System.Windows.Forms.Label labelControl1;
        private System.Windows.Forms.DateTimePicker dateEditE;
        private System.Windows.Forms.DateTimePicker dateEditS;
        private Cowain_Charts.CowainChart chartAlarm;
        private System.Windows.Forms.DataGridView gridControl;
        private Cowain_Charts.CowainChart chartDown;
        private System.Windows.Forms.DataGridView gridControlDT;
    }
}