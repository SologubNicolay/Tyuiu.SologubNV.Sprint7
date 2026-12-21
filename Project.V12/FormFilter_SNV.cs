using Project.V12.Lib.Models;

namespace Project.V12;

public partial class FormFilter_SNV : Form
{
    private readonly ComputerFilter _sourceFilter;

    public ComputerFilter? ResultFilter { get; private set; }

    public FormFilter_SNV()
    {
        InitializeComponent();
        AddLabelRightPadding(tableLayoutPanelFilter_SNV);
        _sourceFilter = new ComputerFilter();
        ConfigurePickersAndHints();
    }

    private static void AddLabelRightPadding(TableLayoutPanel layout)
    {
        foreach (Control control in layout.Controls)
        {
            if (control is Label label)
                label.Margin = new Padding(label.Margin.Left, label.Margin.Top, label.Margin.Right + 16, label.Margin.Bottom);
        }
    }

    public FormFilter_SNV(ComputerFilter currentFilter, IEnumerable<Computer> computers) : this()
    {
        ArgumentNullException.ThrowIfNull(currentFilter);
        ArgumentNullException.ThrowIfNull(computers);

        _sourceFilter = currentFilter.Clone();
        FillValueLists(computers);
        LoadFilterIntoControls();
    }

    private void ConfigurePickersAndHints()
    {
        dateTimePickerReleaseFrom_SNV.MinDate = ComputerLimits.MinReleaseDate;
        dateTimePickerReleaseFrom_SNV.MaxDate = ComputerLimits.MaxReleaseDate;
        dateTimePickerReleaseTo_SNV.MinDate = ComputerLimits.MinReleaseDate;
        dateTimePickerReleaseTo_SNV.MaxDate = ComputerLimits.MaxReleaseDate;
        dateTimePickerReleaseFrom_SNV.Value = ComputerLimits.MinReleaseDate;
        dateTimePickerReleaseTo_SNV.Value = ComputerLimits.MaxReleaseDate;
        dateTimePickerReleaseFrom_SNV.Enabled = checkBoxReleasePeriod_SNV.Checked;
        dateTimePickerReleaseTo_SNV.Enabled = checkBoxReleasePeriod_SNV.Checked;

        toolTipFilter_SNV.SetToolTip(comboBoxManufacturerFilter_SNV, "Ограничить выборку одной фирмой-изготовителем. «(все)» — без ограничения.");
        toolTipFilter_SNV.SetToolTip(comboBoxCpuTypeFilter_SNV, "Ограничить выборку одним типом процессора. «(все)» — без ограничения.");
        toolTipFilter_SNV.SetToolTip(numericUpDownClockFrom_SNV, "Нижняя граница тактовой частоты, ГГц (включительно).");
        toolTipFilter_SNV.SetToolTip(numericUpDownClockTo_SNV, "Верхняя граница тактовой частоты, ГГц (включительно).");
        toolTipFilter_SNV.SetToolTip(numericUpDownRamFrom_SNV, "Минимальный объём ОЗУ, ГБ (включительно).");
        toolTipFilter_SNV.SetToolTip(numericUpDownRamTo_SNV, "Максимальный объём ОЗУ, ГБ (включительно).");
        toolTipFilter_SNV.SetToolTip(numericUpDownStorageFrom_SNV, "Минимальный объём накопителя, ГБ (включительно).");
        toolTipFilter_SNV.SetToolTip(numericUpDownStorageTo_SNV, "Максимальный объём накопителя, ГБ (включительно).");
        toolTipFilter_SNV.SetToolTip(numericUpDownPriceFrom_SNV, "Минимальная цена, руб. (включительно).");
        toolTipFilter_SNV.SetToolTip(numericUpDownPriceTo_SNV, "Максимальная цена, руб. (включительно).");
        toolTipFilter_SNV.SetToolTip(checkBoxReleasePeriod_SNV, "Включите, чтобы отбирать записи за период даты выпуска.");
        toolTipFilter_SNV.SetToolTip(dateTimePickerReleaseFrom_SNV, "Начало периода даты выпуска (включительно).");
        toolTipFilter_SNV.SetToolTip(dateTimePickerReleaseTo_SNV, "Окончание периода даты выпуска (включительно).");
        toolTipFilter_SNV.SetToolTip(buttonApplyFilter_SNV, "Применить введённые условия и вернуться к реестру.");
        toolTipFilter_SNV.SetToolTip(buttonResetFilterDialog_SNV, "Вернуть все поля окна к значениям по умолчанию.");
        toolTipFilter_SNV.SetToolTip(buttonCancelFilter_SNV, "Закрыть окно без изменения действующего фильтра.");
    }

