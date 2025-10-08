using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClosedXML.Excel;

namespace Statistic
{
    public partial class FormChats : Form
    {
        // fio -> дата -> (answered, unanswered)
        private readonly Dictionary<string, Dictionary<DateTime, (int answered, int unanswered)>> results =
            new Dictionary<string, Dictionary<DateTime, (int, int)>>(StringComparer.OrdinalIgnoreCase);

        private readonly List<DateTime> loadedDates = new List<DateTime>();
        private readonly string[] filePaths;

        public FormChats(string[] filePaths)
        {
            InitializeComponent();
            this.filePaths = filePaths;

            InitGrid();

            if (filePaths != null && filePaths.Length > 0)
                LoadFiles(filePaths);
        }

        // --- Добавить в начало класса FormChats (после объявления полей) ---
        private readonly List<string> allowedFios = new List<string>
                {
                    "Архипов Максим",
                    "Половинкин Никита",
                    "Харасев Александр",
                    "Соколов Виктор",
                    "Денисов Андрей",
                    "Мусатов Дмитрий",
                    "Раков Арсений",
                    "Синицын Максим",
                    "Чижиков Иван",
                    "Калякин Дмитрий",
                    "Гаврилов Максим",
                    "Гвоздюк Артем",
                    "Кринкин Сергей",
                    "Вардугин Владимир",
                    "Поддубный Евгений",
                    "Близнецов Андрей",
                    "Бикмаев Ильдар",
                    "Каримов Роман",
                    "Турушкин Евгений",
                    "Богомолов Владимир",
                    "Барчуков Александр",
                    "Царев Дмитрий",
                    "Попов Александр",
                    "Кузин Евгений",
                    "Гребенюк Алексей",
                    "Рейхерт Дмитрий",
                    "Каширский Олег",
                    "Рудометкин Иван",
                    "Загребин Григорий",
                    "Злобин Семен"
                };

        // --- Вторая группа (должна идти в конце отчёта) ---
        private readonly List<string> secondGroup = new List<string>
                {
                    "Попов Александр",
                    "Гаврилов Максим",
                    "Гвоздюк Артем",
                    "Денисов Андрей",
                    "Мусатов Дмитрий",
                    "Раков Арсений"
                };

        private void SaveResult(string fio, DateTime date, int answered, int unanswered)
        {
            if (!results.ContainsKey(fio))
                results[fio] = new Dictionary<DateTime, (int answered, int unanswered)>();

            if (!results[fio].ContainsKey(date))
                results[fio][date] = (0, 0);

            var current = results[fio][date];
            results[fio][date] = (current.answered + answered, current.unanswered + unanswered);
        }

        private void LoadFiles(IEnumerable<string> filePaths)
        {
            results.Clear();
            loadedDates.Clear();

            foreach (var path in filePaths)
            {
                DateTime? date = ExtractDateFromFileName(Path.GetFileNameWithoutExtension(path));
                if (!date.HasValue) continue;

                if (!loadedDates.Contains(date.Value))
                    loadedDates.Add(date.Value);

                string ext = Path.GetExtension(path).ToLower();

                if (ext == ".xlsx" || ext == ".xls")
                {
                    using (var wb = new XLWorkbook(path))
                    {
                        var ws = wb.Worksheet(1);
                        foreach (var row in ws.RowsUsed().Skip(1))
                        {
                            string fio = row.Cell(1).GetString().Trim();
                            fio = Regex.Replace(fio, @"\s+", " "); // убираем лишние пробелы

                            int answered = row.Cell(3).GetValue<int>();
                            int unanswered = row.Cell(4).GetValue<int>();

                            SaveResult(fio, date.Value, answered, unanswered);
                        }
                    }
                }
                else if (ext == ".csv")
                {
                    var lines = File.ReadAllLines(path);
                    foreach (var line in lines.Skip(1))
                    {
                        var parts = line.Split(';');
                        if (parts.Length < 4) continue;

                        string fio = parts[0].Trim();
                        fio = Regex.Replace(fio, @"\s+", " ");

                        int answered = int.TryParse(parts[2], out var a) ? a : 0;
                        int unanswered = int.TryParse(parts[3], out var u) ? u : 0;

                        SaveResult(fio, date.Value, answered, unanswered);
                    }
                }
            }

            loadedDates.Sort();
            RefreshGrid();
        }

