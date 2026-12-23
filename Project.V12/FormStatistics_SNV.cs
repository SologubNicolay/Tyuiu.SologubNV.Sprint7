using System.Globalization;
using System.Windows.Forms.DataVisualization.Charting;
using Project.V12.Lib.Models;
using Project.V12.Lib.Services;

namespace Project.V12
{
public partial class FormStatistics_SNV : Form
{
    private const string ChartAreaId = "chartAreaStatistics_SNV";
    private const string ChartSeriesId = "seriesStatistics_SNV";
    private const string ChartTitleId = "titleStatistics_SNV";

    private static readonly Color[] ChartPalette =
    {
        Color.FromArgb(64, 126, 186),
        Color.FromArgb(84, 158, 132),
        Color.FromArgb(232, 151, 74),
        Color.FromArgb(146, 112, 184),
        Color.FromArgb(201, 111, 121),
        Color.FromArgb(103, 162, 200),
        Color.FromArgb(166, 180, 86)
    };

    private readonly List<Computer> _computers;
    private readonly CultureInfo _culture = CultureInfo.CurrentCulture;

    public FormStatistics_SNV()
    {
        InitializeComponent();
        _computers = new List<Computer>();
        ConfigureChart();
        SetStatisticsHints();
        FillSummary();
    }

    public FormStatistics_SNV(IEnumerable<Computer> computers) : this()
    {
        ArgumentNullException.ThrowIfNull(computers);
        _computers = computers.ToList();
        FillSummary();
        comboBoxChartType_SNV.SelectedIndex = 0;
    }

    private void SetStatisticsHints()
    {
        toolTipStatistics_SNV.SetToolTip(comboBoxChartType_SNV, "Выберите вид диаграммы: структура по изготовителям, средняя цена или гистограмма цен.");
        toolTipStatistics_SNV.SetToolTip(chartStatistics_SNV, "Диаграмма по текущей выборке. Наведите указатель на столбец, чтобы увидеть значение и категорию.");
        toolTipStatistics_SNV.SetToolTip(buttonCloseStatistics_SNV, "Закрыть окно статистики (Esc).");
    }

    /// <summary>Создаёт область построения и серию штатного элемента управления Chart.</summary>
    private void ConfigureChart()
    {
        chartStatistics_SNV.ChartAreas.Clear();
        chartStatistics_SNV.Series.Clear();
        chartStatistics_SNV.Titles.Clear();
        chartStatistics_SNV.Legends.Clear();

        var chartArea = new ChartArea(ChartAreaId)
        {
            BackColor = Color.White
        };

        chartArea.AxisX.MajorGrid.Enabled = false;
        chartArea.AxisX.LineColor = Color.FromArgb(140, 154, 166);
        chartArea.AxisX.LabelStyle.ForeColor = Color.FromArgb(70, 82, 94);
        chartArea.AxisX.LabelStyle.Font = new Font("Segoe UI", 9F);
        chartArea.AxisX.MajorTickMark.LineColor = Color.FromArgb(140, 154, 166);
        chartArea.AxisX.TitleFont = new Font("Segoe UI", 9F, FontStyle.Bold);
        chartArea.AxisX.TitleForeColor = Color.FromArgb(70, 82, 94);
        chartArea.AxisX.Interval = 1;

        chartArea.AxisY.Minimum = 0;
        chartArea.AxisY.LineColor = Color.FromArgb(140, 154, 166);
        chartArea.AxisY.LabelStyle.ForeColor = Color.FromArgb(70, 82, 94);
        chartArea.AxisY.LabelStyle.Font = new Font("Segoe UI", 8.5F);
        chartArea.AxisY.MajorGrid.LineColor = Color.FromArgb(224, 230, 236);
        chartArea.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
        chartArea.AxisY.MajorTickMark.LineColor = Color.FromArgb(140, 154, 166);
        chartArea.AxisY.TitleFont = new Font("Segoe UI", 9F, FontStyle.Bold);
        chartArea.AxisY.TitleForeColor = Color.FromArgb(70, 82, 94);

        chartStatistics_SNV.ChartAreas.Add(chartArea);

        var series = new Series(ChartSeriesId)
        {
            ChartArea = ChartAreaId,
            ChartType = SeriesChartType.Column,
            IsValueShownAsLabel = true,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            LabelForeColor = Color.FromArgb(50, 65, 80),
            Color = ChartPalette[0],
            XValueType = ChartValueType.Int32,
            YValueType = ChartValueType.Double,
            IsXValueIndexed = true
        };
        series["PointWidth"] = "0.6";
        chartStatistics_SNV.Series.Add(series);

        chartStatistics_SNV.Titles.Add(new Title("Диаграмма")
        {
            Name = ChartTitleId,
            Docking = Docking.Top,
            Alignment = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            ForeColor = Color.FromArgb(28, 43, 58)
        });

        chartStatistics_SNV.AntiAliasing = AntiAliasingStyles.All;
        chartStatistics_SNV.TextAntiAliasingQuality = TextAntiAliasingQuality.High;
        chartStatistics_SNV.BackColor = Color.White;
    }