    private void FillValueLists(IEnumerable<Computer> computers)
    {
        var list = computers.ToList();

        var manufacturers = list
            .Select(computer => computer.Manufacturer)
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Distinct(StringComparer.CurrentCultureIgnoreCase)
            .OrderBy(value => value, StringComparer.CurrentCultureIgnoreCase)
            .ToList();

        var cpuTypes = list
            .Select(computer => computer.CpuType)
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Distinct(StringComparer.CurrentCultureIgnoreCase)
            .OrderBy(value => value, StringComparer.CurrentCultureIgnoreCase)
            .ToList();

        comboBoxManufacturerFilter_SNV.Items.Clear();
        comboBoxManufacturerFilter_SNV.Items.Add("(все)");
        foreach (var manufacturer in manufacturers)
            comboBoxManufacturerFilter_SNV.Items.Add(manufacturer);
        comboBoxManufacturerFilter_SNV.SelectedIndex = 0;

        comboBoxCpuTypeFilter_SNV.Items.Clear();
        comboBoxCpuTypeFilter_SNV.Items.Add("(все)");
        foreach (var cpuType in cpuTypes)
            comboBoxCpuTypeFilter_SNV.Items.Add(cpuType);
        comboBoxCpuTypeFilter_SNV.SelectedIndex = 0;
    }

    private void LoadFilterIntoControls()
    {
        comboBoxManufacturerFilter_SNV.SelectedIndex = FindValueIndex(comboBoxManufacturerFilter_SNV, _sourceFilter.Manufacturer);
        comboBoxCpuTypeFilter_SNV.SelectedIndex = FindValueIndex(comboBoxCpuTypeFilter_SNV, _sourceFilter.CpuType);

        numericUpDownClockFrom_SNV.Value = Clamp((decimal)_sourceFilter.ClockFrom, numericUpDownClockFrom_SNV);
        numericUpDownClockTo_SNV.Value = Clamp((decimal)_sourceFilter.ClockTo, numericUpDownClockTo_SNV);
        numericUpDownRamFrom_SNV.Value = Clamp(_sourceFilter.RamFrom, numericUpDownRamFrom_SNV);
        numericUpDownRamTo_SNV.Value = Clamp(_sourceFilter.RamTo, numericUpDownRamTo_SNV);
        numericUpDownStorageFrom_SNV.Value = Clamp(_sourceFilter.StorageFrom, numericUpDownStorageFrom_SNV);
        numericUpDownStorageTo_SNV.Value = Clamp(_sourceFilter.StorageTo, numericUpDownStorageTo_SNV);
        numericUpDownPriceFrom_SNV.Value = Clamp(_sourceFilter.PriceFrom, numericUpDownPriceFrom_SNV);
        numericUpDownPriceTo_SNV.Value = Clamp(_sourceFilter.PriceTo, numericUpDownPriceTo_SNV);

        var hasPeriod = _sourceFilter.ReleaseFrom.HasValue || _sourceFilter.ReleaseTo.HasValue;
        checkBoxReleasePeriod_SNV.Checked = hasPeriod;
        dateTimePickerReleaseFrom_SNV.Value = _sourceFilter.ReleaseFrom ?? ComputerLimits.MinReleaseDate;
        dateTimePickerReleaseTo_SNV.Value = _sourceFilter.ReleaseTo ?? ComputerLimits.MaxReleaseDate;
    }

    private static int FindValueIndex(ComboBox comboBox, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return 0;

        for (var i = 1; i < comboBox.Items.Count; i++)
        {
            if (string.Equals(comboBox.Items[i]?.ToString(), value, StringComparison.CurrentCultureIgnoreCase))
                return i;
        }

        return 0;
    }

    private static decimal Clamp(decimal value, NumericUpDown control) =>
        Math.Min(Math.Max(value, control.Minimum), control.Maximum);

    private void checkBoxReleasePeriod_SNV_CheckedChanged(object? sender, EventArgs e)
    {
        dateTimePickerReleaseFrom_SNV.Enabled = checkBoxReleasePeriod_SNV.Checked;
        dateTimePickerReleaseTo_SNV.Enabled = checkBoxReleasePeriod_SNV.Checked;
    }

