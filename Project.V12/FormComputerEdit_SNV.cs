using Project.V12.Lib.Models;

namespace Project.V12
{
public partial class FormComputerEdit_SNV : Form
{
    private Computer _computer = new Computer();
    private bool _isEditMode;

    public Computer ResultComputer { get; private set; }

    public FormComputerEdit_SNV()
    {
        InitializeComponent();
        AddLabelRightPadding(tableLayoutPanelEdit_SNV);
        dateTimePickerReleaseDate_SNV.MinDate = ComputerLimits.MinReleaseDate;
        dateTimePickerReleaseDate_SNV.MaxDate = ComputerLimits.MaxReleaseDate;
        SetEditHints();
    }

    private static void AddLabelRightPadding(TableLayoutPanel layout)
    {
        foreach (Control control in layout.Controls)
        {
            if (control is Label label)
                label.Margin = new Padding(label.Margin.Left, label.Margin.Top, label.Margin.Right + 16, label.Margin.Bottom);
        }
    }

    public FormComputerEdit_SNV(int newId) : this()
    {
        _computer = new Computer
        {
            Id = newId,
            ReleaseDate = DateTime.Today,
            ClockGHz = 3.0,
            RamGB = 8,
            StorageGB = 512,
            PriceRub = 1000m
        };
        _isEditMode = false;
        Text = "Добавление персональной ЭВМ";
        FillControls();
    }

    public FormComputerEdit_SNV(Computer computer) : this()
    {
        ArgumentNullException.ThrowIfNull(computer);
        _computer = computer.Clone();
        _isEditMode = true;
        Text = "Редактирование персональной ЭВМ";
        FillControls();
    }

    private void SetEditHints()
    {
        toolTipEdit_SNV.SetToolTip(textBoxManufacturer_SNV, "Фирма-изготовитель персонального компьютера. Обязательное поле.");
        toolTipEdit_SNV.SetToolTip(textBoxModel_SNV, "Модель или серия персонального компьютера. Обязательное поле.");
        toolTipEdit_SNV.SetToolTip(textBoxCpuType_SNV, "Тип (модель) процессора. Обязательное поле.");
        toolTipEdit_SNV.SetToolTip(numericUpDownClockGHz_SNV, "Тактовая частота в гигагерцах: от 0,1 до 10,0.");
        toolTipEdit_SNV.SetToolTip(numericUpDownRamGB_SNV, "Объём оперативной памяти в гигабайтах: от 1 до 1024.");
        toolTipEdit_SNV.SetToolTip(numericUpDownStorageGB_SNV, "Объём накопителя (жёсткого диска) в гигабайтах.");
        toolTipEdit_SNV.SetToolTip(dateTimePickerReleaseDate_SNV, "Дата выпуска персонального компьютера.");
        toolTipEdit_SNV.SetToolTip(numericUpDownPriceRub_SNV, "Цена в рублях с точностью до копеек.");
        toolTipEdit_SNV.SetToolTip(textBoxSellerName_SNV, "Наименование фирмы-реализатора. Обязательное поле.");
        toolTipEdit_SNV.SetToolTip(textBoxSellerAddress_SNV, "Адрес фирмы-реализатора. Обязательное поле.");
        toolTipEdit_SNV.SetToolTip(textBoxSellerPhone_SNV, "Контактный телефон фирмы-реализатора. Обязательное поле.");
        toolTipEdit_SNV.SetToolTip(textBoxSellerNote_SNV, "Необязательное примечание: гарантия, условия поставки и другое.");
    }

    private void FillControls()
    {
        textBoxManufacturer_SNV.Text = _computer.Manufacturer;
        textBoxModel_SNV.Text = _computer.Model;
        textBoxCpuType_SNV.Text = _computer.CpuType;
        numericUpDownClockGHz_SNV.Value = Clamp((decimal)_computer.ClockGHz, numericUpDownClockGHz_SNV.Minimum, numericUpDownClockGHz_SNV.Maximum);
        numericUpDownRamGB_SNV.Value = Clamp(_computer.RamGB, numericUpDownRamGB_SNV.Minimum, numericUpDownRamGB_SNV.Maximum);
        numericUpDownStorageGB_SNV.Value = Clamp(_computer.StorageGB, numericUpDownStorageGB_SNV.Minimum, numericUpDownStorageGB_SNV.Maximum);
        dateTimePickerReleaseDate_SNV.Value = Clamp(_computer.ReleaseDate, dateTimePickerReleaseDate_SNV.MinDate, dateTimePickerReleaseDate_SNV.MaxDate);
        numericUpDownPriceRub_SNV.Value = Clamp(_computer.PriceRub, numericUpDownPriceRub_SNV.Minimum, numericUpDownPriceRub_SNV.Maximum);
        textBoxSellerName_SNV.Text = _computer.SellerName;
        textBoxSellerAddress_SNV.Text = _computer.SellerAddress;
        textBoxSellerPhone_SNV.Text = _computer.SellerPhone;
        textBoxSellerNote_SNV.Text = _computer.SellerNote;
    }

    private void ReadControlsIntoComputer()
    {
        _computer.Manufacturer = textBoxManufacturer_SNV.Text.Trim();
        _computer.Model = textBoxModel_SNV.Text.Trim();
        _computer.CpuType = textBoxCpuType_SNV.Text.Trim();
        _computer.ClockGHz = (double)numericUpDownClockGHz_SNV.Value;
        _computer.RamGB = (int)numericUpDownRamGB_SNV.Value;
        _computer.StorageGB = (int)numericUpDownStorageGB_SNV.Value;
        _computer.ReleaseDate = dateTimePickerReleaseDate_SNV.Value.Date;
        _computer.PriceRub = numericUpDownPriceRub_SNV.Value;
        _computer.SellerName = textBoxSellerName_SNV.Text.Trim();
        _computer.SellerAddress = textBoxSellerAddress_SNV.Text.Trim();
        _computer.SellerPhone = textBoxSellerPhone_SNV.Text.Trim();
        _computer.SellerNote = textBoxSellerNote_SNV.Text.Trim();
    }

    private void buttonSaveEdit_SNV_Click(object sender, EventArgs e)
    {
        ReadControlsIntoComputer();
        var errors = ComputerValidator.Validate(_computer);
        if (errors.Count > 0)
        {
            MessageBox.Show(
                this,
                string.Join(Environment.NewLine, errors),
                _isEditMode ? "Проверка изменений" : "Проверка данных",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        ResultComputer = _computer.Clone();
        DialogResult = DialogResult.OK;
    }

    private static decimal Clamp(decimal value, decimal minimum, decimal maximum) =>
        Math.Min(Math.Max(value, minimum), maximum);

    private static DateTime Clamp(DateTime value, DateTime minimum, DateTime maximum) =>
        value < minimum ? minimum : value > maximum ? maximum : value;
}
}
