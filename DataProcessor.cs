using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Statistic
{
    public class DataProcessor
    {
        private readonly List<EventRecord> records;
        private readonly Dictionary<int, string> operatorNames;
        private readonly Dictionary<int, (TimeSpan start, TimeSpan end)> defaultWorkHours;
        private readonly bool useDateFilter;
        private readonly DateTime startDate;
        private readonly DateTime endDate;
        private readonly string selectedOperator;

        public DataProcessor(List<EventRecord> records,
                             Dictionary<int, string> operatorNames,
                             Dictionary<int, (TimeSpan start, TimeSpan end)> defaultWorkHours,
                             bool useDateFilter,
                             DateTime startDate,
                             DateTime endDate,
                             string selectedOperator)
        {
            this.records = records;
            this.operatorNames = operatorNames;
            this.defaultWorkHours = defaultWorkHours ?? new Dictionary<int, (TimeSpan, TimeSpan)>();
            this.useDateFilter = useDateFilter;
            this.startDate = startDate;
            this.endDate = endDate;
            this.selectedOperator = selectedOperator;
        }

        // === Основной расчёт для dgvResults ===
        public List<(string Date, string OperatorName, string Total, string Pause, string Online, string Task, string Invalid, string PercentOnline)>
            ProcessForResults()
        {
            IEnumerable<EventRecord> filtered = records;
            if (useDateFilter)
                filtered = filtered.Where(r => r.Timestamp.Date >= startDate && r.Timestamp.Date <= endDate);
            if (!string.IsNullOrEmpty(selectedOperator))
            {
                int selId = operatorNames.FirstOrDefault(kv => kv.Value == selectedOperator).Key;
                if (selId != 0)
                    filtered = filtered.Where(r => r.OperatorId == selId);
            }

            var result = new List<(string, string, string, string, string, string, string, string)>();
            var groups = filtered.GroupBy(r => new { r.OperatorId, Day = r.Timestamp.Date })
                                 .OrderBy(g => g.Key.Day)
                                 .ThenBy(g => g.Key.OperatorId);

            foreach (var g in groups)
            {
                if (!g.Any()) continue;
                var list = g.OrderBy(x => x.Timestamp).ToList();

                // рабочее окно
                var workHours = defaultWorkHours.TryGetValue(g.Key.OperatorId, out var wh)
                    ? wh
                    : (new TimeSpan(9, 0, 0), new TimeSpan(18, 0, 0));

                DateTime workStart = g.Key.Day.Date + workHours.Item1;
                DateTime workEnd = g.Key.Day.Date + workHours.Item2;

                var eventsInWorkWindow = list
                    .Where(ev => ev.Timestamp >= workStart && ev.Timestamp <= workEnd)
                    .ToList();

                if (!eventsInWorkWindow.Any()) continue;

                // релевантный старт
                var startStatuses = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    "Not in use", "Busy", "Ring+Inuse", "In use", "On Hold", "Ringing", "TaskOn"
                };

                EventRecord firstRelevantEvent = eventsInWorkWindow
                    .FirstOrDefault(ev => startStatuses.Contains(ev.Status));
                if (firstRelevantEvent == null) continue;

                DateTime analysisStart = firstRelevantEvent.Timestamp;
                DateTime analysisEndBy9Hours = analysisStart.AddHours(9);
                DateTime analysisEnd = (analysisEndBy9Hours < workEnd) ? analysisEndBy9Hours : workEnd;

                var eventsInAnalysis = eventsInWorkWindow
                    .Where(ev => ev.Timestamp >= analysisStart && ev.Timestamp <= analysisEnd)
                    .OrderBy(ev => ev.Timestamp)
                    .ToList();

                if (!eventsInAnalysis.Any()) continue;

                // считаем длительности
                var durations = CalculateDurations(eventsInAnalysis, analysisStart, analysisEnd, out var periods);

                // "Всего"
                TimeSpan totalAnalysisTime = analysisEnd - analysisStart;

                // Пауза
                TimeSpan totalPauseRaw = durations.ContainsKey("PauseOn") ? durations["PauseOn"] : TimeSpan.Zero;
                TimeSpan finalPauseToShow;
                TimeSpan pauseDeductionFromTotal;

                if (totalPauseRaw.TotalHours >= 1)
                {
                    finalPauseToShow = totalPauseRaw - TimeSpan.FromHours(1);
                    pauseDeductionFromTotal = TimeSpan.FromHours(1);
                }
                else
                {
                    finalPauseToShow = TimeSpan.Zero;
                    pauseDeductionFromTotal = totalPauseRaw;
                }

                // Задачи
                TimeSpan totalTimeSpentOnTasks = durations.ContainsKey("TaskOn") ? durations["TaskOn"] : TimeSpan.Zero;

                // Итоговое "Всего"
                TimeSpan adjustedTotalWorkTime = totalAnalysisTime - pauseDeductionFromTotal - totalTimeSpentOnTasks;
                if (adjustedTotalWorkTime < TimeSpan.Zero) adjustedTotalWorkTime = TimeSpan.Zero;

                // Онлайн — только Online
                TimeSpan online = durations.ContainsKey("Online") ? durations["Online"] : TimeSpan.Zero;

                // Нерабочее
                TimeSpan invalid = TimeSpan.Zero;
                if (durations.ContainsKey("Invalid")) invalid += durations["Invalid"];
                if (durations.ContainsKey("Unavailable")) invalid += durations["Unavailable"];

                // % онлайн
                double percentOnline = adjustedTotalWorkTime.TotalSeconds > 0
                    ? (online.TotalSeconds / adjustedTotalWorkTime.TotalSeconds) * 100.0
                    : 0.0;

                string opName = operatorNames.ContainsKey(g.Key.OperatorId) ? operatorNames[g.Key.OperatorId] : g.Key.OperatorId.ToString();
                result.Add((
                    g.Key.Day.ToString("dd.MM.yyyy"),
                    opName,
                    adjustedTotalWorkTime.ToString(@"hh\:mm\:ss"),
                    finalPauseToShow.ToString(@"hh\:mm\:ss"),
                    online.ToString(@"hh\:mm\:ss"),
                    totalTimeSpentOnTasks.ToString(@"hh\:mm\:ss"),
                    invalid.ToString(@"hh\:mm\:ss"),
                    $"{percentOnline:F2}%"
                ));
            }
            return result;
        }

        // === Для dgvExcludedDays ===
        public List<(string Date, string OperatorName, string Total, string Pause, string Online, string Task, string Invalid, string PercentOnline)>
            ProcessForExcludedDays()
        {
            IEnumerable<EventRecord> filtered = records;
            if (useDateFilter)
                filtered = filtered.Where(r => r.Timestamp.Date >= startDate && r.Timestamp.Date <= endDate);
            if (!string.IsNullOrEmpty(selectedOperator))
            {
                int selId = operatorNames.FirstOrDefault(kv => kv.Value == selectedOperator).Key;
                if (selId != 0)
                    filtered = filtered.Where(r => r.OperatorId == selId);
            }

            var result = new List<(string, string, string, string, string, string, string, string)>();
            var groups = filtered.GroupBy(r => new { r.OperatorId, Day = r.Timestamp.Date })
                                 .OrderBy(g => g.Key.Day)
                                 .ThenBy(g => g.Key.OperatorId);

            foreach (var g in groups)
            {
                if (!g.Any()) continue;
                var list = g.OrderBy(x => x.Timestamp).ToList();

                var workHours = defaultWorkHours.TryGetValue(g.Key.OperatorId, out var wh)
                    ? wh
                    : (new TimeSpan(9, 0, 0), new TimeSpan(18, 0, 0));

                DateTime workStart = g.Key.Day.Date + workHours.Item1;
                DateTime workEnd = g.Key.Day.Date + workHours.Item2;

                var eventsInWorkWindow = list
                    .Where(ev => ev.Timestamp >= workStart && ev.Timestamp <= workEnd)
                    .OrderBy(ev => ev.Timestamp)
                    .ToList();

                if (!eventsInWorkWindow.Any()) continue;

                var durations = CalculateDurations(eventsInWorkWindow, workStart, workEnd, out var periods);

                TimeSpan totalWorkTime = workEnd - workStart;

                TimeSpan totalPauseRaw = durations.ContainsKey("PauseOn") ? durations["PauseOn"] : TimeSpan.Zero;
                TimeSpan finalPauseToShow;
                TimeSpan pauseDeductionFromTotal;

                if (totalPauseRaw.TotalHours >= 1)
                {
                    finalPauseToShow = totalPauseRaw - TimeSpan.FromHours(1);
                    pauseDeductionFromTotal = TimeSpan.FromHours(1);
                }
                else
                {
                    finalPauseToShow = TimeSpan.Zero;
                    pauseDeductionFromTotal = totalPauseRaw;
                }

                TimeSpan totalTimeSpentOnTasks = durations.ContainsKey("TaskOn") ? durations["TaskOn"] : TimeSpan.Zero;
                TimeSpan adjustedTotalWorkTime = totalWorkTime - pauseDeductionFromTotal - totalTimeSpentOnTasks;
                if (adjustedTotalWorkTime < TimeSpan.Zero) adjustedTotalWorkTime = TimeSpan.Zero;

                TimeSpan online = durations.ContainsKey("Online") ? durations["Online"] : TimeSpan.Zero;

                TimeSpan invalid = TimeSpan.Zero;
                if (durations.ContainsKey("Invalid")) invalid += durations["Invalid"];
                if (durations.ContainsKey("Unavailable")) invalid += durations["Unavailable"];

                double percentOnline = adjustedTotalWorkTime.TotalSeconds > 0
                    ? (online.TotalSeconds / adjustedTotalWorkTime.TotalSeconds) * 100.0
                    : 0.0;

                string opName = operatorNames.ContainsKey(g.Key.OperatorId) ? operatorNames[g.Key.OperatorId] : g.Key.OperatorId.ToString();

                result.Add((
                    g.Key.Day.ToString("dd.MM.yyyy"),
                    opName,
                    adjustedTotalWorkTime.ToString(@"hh\:mm\:ss"),
                    finalPauseToShow.ToString(@"hh\:mm\:ss"),
                    online.ToString(@"hh\:mm\:ss"),
                    totalTimeSpentOnTasks.ToString(@"hh\:mm\:ss"),
                    invalid.ToString(@"hh\:mm\:ss"),
                    $"{percentOnline:F2}%"
                ));
            }
            return result;
        }

        // === Расчёт длительностей ===
        private Dictionary<string, TimeSpan> CalculateDurations(
            List<EventRecord> events,
            DateTime analysisStart,
            DateTime analysisEnd,
            out List<FormDetails.StatePeriod> periods)
        {
            periods = new List<FormDetails.StatePeriod>();
            var durations = new Dictionary<string, TimeSpan>(StringComparer.OrdinalIgnoreCase);

            if (events == null || !events.Any() || analysisEnd <= analysisStart)
                return durations;

            var workStatuses = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            { "Not in use", "Busy", "Ring+Inuse", "In use", "On Hold", "Ringing" };

            var pauseStatuses = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "PauseOn" };
            var taskStatuses = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "TaskOn" };
            var invalidStatuses = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Invalid", "Unavailable" };
            var ignoredStatuses = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            { "Paused", "PauseOff", "TaskOff", "Pause", "paused" };

            void AddToDuration(string key, TimeSpan duration)
            {
                if (duration <= TimeSpan.Zero) return;
                if (!durations.ContainsKey(key)) durations[key] = TimeSpan.Zero;
                durations[key] += duration;
            }

            var evts = events
                .Where(e => !ignoredStatuses.Contains(e.Status))
                .OrderBy(e => e.Timestamp)
                .ToList();

            if (!evts.Any()) return durations;

            string currentType = null;
            DateTime cursorStart = analysisStart;

            if (evts.First().Timestamp > analysisStart)
            {
                currentType = "Online";
                cursorStart = analysisStart;
            }
            else
            {
                var st = evts.First().Status;
                if (workStatuses.Contains(st)) currentType = "Online";
                else if (pauseStatuses.Contains(st)) currentType = "PauseOn";
                else if (taskStatuses.Contains(st)) currentType = "TaskOn";
                else if (invalidStatuses.Contains(st)) currentType = "Invalid";
                else currentType = "Online";
                cursorStart = evts.First().Timestamp;
            }

            foreach (var ev in evts.Skip(1))
            {
                if (ev.Timestamp <= analysisStart) continue;
                if (ev.Timestamp > analysisEnd) break;

                string newType = null;
                if (workStatuses.Contains(ev.Status)) newType = "Online";
                else if (pauseStatuses.Contains(ev.Status)) newType = "PauseOn";
                else if (taskStatuses.Contains(ev.Status)) newType = "TaskOn";
                else if (invalidStatuses.Contains(ev.Status)) newType = "Invalid";

                if (newType == null) continue;

                DateTime segStart = cursorStart < analysisStart ? analysisStart : cursorStart;
                DateTime segEnd = ev.Timestamp > analysisEnd ? analysisEnd : ev.Timestamp;
                if (segEnd > segStart)
                {
                    var segDur = segEnd - segStart;
                    AddToDuration(currentType, segDur);
                    periods.Add(new FormDetails.StatePeriod(currentType, segStart, segEnd, segDur));
                }

                currentType = newType;
                cursorStart = ev.Timestamp;
            }

            DateTime lastSegStart = cursorStart < analysisStart ? analysisStart : cursorStart;
            DateTime lastSegEnd = analysisEnd;
            if (lastSegEnd > lastSegStart && currentType != null)
            {
                var dur = lastSegEnd - lastSegStart;
                AddToDuration(currentType, dur);
                periods.Add(new FormDetails.StatePeriod(currentType, lastSegStart, lastSegEnd, dur));
            }

            return durations;
        }
    }
}