    private void FillSummary()
    {
        var count = StatisticsService.Count(_computers);
        labelCountStats_SNV.Text = $"Количество ПК: {count}";

        if (count == 0)
        {
            const string noData = "—";
            labelSumPriceStats_SNV.Text = $"Суммарная цена: {noData}";
            labelAveragePriceStats_SNV.Text = $"Средняя цена: {noData}";
            labelMinPriceStats_SNV.Text = $"Минимальная цена: {noData}";
            labelMaxPriceStats_SNV.Text = $"Максимальная цена: {noData}";
            labelAverageClockStats_SNV.Text = $"Средняя частота: {noData}";
            labelMinClockStats_SNV.Text = $"Минимальная частота: {noData}";
            labelMaxClockStats_SNV.Text = $"Максимальная частота: {noData}";
            labelAverageRamStats_SNV.Text = $"Средний объём ОЗУ: {noData}";
            labelAverageStorageStats_SNV.Text = $"Средний объём накопителя: {noData}";
            return;
        }

        labelSumPriceStats_SNV.Text =
            $"Суммарная цена: {StatisticsService.SumPrice(_computers).ToString("N2", _culture)} ₽";
        labelAveragePriceStats_SNV.Text =
            $"Средняя цена: {StatisticsService.AveragePrice(_computers).ToString("N2", _culture)} ₽";
        labelMinPriceStats_SNV.Text =
            $"Минимальная цена: {StatisticsService.MinPrice(_computers).ToString("N2", _culture)} ₽";
        labelMaxPriceStats_SNV.Text =
            $"Максимальная цена: {StatisticsService.MaxPrice(_computers).ToString("N2", _culture)} ₽";

        labelAverageClockStats_SNV.Text =
            $"Средняя частота: {StatisticsService.AverageClockGHz(_computers).ToString("0.00", _culture)} ГГц";
        labelMinClockStats_SNV.Text =
            $"Минимальная частота: {StatisticsService.MinClockGHz(_computers).ToString("0.00", _culture)} ГГц";
        labelMaxClockStats_SNV.Text =
            $"Максимальная частота: {StatisticsService.MaxClockGHz(_computers).ToString("0.00", _culture)} ГГц";
        labelAverageRamStats_SNV.Text =
            $"Средний объём ОЗУ: {StatisticsService.AverageRamGB(_computers).ToString("0.0", _culture)} ГБ";
        labelAverageStorageStats_SNV.Text =
            $"Средний объём накопителя: {StatisticsService.AverageStorageGB(_computers).ToString("0", _culture)} ГБ";
    }

    private void comboBoxChartType_SNV_SelectedIndexChanged(object sender, EventArgs e)
    {
        UpdateChart();
    }

