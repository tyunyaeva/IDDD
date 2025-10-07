using DocumentFormat.OpenXml.Spreadsheet;

namespace iD
{
    public partial class MonthOperatorFilterForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Text = "Выберите месяц и оператора";
            this.Width = 300;
            this.Height = 300;
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Label для месяца
            var lblMonth = new Label { Text = "Месяц:", Location = new Point(10, 20), Width = 100 };

            // ComboBox для месяца
            cmbMonth = new ComboBox { Location = new Point(10, 45), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbMonth.Items.AddRange(System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.MonthNames.Take(12).ToArray());
            cmbMonth.SelectedIndex = DateTime.Now.Month - 1;

            // Label для года
            var lblYear = new Label { Text = "Год:", Location = new Point(10, 80), Width = 100 };

            // NumericUpDown для года
            nudYear = new NumericUpDown { Location = new Point(10, 105), Width = 200, Minimum = 2020, Maximum = DateTime.Now.Year + 1, Value = DateTime.Now.Year };

            // Label для оператора
            var lblOperator = new Label { Text = "Оператор:", Location = new Point(10, 140), Width = 100 };

            // ComboBox для оператора
            cmbOperator = new ComboBox { Location = new Point(10, 165), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbOperator.Items.Add("Все операторы");
            foreach (var op in operatorNames.Values.OrderBy(x => x))
                cmbOperator.Items.Add(op);
            cmbOperator.SelectedIndex = 0;

            // Кнопки
            btnOk = new Button { Text = "OK", Location = new Point(10, 220), Width = 80, Height = 30 };
            btnOk.Click += (s, e) => { DialogResult = DialogResult.OK; Close(); };

            btnCancel = new Button { Text = "Отмена", Location = new Point(100, 220), Width = 80, Height = 30 };
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

           
            Controls.Add(lblMonth);
            Controls.Add(cmbMonth);
            Controls.Add(lblYear);
            Controls.Add(nudYear);
            Controls.Add(lblOperator);
            Controls.Add(cmbOperator);
            Controls.Add(btnOk);
            Controls.Add(btnCancel);
            Controls.Add(btnExportFilter);
        }

       

        private void ExportFilterToExcel()
        {
            try
            {
                using (var sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Excel (*.xlsx)|*.xlsx";
                    sfd.FileName = $"Filter_Settings_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                    if (sfd.ShowDialog() != DialogResult.OK) return;

                    using (var wb = new ClosedXML.Excel.XLWorkbook())
                    {
                        var ws = wb.Worksheets.Add("Настройки фильтра");

                        // Заголовки
                        ws.Cell(1, 1).Value = "Настройки фильтра";
                        ws.Cell(1, 1).Style.Font.Bold = true;
                        ws.Cell(1, 1).Style.Font.FontSize = 14;

                        ws.Cell(3, 1).Value = "Месяц";
                        ws.Cell(3, 2).Value = cmbMonth.SelectedItem?.ToString();
                        ws.Cell(4, 1).Value = "Год";
                        ws.Cell(4, 2).Value = nudYear.Value.ToString();
                        ws.Cell(5, 1).Value = "Оператор";
                        ws.Cell(5, 2).Value = cmbOperator.SelectedItem?.ToString();

                        // Список всех операторов
                        ws.Cell(7, 1).Value = "Доступные операторы:";
                        ws.Cell(7, 1).Style.Font.Bold = true;

                        int row = 8;
                        foreach (var op in operatorNames.Values.OrderBy(x => x))
                        {
                            ws.Cell(row, 1).Value = op;
                            row++;
                        }

                        ws.Columns().AdjustToContents();
                        wb.SaveAs(sfd.FileName);
                    }

                    MessageBox.Show("Настройки фильтра успешно экспортированы!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте: {ex.Message}");
            }
        }

        #endregion
    }
}