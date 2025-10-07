using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;

namespace iD
{
    partial class FormDetails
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
            lblOperatorName = new Label();
            lblDate = new Label();
            lblWorkWindow = new Label();
            lblFirstOnLine = new Label();
            lblLastOnLine = new Label();
            dgvDetails = new DataGridView();
            btnClose = new Button();
            btnExportDetails = new Button();
            colStatus = new DataGridViewTextBoxColumn();
            colStart = new DataGridViewTextBoxColumn();
            colEnd = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvDetails).BeginInit();
            SuspendLayout();
            // 
            // lblOperatorName
            // 
            lblOperatorName.AutoSize = true;
            lblOperatorName.Location = new Point(16, 14);
            lblOperatorName.Margin = new Padding(4, 0, 4, 0);
            lblOperatorName.Name = "lblOperatorName";
            lblOperatorName.Size = new Size(100, 20);
            lblOperatorName.TabIndex = 0;
            lblOperatorName.Text = "Оператор: —";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(16, 45);
            lblDate.Margin = new Padding(4, 0, 4, 0);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(63, 20);
            lblDate.TabIndex = 1;
            lblDate.Text = "Дата: —";
            // 
            // lblWorkWindow
            // 
            lblWorkWindow.AutoSize = true;
            lblWorkWindow.Location = new Point(16, 75);
            lblWorkWindow.Margin = new Padding(4, 0, 4, 0);
            lblWorkWindow.Name = "lblWorkWindow";
            lblWorkWindow.Size = new Size(127, 20);
            lblWorkWindow.TabIndex = 2;
            lblWorkWindow.Text = "Рабочее окно: —";
            // 
            // lblFirstOnLine
            // 
            lblFirstOnLine.AutoSize = true;
            lblFirstOnLine.Location = new Point(16, 106);
            lblFirstOnLine.Margin = new Padding(4, 0, 4, 0);
            lblFirstOnLine.Name = "lblFirstOnLine";
            lblFirstOnLine.Size = new Size(135, 20);
            lblFirstOnLine.TabIndex = 3;
            lblFirstOnLine.Text = "Первая запись: —";
            // 
            // lblLastOnLine
            // 
            lblLastOnLine.AutoSize = true;
            lblLastOnLine.Location = new Point(16, 137);
            lblLastOnLine.Margin = new Padding(4, 0, 4, 0);
            lblLastOnLine.Name = "lblLastOnLine";
            lblLastOnLine.Size = new Size(159, 20);
            lblLastOnLine.TabIndex = 4;
            lblLastOnLine.Text = "Последняя запись: —";
            // 
            // dgvDetails
            // 
            dgvDetails.AllowUserToAddRows = false;
            dgvDetails.AllowUserToDeleteRows = false;
            dgvDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetails.Columns.AddRange(new DataGridViewColumn[] { colStatus, colStart, colEnd });
            dgvDetails.Location = new Point(13, 162);
            dgvDetails.Margin = new Padding(4, 5, 4, 5);
            dgvDetails.Name = "dgvDetails";
            dgvDetails.ReadOnly = true;
            dgvDetails.RowHeadersWidth = 51;
            dgvDetails.Size = new Size(490, 345);
            dgvDetails.TabIndex = 5;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(370, 517);
            btnClose.Margin = new Padding(4, 5, 4, 5);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(133, 46);
            btnClose.TabIndex = 6;
            btnClose.Text = "Закрыть";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // btnExportDetails
            // 
            btnExportDetails.Location = new Point(10, 517);
            btnExportDetails.Margin = new Padding(4, 5, 4, 5);
            btnExportDetails.Name = "btnExportDetails";
            btnExportDetails.Size = new Size(133, 46);
            btnExportDetails.TabIndex = 7;
            btnExportDetails.Text = "Экспорт";
            btnExportDetails.UseVisualStyleBackColor = true;
            btnExportDetails.Click += BtnExportDetails_Click;
            // 
            // colStatus
            // 
            colStatus.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colStatus.HeaderText = "Статус";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // colStart
            // 
            colStart.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colStart.HeaderText = "С";
            colStart.MinimumWidth = 6;
            colStart.Name = "colStart";
            colStart.ReadOnly = true;
            // 
            // colEnd
            // 
            colEnd.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colEnd.HeaderText = "По";
            colEnd.MinimumWidth = 6;
            colEnd.Name = "colEnd";
            colEnd.ReadOnly = true;
            // 
            // FormDetails
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(516, 577);
            Controls.Add(btnExportDetails);
            Controls.Add(btnClose);
            Controls.Add(dgvDetails);
            Controls.Add(lblLastOnLine);
            Controls.Add(lblFirstOnLine);
            Controls.Add(lblWorkWindow);
            Controls.Add(lblDate);
            Controls.Add(lblOperatorName);
            Margin = new Padding(4, 5, 4, 5);
            Name = "FormDetails";
            Text = "Детали по оператору";
            ((System.ComponentModel.ISupportInitialize)dgvDetails).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblOperatorName;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblWorkWindow;
        private System.Windows.Forms.Label lblFirstOnLine;
        private System.Windows.Forms.Label lblLastOnLine;
        private System.Windows.Forms.DataGridView dgvDetails;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnExportDetails;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colStart;
        private DataGridViewTextBoxColumn colEnd;
    }
}