using System;
using System.Windows.Forms;

namespace iD
{
    public partial class FormEmails : Form
    {
        private readonly int selectedMonth;
        private readonly int selectedYear;
        private readonly string selectedOperator;
        private readonly string filePath;

        public FormEmails(string filePath)
        {
            InitializeComponent();
            this.filePath = filePath;

            LoadEmailsData();
        }

        private void LoadEmailsData()
        {
            // TODO: сюда вставь логику обработки Excel с письмами
            MessageBox.Show(
                $"Загружены письма\nФайл: {filePath}\nОператор: {selectedOperator}\nМесяц: {selectedMonth}.{selectedYear}",
                "FormEmails"
            );
        }
    }
}
