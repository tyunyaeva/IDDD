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
    public partial class FormDetails : Form
    {
        private readonly Dictionary<int, string> operatorNames;
        private readonly Dictionary<int, (TimeSpan start, TimeSpan end)> defaultWorkHours; // Жестко заданное расписание
        private DateTime currentDate;
        private string currentOperatorName;
        private List<EventRecord> filteredEvents;
        private List<EventRecord> rawRecords;

        // StatePeriod определен внутри этого файла
        public class StatePeriod
        {
            public string Status { get; }
            public DateTime Start { get; }
            public DateTime End { get; }
            public TimeSpan Duration { get; }

            public StatePeriod(string status, DateTime start, DateTime end, TimeSpan duration)
            {
                Status = status;
                Start = start;
                End = end;
                Duration = duration;
            }
        }

        public FormDetails(string operatorName, DateTime date, List<EventRecord> events,
                   Dictionary<int, string> operatorNames,
                   Dictionary<int, (TimeSpan start, TimeSpan end)> defaultWorkHours) // Принимаем расписание
        {
            this.operatorNames = operatorNames;
            this.defaultWorkHours = defaultWorkHours; // Сохраняем расписание
            this.currentDate = date;
            this.currentOperatorName = operatorName;
            this.rawRecords = events;
            InitializeComponent();
            InitializeData();
        }

        private void InitializeData()
        {
            // --- 1. Определяем рабочее окно из ЖЕСТКО ЗАДАННОГО расписания ---
            var workHours = defaultWorkHours.TryGetValue(
                operatorNames.FirstOrDefault(kv => kv.Value == currentOperatorName).Key,
                out var wh
            ) ? wh : (new TimeSpan(9, 0, 0), new TimeSpan(18, 0, 0));

            DateTime workStart = currentDate.Date + workHours.Item1;
            DateTime workEnd = currentDate.Date + workHours.Item2;

            // --- 2. Берём события по этому дню ---
            filteredEvents = rawRecords
                .Where(r => r.OperatorId == operatorNames.FirstOrDefault(kv => kv.Value == currentOperatorName).Key &&
                            r.Timestamp.Date == currentDate.Date)
                .Where(e => e.Timestamp >= workStart && e.Timestamp <= workEnd)
                .OrderBy(e => e.Timestamp)
                .ToList();

            // --- 3. Находим analysisStart/analysisEnd так же, как в DataProcessor ---
            DateTime analysisStart = workStart;
            DateTime analysisEnd = workEnd;
            EventRecord firstRelevant = null;

            if (filteredEvents.Any())
            {
                var startStatuses = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Not in use", "Busy", "Ring+Inuse", "In use", "On Hold", "TaskOn", "Ringing"             };

                firstRelevant = filteredEvents.FirstOrDefault(ev => startStatuses.Contains(ev.Status));
                if (firstRelevant != null)
                {
                    analysisStart = firstRelevant.Timestamp;
                    var nineHours = analysisStart.AddHours(9);
                    analysisEnd = nineHours < workEnd ? nineHours : workEnd;
                }
            }

            // --- 4. Выводим общие метки ---
            lblWorkWindow.Text = $"Рабочее окно: {workHours.Item1:hh\\:mm} - {workHours.Item2:hh\\:mm}";
            lblDate.Text = $"Дата: {currentDate:dd.MM.yyyy}";
            lblOperatorName.Text = $"Оператор: {currentOperatorName}";

            // --- 5. Считаем периоды ---
            var periods = CalculateGroupedPeriods(filteredEvents, analysisStart, analysisEnd);

            // --- 6. Выводим метки первой/последней записи анализа ---
            if (firstRelevant != null)
            {
                lblFirstOnLine.Text = $"Первая запись для анализа: {firstRelevant.Timestamp:HH:mm:ss}, Статус: {firstRelevant.Status}";
            }
            else
            {
                lblFirstOnLine.Text = "Первая запись для анализа: —";
            }

            if (periods.Any())
            {
                var lastPeriod = periods.Last();
                lblLastOnLine.Text = $"Последняя запись для анализа: {lastPeriod.End:HH:mm:ss}, Статус: {lastPeriod.Status}";
            }
            else
            {
                lblLastOnLine.Text = "Последняя запись для анализа: —";
            }

            // --- 7. Заполняем таблицу ---
            dgvDetails.Rows.Clear();
            foreach (var p in periods)
            {
                dgvDetails.Rows.Add(
                    p.Status,
                    p.Start.ToString("HH:mm:ss"),
                    p.End.ToString("HH:mm:ss")
                );
            }
        }



        public void RefreshData()
        {
            InitializeData();
        }

        private (EventRecord first, EventRecord last) GetFirstAndLastWorkEvents(List<EventRecord> events)
        {
            if (!events.Any()) return (null, null);

            var workingStatuses = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "Not in use", "Busy", "Ring+Inuse", "In use", "On Hold", "Ringing" // Добавлено "Ringing"
    };

            EventRecord firstWorkingEvent = null;
            EventRecord lastWorkingEvent = null;

            foreach (var ev in events)
            {
                if (workingStatuses.Contains(ev.Status))
                {
                    if (firstWorkingEvent == null) // Устанавливаем первую рабочую запись
                    {
                        firstWorkingEvent = ev;
                    }
                    lastWorkingEvent = ev; // Всегда обновляем последнюю рабочую запись
                }
            }

            return (firstWorkingEvent, lastWorkingEvent);
        }

        // Метод для группировки статусов и создания списка периодов
        private List<StatePeriod> CalculateGroupedPeriods(List<EventRecord> events, DateTime analysisStart, DateTime analysisEnd)
        {
            var periods = new List<StatePeriod>();
            if (analysisEnd <= analysisStart) return periods;

            if (!events.Any())
            {
                // Если событий нет — один "Нет статуса" на всё окно
                periods.Add(new StatePeriod("Нет статуса", analysisStart, analysisEnd, analysisEnd - analysisStart));
                return periods;
            }

            string currentStatus = ClassifyStatus(events.First().Status);
            DateTime currentStart = events.First().Timestamp < analysisStart ? analysisStart : events.First().Timestamp;

            for (int i = 1; i < events.Count; i++)
            {
                var ev = events[i];
                if (ev.Timestamp < analysisStart) continue;
                if (ev.Timestamp > analysisEnd) break;

                string newStatus = ClassifyStatus(ev.Status);
                if (newStatus == null) continue;

                if (!string.Equals(newStatus, currentStatus, StringComparison.OrdinalIgnoreCase))
                {
                    // обрезаем строго по analysisStart/analysisEnd
                    DateTime segStart = currentStart < analysisStart ? analysisStart : currentStart;
                    DateTime segEnd = ev.Timestamp > analysisEnd ? analysisEnd : ev.Timestamp;

                    if (segEnd > segStart)
                    {
                        periods.Add(new StatePeriod(
                            currentStatus ?? "Нет статуса",
                            segStart,
                            segEnd,
                            segEnd - segStart
                        ));
                    }

                    currentStatus = newStatus;
                    currentStart = ev.Timestamp;
                }
            }

            // Закрываем последний сегмент до analysisEnd
            DateTime lastSegStart = currentStart < analysisStart ? analysisStart : currentStart;
            DateTime lastSegEnd = analysisEnd;
            if (lastSegEnd > lastSegStart)
            {
                periods.Add(new StatePeriod(
                    currentStatus ?? "Нет статуса",
                    lastSegStart,
                    lastSegEnd,
                    lastSegEnd - lastSegStart
                ));
            }

            return periods;
        }



        // Метод для классификации статусов

        private string ClassifyStatus(string status)
        {
            var onlineStatuses = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "Not in use", "Busy", "Ring+Inuse", "In use", "On Hold", "Ringing"
    };

            if (onlineStatuses.Contains(status))
                return "Онлайн";

            if (status.Equals("PauseOn", StringComparison.OrdinalIgnoreCase))
                return "На паузе";

            if (status.Equals("TaskOn", StringComparison.OrdinalIgnoreCase))
                return "Задача";

            if (status.Equals("Invalid", StringComparison.OrdinalIgnoreCase) ||
                status.Equals("Unavailable", StringComparison.OrdinalIgnoreCase))
                return "Нерабочее";

            // paused, PauseOff, TaskOff, Pause и прочие — игнорируем
            return null;
        }
        private void BtnExportDetails_Click(object sender, EventArgs e)
        {
            ExportDetailsToExcel();
        }

        private void ExportDetailsToExcel()
        {
            try
            {
                using (var sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Excel (*.xlsx)|*.xlsx";
                    sfd.FileName = $"Details_{currentOperatorName}_{currentDate:yyyyMMdd}.xlsx";

                    if (sfd.ShowDialog() != DialogResult.OK) return;

                    using (var wb = new XLWorkbook())
                    {
                        var ws = wb.Worksheets.Add("Детали");

                        ws.Cell(1, 1).Value = "Оператор";
                        ws.Cell(1, 2).Value = lblOperatorName.Text;
                        ws.Cell(2, 1).Value = "Дата";
                        ws.Cell(2, 2).Value = lblDate.Text;
                        ws.Cell(3, 1).Value = "Рабочее окно";
                        ws.Cell(3, 2).Value = lblWorkWindow.Text;
                        ws.Cell(4, 1).Value = "Первая запись";
                        ws.Cell(4, 2).Value = lblFirstOnLine.Text;
                        ws.Cell(5, 1).Value = "Последняя запись";
                        ws.Cell(5, 2).Value = lblLastOnLine.Text;

                        ws.Cell(7, 1).Value = "Статус";
                        ws.Cell(7, 2).Value = "С";
                        ws.Cell(7, 3).Value = "По";
                        ws.Range(7, 1, 7, 3).Style.Font.Bold = true;

                        for (int i = 0; i < dgvDetails.Rows.Count; i++)
                        {
                            ws.Cell(8 + i, 1).Value = dgvDetails.Rows[i].Cells[0].Value?.ToString();
                            ws.Cell(8 + i, 2).Value = dgvDetails.Rows[i].Cells[1].Value?.ToString();
                            ws.Cell(8 + i, 3).Value = dgvDetails.Rows[i].Cells[2].Value?.ToString();
                        }

                        ws.Columns().AdjustToContents();
                        wb.SaveAs(sfd.FileName);
                    }

                    MessageBox.Show("Данные успешно экспортированы!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте: {ex.Message}");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