    private void UpdateChart()
    {
        if (comboBoxChartType_SNV.SelectedIndex < 0)
            return;

        List<ChartPoint> points;
        string title;
        string axisXTitle;
        string axisYTitle;
        bool integerScale;

        switch (comboBoxChartType_SNV.SelectedIndex)
        {
            case 0:
                points = ChartDataService.CountByManufacturer(_computers);
                title = "Количество ПК по фирмам-изготовителям, шт.";
                axisXTitle = "Фирма-изготовитель";
                axisYTitle = "Количество, шт.";
                integerScale = true;
                break;
            case 1:
                points = ChartDataService.AveragePriceByManufacturer(_computers);
                title = "Средняя цена ПК по фирмам-изготовителям, руб.";
                axisXTitle = "Фирма-изготовитель";
                axisYTitle = "Средняя цена, руб.";
                integerScale = false;
                break;
            default:
                points = ChartDataService.PriceHistogram(_computers, 5);
                title = "Гистограмма цен: количество ПК в интервалах, шт.";
                axisXTitle = "Цена, руб.";
                axisYTitle = "Количество, шт.";
                integerScale = true;
                break;
        }

        var chartArea = chartStatistics_SNV.ChartAreas[ChartAreaId];
        var series = chartStatistics_SNV.Series[ChartSeriesId];

        series.Points.Clear();
        chartStatistics_SNV.Titles[ChartTitleId].Text = title;
        chartArea.AxisX.Title = axisXTitle;
        chartArea.AxisY.Title = axisYTitle;
        chartArea.AxisX.LabelStyle.Angle = points.Count > 8 ? -25 : 0;
        series.LabelFormat = integerScale ? "0" : "N0";
        series["PointWidth"] = comboBoxChartType_SNV.SelectedIndex == 2 ? "1" : "0.6";

        var suffix = integerScale ? "шт." : "руб.";
        for (var i = 0; i < points.Count; i++)
        {
            var point = points[i];
            var pointIndex = series.Points.AddXY(i, point.Value);
            var dataPoint = series.Points[pointIndex];
            dataPoint.AxisLabel = point.Label;
            dataPoint.Color = ChartPalette[i % ChartPalette.Length];
            dataPoint.Label = integerScale
                ? point.Value.ToString("0", _culture)
                : point.Value.ToString("N0", _culture);
            dataPoint.ToolTip = $"{point.Label}: {dataPoint.Label} {suffix}";
        }

        if (points.Count == 0)
        {
            chartArea.AxisY.Minimum = 0;
            chartArea.AxisY.Maximum = 1;
            chartArea.AxisY.Interval = 0.25;
            chartArea.AxisY.LabelStyle.Format = "0.##";
            return;
        }

        var maximum = points.Max(point => point.Value);
        if (integerScale)
        {
            double interval;
            double axisMaximum = GetIntegerAxisScale(maximum, out interval);
            chartArea.AxisY.Minimum = 0;
            chartArea.AxisY.Maximum = axisMaximum;
            chartArea.AxisY.Interval = interval;
            chartArea.AxisY.LabelStyle.Format = "0";
        }
        else
        {
            double interval;
            double axisMaximum = GetPriceAxisScale(maximum, out interval);
            chartArea.AxisY.Minimum = 0;
            chartArea.AxisY.Maximum = axisMaximum;
            chartArea.AxisY.Interval = interval;
            chartArea.AxisY.LabelStyle.Format = "N0";
        }
    }

    private static double GetIntegerAxisScale(double maximum, out double interval)
    {
        if (double.IsNaN(maximum) || maximum <= 0)
        {
            interval = 1;
            return 4;
        }

        var requiredStep = maximum / 4.0;
        var magnitude = Math.Pow(10, Math.Floor(Math.Log10(requiredStep)));
        var normalized = requiredStep / magnitude;
        double niceStep;

        if (normalized <= 1) niceStep = 1;
        else if (normalized <= 2) niceStep = 2;
        else if (normalized <= 5) niceStep = 5;
        else niceStep = 10;

        var step = Math.Max(1, niceStep * magnitude);
        interval = step;
        return step * 4;
    }

    private static double GetPriceAxisScale(double maximum, out double interval)
    {
        if (double.IsNaN(maximum) || maximum <= 0)
        {
            interval = 0.25;
            return 1;
        }

        var magnitude = Math.Pow(10, Math.Floor(Math.Log10(maximum)));
        var normalized = maximum / magnitude;
        double niceMaximum;

        if (normalized <= 1) niceMaximum = 1;
        else if (normalized <= 2) niceMaximum = 2;
        else if (normalized <= 5) niceMaximum = 5;
        else niceMaximum = 10;

        niceMaximum *= magnitude;
        interval = niceMaximum / 4.0;
        return niceMaximum;
    }
}
}
