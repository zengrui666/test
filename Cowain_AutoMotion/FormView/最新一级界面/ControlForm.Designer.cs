namespace Cowain_Form.FormView
{
    partial class ControlForm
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
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.panel1 = new System.Windows.Forms.Panel();
            this.gridControl = new System.Windows.Forms.DataGridView();
            this.col使用 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLSL = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUSL = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStandard = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dockPanel1 = new System.Windows.Forms.Panel();
            this.gridControl_View = new System.Windows.Forms.DataGridView();
            this.gridColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.labelControl8 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl)).BeginInit();
            this.dockPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl_View)).BeginInit();
            this.SuspendLayout();
            //
            // splitContainer1
            //
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Panel1.Controls.Add(this.panel1);
            this.splitContainer1.Panel2.Controls.Add(this.dockPanel1);
            this.splitContainer1.Panel2MinSize = 320;
            this.splitContainer1.Size = new System.Drawing.Size(1364, 606);
            this.splitContainer1.SplitterDistance = 964;
            this.splitContainer1.TabIndex = 0;
            //
            // panel1
            //
            this.panel1.Controls.Add(this.gridControl);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(964, 606);
            this.panel1.TabIndex = 6;
            //
            // gridControl
            //
            this.gridControl.AllowUserToAddRows = false;
            this.gridControl.AllowUserToDeleteRows = false;
            this.gridControl.AllowUserToResizeRows = false;
            this.gridControl.AutoGenerateColumns = false;
            this.gridControl.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridControl.BackgroundColor = System.Drawing.SystemColors.Window;
            this.gridControl.ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.gridControl.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridControl.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridControl.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col使用,
            this.colName,
            this.colLSL,
            this.colUSL,
            this.colStandard});
            this.gridControl.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.gridControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl.Location = new System.Drawing.Point(0, 0);
            this.gridControl.MultiSelect = false;
            this.gridControl.Name = "gridControl";
            this.gridControl.ReadOnly = true;
            this.gridControl.RowHeadersVisible = false;
            this.gridControl.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridControl.Size = new System.Drawing.Size(964, 606);
            this.gridControl.TabIndex = 40;
            this.gridControl.DoubleClick += new System.EventHandler(this.gridView_DoubleClick);
            //
            // col使用
            //
            this.col使用.DataPropertyName = "Enable";
            this.col使用.HeaderText = "启用";
            this.col使用.Name = "col使用";
            this.col使用.Width = 173;
            //
            // colName
            //
            this.colName.DataPropertyName = "Key Name";
            this.colName.HeaderText = "Key Name";
            this.colName.Name = "colName";
            this.colName.Width = 198;
            //
            // colLSL
            //
            this.colLSL.DataPropertyName = "LSL";
            this.colLSL.HeaderText = "LSL";
            this.colLSL.Name = "colLSL";
            this.colLSL.Width = 190;
            //
            // colUSL
            //
            this.colUSL.DataPropertyName = "USL";
            this.colUSL.HeaderText = "USL";
            this.colUSL.Name = "colUSL";
            this.colUSL.Width = 185;
            //
            // colStandard
            //
            this.colStandard.DataPropertyName = "Standard";
            this.colStandard.HeaderText = "Standard";
            this.colStandard.Name = "colStandard";
            this.colStandard.Width = 216;
            //
            // dockPanel1
            //
            this.dockPanel1.Controls.Add(this.gridControl_View);
            this.dockPanel1.Controls.Add(this.btnSave);
            this.dockPanel1.Controls.Add(this.btnEdit);
            this.dockPanel1.Controls.Add(this.labelControl8);
            this.dockPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dockPanel1.Location = new System.Drawing.Point(0, 0);
            this.dockPanel1.Name = "dockPanel1";
            this.dockPanel1.Size = new System.Drawing.Size(396, 606);
            this.dockPanel1.TabIndex = 7;
            //
            // gridControl_View
            //
            this.gridControl_View.AllowUserToAddRows = false;
            this.gridControl_View.AllowUserToDeleteRows = false;
            this.gridControl_View.AllowUserToResizeRows = false;
            this.gridControl_View.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridControl_View.AutoGenerateColumns = false;
            this.gridControl_View.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridControl_View.BackgroundColor = System.Drawing.SystemColors.Window;
            this.gridControl_View.ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.gridControl_View.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridControl_View.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridControl_View.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.gridColumn1,
            this.gridColumn4,
            this.gridColumn2,
            this.gridColumn3});
            this.gridControl_View.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.gridControl_View.Location = new System.Drawing.Point(3, 52);
            this.gridControl_View.MultiSelect = false;
            this.gridControl_View.Name = "gridControl_View";
            this.gridControl_View.ReadOnly = true;
            this.gridControl_View.RowHeadersVisible = false;
            this.gridControl_View.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridControl_View.Size = new System.Drawing.Size(385, 460);
            this.gridControl_View.TabIndex = 44;
            //
            // gridColumn1
            //
            this.gridColumn1.DataPropertyName = "Key Name";
            this.gridColumn1.HeaderText = "Key Name";
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Width = 149;
            //
            // gridColumn4
            //
            this.gridColumn4.DataPropertyName = "LSL";
            this.gridColumn4.HeaderText = "LSL";
            this.gridColumn4.Name = "gridColumn4";
            this.gridColumn4.Width = 110;
            //
            // gridColumn2
            //
            this.gridColumn2.DataPropertyName = "USL";
            this.gridColumn2.HeaderText = "USL";
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.Width = 125;
            //
            // gridColumn3
            //
            this.gridColumn3.DataPropertyName = "报错类型";
            this.gridColumn3.HeaderText = "报错类型";
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.Visible = false;
            //
            // btnSave
            //
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.Location = new System.Drawing.Point(288, 530);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 32);
            this.btnSave.TabIndex = 43;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnEdit
            //
            this.btnEdit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEdit.Location = new System.Drawing.Point(178, 530);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(75, 32);
            this.btnEdit.TabIndex = 42;
            this.btnEdit.Text = "Edit";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            //
            // labelControl8
            //
            this.labelControl8.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.labelControl8.AutoSize = true;
            this.labelControl8.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl8.Location = new System.Drawing.Point(143, 11);
            this.labelControl8.Name = "labelControl8";
            this.labelControl8.Size = new System.Drawing.Size(101, 24);
            this.labelControl8.TabIndex = 41;
            this.labelControl8.Text = "Spec Limits";
            //
            // ControlForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1364, 606);
            this.Controls.Add(this.splitContainer1);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ControlForm";
            this.Text = "ControlForm";
            this.Load += new System.EventHandler(this.ControlForm_Load);
            this.VisibleChanged += new System.EventHandler(this.ControlForm_VisibleChanged);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridControl)).EndInit();
            this.dockPanel1.ResumeLayout(false);
            this.dockPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl_View)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel dockPanel1;
        private System.Windows.Forms.DataGridView gridControl;
        private System.Windows.Forms.DataGridView gridControl_View;
        private System.Windows.Forms.DataGridViewCheckBoxColumn col使用;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLSL;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUSL;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStandard;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridColumn3;
        private System.Windows.Forms.Label labelControl8;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnEdit;
    }
}
