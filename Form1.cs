using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ClosedXML.Excel;
// DocumentFormat.OpenXml.Bibliography не используется, можно удалить
// using DocumentFormat.OpenXml.Bibliography;

namespace Statistic
{
    public partial class Form1 : Form
    {
        // --- ЖЕСТКО ЗАДАННОЕ РАСПИСАНИЕ ---
        public static readonly Dictionary<int, (TimeSpan start, TimeSpan end)> DefaultWorkHours = new Dictionary<int, (TimeSpan, TimeSpan)>
        {
              // Сар
            { 2580, (new TimeSpan(7, 0, 0), new TimeSpan(18, 0, 0)) }, // Архипов
            { 2512, (new TimeSpan(7, 0, 0), new TimeSpan(18, 0, 0)) }, // Половинкин
            { 2588, (new TimeSpan(7, 0, 0), new TimeSpan(18, 0, 0)) }, // Харасев
            { 1562, (new TimeSpan(7, 0, 0), new TimeSpan(18, 0, 0)) }, // Соколов
            // Астана
            { 21127, (new TimeSpan(6, 0, 0), new TimeSpan(17, 0, 0)) }, // Близнецов
            // Уфа
            { 21311, (new TimeSpan(6, 0, 0), new TimeSpan(17, 0, 0)) }, // Бикмаев
            // Казань
            { 20208, (new TimeSpan(8, 0, 0), new TimeSpan(19, 0, 0)) }, // Турушкин
            // МСК
            { 10141, (new TimeSpan(8, 0, 0), new TimeSpan(19, 0, 0)) }, // Богомолов
            { 10178, (new TimeSpan(8, 0, 0), new TimeSpan(19, 0, 0)) }, // Барчуков
            { 10320, (new TimeSpan(8, 0, 0), new TimeSpan(19, 0, 0)) }, // Царев
            // Воронеж
            { 22124, (new TimeSpan(8, 0, 0), new TimeSpan(19, 0, 0)) }, // Кузин
            // Красноярск
            { 1902, (new TimeSpan(4, 0, 0), new TimeSpan(13, 0, 0)) }, // Гребенюк
            // Новосибирск
            { 50308, (new TimeSpan(4, 0, 0), new TimeSpan(13, 0, 0)) }, // Рейхерт
            // Ростов
            { 41102, (new TimeSpan(8, 0, 0), new TimeSpan(19, 0, 0)) }, // Каширский
            { 41122, (new TimeSpan(8, 0, 0), new TimeSpan(19, 0, 0)) }, // Рудометкин
            // СПб
            { 30413, (new TimeSpan(8, 0, 0), new TimeSpan(19, 0, 0)) }, // Загребин
            { 30401, (new TimeSpan(8, 0, 0), new TimeSpan(19, 0, 0)) }, // Злобин
            // Сар (новые)
            { 1569, (new TimeSpan(7, 0, 0), new TimeSpan(18, 0, 0)) }, // Денисов
            { 2584, (new TimeSpan(7, 0, 0), new TimeSpan(18, 0, 0)) }, // Мусатов
            { 2566, (new TimeSpan(7, 0, 0), new TimeSpan(18, 0, 0)) }, // Раков
            { 2525, (new TimeSpan(7, 0, 0), new TimeSpan(18, 0, 0)) }, // Кринкин
            { 1502, (new TimeSpan(7, 0, 0), new TimeSpan(18, 0, 0)) }, // Синицын
            { 1566, (new TimeSpan(7, 0, 0), new TimeSpan(18, 0, 0)) }, // Чижиков
            { 2513, (new TimeSpan(7, 0, 0), new TimeSpan(18, 0, 0)) }, // Калякин
            { 2581, (new TimeSpan(7, 0, 0), new TimeSpan(18, 0, 0)) }, // Гаврилов
            { 2504, (new TimeSpan(7, 0, 0), new TimeSpan(18, 0, 0)) }, // Гвоздюк
            // МСК (новый)
            { 10260, (new TimeSpan(8, 0, 0), new TimeSpan(19, 0, 0)) }, // Попов
        };
        // -------------------------------
        // Статические словари
        public static readonly Dictionary<int, string> operatorNames = new Dictionary<int, string>
        {
             // Сар
                { 2580, "Архипов Максим Викторович" },
                { 2512, "Половинкин Никита Алексеевич" },
                { 2588, "Харасев Александр Ильич" },
                { 1562, "Соколов Виктор Сергеевич" },
                { 1569, "Денисов Андрей Алексеевич" },
                { 2584, "Мусатов Дмитрий Вячеславович" },
                { 2566, "Раков Арсений Вячеславович" },
                { 1502, "Синицын Максим Михайлович" },
                { 1566, "Чижиков Иван Николаевич" },
                { 2513, "Калякин Дмитрий Юрьевич" },
                { 2581, "Гаврилов Максим Юрьевич" },
                { 2504, "Гвоздюк Артем Александрович" },
                { 2525, "Кринкин Сергей Сергеевич" },
                { 1512, "Вардугин Владимир Владимирович" },
                // --- ИСПРАВЛЕНО: Добавлен отсутствующий ID 2589 ---
                { 2589, "Поддубный Евгений Вячеславович" },
                // --- КОНЕЦ ИСПРАВЛЕНИЯ ---
                // Астана
                { 21127, "Близнецов Андрей Владимирович" },
                // Уфа
                { 21311, "Бикмаев Ильдар Финатович" },
                { 21312, "Каримов Роман"},
                // Казань
                { 20208, "Турушкин Евгений Александрович" },
                // МСК
                { 10141, "Богомолов Владимир Юрьевич" },
                { 10178, "Барчуков Александр Сергеевич" },
                { 10320, "Царев Дмитрий Александрович" },
                { 10260, "Попов Александр Михайлович" },
                // Воронеж
                { 22124, "Кузин Евгений Алексеевич" },
                // Красноярск
                { 1902, "Гребенюк Алексей Сергеевич" },
                // Новосибирск
                { 50308, "Рейхерт Дмитрий Александрович" },
                // Ростов
                { 41102, "Каширский Олег Олегович" },
                { 41122, "Рудометкин Иван Викторович" },
                // СПб
                { 30413, "Загребин Григорий Владиславович" },
                { 30401, "Злобин Семен Олегович" },
        };
        private string selectedOperator = string.Empty;
        private int filterMonth;
        private int filterYear;
        private string lastLoadedCallsFilePath; // Сохраняем путь к файлу звонков
        private string lastLoadedMbkFilePath;   // --- ДОБАВЛЕНО: Сохраняем путь к файлу MBK ---
        private List<(string Date, string OperatorName, string Total, string Pause, string Online, string Task, string Invalid, string PercentOnline)> excludedDataCache = new List<(string, string, string, string, string, string, string, string)>();
        private List<EventRecord> rawRecords = new List<EventRecord>();
        // --- ДОБАВЛЕНО: Список для хранения записей MBK ---
        private List<MbkRecord> mbkRecords = new List<MbkRecord>();
        private FormDetails currentDetailsForm;

