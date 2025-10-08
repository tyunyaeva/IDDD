namespace Statistic
{
    partial class FormCallsStatistics
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvResults2;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvResults2 = new DataGridView();
            btnExport = new Button();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvResults2).BeginInit();
            SuspendLayout();
            // 
            // dgvResults2
            // 
            dgvResults2.AllowUserToAddRows = false;
            dgvResults2.AllowUserToDeleteRows = false;
            dgvResults2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvResults2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResults2.Location = new Point(12, 93);
            dgvResults2.Name = "dgvResults2";
            dgvResults2.ReadOnly = true;
            dgvResults2.RowHeadersVisible = false;
            dgvResults2.RowHeadersWidth = 51;
            dgvResults2.Size = new Size(518, 300);
            dgvResults2.TabIndex = 0;
            // 
            // btnExport
            // 
            btnExport.Location = new Point(12, 26);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(120, 30);
            btnExport.TabIndex = 1;
            btnExport.Text = "Выгрузить";
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += btnExport_Click;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(356, 26);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(174, 30);
            btnClose.TabIndex = 2;
            btnClose.Text = "К выбору отчета";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // FormCallsStatistics
            // 
            ClientSize = new Size(542, 405);
            Controls.Add(btnClose);
            Controls.Add(btnExport);
            Controls.Add(dgvResults2);
            Name = "FormCallsStatistics";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Звонки — Статистика";
            ((System.ComponentModel.ISupportInitialize)dgvResults2).EndInit();
            ResumeLayout(false);

        }
    }
}