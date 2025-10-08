using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.IO;
using System.Windows.Forms;

namespace Statistic
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetHighDpiMode(HighDpiMode.SystemAware);

            while (true)
            {
                using (var sourceForm = new FormSelectSource())
                {
                    if (sourceForm.ShowDialog() != DialogResult.OK)
                        break;

                    switch (sourceForm.SelectedReportType)
                    {
                        case ReportType.Calls:
                            HandleCallsReport();
                            break;
                        case ReportType.CallsStatistics:
                            HandleCallsStatisticsReport();
                            break;
                        case ReportType.Chats:
                            HandleChatsReport();
                            break;
                        case ReportType.Emails:
                            HandleEmailsReport();
                            break;
                        case ReportType.Tasks:
                            HandleTasksReport();
                            break;
                        default:
                            MessageBox.Show("Неизвестный тип отчёта", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            break;
                    }
                }
            }
        }

        private static void HandleCallsReport()
        {
            var filterForm = new MonthOperatorFilterForm(Form1.operatorNames);
            if (filterForm.ShowDialog() != DialogResult.OK) return;

            string basePath = @"E:\Для работы\iD";
            string callsFile = Path.Combine(basePath, "Звонки.xlsx");
            string mbkFile = Path.Combine(basePath, "МВК.xlsx");

            if (!File.Exists(callsFile) || !File.Exists(mbkFile))
            {
                MessageBox.Show($"Файлы не найдены:\n{callsFile}\n{mbkFile}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var form1 = new Form1(
                filterForm.SelectedMonth,
                filterForm.SelectedYear,
                filterForm.SelectedOperator,
                callsFile,
                mbkFile
            );
            form1.ShowDialog();
        }

        private static void HandleCallsStatisticsReport()
        {
            var filterForm = new MonthOperatorFilterForm(Form1.operatorNames);
            if (filterForm.ShowDialog() != DialogResult.OK) return;

            string basePath = @"E:\Для работы\iD";
            string callsFile = Path.Combine(basePath, "Звонки.xlsx");
            string mbkFile = Path.Combine(basePath, "МВК.xlsx");

            if (!File.Exists(callsFile) || !File.Exists(mbkFile))
            {
                MessageBox.Show($"Файлы не найдены:\n{callsFile}\n{mbkFile}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var form = new FormCallsStatistics(
                filterForm.SelectedMonth,
                filterForm.SelectedYear,
                filterForm.SelectedOperator,
                callsFile,
                mbkFile
            );
            form.ShowDialog();
        }

        private static void HandleChatsReport()
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "Excel and CSV files|*.xlsx;*.xls;*.csv|All files|*.*";
                ofd.Multiselect = true;
                ofd.Title = "Выберите файлы выгрузки чатов";
                if (ofd.ShowDialog() != DialogResult.OK) return;

                var form = new FormChats(ofd.FileNames);
                form.ShowDialog();
            }
        }

        private static void HandleEmailsReport()
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "Excel Files|*.xlsx;*.xls|All files|*.*";
                ofd.Title = "Выберите файл выгрузки писем";
                if (ofd.ShowDialog() != DialogResult.OK) return;

                var form = new FormEmails(ofd.FileName);
                form.ShowDialog();
            }
        }

        private static void HandleTasksReport()
        {
            var filterForm = new MonthOperatorFilterForm(Form1.operatorNames);
            if (filterForm.ShowDialog() != DialogResult.OK) return;

            string basePath = @"E:\Для работы\iD";
            string callsFile = Path.Combine(basePath, "Звонки.xlsx");

            if (!File.Exists(callsFile))
            {
                MessageBox.Show($"Файл не найден:\n{callsFile}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var form = new FormTasks(
                filterForm.SelectedMonth,
                filterForm.SelectedYear,
                callsFile,
                filterForm.SelectedOperator
            );

            form.ShowDialog();
        }
    }
}