using static System.Net.Mime.MediaTypeNames;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Statistic
{
    
        partial class Form1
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
                components = new System.ComponentModel.Container();
                DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
                DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
                DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
                DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
                DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
                DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
                DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
                DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
                DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
                contextMenuStrip1 = new ContextMenuStrip(components);
                btnExport = new Button();
                btnLoad = new Button();
                lblSelectedOperator = new Label();
                dgvResults = new DataGridView();
                colDate = new DataGridViewTextBoxColumn();
                colOperator = new DataGridViewTextBoxColumn();
                colTotal = new DataGridViewTextBoxColumn();
                colPause = new DataGridViewTextBoxColumn();
                colOnline = new DataGridViewTextBoxColumn();
                colTask = new DataGridViewTextBoxColumn();
                colInvalid = new DataGridViewTextBoxColumn();
                colPercentOnline = new DataGridViewTextBoxColumn();
                btnResetFilters = new Button();
                lblSelectedMonth = new Label();
                label1 = new Label();
                Vezd = new TabControl();
                tabPage1 = new TabPage();
                button22 = new Button();
                button1 = new Button();
                lblAveragePercent = new Label();
                statusStrip = new StatusStrip();
                lblStatusTotal = new ToolStripStatusLabel();
                lblStatusFiltered = new ToolStripStatusLabel();
                lblStatusOperators = new ToolStripStatusLabel();
                tabPage2 = new TabPage();
                lblSelectedMonthMBK = new Label();
                lblSelectedOperatorMBK = new Label();
                MBKLA = new Label();
                btnExportMBK = new Button();
                DgvMBK = new DataGridView();
                ID_MBK = new DataGridViewTextBoxColumn();
                StartDateMBK = new DataGridViewTextBoxColumn();
                StopDateMBK = new DataGridViewTextBoxColumn();
                NAme = new DataGridViewTextBoxColumn();
                tabPage3 = new TabPage();
                lblSelectedMonthMBK2 = new Label();
                lblSelectedOperatorMBK2 = new Label();
                lblAveragePercentExcluded = new Label();
                dgvExcludedDays = new DataGridView();
                colExDate = new DataGridViewTextBoxColumn();
                colExOperator = new DataGridViewTextBoxColumn();
                colExTotal = new DataGridViewTextBoxColumn();
                colExPause = new DataGridViewTextBoxColumn();
                colExOnline = new DataGridViewTextBoxColumn();
                colExTask = new DataGridViewTextBoxColumn();
                colExInvalid = new DataGridViewTextBoxColumn();
                colExPercentOnline = new DataGridViewTextBoxColumn();
                btnExportDetailsAll = new Button();
                ((System.ComponentModel.ISupportInitialize)dgvResults).BeginInit();
                Vezd.SuspendLayout();
                tabPage1.SuspendLayout();
                statusStrip.SuspendLayout();
                tabPage2.SuspendLayout();
                ((System.ComponentModel.ISupportInitialize)DgvMBK).BeginInit();
                tabPage3.SuspendLayout();
                ((System.ComponentModel.ISupportInitialize)dgvExcludedDays).BeginInit();
                SuspendLayout();
                // 
                // contextMenuStrip1
                // 
                contextMenuStrip1.ImageScalingSize = new Size(20, 20);
                contextMenuStrip1.Name = "contextMenuStrip1";
                contextMenuStrip1.Size = new Size(61, 4);
                // 
                // btnExport
                // 
                btnExport.Location = new Point(444, 16);
                btnExport.Name = "btnExport";
                btnExport.Size = new Size(132, 39);
                btnExport.TabIndex = 4;
                btnExport.Text = "Экспорт CSV";
                btnExport.UseVisualStyleBackColor = true;
                // 
                // btnLoad
                // 
                btnLoad.Location = new Point(306, 16);
                btnLoad.Name = "btnLoad";
                btnLoad.Size = new Size(132, 39);
                btnLoad.TabIndex = 5;
                btnLoad.Text = "Загрузить файл";
                btnLoad.UseVisualStyleBackColor = true;
                // 
                // lblSelectedOperator
                // 
                lblSelectedOperator.AccessibleRole = AccessibleRole.ToolBar;
                lblSelectedOperator.AutoSize = true;
                lblSelectedOperator.Location = new Point(22, 92);
                lblSelectedOperator.Name = "lblSelectedOperator";
                lblSelectedOperator.Size = new Size(109, 20);
                lblSelectedOperator.TabIndex = 10;
                lblSelectedOperator.Text = "Оператор: Все";
                // 
                // dgvResults
                // 
                dgvResults.AllowUserToAddRows = false;
                dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dataGridViewCellStyle1.BackColor = SystemColors.Control;
                dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
                dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
                dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
                dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
                dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
                dgvResults.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
                dgvResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
                dgvResults.Columns.AddRange(new DataGridViewColumn[] { colDate, colOperator, colTotal, colPause, colOnline, colTask, colInvalid, colPercentOnline });
                dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dataGridViewCellStyle2.BackColor = SystemColors.Window;
                dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
                dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
                dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
                dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
                dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
                dgvResults.DefaultCellStyle = dataGridViewCellStyle2;
                dgvResults.Location = new Point(22, 126);
                dgvResults.Name = "dgvResults";
                dgvResults.ReadOnly = true;
                dgvResults.RowHeadersWidth = 51;
                dgvResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvResults.Size = new Size(883, 501);
                dgvResults.TabIndex = 13;
                // 
                // colDate
                // 
                colDate.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                colDate.HeaderText = "Дата";
                colDate.MinimumWidth = 6;
                colDate.Name = "colDate";
                colDate.ReadOnly = true;
                // 
                // colOperator
                // 
                colOperator.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                colOperator.HeaderText = "Оператор";
                colOperator.MinimumWidth = 6;
                colOperator.Name = "colOperator";
                colOperator.ReadOnly = true;
                // 
                // colTotal
                // 
                colTotal.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                colTotal.HeaderText = "Всего";
                colTotal.MinimumWidth = 6;
                colTotal.Name = "colTotal";
                colTotal.ReadOnly = true;
                // 
                // colPause
                // 
                colPause.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                colPause.HeaderText = "На паузе";
                colPause.MinimumWidth = 6;
                colPause.Name = "colPause";
                colPause.ReadOnly = true;
                // 
                // colOnline
                // 
                colOnline.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                colOnline.HeaderText = "Онлайн";
                colOnline.MinimumWidth = 6;
                colOnline.Name = "colOnline";
                colOnline.ReadOnly = true;
                // 
                // colTask
                // 
                colTask.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                colTask.HeaderText = "Задача";
                colTask.MinimumWidth = 6;
                colTask.Name = "colTask";
                colTask.ReadOnly = true;
                // 
                // colInvalid
                // 
                colInvalid.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                colInvalid.HeaderText = "Нерабочее";
                colInvalid.MinimumWidth = 6;
                colInvalid.Name = "colInvalid";
                colInvalid.ReadOnly = true;
                // 
                // colPercentOnline
                // 
                colPercentOnline.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                colPercentOnline.HeaderText = "% Онлайн";
                colPercentOnline.MinimumWidth = 6;
                colPercentOnline.Name = "colPercentOnline";
                colPercentOnline.ReadOnly = true;
                // 
                // btnResetFilters
                // 
                btnResetFilters.Location = new Point(306, 60);
                btnResetFilters.Name = "btnResetFilters";
                btnResetFilters.Size = new Size(132, 39);
                btnResetFilters.TabIndex = 18;
                btnResetFilters.Text = "Сброс фильтров";
                btnResetFilters.UseVisualStyleBackColor = true;
                // 
                // lblSelectedMonth
                // 
                lblSelectedMonth.AutoSize = true;
                lblSelectedMonth.Location = new Point(22, 60);
                lblSelectedMonth.Name = "lblSelectedMonth";
                lblSelectedMonth.Size = new Size(76, 20);
                lblSelectedMonth.TabIndex = 20;
                lblSelectedMonth.Text = "Месяц: —";
                // 
                // label1
                // 
                label1.AutoSize = true;
                label1.Font = new System.Drawing.Font("Segoe UI", 15F);
                label1.ForeColor = Color.Navy;
                label1.Location = new Point(22, 20);
                label1.Name = "label1";
                label1.Size = new Size(51, 35);
                label1.TabIndex = 22;
                label1.Text = "KPI";
                // 
                // Vezd
                // 
                Vezd.Controls.Add(tabPage1);
                Vezd.Controls.Add(tabPage2);
                Vezd.Controls.Add(tabPage3);
                Vezd.Location = new Point(0, 1);
                Vezd.Name = "Vezd";
                Vezd.SelectedIndex = 0;
                Vezd.Size = new Size(931, 716);
                Vezd.TabIndex = 23;
                // 
                // tabPage1
                // 
                tabPage1.Controls.Add(button22);
                tabPage1.Controls.Add(button1);
                tabPage1.Controls.Add(lblAveragePercent);
                tabPage1.Controls.Add(statusStrip);
                tabPage1.Controls.Add(dgvResults);
                tabPage1.Controls.Add(label1);
                tabPage1.Controls.Add(btnExport);
                tabPage1.Controls.Add(btnLoad);
                tabPage1.Controls.Add(lblSelectedMonth);
                tabPage1.Controls.Add(lblSelectedOperator);
                tabPage1.Controls.Add(btnResetFilters);
                tabPage1.Location = new Point(4, 29);
                tabPage1.Name = "tabPage1";
                tabPage1.Padding = new Padding(3);
                tabPage1.Size = new Size(923, 683);
                tabPage1.TabIndex = 0;
                tabPage1.Text = "Звонки";
                // 
                // button22
                // 
                button22.Location = new Point(444, 61);
                button22.Name = "button22";
                button22.Size = new Size(132, 39);
                button22.TabIndex = 26;
                button22.Text = "Экспорт деталей";
                button22.UseVisualStyleBackColor = true;
                button22.Click += button22_Click;
                // 
                // button1
                // 
                button1.Location = new Point(773, 81);
                button1.Name = "button1";
                button1.Size = new Size(132, 39);
                button1.TabIndex = 25;
                button1.Text = "К выбору отчета";
                button1.UseVisualStyleBackColor = true;
                button1.Click += button1_Click;
                // 
                // lblAveragePercent
                // 
                lblAveragePercent.AutoSize = true;
                lblAveragePercent.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, FontStyle.Bold | FontStyle.Italic);
                lblAveragePercent.Location = new Point(588, 23);
                lblAveragePercent.Name = "lblAveragePercent";
                lblAveragePercent.Size = new Size(300, 23);
                lblAveragePercent.TabIndex = 24;
                lblAveragePercent.Text = "\"Средний % онлайн за период: --%\"";
                lblAveragePercent.Click += lblAveragePercent_Click;
                // 
                // statusStrip
                // 
                statusStrip.ImageScalingSize = new Size(20, 20);
                statusStrip.Items.AddRange(new ToolStripItem[] { lblStatusTotal, lblStatusFiltered, lblStatusOperators });
                statusStrip.Location = new Point(3, 654);
                statusStrip.Name = "statusStrip";
                statusStrip.Size = new Size(917, 26);
                statusStrip.TabIndex = 23;
                statusStrip.Text = "statusStrip2";
                // 
                // lblStatusTotal
                // 
                lblStatusTotal.Name = "lblStatusTotal";
                lblStatusTotal.Size = new Size(90, 20);
                lblStatusTotal.Text = "Всего строк";
                // 
                // lblStatusFiltered
                // 
                lblStatusFiltered.Name = "lblStatusFiltered";
                lblStatusFiltered.Size = new Size(119, 20);
                lblStatusFiltered.Text = "Отфильтровано";
                // 
                // lblStatusOperators
                // 
                lblStatusOperators.Name = "lblStatusOperators";
                lblStatusOperators.Size = new Size(146, 20);
                lblStatusOperators.Text = "Кол-во операторов";
                // 
                // tabPage2
                // 
                tabPage2.BackColor = SystemColors.Control;
                tabPage2.Controls.Add(lblSelectedMonthMBK);
                tabPage2.Controls.Add(lblSelectedOperatorMBK);
                tabPage2.Controls.Add(MBKLA);
                tabPage2.Controls.Add(btnExportMBK);
                tabPage2.Controls.Add(DgvMBK);
                tabPage2.Location = new Point(4, 29);
                tabPage2.Name = "tabPage2";
                tabPage2.Padding = new Padding(3);
                tabPage2.Size = new Size(923, 683);
                tabPage2.TabIndex = 1;
                tabPage2.Text = "М/В/К";
                // 
                // lblSelectedMonthMBK
                // 
                lblSelectedMonthMBK.AutoSize = true;
                lblSelectedMonthMBK.Location = new Point(18, 76);
                lblSelectedMonthMBK.Name = "lblSelectedMonthMBK";
                lblSelectedMonthMBK.Size = new Size(76, 20);
                lblSelectedMonthMBK.TabIndex = 25;
                lblSelectedMonthMBK.Text = "Месяц: —";
                // 
                // lblSelectedOperatorMBK
                // 
                lblSelectedOperatorMBK.AccessibleRole = AccessibleRole.ToolBar;
                lblSelectedOperatorMBK.AutoSize = true;
                lblSelectedOperatorMBK.Location = new Point(18, 108);
                lblSelectedOperatorMBK.Name = "lblSelectedOperatorMBK";
                lblSelectedOperatorMBK.Size = new Size(109, 20);
                lblSelectedOperatorMBK.TabIndex = 24;
                lblSelectedOperatorMBK.Text = "Оператор: Все";
                // 
                // MBKLA
                // 
                MBKLA.AutoSize = true;
                MBKLA.Font = new System.Drawing.Font("Segoe UI", 15F);
                MBKLA.ForeColor = Color.Navy;
                MBKLA.Location = new Point(8, 15);
                MBKLA.Name = "MBKLA";
                MBKLA.Size = new Size(457, 35);
                MBKLA.TabIndex = 23;
                MBKLA.Text = "Мероприятия/Выезды/Командировки";
                // 
                // btnExportMBK
                // 
                btnExportMBK.Location = new Point(486, 11);
                btnExportMBK.Name = "btnExportMBK";
                btnExportMBK.Size = new Size(132, 39);
                btnExportMBK.TabIndex = 19;
                btnExportMBK.Text = "Экспорт CSV";
                btnExportMBK.UseVisualStyleBackColor = true;
                btnExportMBK.Click += btnExportMBK_Click;
                // 
                // DgvMBK
                // 
                DgvMBK.AllowUserToAddRows = false;
                DgvMBK.AllowUserToDeleteRows = false;
                dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dataGridViewCellStyle3.BackColor = SystemColors.Control;
                dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
                dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
                dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
                dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
                dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
                DgvMBK.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
                DgvMBK.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
                DgvMBK.Columns.AddRange(new DataGridViewColumn[] { ID_MBK, StartDateMBK, StopDateMBK, NAme });
                dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dataGridViewCellStyle4.BackColor = SystemColors.Window;
                dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 9F);
                dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
                dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
                dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
                dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
                DgvMBK.DefaultCellStyle = dataGridViewCellStyle4;
                DgvMBK.Location = new Point(0, 194);
                DgvMBK.Name = "DgvMBK";
                DgvMBK.ReadOnly = true;
                dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dataGridViewCellStyle5.BackColor = SystemColors.Control;
                dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 9F);
                dataGridViewCellStyle5.ForeColor = SystemColors.WindowText;
                dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
                dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
                dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
                DgvMBK.RowHeadersDefaultCellStyle = dataGridViewCellStyle5;
                DgvMBK.RowHeadersWidth = 51;
                DgvMBK.Size = new Size(917, 486);
                DgvMBK.TabIndex = 0;
                // 
                // ID_MBK
                // 
                ID_MBK.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                ID_MBK.HeaderText = "Оператор";
                ID_MBK.MinimumWidth = 6;
                ID_MBK.Name = "ID_MBK";
                ID_MBK.ReadOnly = true;
                ID_MBK.Resizable = DataGridViewTriState.False;
                // 
                // StartDateMBK
                // 
                StartDateMBK.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                StartDateMBK.HeaderText = "Дата с";
                StartDateMBK.MinimumWidth = 6;
                StartDateMBK.Name = "StartDateMBK";
                StartDateMBK.ReadOnly = true;
                StartDateMBK.Resizable = DataGridViewTriState.False;
                // 
                // StopDateMBK
                // 
                StopDateMBK.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                StopDateMBK.HeaderText = "Дата по";
                StopDateMBK.MinimumWidth = 6;
                StopDateMBK.Name = "StopDateMBK";
                StopDateMBK.ReadOnly = true;
                StopDateMBK.Resizable = DataGridViewTriState.False;
                // 
                // NAme
                // 
                NAme.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                NAme.HeaderText = "Что было";
                NAme.MinimumWidth = 6;
                NAme.Name = "NAme";
                NAme.ReadOnly = true;
                NAme.Resizable = DataGridViewTriState.False;
                // 
                // tabPage3
                // 
                tabPage3.BackColor = SystemColors.Control;
                tabPage3.Controls.Add(lblSelectedMonthMBK2);
                tabPage3.Controls.Add(lblSelectedOperatorMBK2);
                tabPage3.Controls.Add(lblAveragePercentExcluded);
                tabPage3.Controls.Add(dgvExcludedDays);
                tabPage3.Location = new Point(4, 29);
                tabPage3.Name = "tabPage3";
                tabPage3.Size = new Size(923, 683);
                tabPage3.TabIndex = 2;
                tabPage3.Text = "Звонки М/В/К";
                // 
                // lblSelectedMonthMBK2
                // 
                lblSelectedMonthMBK2.AutoSize = true;
                lblSelectedMonthMBK2.Location = new Point(29, 80);
                lblSelectedMonthMBK2.Name = "lblSelectedMonthMBK2";
                lblSelectedMonthMBK2.Size = new Size(76, 20);
                lblSelectedMonthMBK2.TabIndex = 27;
                lblSelectedMonthMBK2.Text = "Месяц: —";
                // 
                // lblSelectedOperatorMBK2
                // 
                lblSelectedOperatorMBK2.AccessibleRole = AccessibleRole.ToolBar;
                lblSelectedOperatorMBK2.AutoSize = true;
                lblSelectedOperatorMBK2.Location = new Point(29, 112);
                lblSelectedOperatorMBK2.Name = "lblSelectedOperatorMBK2";
                lblSelectedOperatorMBK2.Size = new Size(109, 20);
                lblSelectedOperatorMBK2.TabIndex = 26;
                lblSelectedOperatorMBK2.Text = "Оператор: Все";
                // 
                // lblAveragePercentExcluded
                // 
                lblAveragePercentExcluded.AutoSize = true;
                lblAveragePercentExcluded.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, FontStyle.Bold | FontStyle.Italic);
                lblAveragePercentExcluded.Location = new Point(594, 30);
                lblAveragePercentExcluded.Name = "lblAveragePercentExcluded";
                lblAveragePercentExcluded.Size = new Size(300, 23);
                lblAveragePercentExcluded.TabIndex = 25;
                lblAveragePercentExcluded.Text = "\"Средний % онлайн за период: --%\"";
                // 
                // dgvExcludedDays
                // 
                dgvExcludedDays.AllowUserToAddRows = false;
                dgvExcludedDays.AllowUserToDeleteRows = false;
                dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dataGridViewCellStyle6.BackColor = SystemColors.Control;
                dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 9F);
                dataGridViewCellStyle6.ForeColor = SystemColors.WindowText;
                dataGridViewCellStyle6.SelectionBackColor = SystemColors.Highlight;
                dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
                dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
                dgvExcludedDays.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
                dgvExcludedDays.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
                dgvExcludedDays.Columns.AddRange(new DataGridViewColumn[] { colExDate, colExOperator, colExTotal, colExPause, colExOnline, colExTask, colExInvalid, colExPercentOnline });
                dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dataGridViewCellStyle7.BackColor = SystemColors.Window;
                dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 9F);
                dataGridViewCellStyle7.ForeColor = SystemColors.ControlText;
                dataGridViewCellStyle7.SelectionBackColor = SystemColors.Highlight;
                dataGridViewCellStyle7.SelectionForeColor = SystemColors.HighlightText;
                dataGridViewCellStyle7.WrapMode = DataGridViewTriState.False;
                dgvExcludedDays.DefaultCellStyle = dataGridViewCellStyle7;
                dgvExcludedDays.Location = new Point(3, 170);
                dgvExcludedDays.Name = "dgvExcludedDays";
                dgvExcludedDays.ReadOnly = true;
                dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dataGridViewCellStyle8.BackColor = SystemColors.Control;
                dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI", 9F);
                dataGridViewCellStyle8.ForeColor = SystemColors.WindowText;
                dataGridViewCellStyle8.SelectionBackColor = SystemColors.Highlight;
                dataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText;
                dataGridViewCellStyle8.WrapMode = DataGridViewTriState.True;
                dgvExcludedDays.RowHeadersDefaultCellStyle = dataGridViewCellStyle8;
                dgvExcludedDays.RowHeadersWidth = 51;
                dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dgvExcludedDays.RowsDefaultCellStyle = dataGridViewCellStyle9;
                dgvExcludedDays.Size = new Size(904, 510);
                dgvExcludedDays.TabIndex = 0;
                // 
                // colExDate
                // 
                colExDate.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                colExDate.HeaderText = "Дата";
                colExDate.MinimumWidth = 6;
                colExDate.Name = "colExDate";
                colExDate.ReadOnly = true;
                // 
                // colExOperator
                // 
                colExOperator.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                colExOperator.HeaderText = "Оператор";
                colExOperator.MinimumWidth = 6;
                colExOperator.Name = "colExOperator";
                colExOperator.ReadOnly = true;
                // 
                // colExTotal
                // 
                colExTotal.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                colExTotal.HeaderText = "Всего";
                colExTotal.MinimumWidth = 6;
                colExTotal.Name = "colExTotal";
                colExTotal.ReadOnly = true;
                // 
                // colExPause
                // 
                colExPause.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                colExPause.HeaderText = "На паузе";
                colExPause.MinimumWidth = 6;
                colExPause.Name = "colExPause";
                colExPause.ReadOnly = true;
                // 
                // colExOnline
                // 
                colExOnline.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                colExOnline.HeaderText = "Онлайн";
                colExOnline.MinimumWidth = 6;
                colExOnline.Name = "colExOnline";
                colExOnline.ReadOnly = true;
                // 
                // colExTask
                // 
                colExTask.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                colExTask.HeaderText = "Задача";
                colExTask.MinimumWidth = 6;
                colExTask.Name = "colExTask";
                colExTask.ReadOnly = true;
                // 
                // colExInvalid
                // 
                colExInvalid.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                colExInvalid.HeaderText = "Нерабочее";
                colExInvalid.MinimumWidth = 6;
                colExInvalid.Name = "colExInvalid";
                colExInvalid.ReadOnly = true;
                // 
                // colExPercentOnline
                // 
                colExPercentOnline.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                colExPercentOnline.HeaderText = "% Онлайн";
                colExPercentOnline.MinimumWidth = 6;
                colExPercentOnline.Name = "colExPercentOnline";
                colExPercentOnline.ReadOnly = true;
                // 
                // btnExportDetailsAll
                // 
                btnExportDetailsAll.Location = new Point(420, 12);
                btnExportDetailsAll.Name = "btnExportDetailsAll";
                btnExportDetailsAll.Size = new Size(160, 29);
                btnExportDetailsAll.TabIndex = 10;
                btnExportDetailsAll.Text = "Выгрузить детали";
                btnExportDetailsAll.UseVisualStyleBackColor = true;
                btnExportDetailsAll.Click += BtnExportDetailsAll_Click;
                // 
                // Form1
                // 
                AutoScaleDimensions = new SizeF(8F, 20F);
                AutoScaleMode = AutoScaleMode.Font;
                ClientSize = new Size(926, 717);
                Controls.Add(Vezd);
                Controls.Add(btnExportDetailsAll);
                Name = "Form1";
                Text = "Анализ операторов";
                ((System.ComponentModel.ISupportInitialize)dgvResults).EndInit();
                Vezd.ResumeLayout(false);
                tabPage1.ResumeLayout(false);
                tabPage1.PerformLayout();
                statusStrip.ResumeLayout(false);
                statusStrip.PerformLayout();
                tabPage2.ResumeLayout(false);
                tabPage2.PerformLayout();
                ((System.ComponentModel.ISupportInitialize)DgvMBK).EndInit();
                tabPage3.ResumeLayout(false);
                tabPage3.PerformLayout();
                ((System.ComponentModel.ISupportInitialize)dgvExcludedDays).EndInit();
                ResumeLayout(false);
            }

            #endregion
            private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
            private System.Windows.Forms.Button btnExport;
            private System.Windows.Forms.Button btnLoad;
            private System.Windows.Forms.Label lblSelectedOperator;
            private System.Windows.Forms.DataGridView dgvResults;
            private System.Windows.Forms.Button btnResetFilters;
            private System.Windows.Forms.Label lblSelectedMonth;
            private DataGridViewTextBoxColumn colDate;
            private DataGridViewTextBoxColumn colOperator;
            private DataGridViewTextBoxColumn colTotal;
            private DataGridViewTextBoxColumn colPause;
            private DataGridViewTextBoxColumn colOnline;
            private DataGridViewTextBoxColumn colTask;
            private DataGridViewTextBoxColumn colInvalid;
            private DataGridViewTextBoxColumn colPercentOnline;
            private Label label1;
            private TabControl Vezd;
            private TabPage tabPage1;
            private TabPage tabPage2;
            private StatusStrip statusStrip;
            private ToolStripStatusLabel lblStatusTotal;
            private ToolStripStatusLabel lblStatusFiltered;
            private ToolStripStatusLabel lblStatusOperators;
            private TabPage tabPage3;
            private Label lblAveragePercent;
            private Label MBKLA;
            private Button btnExportMBK;
            private DataGridView DgvMBK;
            private DataGridViewTextBoxColumn ID_MBK;
            private DataGridViewTextBoxColumn StartDateMBK;
            private DataGridViewTextBoxColumn StopDateMBK;
            private DataGridViewTextBoxColumn NAme;
            private Label lblSelectedMonthMBK;
            private Label lblSelectedOperatorMBK;
            private DataGridView dgvExcludedDays;
            private DataGridViewTextBoxColumn colExDate;
            private DataGridViewTextBoxColumn colExOperator;
            private DataGridViewTextBoxColumn colExTotal;
            private DataGridViewTextBoxColumn colExPause;
            private DataGridViewTextBoxColumn colExOnline;
            private DataGridViewTextBoxColumn colExTask;
            private DataGridViewTextBoxColumn colExInvalid;
            private DataGridViewTextBoxColumn colExPercentOnline;
            private Label lblAveragePercentExcluded;
            private Label lblSelectedMonthMBK2;
            private Label lblSelectedOperatorMBK2;
            private Button button1;
            private System.Windows.Forms.Button btnExportDetailsAll;
            private Button button22;
        }
    
}
