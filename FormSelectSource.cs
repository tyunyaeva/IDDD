// FormSelectSource.cs
using System;
using System.Windows.Forms;

namespace iD
{
    public partial class FormSelectSource : Form
    {
        public ReportType SelectedReportType { get; private set; }

        public FormSelectSource()
        {
            InitializeComponent();
        }

        private void btnCalls_Click(object sender, EventArgs e)
        {
            SelectedReportType = ReportType.Calls;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void button1_Click(object sender, EventArgs e) // Звонки (Статистика)
        {
            SelectedReportType = ReportType.CallsStatistics;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void button2_Click(object sender, EventArgs e) // Задачи
        {
            SelectedReportType = ReportType.Tasks;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnChats_Click(object sender, EventArgs e)
        {
            SelectedReportType = ReportType.Chats;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnEmails_Click(object sender, EventArgs e)
        {
            SelectedReportType = ReportType.Emails;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}