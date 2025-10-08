using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClosedXML.Excel;

namespace Statistic
{
    public partial class FormTasks : Form
    {
        private readonly int month;
        private readonly int year;
        private readonly string callsFile;
        private readonly string selectedOperator;

        public FormTasks(int month, int year, string callsFile, string selectedOperator = "")
        {
            InitializeComponent();
            this.month = month;
            this.year = year;
            this.callsFile = callsFile;
            this.selectedOperator = selectedOperator;

            LoadTaskSummary(); // Заполняем DataGridView при открытии формы
        }

        /// <summary>
        /// Загружает события и считает количество и суммарное время в статусе TaskOn для каждого оператора
        /// </summary>
        private void LoadTaskSummary()
        {
            var (rawRecords, _) = Form1.LoadRawRecords(callsFile);

            DateTime startDate = new DateTime(year, month, 1);
            DateTime endDate = new DateTime(year, month, DateTime.DaysInMonth(year, month));

            var filtered = rawRecords
                .Where(r => r.Timestamp.Date >= startDate && r.Timestamp.Date <= endDate);

            if (!string.IsNullOrEmpty(selectedOperator))
            {
                int selId = Form1.operatorNames.FirstOrDefault(kv => kv.Value == selectedOperator).Key;
                if (selId != 0)
                    filtered = filtered.Where(r => r.OperatorId == selId);
            }

            var taskSummary = new Dictionary<string, (int Count, TimeSpan Duration)>();

            foreach (var group in filtered.GroupBy(r => r.OperatorId))
            {
                string opName = Form1.operatorNames.GetValueOrDefault(group.Key, group.Key.ToString());
                int taskCount = 0;
                TimeSpan taskTotal = TimeSpan.Zero;

                var events = group.OrderBy(r => r.Timestamp).ToList();
                for (int i = 0; i < events.Count; i++)
                {
                    if (events[i].Status.Equals("TaskOn", StringComparison.OrdinalIgnoreCase))
                    {
                        DateTime start = events[i].Timestamp;
                        DateTime end = (i + 1 < events.Count) ? events[i + 1].Timestamp : start.Date.AddDays(1).AddSeconds(-1);
                        taskTotal += end - start;
                        taskCount++;
                    }
                }

                if (taskCount > 0)
                    taskSummary[opName] = (taskCount, taskTotal);
            }

            dgvTasks.Rows.Clear();
            dgvTasks.Columns.Clear();
            dgvTasks.Columns.Add("Operator", "Оператор");
            dgvTasks.Columns.Add("Count", "Количество TaskOn");
            dgvTasks.Columns.Add("Duration", "Общее время в TaskOn");

            foreach (var kv in taskSummary.OrderBy(kv => kv.Key))
            {
                dgvTasks.Rows.Add(
                    kv.Key,
                    kv.Value.Count,
                    $"{(int)kv.Value.Duration.TotalHours:D2}:{kv.Value.Duration.Minutes:D2}:{kv.Value.Duration.Seconds:D2}"
                );
            }
        }

        /// <summary>
        /// Экспорт DataGridView в Excel
        /// </summary>
        private void btnExport_Click(object sender, EventArgs e)
        {
            if (dgvTasks.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта", "Экспорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel Files|*.xlsx";
                sfd.FileName = $"Task_Statistics_{month}_{year}.xlsx";

                if (sfd.ShowDialog() != DialogResult.OK) return;

                using (var wb = new XLWorkbook())
                {
                    var ws = wb.Worksheets.Add("TaskOn");
                    ws.Cell(1, 1).Value = "Оператор";
                    ws.Cell(1, 2).Value = "Количество TaskOn";
                    ws.Cell(1, 3).Value = "Время в TaskOn";

                    int r = 2;
                    foreach (DataGridViewRow row in dgvTasks.Rows)
                    {
                        if (row.IsNewRow) continue;
                        ws.Cell(r, 1).Value = row.Cells[0].Value?.ToString();
                        ws.Cell(r, 2).Value = row.Cells[1].Value?.ToString();
                        ws.Cell(r, 3).Value = row.Cells[2].Value?.ToString();
                        r++;
                    }

                    ws.Columns().AdjustToContents();
                    wb.SaveAs(sfd.FileName);
                }

                MessageBox.Show("Экспорт завершён", "Экспорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        /// <summary>
        /// Закрыть форму
        /// </summary>
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