    private void buttonResetFilterDialog_SNV_Click(object? sender, EventArgs e)
    {
        comboBoxManufacturerFilter_SNV.SelectedIndex = 0;
        comboBoxCpuTypeFilter_SNV.SelectedIndex = 0;
        numericUpDownClockFrom_SNV.Value = numericUpDownClockFrom_SNV.Minimum;
        numericUpDownClockTo_SNV.Value = numericUpDownClockTo_SNV.Maximum;
        numericUpDownRamFrom_SNV.Value = numericUpDownRamFrom_SNV.Minimum;
        numericUpDownRamTo_SNV.Value = numericUpDownRamTo_SNV.Maximum;
        numericUpDownStorageFrom_SNV.Value = numericUpDownStorageFrom_SNV.Minimum;
        numericUpDownStorageTo_SNV.Value = numericUpDownStorageTo_SNV.Maximum;
        numericUpDownPriceFrom_SNV.Value = numericUpDownPriceFrom_SNV.Minimum;
        numericUpDownPriceTo_SNV.Value = numericUpDownPriceTo_SNV.Maximum;
        checkBoxReleasePeriod_SNV.Checked = false;
        dateTimePickerReleaseFrom_SNV.Value = ComputerLimits.MinReleaseDate;
        dateTimePickerReleaseTo_SNV.Value = ComputerLimits.MaxReleaseDate;
    }

    private void buttonApplyFilter_SNV_Click(object? sender, EventArgs e)
    {
        if (!ValidateRanges())
            return;

        ResultFilter = new ComputerFilter
        {
            Manufacturer = SelectedText(comboBoxManufacturerFilter_SNV),
            CpuType = SelectedText(comboBoxCpuTypeFilter_SNV),
            ClockFrom = (double)numericUpDownClockFrom_SNV.Value,
            ClockTo = (double)numericUpDownClockTo_SNV.Value,
            RamFrom = (int)numericUpDownRamFrom_SNV.Value,
            RamTo = (int)numericUpDownRamTo_SNV.Value,
            StorageFrom = (int)numericUpDownStorageFrom_SNV.Value,
            StorageTo = (int)numericUpDownStorageTo_SNV.Value,
            PriceFrom = numericUpDownPriceFrom_SNV.Value,
            PriceTo = numericUpDownPriceTo_SNV.Value,
            ReleaseFrom = checkBoxReleasePeriod_SNV.Checked ? dateTimePickerReleaseFrom_SNV.Value.Date : null,
            ReleaseTo = checkBoxReleasePeriod_SNV.Checked ? dateTimePickerReleaseTo_SNV.Value.Date : null
        };

        DialogResult = DialogResult.OK;
    }

    private static string? SelectedText(ComboBox comboBox) =>
        comboBox.SelectedIndex > 0 ? comboBox.SelectedItem?.ToString() : null;

    private bool ValidateRanges()
    {
        if (numericUpDownClockFrom_SNV.Value > numericUpDownClockTo_SNV.Value)
            return ShowRangeError("Диапазон тактовой частоты задан неверно: значение «от» больше значения «до».");
        if (numericUpDownRamFrom_SNV.Value > numericUpDownRamTo_SNV.Value)
            return ShowRangeError("Диапазон объёма ОЗУ задан неверно: значение «от» больше значения «до».");
        if (numericUpDownStorageFrom_SNV.Value > numericUpDownStorageTo_SNV.Value)
            return ShowRangeError("Диапазон объёма накопителя задан неверно: значение «от» больше значения «до».");
        if (numericUpDownPriceFrom_SNV.Value > numericUpDownPriceTo_SNV.Value)
            return ShowRangeError("Диапазон цены задан неверно: значение «от» больше значения «до».");
        if (checkBoxReleasePeriod_SNV.Checked && dateTimePickerReleaseFrom_SNV.Value.Date > dateTimePickerReleaseTo_SNV.Value.Date)
            return ShowRangeError("Период даты выпуска задан неверно: дата «с» позже даты «по».");

        return true;
    }

    private bool ShowRangeError(string message)
    {
        MessageBox.Show(this, message, "Проверка фильтра", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return false;
    }

    private void numericUpDownStorageTo_SNV_ValueChanged(object sender, EventArgs e)
    {

    }
}
