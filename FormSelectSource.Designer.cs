namespace Statistic
{
    partial class FormSelectSource
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Button btnCalls;
        private System.Windows.Forms.Button btnChats;
        private System.Windows.Forms.Button btnEmails;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            btnCalls = new Button();
            btnChats = new Button();
            btnEmails = new Button();
            button1 = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // btnCalls
            // 
            btnCalls.Location = new Point(50, 28);
            btnCalls.Size = new Size(200, 50);
            btnCalls.Text = "Звонки (Расширенные)";
            btnCalls.UseVisualStyleBackColor = true;
            btnCalls.Click += btnCalls_Click;
            // 
            // button1
            // 
            button1.Location = new Point(50, 95);
            button1.Size = new Size(200, 50);
            button1.Text = "Звонки (Статистика)";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(50, 166);
            button2.Size = new Size(200, 50);
            button2.Text = "Задачи";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // btnChats
            // 
            btnChats.Location = new Point(50, 233);
            btnChats.Size = new Size(200, 50);
            btnChats.Text = "Чаты";
            btnChats.UseVisualStyleBackColor = true;
            btnChats.Click += btnChats_Click;
            // 
            // btnEmails
            // 
            btnEmails.Location = new Point(50, 302);
            btnEmails.Size = new Size(200, 50);
            btnEmails.Text = "Письма";
            btnEmails.UseVisualStyleBackColor = true;
            btnEmails.Click += btnEmails_Click;
            // 
            // FormSelectSource
            // 
            ClientSize = new Size(300, 370);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(btnEmails);
            Controls.Add(btnChats);
            Controls.Add(btnCalls);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormSelectSource";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Выбор отчета";
            ResumeLayout(false);
        }
    }
}