        private DateTime? ExtractDateFromFileName(string fileName)
        {
            // ожидаем "22.09.2025" или "22_09_25"
            var match = Regex.Match(fileName, @"(\d{2}[._]\d{2}[._]\d{2,4})");
            if (match.Success)
            {
                string val = match.Groups[1].Value.Replace('_', '.');
                if (DateTime.TryParseExact(val,
                    new[] { "dd.MM.yyyy", "dd.MM.yy" },
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt))
                {
                    return dt;
                }
            }
            return null;
        }
        private void Back_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void InitGrid()
        {
            dgvChatsResults.Columns.Clear();
            dgvChatsResults.AutoGenerateColumns = false;
            dgvChatsResults.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colFio",
                HeaderText = "ФИО",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });
        }


        private void RefreshGrid()
        {
            dgvChatsResults.Columns.Clear();
            dgvChatsResults.Rows.Clear();

            // --- Колонки: ФИ + даты + Сумма ---
            dgvChatsResults.Columns.Add("ФИ", "ФИ");
            foreach (var d in loadedDates)
                dgvChatsResults.Columns.Add(d.ToString("dd.MM.yy"), d.ToString("dd.MM.yy"));
            dgvChatsResults.Columns.Add("Сумма", "Сумма");

            // --- Получение ФИ в формате Фамилия + Имя ---
            string GetDisplayFio(string fio)
            {
                fio = Regex.Replace(fio.Trim(), @"\s+", " ");
                var parts = fio.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length < 2) return fio;

                return parts[1] + " " + parts[0]; // Фамилия Имя
            }

            bool MatchesAllowed(string fio)
            {
                var fi = GetDisplayFio(fio);
                return allowedFios.Any(a =>
                    string.Equals(a.Replace("ё", "е"), fi.Replace("ё", "е"), StringComparison.OrdinalIgnoreCase));
            }

            // --- Фильтруем только разрешённые ФИ ---
            var filteredResults = results
                .Where(r => MatchesAllowed(r.Key))
                .ToDictionary(r => r.Key, r => r.Value, StringComparer.OrdinalIgnoreCase);

            // --- Разделение на группы ---
            var mainGroup = filteredResults
                .Where(r => !secondGroup.Contains(GetDisplayFio(r.Key), StringComparer.OrdinalIgnoreCase))
                .OrderBy(r => GetDisplayFio(r.Key).Split(' ')[0])
                .ToList();

            var endGroup = filteredResults
                .Where(r => secondGroup.Contains(GetDisplayFio(r.Key), StringComparer.OrdinalIgnoreCase))
                .OrderBy(r => GetDisplayFio(r.Key).Split(' ')[0])
                .ToList();

            // --- Добавление строк ---
            void AddGroupToGrid(IEnumerable<KeyValuePair<string, Dictionary<DateTime, (int answered, int unanswered)>>> group)
            {
                foreach (var entry in group)
                {
                    string fioDisplay = GetDisplayFio(entry.Key);
                    var dataByDate = entry.Value;

                    int sumAnswered = 0;
                    int sumUnanswered = 0;

                    var rowAnswered = new List<object> { fioDisplay };
                    var rowUnanswered = new List<object> { "" };

                    foreach (var date in loadedDates)
                    {
                        int answered = 0, unanswered = 0;
                        if (dataByDate.TryGetValue(date, out var data))
                        {
                            answered = data.answered;
                            unanswered = data.unanswered;
                        }

                        rowAnswered.Add(answered);
                        rowUnanswered.Add(unanswered);

                        sumAnswered += answered;
                        sumUnanswered += unanswered;
                    }

                    rowAnswered.Add(sumAnswered);
                    rowUnanswered.Add(sumUnanswered);

                    dgvChatsResults.Rows.Add(rowAnswered.ToArray());
                    dgvChatsResults.Rows.Add(rowUnanswered.ToArray());
                }
            }

            // --- Основная группа ---
            AddGroupToGrid(mainGroup);

            // --- Разделительная пустая строка ---
            if (mainGroup.Any() && endGroup.Any())
                dgvChatsResults.Rows.Add("", "", "", "", "");

            // --- Вторая группа ---
            AddGroupToGrid(endGroup);
        }


        // Экспорт
        private void EXp_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel Files|*.xlsx";
                sfd.FileName = "Отчет_по_чатам.xlsx";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    ExportToExcel(sfd.FileName);
                }
            }
        }

        private void ExportToExcel(string exportPath)
        {
            using (var wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add("Отчет по чатам");

                for (int col = 0; col < dgvChatsResults.Columns.Count; col++)
                {
                    ws.Cell(1, col + 1).Value = dgvChatsResults.Columns[col].HeaderText;
                    ws.Cell(1, col + 1).Style.Font.Bold = true;
                }

                for (int row = 0; row < dgvChatsResults.Rows.Count; row++)
                {
                    for (int col = 0; col < dgvChatsResults.Columns.Count; col++)
                    {
                        var cellValue = dgvChatsResults.Rows[row].Cells[col].Value;
                        ws.Cell(row + 2, col + 1).Value = cellValue?.ToString() ?? "";
                    }
                }

                ws.Columns().AdjustToContents();
                wb.SaveAs(exportPath);
            }

            MessageBox.Show("Файл успешно сохранён: " + exportPath, "Экспорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
