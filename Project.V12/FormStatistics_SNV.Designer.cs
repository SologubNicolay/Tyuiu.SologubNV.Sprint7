using System.Windows.Forms.DataVisualization.Charting;

#nullable disable

namespace Project.V12
{
    partial class FormStatistics_SNV
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            toolTipStatistics_SNV = new ToolTip(components);
            tableLayoutPanelStatisticsRoot_SNV = new TableLayoutPanel();
            groupBoxStatisticsSummary_SNV = new GroupBox();
            flowLayoutPanelStatsValues_SNV = new FlowLayoutPanel();
            labelCountStats_SNV = new Label();
            labelSumPriceStats_SNV = new Label();
            labelAveragePriceStats_SNV = new Label();
            labelMinPriceStats_SNV = new Label();
            labelMaxPriceStats_SNV = new Label();
            labelAverageClockStats_SNV = new Label();
            labelMinClockStats_SNV = new Label();
            labelMaxClockStats_SNV = new Label();
            labelAverageRamStats_SNV = new Label();
            labelAverageStorageStats_SNV = new Label();
            groupBoxChart_SNV = new GroupBox();
            tableLayoutPanelChart_SNV = new TableLayoutPanel();
            flowLayoutPanelChartControls_SNV = new FlowLayoutPanel();
            labelChartType_SNV = new Label();
            comboBoxChartType_SNV = new ComboBox();
            chartStatistics_SNV = new Chart();
            panelStatisticsBottom_SNV = new Panel();
            labelStatisticsFootNote_SNV = new Label();
            buttonCloseStatistics_SNV = new Button();
            tableLayoutPanelStatisticsRoot_SNV.SuspendLayout();
            groupBoxStatisticsSummary_SNV.SuspendLayout();
            flowLayoutPanelStatsValues_SNV.SuspendLayout();
            groupBoxChart_SNV.SuspendLayout();
            tableLayoutPanelChart_SNV.SuspendLayout();
            flowLayoutPanelChartControls_SNV.SuspendLayout();
            panelStatisticsBottom_SNV.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanelStatisticsRoot_SNV
            // 
            tableLayoutPanelStatisticsRoot_SNV.ColumnCount = 1;
            tableLayoutPanelStatisticsRoot_SNV.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanelStatisticsRoot_SNV.Controls.Add(groupBoxStatisticsSummary_SNV, 0, 0);
            tableLayoutPanelStatisticsRoot_SNV.Controls.Add(groupBoxChart_SNV, 0, 1);
            tableLayoutPanelStatisticsRoot_SNV.Controls.Add(panelStatisticsBottom_SNV, 0, 2);
            tableLayoutPanelStatisticsRoot_SNV.Dock = DockStyle.Fill;
            tableLayoutPanelStatisticsRoot_SNV.Location = new Point(0, 0);
            tableLayoutPanelStatisticsRoot_SNV.Name = "tableLayoutPanelStatisticsRoot_SNV";
            tableLayoutPanelStatisticsRoot_SNV.Padding = new Padding(12, 8, 12, 8);
            tableLayoutPanelStatisticsRoot_SNV.RowCount = 3;
            tableLayoutPanelStatisticsRoot_SNV.RowStyles.Add(new RowStyle(SizeType.Absolute, 166F));
            tableLayoutPanelStatisticsRoot_SNV.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelStatisticsRoot_SNV.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutPanelStatisticsRoot_SNV.Size = new Size(1240, 840);
            tableLayoutPanelStatisticsRoot_SNV.TabIndex = 0;
            // 
            // groupBoxStatisticsSummary_SNV
            // 
            groupBoxStatisticsSummary_SNV.Controls.Add(flowLayoutPanelStatsValues_SNV);
            groupBoxStatisticsSummary_SNV.Dock = DockStyle.Fill;
            groupBoxStatisticsSummary_SNV.Location = new Point(15, 11);
            groupBoxStatisticsSummary_SNV.Name = "groupBoxStatisticsSummary_SNV";
            groupBoxStatisticsSummary_SNV.Size = new Size(1210, 160);
            groupBoxStatisticsSummary_SNV.TabIndex = 0;
            groupBoxStatisticsSummary_SNV.TabStop = false;
            groupBoxStatisticsSummary_SNV.Text = "Статистика по текущей выборке";
            // 
            // flowLayoutPanelStatsValues_SNV
            // 
            flowLayoutPanelStatsValues_SNV.AutoScroll = true;
            flowLayoutPanelStatsValues_SNV.BackColor = Color.White;
            flowLayoutPanelStatsValues_SNV.Controls.Add(labelCountStats_SNV);
            flowLayoutPanelStatsValues_SNV.Controls.Add(labelSumPriceStats_SNV);
            flowLayoutPanelStatsValues_SNV.Controls.Add(labelAveragePriceStats_SNV);
            flowLayoutPanelStatsValues_SNV.Controls.Add(labelMinPriceStats_SNV);
            flowLayoutPanelStatsValues_SNV.Controls.Add(labelMaxPriceStats_SNV);
            flowLayoutPanelStatsValues_SNV.Controls.Add(labelAverageClockStats_SNV);
            flowLayoutPanelStatsValues_SNV.Controls.Add(labelMinClockStats_SNV);
            flowLayoutPanelStatsValues_SNV.Controls.Add(labelMaxClockStats_SNV);
            flowLayoutPanelStatsValues_SNV.Controls.Add(labelAverageRamStats_SNV);
            flowLayoutPanelStatsValues_SNV.Controls.Add(labelAverageStorageStats_SNV);
            flowLayoutPanelStatsValues_SNV.Dock = DockStyle.Fill;
            flowLayoutPanelStatsValues_SNV.Location = new Point(3, 19);
            flowLayoutPanelStatsValues_SNV.Name = "flowLayoutPanelStatsValues_SNV";
            flowLayoutPanelStatsValues_SNV.Padding = new Padding(8, 6, 8, 6);
            flowLayoutPanelStatsValues_SNV.Size = new Size(1204, 138);
            flowLayoutPanelStatsValues_SNV.TabIndex = 0;
            flowLayoutPanelStatsValues_SNV.WrapContents = true;
            // 
            // labelCountStats_SNV
            // 
            labelCountStats_SNV.AutoSize = true;
            labelCountStats_SNV.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            labelCountStats_SNV.ForeColor = Color.FromArgb(28, 54, 84);
            labelCountStats_SNV.Location = new Point(11, 6);
            labelCountStats_SNV.Margin = new Padding(3, 0, 18, 0);
            labelCountStats_SNV.Name = "labelCountStats_SNV";
            labelCountStats_SNV.Padding = new Padding(0, 5, 0, 5);
            labelCountStats_SNV.Size = new Size(0, 15);
            labelCountStats_SNV.TabIndex = 0;
            labelCountStats_SNV.Text = "Количество ПК: 0";
            // 
            // labelSumPriceStats_SNV
            // 
            labelSumPriceStats_SNV.AutoSize = true;
            labelSumPriceStats_SNV.Font = new Font("Segoe UI", 10F, GraphicsUnit.Point);
            labelSumPriceStats_SNV.Location = new Point(35, 6);
            labelSumPriceStats_SNV.Margin = new Padding(3, 0, 18, 0);
            labelSumPriceStats_SNV.Name = "labelSumPriceStats_SNV";
            labelSumPriceStats_SNV.Padding = new Padding(0, 5, 0, 5);
            labelSumPriceStats_SNV.Size = new Size(0, 15);
            labelSumPriceStats_SNV.TabIndex = 1;
            labelSumPriceStats_SNV.Text = "Суммарная цена: —";
            // 
            // labelAveragePriceStats_SNV
            // 
            labelAveragePriceStats_SNV.AutoSize = true;
            labelAveragePriceStats_SNV.Font = new Font("Segoe UI", 10F, GraphicsUnit.Point);
            labelAveragePriceStats_SNV.Location = new Point(59, 6);
            labelAveragePriceStats_SNV.Margin = new Padding(3, 0, 18, 0);
            labelAveragePriceStats_SNV.Name = "labelAveragePriceStats_SNV";
            labelAveragePriceStats_SNV.Padding = new Padding(0, 5, 0, 5);
            labelAveragePriceStats_SNV.Size = new Size(0, 15);
            labelAveragePriceStats_SNV.TabIndex = 2;
            labelAveragePriceStats_SNV.Text = "Средняя цена: —";
            // 
            // labelMinPriceStats_SNV
            // 
            labelMinPriceStats_SNV.AutoSize = true;
            labelMinPriceStats_SNV.Font = new Font("Segoe UI", 10F, GraphicsUnit.Point);
            labelMinPriceStats_SNV.Location = new Point(83, 6);
            labelMinPriceStats_SNV.Margin = new Padding(3, 0, 18, 0);
            labelMinPriceStats_SNV.Name = "labelMinPriceStats_SNV";
            labelMinPriceStats_SNV.Padding = new Padding(0, 5, 0, 5);
            labelMinPriceStats_SNV.Size = new Size(0, 15);
            labelMinPriceStats_SNV.TabIndex = 3;
            labelMinPriceStats_SNV.Text = "Минимальная цена: —";
            // 
            // labelMaxPriceStats_SNV
            // 
            labelMaxPriceStats_SNV.AutoSize = true;
            labelMaxPriceStats_SNV.Font = new Font("Segoe UI", 10F, GraphicsUnit.Point);
            labelMaxPriceStats_SNV.Location = new Point(107, 6);
            labelMaxPriceStats_SNV.Margin = new Padding(3, 0, 18, 0);
            labelMaxPriceStats_SNV.Name = "labelMaxPriceStats_SNV";
            labelMaxPriceStats_SNV.Padding = new Padding(0, 5, 0, 5);
            labelMaxPriceStats_SNV.Size = new Size(0, 15);
            labelMaxPriceStats_SNV.TabIndex = 4;
            labelMaxPriceStats_SNV.Text = "Максимальная цена: —";
            // 
            // labelAverageClockStats_SNV
            // 
            labelAverageClockStats_SNV.AutoSize = true;
            labelAverageClockStats_SNV.Font = new Font("Segoe UI", 10F, GraphicsUnit.Point);
            labelAverageClockStats_SNV.Location = new Point(131, 6);
            labelAverageClockStats_SNV.Margin = new Padding(3, 0, 18, 0);
            labelAverageClockStats_SNV.Name = "labelAverageClockStats_SNV";
            labelAverageClockStats_SNV.Padding = new Padding(0, 5, 0, 5);
            labelAverageClockStats_SNV.Size = new Size(0, 15);
            labelAverageClockStats_SNV.TabIndex = 5;
            labelAverageClockStats_SNV.Text = "Средняя частота: —";
            // 
            // labelMinClockStats_SNV
            // 
            labelMinClockStats_SNV.AutoSize = true;
            labelMinClockStats_SNV.Font = new Font("Segoe UI", 10F, GraphicsUnit.Point);
            labelMinClockStats_SNV.Location = new Point(155, 6);
            labelMinClockStats_SNV.Margin = new Padding(3, 0, 18, 0);
            labelMinClockStats_SNV.Name = "labelMinClockStats_SNV";
            labelMinClockStats_SNV.Padding = new Padding(0, 5, 0, 5);
            labelMinClockStats_SNV.Size = new Size(0, 15);
            labelMinClockStats_SNV.TabIndex = 6;
            labelMinClockStats_SNV.Text = "Минимальная частота: —";
            // 
            // labelMaxClockStats_SNV
            // 
            labelMaxClockStats_SNV.AutoSize = true;
            labelMaxClockStats_SNV.Font = new Font("Segoe UI", 10F, GraphicsUnit.Point);
            labelMaxClockStats_SNV.Location = new Point(179, 6);
            labelMaxClockStats_SNV.Margin = new Padding(3, 0, 18, 0);
            labelMaxClockStats_SNV.Name = "labelMaxClockStats_SNV";
            labelMaxClockStats_SNV.Padding = new Padding(0, 5, 0, 5);
            labelMaxClockStats_SNV.Size = new Size(0, 15);
            labelMaxClockStats_SNV.TabIndex = 7;
            labelMaxClockStats_SNV.Text = "Максимальная частота: —";
            // 
            // labelAverageRamStats_SNV
            // 
            labelAverageRamStats_SNV.AutoSize = true;
            labelAverageRamStats_SNV.Font = new Font("Segoe UI", 10F, GraphicsUnit.Point);
            labelAverageRamStats_SNV.Location = new Point(203, 6);
            labelAverageRamStats_SNV.Margin = new Padding(3, 0, 18, 0);
            labelAverageRamStats_SNV.Name = "labelAverageRamStats_SNV";
            labelAverageRamStats_SNV.Padding = new Padding(0, 5, 0, 5);
            labelAverageRamStats_SNV.Size = new Size(0, 15);
            labelAverageRamStats_SNV.TabIndex = 8;
            labelAverageRamStats_SNV.Text = "Средний объём ОЗУ: —";
            // 
            // labelAverageStorageStats_SNV
            // 
            labelAverageStorageStats_SNV.AutoSize = true;
            labelAverageStorageStats_SNV.Font = new Font("Segoe UI", 10F, GraphicsUnit.Point);
            labelAverageStorageStats_SNV.Location = new Point(227, 6);
            labelAverageStorageStats_SNV.Margin = new Padding(3, 0, 18, 0);
            labelAverageStorageStats_SNV.Name = "labelAverageStorageStats_SNV";
            labelAverageStorageStats_SNV.Padding = new Padding(0, 5, 0, 5);
            labelAverageStorageStats_SNV.Size = new Size(0, 15);
            labelAverageStorageStats_SNV.TabIndex = 9;
            labelAverageStorageStats_SNV.Text = "Средний объём накопителя: —";
            // 
            // groupBoxChart_SNV
            // 
            groupBoxChart_SNV.Controls.Add(tableLayoutPanelChart_SNV);
            groupBoxChart_SNV.Dock = DockStyle.Fill;
            groupBoxChart_SNV.Location = new Point(15, 177);
            groupBoxChart_SNV.Name = "groupBoxChart_SNV";
            groupBoxChart_SNV.Size = new Size(1210, 593);
            groupBoxChart_SNV.TabIndex = 1;
            groupBoxChart_SNV.TabStop = false;
            groupBoxChart_SNV.Text = "Диаграмма";
            // 
            // tableLayoutPanelChart_SNV
            // 
            tableLayoutPanelChart_SNV.ColumnCount = 1;
            tableLayoutPanelChart_SNV.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanelChart_SNV.Controls.Add(flowLayoutPanelChartControls_SNV, 0, 0);
            tableLayoutPanelChart_SNV.Controls.Add(chartStatistics_SNV, 0, 1);
            tableLayoutPanelChart_SNV.Dock = DockStyle.Fill;
            tableLayoutPanelChart_SNV.Location = new Point(3, 19);
            tableLayoutPanelChart_SNV.Name = "tableLayoutPanelChart_SNV";
            tableLayoutPanelChart_SNV.RowCount = 2;
            tableLayoutPanelChart_SNV.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tableLayoutPanelChart_SNV.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelChart_SNV.Size = new Size(1204, 571);
            tableLayoutPanelChart_SNV.TabIndex = 0;
            // 
            // flowLayoutPanelChartControls_SNV
            // 
            flowLayoutPanelChartControls_SNV.AutoSize = true;
            flowLayoutPanelChartControls_SNV.Controls.Add(labelChartType_SNV);
            flowLayoutPanelChartControls_SNV.Controls.Add(comboBoxChartType_SNV);
            flowLayoutPanelChartControls_SNV.Dock = DockStyle.Fill;
            flowLayoutPanelChartControls_SNV.Location = new Point(3, 3);
            flowLayoutPanelChartControls_SNV.Name = "flowLayoutPanelChartControls_SNV";
            flowLayoutPanelChartControls_SNV.Padding = new Padding(4, 3, 4, 3);
            flowLayoutPanelChartControls_SNV.Size = new Size(1198, 35);
            flowLayoutPanelChartControls_SNV.TabIndex = 0;
            flowLayoutPanelChartControls_SNV.WrapContents = false;
            // 
            // labelChartType_SNV
            // 
            labelChartType_SNV.Anchor = AnchorStyles.Left;
            labelChartType_SNV.AutoSize = true;
            labelChartType_SNV.Location = new Point(10, 10);
            labelChartType_SNV.Margin = new Padding(3, 6, 6, 3);
            labelChartType_SNV.Name = "labelChartType_SNV";
            labelChartType_SNV.Size = new Size(99, 15);
            labelChartType_SNV.TabIndex = 0;
            labelChartType_SNV.Text = "Тип диаграммы:";
            // 
            // comboBoxChartType_SNV
            // 
            comboBoxChartType_SNV.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxChartType_SNV.FormattingEnabled = true;
            comboBoxChartType_SNV.Items.AddRange(new object[]
            {
                "Количество ПК по изготовителям, шт.",
                "Средняя цена по изготовителям, руб.",
                "Гистограмма цен (5 интервалов), шт."
            });
            comboBoxChartType_SNV.Location = new Point(118, 13);
            comboBoxChartType_SNV.Name = "comboBoxChartType_SNV";
            comboBoxChartType_SNV.Size = new Size(380, 23);
            comboBoxChartType_SNV.TabIndex = 1;
            comboBoxChartType_SNV.SelectedIndexChanged += comboBoxChartType_SNV_SelectedIndexChanged;
            // 
            // chartStatistics_SNV
            // 
            chartStatistics_SNV.BackColor = Color.White;
            chartStatistics_SNV.Dock = DockStyle.Fill;
            chartStatistics_SNV.Location = new Point(3, 44);
            chartStatistics_SNV.Name = "chartStatistics_SNV";
            chartStatistics_SNV.Size = new Size(1198, 524);
            chartStatistics_SNV.TabIndex = 1;
            // 
            // panelStatisticsBottom_SNV
            // 
            panelStatisticsBottom_SNV.Controls.Add(labelStatisticsFootNote_SNV);
            panelStatisticsBottom_SNV.Controls.Add(buttonCloseStatistics_SNV);
            panelStatisticsBottom_SNV.Dock = DockStyle.Fill;
            panelStatisticsBottom_SNV.Location = new Point(15, 776);
            panelStatisticsBottom_SNV.Name = "panelStatisticsBottom_SNV";
            panelStatisticsBottom_SNV.Size = new Size(1210, 56);
            panelStatisticsBottom_SNV.TabIndex = 2;
            // 
            // labelStatisticsFootNote_SNV
            // 
            labelStatisticsFootNote_SNV.AutoSize = true;
            labelStatisticsFootNote_SNV.ForeColor = Color.FromArgb(95, 105, 115);
            labelStatisticsFootNote_SNV.Location = new Point(8, 21);
            labelStatisticsFootNote_SNV.Name = "labelStatisticsFootNote_SNV";
            labelStatisticsFootNote_SNV.Size = new Size(392, 15);
            labelStatisticsFootNote_SNV.TabIndex = 0;
            labelStatisticsFootNote_SNV.Text = "Показатели рассчитаны по строкам, прошедшим поиск и фильтрацию.";
            // 
            // buttonCloseStatistics_SNV
            // 
            buttonCloseStatistics_SNV.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonCloseStatistics_SNV.DialogResult = DialogResult.Cancel;
            buttonCloseStatistics_SNV.Location = new Point(1070, 11);
            buttonCloseStatistics_SNV.Name = "buttonCloseStatistics_SNV";
            buttonCloseStatistics_SNV.Size = new Size(130, 34);
            buttonCloseStatistics_SNV.TabIndex = 1;
            buttonCloseStatistics_SNV.Text = "Закрыть";
            buttonCloseStatistics_SNV.UseVisualStyleBackColor = true;
            // 
            // FormStatistics_SNV
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 247, 250);
            CancelButton = buttonCloseStatistics_SNV;
            ClientSize = new Size(1240, 840);
            Controls.Add(tableLayoutPanelStatisticsRoot_SNV);
            Font = new Font("Segoe UI", 9F, GraphicsUnit.Point);
            MinimumSize = new Size(980, 680);
            Name = "FormStatistics_SNV";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Статистика и диаграмма — Персональные ЭВМ";
            tableLayoutPanelStatisticsRoot_SNV.ResumeLayout(false);
            groupBoxStatisticsSummary_SNV.ResumeLayout(false);
            flowLayoutPanelStatsValues_SNV.ResumeLayout(false);
            flowLayoutPanelStatsValues_SNV.PerformLayout();
            groupBoxChart_SNV.ResumeLayout(false);
            tableLayoutPanelChart_SNV.ResumeLayout(false);
            tableLayoutPanelChart_SNV.PerformLayout();
            flowLayoutPanelChartControls_SNV.ResumeLayout(false);
            flowLayoutPanelChartControls_SNV.PerformLayout();
            panelStatisticsBottom_SNV.ResumeLayout(false);
            panelStatisticsBottom_SNV.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ToolTip toolTipStatistics_SNV;
        private TableLayoutPanel tableLayoutPanelStatisticsRoot_SNV;
        private GroupBox groupBoxStatisticsSummary_SNV;
        private FlowLayoutPanel flowLayoutPanelStatsValues_SNV;
        private GroupBox groupBoxChart_SNV;
        private TableLayoutPanel tableLayoutPanelChart_SNV;
        private FlowLayoutPanel flowLayoutPanelChartControls_SNV;
        private ComboBox comboBoxChartType_SNV;
        private Chart chartStatistics_SNV;
        private Panel panelStatisticsBottom_SNV;
        private Label labelStatisticsFootNote_SNV;
        private Button buttonCloseStatistics_SNV;
        private Label labelChartType_SNV;
        private Label labelCountStats_SNV;
        private Label labelSumPriceStats_SNV;
        private Label labelAveragePriceStats_SNV;
        private Label labelMinPriceStats_SNV;
        private Label labelMaxPriceStats_SNV;
        private Label labelAverageClockStats_SNV;
        private Label labelMinClockStats_SNV;
        private Label labelMaxClockStats_SNV;
        private Label labelAverageRamStats_SNV;
        private Label labelAverageStorageStats_SNV;
    }
}
