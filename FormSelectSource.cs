using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Statistic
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
