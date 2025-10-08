namespace Statistic
{
    partial class FormChats
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvChatsResults;


        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvChatsResults = new DataGridView();
            EXp = new Button();
            Back = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvChatsResults).BeginInit();
            SuspendLayout();
            // 
            // dgvChatsResults
            // 
            dgvChatsResults.AllowUserToAddRows = false;
            dgvChatsResults.AllowUserToDeleteRows = false;
            dgvChatsResults.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvChatsResults.ColumnHeadersHeight = 29;
            dgvChatsResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvChatsResults.Location = new Point(12, 57);
            dgvChatsResults.Name = "dgvChatsResults";
            dgvChatsResults.ReadOnly = true;
            dgvChatsResults.RowHeadersWidth = 51;
            dgvChatsResults.Size = new Size(776, 381);
            dgvChatsResults.TabIndex = 0;
            // 
            // EXp
            // 
            EXp.Location = new Point(12, 12);
            EXp.Name = "EXp";
            EXp.Size = new Size(143, 29);
            EXp.TabIndex = 2;
            EXp.Text = "Выгрузить";
            EXp.UseVisualStyleBackColor = true;
            EXp.Click += EXp_Click;
            // 
            // Back
            // 
            Back.Location = new Point(645, 12);
            Back.Name = "Back";
            Back.Size = new Size(143, 29);
            Back.TabIndex = 3;
            Back.Text = "К выбору отчета";
            Back.UseVisualStyleBackColor = true;
            Back.Click += Back_Click;
            // 
            // FormChats
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Back);
            Controls.Add(EXp);
            Controls.Add(dgvChatsResults);
            Name = "FormChats";
            Text = "Отчёт по чатам";
            ((System.ComponentModel.ISupportInitialize)dgvChatsResults).EndInit();
            ResumeLayout(false);
        }

        private Button EXp;
        private Button Back;
    }
}