        public Form1()
        {
            InitializeComponent();
            InitializeEventHandlers();
        }

        // --- ИЗМЕНЕНО: Конструктор теперь принимает путь к файлу MBK ---
        public Form1(int month, int year, string selectedOperator, string callsFilePath, string mbkFilePath)
        {
            InitializeComponent();
            this.filterMonth = month;
            this.filterYear = year;
            this.selectedOperator = selectedOperator;
            this.lastLoadedCallsFilePath = callsFilePath;
            // --- ДОБАВЛЕНО: Сохраняем путь к файлу MBK ---
            this.lastLoadedMbkFilePath = mbkFilePath;
            InitializeEventHandlers();
            lblSelectedMonth.Text = $"Месяц: {CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(month)} {year}";
            lblSelectedOperator.Text = $"Оператор: {(string.IsNullOrWhiteSpace(selectedOperator) ? "Все операторы" : selectedOperator)}";
            // --- ИЗМЕНЕНО: Передаем путь к файлу MBK ---
            LoadAndProcessFile(callsFilePath, mbkFilePath, selectedOperator);
        }

        private void InitializeEventHandlers()
        {
            btnLoad.Click += BtnLoad_Click;
            btnResetFilters.Click += BtnResetFilters_Click;
            btnExport.Click += BtnExport_Click;
            dgvResults.CellDoubleClick += DgvResults_CellDoubleClick;
            dgvExcludedDays.CellDoubleClick += DgvExcludedDays_CellDoubleClick;

        }
        private void button22_Click(object sender, EventArgs e)
        {
            // просто переиспользуем существующую логику
            BtnExportDetailsAll_Click(sender, e);
        }
        private void BtnLoad_Click(object sender, EventArgs e) => OpenMonthOperatorFilterAndLoadData();
        private void BtnResetFilters_Click(object sender, EventArgs e) => OpenMonthOperatorFilterAndLoadData();
        private void OpenMonthOperatorFilterAndLoadData()
        {
            using (var picker = new MonthOperatorFilterForm(operatorNames))
            {
                if (picker.ShowDialog() != DialogResult.OK) return;

                filterMonth = picker.SelectedMonth != 0 ? picker.SelectedMonth : DateTime.Now.Month;
                filterYear = picker.SelectedYear != 0 ? picker.SelectedYear : DateTime.Now.Year;
                selectedOperator = picker.SelectedOperator ?? string.Empty;

                lblSelectedMonth.Text = $"Месяц: {CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(filterMonth)} {filterYear}";
                lblSelectedOperator.Text = $"Оператор: {(string.IsNullOrWhiteSpace(selectedOperator) ? "Все операторы" : selectedOperator)}";

                // --- Автоматическая загрузка файлов вместо диалога ---
                string basePath = @"E:\Для работы\iD"; // 📌 укажи свою папку

                string callsFile = Path.Combine(basePath, "Звонки.xlsx");
                string mbkFile = Path.Combine(basePath, "МВК.xlsx");

                if (!File.Exists(callsFile) || !File.Exists(mbkFile))
                {
                    MessageBox.Show(
                        $"Не найдены файлы:\n{callsFile}\n{mbkFile}",
                        "Ошибка загрузки",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    return;
                }

                lastLoadedCallsFilePath = callsFile;
                lastLoadedMbkFilePath = mbkFile;

                // Запускаем обработку
                LoadAndProcessFile(lastLoadedCallsFilePath, lastLoadedMbkFilePath, selectedOperator);
            }
        }


        // --- ИЗМЕНЕНО: Метод теперь принимает путь к файлу MBK ---
        private void LoadAndProcessFile(string callsFilePath, string mbkFilePath, string selectedOperator)
        {
            if (!File.Exists(callsFilePath))
            {
                MessageBox.Show("Файл звонков не найден: " + callsFilePath);
                return;
            }
            string tempCallsFile = Path.Combine(Path.GetTempPath(), "data_copy.xlsx");
            File.Copy(callsFilePath, tempCallsFile, true);
            var (loaded, skipped) = LoadExcel(tempCallsFile);
            rawRecords = loaded;
            if (skipped.Any())
                File.WriteAllLines("log.txt", skipped);

            // --- ДОБАВЛЕНО: Загрузка и обработка файла MBK ---
            if (!string.IsNullOrEmpty(mbkFilePath) && File.Exists(mbkFilePath))
            {
                string tempMbkFile = Path.Combine(Path.GetTempPath(), "mbk_copy.xlsx");
                File.Copy(mbkFilePath, tempMbkFile, true);
                mbkRecords = LoadMbkExcel(tempMbkFile); // Новый метод загрузки MBK
            }
            else
            {
                mbkRecords = new List<MbkRecord>(); // Очищаем, если файл не указан или не найден
                if (!string.IsNullOrEmpty(mbkFilePath))
                {
                    MessageBox.Show("Файл MBK не найден: " + mbkFilePath);
                }
            }
            ProcessData(selectedOperator);
            lblStatusTotal.Text = $"Всего строк: {rawRecords.Count + skipped.Count}";
            lblStatusOperators.Text = $"Кол-во операторов: {operatorNames.Count}";
        }

        private (List<EventRecord> records, List<string> skipped) LoadExcel(string path)
        {
            var list = new List<EventRecord>();
            var skipped = new List<string>();
            string[] formats = { "dd.MM.yyyy H:mm", "dd.MM.yyyy H:mm:ss", "dd.MM.yyyy HH:mm", "dd.MM.yyyy HH:mm:ss", "dd.MM.yyyy" };
            using (var wb = new XLWorkbook(path))
            {
                var ws = wb.Worksheet(1);
                var used = ws.RangeUsed();
                if (used == null) return (list, skipped);
                int rowIndex = used.FirstRowUsed().RowNumber() + 1;
                foreach (var row in used.RowsUsed().Skip(1))
                {
                    try
                    {
                        string sOp = row.Cell(1).GetValue<string>()?.Trim() ?? "";
                        string sStatus = row.Cell(2).GetValue<string>()?.Trim() ?? "";
                        string sDate = row.Cell(3).GetValue<string>()?.Trim() ?? "";
                        if (string.IsNullOrWhiteSpace(sOp) || string.IsNullOrWhiteSpace(sStatus) || string.IsNullOrWhiteSpace(sDate))
                        {
                            skipped.Add($"Строка {rowIndex}: пустое поле");
                            rowIndex++;
                            continue;
                        }
                        if (!int.TryParse(sOp, out int opId))
                        {
                            try { opId = Convert.ToInt32(row.Cell(1).GetValue<double>()); }
                            catch { skipped.Add($"Строка {rowIndex}: неверный оператор '{sOp}'"); rowIndex++; continue; }
                        }
                        if (!DateTime.TryParseExact(sDate, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime ts))
                        {
                            if (!DateTime.TryParse(sDate, out ts)) { skipped.Add($"Строка {rowIndex}: неверная дата '{sDate}'"); rowIndex++; continue; }
                        }
                        list.Add(new EventRecord { OperatorId = opId, Status = sStatus, Timestamp = ts });
                    }
                    catch (Exception ex) { skipped.Add($"Строка {rowIndex}: исключение {ex.Message}"); }
                    finally { rowIndex++; }
                }
            }
            return (list, skipped);
        }

        // --- ДОБАВЛЕНО: Новый метод для загрузки файла MBK ---
        private List<MbkRecord> LoadMbkExcel(string path)
        {
            var list = new List<MbkRecord>();
            try
            {
                using (var wb = new XLWorkbook(path))
                {
                    var ws = wb.Worksheet(1);
                    var used = ws.RangeUsed();
                    if (used == null) return list;
                    // Предполагаем, что формат даты в файле MBK такой же, как и в основном файле
                    string[] formats = { "dd.MM.yyyy H:mm", "dd.MM.yyyy H:mm:ss", "dd.MM.yyyy HH:mm", "dd.MM.yyyy HH:mm:ss" };
                    foreach (var row in used.RowsUsed().Skip(1)) // Пропускаем заголовок
                    {
                        try
                        {
                            // Предполагаем, что столбцы: ID, StartDate, StopDate, Label
                            string sId = row.Cell(1).GetValue<string>()?.Trim() ?? "";
                            string sStart = row.Cell(2).GetValue<string>()?.Trim() ?? "";
                            string sStop = row.Cell(3).GetValue<string>()?.Trim() ?? "";
                            string sLabel = row.Cell(4).GetValue<string>()?.Trim() ?? "";
                            if (string.IsNullOrWhiteSpace(sId) || string.IsNullOrWhiteSpace(sStart) || string.IsNullOrWhiteSpace(sStop))
                                continue;
                            if (!int.TryParse(sId, out int id))
                                continue;
                            if (!DateTime.TryParseExact(sStart, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startTs))
                                continue;
                            if (!DateTime.TryParseExact(sStop, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime stopTs))
                                continue;
                            list.Add(new MbkRecord { ID = id, StartDate = startTs, StopDate = stopTs, Label = sLabel });
                        }
                        catch (Exception ex)
                        {
                            // Пропускаем строки с ошибками парсинга
                            // Можно логировать, если нужно
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке файла MBK: {ex.Message}");
            }
            return list;
        }

        // --- ИСПРАВЛЕНО: Новый метод ProcessData ---
        private void ProcessData(string selectedOperator = "")
        {
            dgvResults.Rows.Clear();
            dgvExcludedDays.Rows.Clear(); // Очищаем новую таблицу
            dgvResults.Refresh();
            dgvExcludedDays.Refresh();
            // Очищаем кэш исключенных данных
            excludedDataCache.Clear();

            // --- Переменные для расчета среднего процента ---
            double totalPercentResults = 0.0; // Для dgvResults
            int countResults = 0;             // Для dgvResults
            double totalPercentExcluded = 0.0; // Для dgvExcludedDays
            int countExcluded = 0;            // Для dgvExcludedDays
                                              // -------------------------------------------------
            if (!rawRecords.Any()) return;

            DateTime startDate = new DateTime(filterYear, filterMonth, 1);
            DateTime endDate = new DateTime(filterYear, filterMonth, DateTime.DaysInMonth(filterYear, filterMonth));

            // --- ШАГ 1: Фильтрация rawRecords ---
            IEnumerable<EventRecord> filteredRawRecords = rawRecords;
            // Убираем условие if (useDateFilter), так как переменная не существует.
            // Всегда применяем фильтр по дате, основанному на filterMonth/filterYear.
            filteredRawRecords = filteredRawRecords.Where(r => r.Timestamp.Date >= startDate && r.Timestamp.Date <= endDate);
            string actualOperator = selectedOperator == "Все операторы" ? string.Empty : selectedOperator;
            if (!string.IsNullOrEmpty(actualOperator))

            {
                int selId = operatorNames.FirstOrDefault(kv => kv.Value == selectedOperator).Key;
                if (selId != 0)
                    filteredRawRecords = filteredRawRecords.Where(r => r.OperatorId == selId);
            }
            var filteredRawList = filteredRawRecords.ToList();

            // --- ШАГ 2: Фильтрация mbkRecords ---
            IEnumerable<MbkRecord> filteredMbkRecords = mbkRecords;
            if (mbkRecords.Any())
            {
                // Фильтр по месяцу и году
                filteredMbkRecords = filteredMbkRecords.Where(r =>
                    r.StartDate.Month == filterMonth && r.StartDate.Year == filterYear);
                // Фильтр по оператору (если выбран)
                if (!string.IsNullOrEmpty(selectedOperator))
                {
                    int selId = operatorNames.FirstOrDefault(kv => kv.Value == selectedOperator).Key;
                    if (selId != 0)
                    {
                        filteredMbkRecords = filteredMbkRecords.Where(r => r.ID == selId);
                    }
                }
            }
            var filteredMbkList = filteredMbkRecords.ToList();

            // --- ШАГ 3: Определение дней для исключения (daysToExclude) ---
            var daysToExclude = new HashSet<(DateTime Date, int OperatorId)>();
            if (filteredMbkList.Any())
            {
                foreach (var mbkRecord in filteredMbkList)
                {
                    DateTime currentDate = mbkRecord.StartDate.Date;
                    while (currentDate <= mbkRecord.StopDate.Date)
                    {
                        daysToExclude.Add((currentDate, mbkRecord.ID));
                        currentDate = currentDate.AddDays(1);
                    }
                }
            }

            // --- ШАГ 4: Разделение filteredRawRecords ---
            var recordsForResultsDays = new List<EventRecord>();
            var recordsForExcludedDays = new List<EventRecord>();

            // Группируем filteredRawList по оператору и дню для эффективности
            var groupedRawRecords = filteredRawList.GroupBy(r => new { r.OperatorId, Day = r.Timestamp.Date });

            foreach (var group in groupedRawRecords)
            {
                var exclusionKey = (group.Key.Day.Date, group.Key.OperatorId);
                if (daysToExclude.Contains(exclusionKey))
                {
                    // День и оператор попадают под исключение -> добавляем все записи группы в recordsForExcludedDays
                    recordsForExcludedDays.AddRange(group);
                }
                else
                {
                    // День и оператор НЕ попадают под исключение -> добавляем все записи группы в recordsForResultsDays
                    recordsForResultsDays.AddRange(group);
                }
            }

            // --- ШАГ 5: Расчет и заполнение dgvExcludedDays ---
            var processorForExcluded = new DataProcessor(
                recordsForExcludedDays, // Передаем только записи для исключенных дней
                operatorNames,
                DefaultWorkHours, // Передаем ЖЕСТКО ЗАДАННОЕ расписание
                false, // useDateFilter - не нужно, записи уже отфильтрованы
                DateTime.MinValue, // startDate - не используется
                DateTime.MaxValue, // endDate - не используется
                string.Empty // selectedOperator - не используется
            );
            var processedExcluded = processorForExcluded.ProcessForExcludedDays(); // Используем ProcessForExcludedDays

            if (processedExcluded != null)
            {
                foreach (var r in processedExcluded)
                {
                    dgvExcludedDays.Rows.Add(r.Date, r.OperatorName, r.Total, r.Pause, r.Online, r.Task, r.Invalid, r.PercentOnline);
                    // Суммируем для среднего по исключенным
                    if (double.TryParse(r.PercentOnline.Replace("%", "").Trim(), out double percent))
                    {
                        totalPercentExcluded += percent;
                        countExcluded++;
                    }
                    // Сохраняем в кэш (если нужно)
                    excludedDataCache.Add(r);
                }
            }

            // --- ШАГ 6: Расчет и заполнение dgvResults ---
            var processorForResults = new DataProcessor(
                recordsForResultsDays, // Передаем только записи для обычных дней
                operatorNames,
                DefaultWorkHours, // Передаем ЖЕСТКО ЗАДАННОЕ расписание
                false, // useDateFilter - не нужно, записи уже отфильтрованы
                DateTime.MinValue, // startDate - не используется
                DateTime.MaxValue, // endDate - не используется
                string.Empty // selectedOperator - не используется
            );
            var processedResults = processorForResults.ProcessForResults(); // Используем ProcessForResults

            if (processedResults != null)
            {
                foreach (var r in processedResults)
                {
                    dgvResults.Rows.Add(r.Date, r.OperatorName, r.Total, r.Pause, r.Online, r.Task, r.Invalid, r.PercentOnline);
                    // Суммируем для среднего по основным результатам
                    if (double.TryParse(r.PercentOnline.Replace("%", "").Trim(), out double percent))
                    {
                        totalPercentResults += percent;
                        countResults++;
                    }
                }
            }


            lblStatusFiltered.Text = $"Отфильтровано: {dgvResults.Rows.Count}";
            dgvResults.Refresh();
            dgvExcludedDays.Refresh(); // Обновляем новую таблицу

            // --- Обновляем отображение среднего процента для dgvResults ---
            if (countResults > 0)
            {
                double averagePercentResults = totalPercentResults / countResults;
                lblAveragePercent.Text = $"Средний % онлайн за период: {averagePercentResults:F2}%";
            }
            else
            {
                lblAveragePercent.Text = "Средний % онлайн за период: --%";
            }
            // ------------------------------------------------------------

            // --- ДОБАВЛЕНО: Расчет и отображение среднего процента для dgvExcludedDays ---
            if (countExcluded > 0)
            {
                double averagePercentExcluded = totalPercentExcluded / countExcluded;
                // Предполагается, что lblAveragePercentExcluded существует на tabPage3
                lblAveragePercentExcluded.Text = $"Средний % онлайн за период: {averagePercentExcluded:F2}%";
            }
            else
            {
                lblAveragePercentExcluded.Text = "Средний % онлайн за период: --%";
            }
            // ----------------------------------------------------------------------------

            // --- Заполняем DgvMBK (логика остается прежней) ---
            DgvMBK.Rows.Clear();
            DgvMBK.Refresh();

            if (mbkRecords.Any())
            {
                IEnumerable<MbkRecord> mbkFiltered = mbkRecords;
                // Фильтр по месяцу
                mbkFiltered = mbkFiltered.Where(r => r.StartDate.Month == filterMonth && r.StartDate.Year == filterYear);
                // Фильтр по оператору (из UI)
                if (!string.IsNullOrEmpty(selectedOperator))
                {
                    int selId = operatorNames.FirstOrDefault(kv => kv.Value == selectedOperator).Key;
                    if (selId != 0)
                    {
                        mbkFiltered = mbkFiltered.Where(r => r.ID == selId);
                    }
                }

                foreach (var r in mbkFiltered.OrderBy(r => r.StartDate))
                {
                    string operatorDisplay = operatorNames.GetValueOrDefault(r.ID, r.ID.ToString());
                    DgvMBK.Rows.Add(
                        operatorDisplay,
                        r.StartDate.ToString(@"dd.MM.yyyy HH:mm"),
                        r.StopDate.ToString(@"dd.MM.yyyy HH:mm"),
                        r.Label
                    );
                }
            }
            DgvMBK.Refresh();

            // ------------------------

            // --- Синхронизация меток между вкладками ---
            string monthYearText = $"{CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(filterMonth)} {filterYear}";
            lblSelectedMonth.Text = $"Месяц: {monthYearText}";
            lblSelectedMonthMBK.Text = $"Месяц: {monthYearText}";
            lblSelectedMonthMBK2.Text = $"Месяц: {monthYearText}";
            string operatorText = string.IsNullOrWhiteSpace(selectedOperator) ? "Все" : selectedOperator;
            lblSelectedOperator.Text = $"Оператор: {operatorText}";
            lblSelectedOperatorMBK.Text = $"Оператор: {operatorText}";
            lblSelectedOperatorMBK2.Text = $"Оператор: {operatorText}";

            // --------------------------------------------------------------------
        }

        private void DgvResults_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvResults.Rows[e.RowIndex];
            if (!DateTime.TryParseExact(row.Cells[0].Value.ToString(), "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime day))
                return;
            string opName = row.Cells[1].Value.ToString();
            int opId = operatorNames.FirstOrDefault(kv => kv.Value == opName).Key;
            if (opId == 0 && int.TryParse(opName, out int parsed)) opId = parsed;
            if (opId == 0) return;

            var events = rawRecords
                .Where(r => r.OperatorId == opId && r.Timestamp.Date == day.Date)
                .OrderBy(r => r.Timestamp)
                .ToList();

            if (!events.Any()) return;

            var form = new FormDetails(
                operatorNames.GetValueOrDefault(opId, opId.ToString()),
                day,
                events,
                operatorNames,
                DefaultWorkHours // Передаем ЖЕСТКО ЗАДАННОЕ расписание
            );
            if (form.ShowDialog() == DialogResult.OK)
            {
                RefreshData();
            }
        }

        private void DgvExcludedDays_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Логика аналогична DgvResults_CellDoubleClick, но использует ВСЕ события дня, без фильтрации по рабочему окну или 9 часам
            if (e.RowIndex < 0) return;
            var row = dgvExcludedDays.Rows[e.RowIndex];
            // Проверяем и парсим дату (предполагается, что она в 0-й колонке)
            if (!DateTime.TryParseExact(row.Cells[0].Value.ToString(), "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime day))
                return;
            // Получаем имя оператора (предполагается, что оно во 2-й колонке)
            string opName = row.Cells[1].Value.ToString();
            // Находим ID оператора по имени
            int opId = operatorNames.FirstOrDefault(kv => kv.Value == opName).Key;
            if (opId == 0 && int.TryParse(opName, out int parsed)) opId = parsed; // На случай, если в ячейке ID, а не имя
            if (opId == 0) return; // Не удалось определить оператора

            // Фильтруем ВСЕ исходные записи rawRecords для конкретного оператора и дня
            var events = rawRecords
                .Where(r => r.OperatorId == opId && r.Timestamp.Date == day.Date)
                .OrderBy(r => r.Timestamp)
                .ToList();

            if (!events.Any()) return; // Нет данных для отображения

            // Создаем и показываем форму деталей
            // Передаем ВСЕ события, без фильтрации по рабочему окну
            currentDetailsForm = new FormDetails(
                operatorNames.GetValueOrDefault(opId, opId.ToString()), // Имя или ID оператора для заголовка
                day, // Дата
                events, // ВСЕ отфилильтрованные записи для дня
                operatorNames, // Словарь имен операторов
                DefaultWorkHours // Жестко заданное расписание (может использоваться в FormDetails для других целей)
            );
            // Открываем форму. Если нажата OK (например, после обновления данных), обновляем основную форму
            if (currentDetailsForm.ShowDialog() == DialogResult.OK)
            {
                RefreshData(); // Перезагружаем данные в Form1
            }
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (dgvResults.Rows.Count == 0) { MessageBox.Show("Нет данных для экспорта"); return; }
            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel (*.xlsx)|*.xlsx";
                sfd.FileName = "Report_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";
                if (sfd.ShowDialog() != DialogResult.OK) return;
                using (var wb = new XLWorkbook())
                {
                    var ws = wb.Worksheets.Add("Результаты");
                    for (int c = 0; c < dgvResults.Columns.Count; c++)
                    {
                        ws.Cell(1, c + 1).Value = dgvResults.Columns[c].HeaderText;
                        ws.Cell(1, c + 1).Style.Font.Bold = true;
                    }
                    for (int r = 0; r < dgvResults.Rows.Count; r++)
                        for (int c = 0; c < dgvResults.Columns.Count; c++)
                            ws.Cell(r + 2, c + 1).Value = dgvResults.Rows[r].Cells[c].Value?.ToString();
                    ws.Columns().AdjustToContents();
                    wb.SaveAs(sfd.FileName);
                }
                MessageBox.Show("Успешно сохранено:" + sfd.FileName);
            }
        }

        public void RefreshData()
        {
            if (rawRecords.Any() && !string.IsNullOrEmpty(lastLoadedCallsFilePath) && !string.IsNullOrEmpty(lastLoadedMbkFilePath))
            {
                // --- ИЗМЕНЕНО: Передаем путь к файлу MBK ---
                LoadAndProcessFile(lastLoadedCallsFilePath, lastLoadedMbkFilePath, selectedOperator);
            }
        }

        private void Obnova_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                // Пересчитываем данные в Form1
                if (rawRecords.Any() && !string.IsNullOrEmpty(lastLoadedCallsFilePath) && !string.IsNullOrEmpty(lastLoadedMbkFilePath))
                {
                    // --- ИЗМЕНЕНО: Передаем путь к файлу MBK ---
                    LoadAndProcessFile(lastLoadedCallsFilePath, lastLoadedMbkFilePath, selectedOperator);
                }
                else
                {
                    MessageBox.Show("Нет загруженных данных для обновления.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void BtnExportDetailsAll_Click(object sender, EventArgs e)
        {
            if (dgvResults.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта деталей.", "Экспорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel Files|*.xlsx";
                sfd.FileName = $"Details_All_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    using (var wb = new ClosedXML.Excel.XLWorkbook())
                    {
                        // Пройдёмся по строкам dgvResults.
                        // Ожидаем, что в dgvResults в столбцах: 0 - Дата (dd.MM.yyyy), 1 - Оператор
                        var processedSheets = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                        foreach (DataGridViewRow row in dgvResults.Rows)
                        {
                            if (row.IsNewRow) continue;
                            var dateCell = row.Cells[0].Value?.ToString();
                            var opCell = row.Cells[1].Value?.ToString();
                            if (string.IsNullOrWhiteSpace(dateCell) || string.IsNullOrWhiteSpace(opCell)) continue;

                            if (!DateTime.TryParseExact(dateCell, "dd.MM.yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime day))
                                continue;

                            // Найдем ID оператора по имени
                            int opId = operatorNames.FirstOrDefault(kv => kv.Value == opCell).Key;
                            if (opId == 0 && int.TryParse(opCell, out int parsed)) opId = parsed;
                            if (opId == 0) continue;

                            // Собираем события из rawRecords для этого оператора и дня
                            var events = rawRecords
                                .Where(r => r.OperatorId == opId && r.Timestamp.Date == day.Date)
                                .OrderBy(r => r.Timestamp)
                                .ToList();

                            if (!events.Any()) continue;

                            // Имя листа: <Фамилия_Имя_YYYYMMdd> — ограничим длину имени листа до 31 символ
                            string opDisplay = operatorNames.GetValueOrDefault(opId, opId.ToString());
                            string sheetNameBase = $"{SanitizeSheetName(opDisplay)}_{day:yyyyMMdd}";
                            string sheetName = sheetNameBase;
                            int suffix = 1;
                            while (processedSheets.Contains(sheetName) || sheetName.Length > 31)
                            {
                                // укоротим базу, или добавим суффикс
                                string baseShort = sheetNameBase;
                                if (baseShort.Length > 25) baseShort = baseShort.Substring(0, 25);
                                sheetName = $"{baseShort}_{suffix}";
                                suffix++;
                            }
                            processedSheets.Add(sheetName);

                            var ws = wb.Worksheets.Add(sheetName);

                            // Заголовки, как в FormDetails.ExportDetailsToExcel
                            ws.Cell(1, 1).Value = "Оператор";
                            ws.Cell(1, 2).Value = opDisplay;
                            ws.Cell(2, 1).Value = "Дата";
                            ws.Cell(2, 2).Value = day.ToString("dd.MM.yyyy");
                            // Попытаемся восстановить рабочее окно из DefaultWorkHours
                            (TimeSpan start, TimeSpan end) workHours;
                            if (!DefaultWorkHours.TryGetValue(opId, out workHours))
                            {
                                workHours = (new TimeSpan(9, 0, 0), new TimeSpan(18, 0, 0));
                            }
                            ws.Cell(3, 1).Value = "Рабочее окно";
                            ws.Cell(3, 2).Value = $"{workHours.start:hh\\:mm} - {workHours.end:hh\\:mm}";

                            // Попробуем найти первую/последнюю запись и вывести их
                            var eventsInWindow = events.Where(ev =>
                                ev.Timestamp >= day.Date + workHours.start && ev.Timestamp <= day.Date + workHours.end).OrderBy(ev => ev.Timestamp).ToList();

                            if (eventsInWindow.Any())
                            {
                                ws.Cell(4, 1).Value = "Первая запись";
                                ws.Cell(4, 2).Value = $"{eventsInWindow.First().Timestamp:HH:mm:ss}, Статус: {eventsInWindow.First().Status}";
                                ws.Cell(5, 1).Value = "Последняя запись";
                                ws.Cell(5, 2).Value = $"{eventsInWindow.Last().Timestamp:HH:mm:ss}, Статус: {eventsInWindow.Last().Status}";
                            }
                            else
                            {
                                ws.Cell(4, 1).Value = "Первая запись";
                                ws.Cell(4, 2).Value = "—";
                                ws.Cell(5, 1).Value = "Последняя запись";
                                ws.Cell(5, 2).Value = "—";
                            }

                            // Таблица периодов (Status, С, По)
                            ws.Cell(7, 1).Value = "Статус";
                            ws.Cell(7, 2).Value = "С";
                            ws.Cell(7, 3).Value = "По";
                            ws.Range(7, 1, 7, 3).Style.Font.Bold = true;

                            // Используем ту же логику, что в FormDetails: рассчитаем периоды.
                            var periods = CalculatePeriodsForExport(events, day, workHours.start, workHours.end);

                            int rowIndex = 8;
                            foreach (var p in periods)
                            {
                                ws.Cell(rowIndex, 1).Value = p.Status;
                                ws.Cell(rowIndex, 2).Value = p.Start.ToString("HH:mm:ss");
                                ws.Cell(rowIndex, 3).Value = p.End.ToString("HH:mm:ss");
                                rowIndex++;
                            }

                            ws.Columns().AdjustToContents();
                        }

                        // Сохраняем книгу
                        wb.SaveAs(sfd.FileName);
                    }

                    MessageBox.Show("Детали успешно экспортированы.", "Экспорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private string SanitizeSheetName(string name)
        {
            // Удаляем недопустимые символы для имени листа
            var invalid = System.IO.Path.GetInvalidFileNameChars().Concat(new char[] { '[', ']', '*', '?', '/', '\\' }).ToArray();
            var clean = new string(name.Where(c => !invalid.Contains(c)).ToArray());
            if (string.IsNullOrWhiteSpace(clean)) clean = "Operator";
            // Ограничим длину — Excel ограничивает 31 символ
            if (clean.Length > 25) clean = clean.Substring(0, 25);
            return clean.Replace(" ", "_");
        }

        // Возвращает список похожих StatePeriod (Status, Start, End) — упрощённо повторяет логику FormDetails.CalculateGroupedPeriods
        private List<(string Status, DateTime Start, DateTime End)> CalculatePeriodsForExport(List<EventRecord> events, DateTime currentDate, TimeSpan workStartTs, TimeSpan workEndTs)
        {
            var result = new List<(string, DateTime, DateTime)>();
            DateTime workStart = currentDate.Date + workStartTs;
            DateTime workEnd = currentDate.Date + workEndTs;
            var list = events
                .Where(e => e.Timestamp >= workStart && e.Timestamp <= workEnd)
                .OrderBy(e => e.Timestamp)
                .ToList();

            if (!list.Any())
            {
                result.Add(("Нет статуса", workStart, workEnd));
                return result;
            }

            // Функция классификации (как в FormDetails)
            string Classify(string status)
            {
                var online = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Not in use", "Busy", "Ring+Inuse", "In use", "On Hold", "Ringing" };
                if (online.Contains(status)) return "Онлайн";
                if (status.Equals("PauseOn", StringComparison.OrdinalIgnoreCase)) return "На паузе";
                if (status.Equals("TaskOn", StringComparison.OrdinalIgnoreCase)) return "Задача";
                if (status.Equals("Invalid", StringComparison.OrdinalIgnoreCase) || status.Equals("Unavailable", StringComparison.OrdinalIgnoreCase)) return "Нерабочее";
                return null;
            }

            string currentStatus = Classify(list.First().Status) ?? "Нет статуса";
            DateTime currentStart = list.First().Timestamp < workStart ? workStart : list.First().Timestamp;

            for (int i = 1; i < list.Count; i++)
            {
                var ev = list[i];
                if (ev.Timestamp < workStart) continue;
                if (ev.Timestamp > workEnd) break;
                string newStatus = Classify(ev.Status);
                if (newStatus == null) continue;

                if (!string.Equals(newStatus, currentStatus, StringComparison.OrdinalIgnoreCase))
                {
                    DateTime segStart = currentStart < workStart ? workStart : currentStart;
                    DateTime segEnd = ev.Timestamp > workEnd ? workEnd : ev.Timestamp;
                    if (segEnd > segStart)
                        result.Add((currentStatus ?? "Нет статуса", segStart, segEnd));

                    currentStatus = newStatus;
                    currentStart = ev.Timestamp;
                }
            }

            DateTime lastSegStart = currentStart < workStart ? workStart : currentStart;
            DateTime lastSegEnd = workEnd;
            if (lastSegEnd > lastSegStart)
                result.Add((currentStatus ?? "Нет статуса", lastSegStart, lastSegEnd));

            return result;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Простой возврат к выбору отчёта — закрываем текущую форму.
            this.Close();
        }
        private void btnExportMBK_Click(object sender, EventArgs e)
        {
            if (DgvMBK.Rows.Count == 0) { MessageBox.Show("Нет данных для экспорта"); return; }
            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel (*.xlsx)|*.xlsx";
                sfd.FileName = "MBK_Report_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";
                if (sfd.ShowDialog() != DialogResult.OK) return;
                using (var wb = new XLWorkbook())
                {
                    var ws = wb.Worksheets.Add("МВК");
                    for (int c = 0; c < DgvMBK.Columns.Count; c++)
                    {
                        ws.Cell(1, c + 1).Value = DgvMBK.Columns[c].HeaderText;
                        ws.Cell(1, c + 1).Style.Font.Bold = true;
                    }
                    for (int r = 0; r < DgvMBK.Rows.Count; r++)
                        for (int c = 0; c < DgvMBK.Columns.Count; c++)
                            ws.Cell(r + 2, c + 1).Value = DgvMBK.Rows[r].Cells[c].Value?.ToString();
                    ws.Columns().AdjustToContents();
                    wb.SaveAs(sfd.FileName);
                }
                MessageBox.Show("Успешно сохранено:" + sfd.FileName);
            }
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {
        }

        private void lblAveragePercent_Click(object sender, EventArgs e)
        {
        }
        public static (List<EventRecord> records, List<string> skipped) LoadRawRecords(string path)
        {
            var list = new List<EventRecord>();
            var skipped = new List<string>();
            string[] formats = { "dd.MM.yyyy H:mm", "dd.MM.yyyy H:mm:ss", "dd.MM.yyyy HH:mm", "dd.MM.yyyy HH:mm:ss", "dd.MM.yyyy" };
            using (var wb = new XLWorkbook(path))
            {
                var ws = wb.Worksheet(1);
                var used = ws.RangeUsed();
                if (used == null) return (list, skipped);
                int rowIndex = used.FirstRowUsed().RowNumber() + 1;
                foreach (var row in used.RowsUsed().Skip(1))
                {
                    try
                    {
                        string sOp = row.Cell(1).GetValue<string>()?.Trim() ?? "";
                        string sStatus = row.Cell(2).GetValue<string>()?.Trim() ?? "";
                        string sDate = row.Cell(3).GetValue<string>()?.Trim() ?? "";
                        if (string.IsNullOrWhiteSpace(sOp) || string.IsNullOrWhiteSpace(sStatus) || string.IsNullOrWhiteSpace(sDate))
                        {
                            skipped.Add($"Строка {rowIndex}: пустое поле");
                            rowIndex++;
                            continue;
                        }
                        if (!int.TryParse(sOp, out int opId))
                        {
                            try { opId = Convert.ToInt32(row.Cell(1).GetValue<double>()); }
                            catch { skipped.Add($"Строка {rowIndex}: неверный оператор '{sOp}'"); rowIndex++; continue; }
                        }
                        if (!DateTime.TryParseExact(sDate, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime ts))
                        {
                            if (!DateTime.TryParse(sDate, out ts)) { skipped.Add($"Строка {rowIndex}: неверная дата '{sDate}'"); rowIndex++; continue; }
                        }
                        list.Add(new EventRecord { OperatorId = opId, Status = sStatus, Timestamp = ts });
                    }
                    catch (Exception ex) { skipped.Add($"Строка {rowIndex}: исключение {ex.Message}"); }
                    finally { rowIndex++; }
                }
            }
            return (list, skipped);
        }
    }

}

