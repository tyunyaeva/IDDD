using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Statistic
{
    public partial class MonthOperatorFilterForm : Form
    {
        private ComboBox cmbMonth;
        private NumericUpDown nudYear;
        private ComboBox cmbOperator;
        private Button btnOk;
        private Button btnCancel;
        private Dictionary<int, string> operatorNames;
        private Button btnExportFilter;

        public int SelectedMonth => cmbMonth.SelectedIndex + 1;
        public int SelectedYear => (int)nudYear.Value;
        public string SelectedOperator => cmbOperator.SelectedItem?.ToString();

        public MonthOperatorFilterForm(Dictionary<int, string> operatorNames)
        {
            this.operatorNames = operatorNames;
            InitializeComponent();
        }
    }
}
