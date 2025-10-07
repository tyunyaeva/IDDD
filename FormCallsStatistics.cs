using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ClosedXML.Excel;
using static iD.Program;

namespace iD
{
    public partial class FormCallsStatistics : Form
    {
        private readonly int month;
        private readonly int year;
        private readonly string selectedOperator;
        private readonly string callsFile;
        private readonly string mbkFile;

        public FormCallsStatistics(int month, int year, string selectedOperator,
                                   string callsFile, string mbkFile)
        {
            InitializeComponent();
            this.month = month;
            this.year = year;
            this.selectedOperator = selectedOperator;
            this.callsFile = callsFile;
            this.mbkFile = mbkFile;

            LoadData();
        }

        private void LoadData()
        {
            // 1. Загрузка всех записей
            var (rawRecords, _) = Form1.LoadRawRecords(callsFile);

            // 2. Загрузка МВК
            var mbkRecords = new List<MbkRecord>();
            if (!string.IsNullOrEmpty(mbkFile) && File.Exists(mbkFile))
                mbkRecords = LoadMbkExcel(mbkFile);

            // 3. Фильтрация по месяцу и оператору
            DateTime startDate = new DateTime(year, month, 1);
            DateTime endDate = new DateTime(year, month, DateTime.DaysInMonth(year, month));

            var filteredRaw = rawRecords
                .Where(r => r.Timestamp.Date >= startDate && r.Timestamp.Date <= endDate)
                .ToList();

            if (selectedOperator != "Все операторы" && !string.IsNullOrEmpty(selectedOperator))
            {
                int opId = Form1.operatorNames.FirstOrDefault(kv => kv.Value == selectedOperator).Key;
                if (opId != 0)
                    filteredRaw = filteredRaw.Where(r => r.OperatorId == opId).ToList();
            }

            // 4. Определяем дни для исключения (МВК)
            var daysToExclude = new HashSet<(DateTime Date, int OperatorId)>();
            foreach (var mbk in mbkRecords.Where(m => m.StartDate.Year == year && m.StartDate.Month == month))
            {
                DateTime cur = mbk.StartDate.Date;
                while (cur <= mbk.StopDate.Date)
                {
                    daysToExclude.Add((cur, mbk.ID));
                    cur = cur.AddDays(1);
                }
            }

            // 5. Отбираем только обычные дни (без МВК)
            var recordsForStats = new List<EventRecord>();
            var grouped = filteredRaw.GroupBy(r => new { r.OperatorId, r.Timestamp.Date });
            foreach (var g in grouped)
            {
                if (!daysToExclude.Contains((g.Key.Date, g.Key.OperatorId)))
                {
                    recordsForStats.AddRange(g);
                }
            }

            // 6. Обрабатываем ТОЛЬКО обычные дни
            var processor = new DataProcessor(
                recordsForStats,
                Form1.operatorNames,
                Form1.DefaultWorkHours,
                false,
                DateTime.MinValue,
                DateTime.MaxValue,
                ""
            );

            var results = processor.ProcessForResults(); // Это уже без МВК

            // 7. Агрегация: Средний % онлайн по каждому оператору (даже если нет данных)
                    var summary = Form1.operatorNames
            .Select(op => {
                var operatorResults = results.Where(r => r.OperatorName == op.Value).ToList();
                double avgPercent = 0.0;
                if (operatorResults.Count > 0)
                {
                    double totalPercent = operatorResults.Sum(x => ParsePercent(x.PercentOnline));
                    avgPercent = totalPercent / operatorResults.Count;
                }
                return new
                {
                    Operator = op.Value,
                    PercentOverall = $"{avgPercent:F2}%"
                };
            })
            .OrderBy(s => s.Operator) // сортируем по алфавиту ФИО
            .ToList();
            // 8. Заполнение DataGridView (только Оператор и % онлайн)
            dgvResults2.Rows.Clear();
            dgvResults2.Columns.Clear();
            dgvResults2.Columns.Add("Operator", "Оператор");
            dgvResults2.Columns.Add("PercentOverall", "% онлайн");

            foreach (var s in summary)
                dgvResults2.Rows.Add(s.Operator, s.PercentOverall);
        }

        private double ParsePercent(string percentStr)
        {
            if (string.IsNullOrWhiteSpace(percentStr)) return 0.0;
            // Убираем знак %, пробелы и приводим десятичный разделитель к точке
            string cleaned = percentStr.Replace("%", "").Trim().Replace(',', '.');
            if (double.TryParse(cleaned, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double p))
                return p;
            return 0.0;
        }


        private void btnCalls_Click(object sender, EventArgs e)
        {
           
            this.Close();
        }
        

        private List<MbkRecord> LoadMbkExcel(string path)
        {
            var list = new List<MbkRecord>();
            try
            {
                string[] formats = { "dd.MM.yyyy H:mm", "dd.MM.yyyy H:mm:ss", "dd.MM.yyyy HH:mm", "dd.MM.yyyy HH:mm:ss", "dd.MM.yyyy" };
                using (var wb = new XLWorkbook(path))
                {
                    var ws = wb.Worksheet(1);
                    var used = ws.RangeUsed();
                    if (used == null) return list;
                    foreach (var row in used.RowsUsed().Skip(1)) // предполагаем, что есть заголовок
                    {
                        try
                        {
                            string sId = row.Cell(1).GetValue<string>()?.Trim() ?? "";
                            string sStart = row.Cell(2).GetValue<string>()?.Trim() ?? "";
                            string sStop = row.Cell(3).GetValue<string>()?.Trim() ?? "";
                            string sLabel = row.Cell(4).GetValue<string>()?.Trim() ?? "";

                            if (string.IsNullOrWhiteSpace(sId) || string.IsNullOrWhiteSpace(sStart) || string.IsNullOrWhiteSpace(sStop))
                                continue;

                            if (!int.TryParse(sId, out int id))
                            {
                                if (!int.TryParse(row.Cell(1).GetValue<double>().ToString(CultureInfo.InvariantCulture), out id))
                                    continue;
                            }

                            if (!DateTime.TryParseExact(sStart, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startTs))
                            {
                                if (!DateTime.TryParse(sStart, out startTs)) continue;
                            }

                            if (!DateTime.TryParseExact(sStop, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime stopTs))
                            {
                                if (!DateTime.TryParse(sStop, out stopTs)) continue;
                            }

                            list.Add(new MbkRecord { ID = id, StartDate = startTs, StopDate = stopTs, Label = sLabel });
                        }
                        catch
                        {
                            // пропускаем строку с ошибкой
                        }
                    }
                }
            }
            catch
            {
                // Если не удалось открыть — возвращаем пустой список
            }
            return list;
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (dgvResults2.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта", "Экспорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel Files|*.xlsx";
                sfd.FileName = $"Звонки_Статистика_{month}_{year}.xlsx";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (var wb = new XLWorkbook())
                    {
                        var ws = wb.Worksheets.Add("Статистика");
                        ws.Cell(1, 1).Value = "ФИО";
                        ws.Cell(1, 2).Value = "% Онлайн (за месяц)";

                        int r = 2;
                        foreach (DataGridViewRow row in dgvResults2.Rows)
                        {
                            if (row.IsNewRow) continue;
                            ws.Cell(r, 1).Value = row.Cells[0].Value?.ToString() ?? "";
                            ws.Cell(r, 2).Value = row.Cells[1].Value?.ToString() ?? ""; // ← % онлайн
                            r++;
                        }

                        wb.SaveAs(sfd.FileName);
                    }

                    MessageBox.Show("Экспорт завершён", "Экспорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}