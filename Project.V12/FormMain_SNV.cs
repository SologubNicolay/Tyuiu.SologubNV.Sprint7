using System.Globalization;
using Project.V12.Lib.Data;
using Project.V12.Lib.Models;
using Project.V12.Lib.Services;

namespace Project.V12;

public partial class FormMain_SNV : Form
{
    private readonly CultureInfo _culture = CultureInfo.CurrentCulture;

    private List<Computer> _allComputers = new();
    private List<Computer> _visibleComputers = new();
    private ComputerFilter _filter = new();
    private ComputerSortField _sortField = ComputerSortField.Id;
    private bool _sortAscending = true;
    private string? _currentFilePath;
    private bool _isDirty;
    private bool _isDemoData;
    private bool _suppressViewEvents;

    public FormMain_SNV()
    {
        InitializeComponent();
        SetMainHints();
        UpdateWindowTitle();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        TryLoadDemoData();
    }

    private void TryLoadDemoData()
    {
        var demoPath = Path.Combine(AppContext.BaseDirectory, "Data", "computers.csv");
        if (File.Exists(demoPath))
        {
            try
            {
                _allComputers = CsvStorage.Load(demoPath);
                _isDemoData = true;
                _isDirty = false;
            }
            catch (Exception ex)
            {
                _allComputers = new List<Computer>();
                _isDemoData = false;
                MessageBox.Show(
                    this,
                    $"Не удалось загрузить демонстрационный набор.{Environment.NewLine}{ex.Message}",
                    "Демонстрационные данные",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        ApplyView();
    }

    private void SetMainHints()
    {
        toolTipHints_SNV.SetToolTip(
            textBoxSearch_SNV,
            "Введите часть названия изготовителя, модели, процессора, продавца, адреса, телефона или примечания. Поиск идёт сразу при вводе, без учёта регистра.");
        toolTipHints_SNV.SetToolTip(buttonSearch_SNV, "Применить поиск и перейти к таблице.");
        toolTipHints_SNV.SetToolTip(
            buttonFilter_SNV,
            "Открыть окно фильтра: изготовитель, тип процессора, диапазоны частоты, ОЗУ, накопителя, цены и период даты выпуска.");
        toolTipHints_SNV.SetToolTip(buttonClearSearch_SNV, "Очистить поле быстрого поиска.");
        toolTipHints_SNV.SetToolTip(
            dataGridViewComputers_SNV,
            "Реестр персональных ЭВМ. Щелчок по заголовку столбца сортирует таблицу, двойной щелчок по строке открывает запись для редактирования.");
    }

    

    private void ApplyView(int? preferredSelectionId = null)
    {
        var selectedId = preferredSelectionId ?? GetSelectedComputer()?.Id;

        var result = ComputerSearchService.Search(_allComputers, textBoxSearch_SNV.Text);
        result = ComputerFilterService.Apply(result, _filter);
        result = ComputerSortService.Sort(result, _sortField, _sortAscending);
        _visibleComputers = result;

        RefreshGrid(selectedId);
        UpdateStatus();
        UpdateWindowTitle();
    }

    private Computer? GetSelectedComputer() =>
        dataGridViewComputers_SNV.CurrentRow?.Tag as Computer;

    private void RefreshGrid(int? selectedId)
    {
        _suppressViewEvents = true;
        try
        {
            dataGridViewComputers_SNV.Rows.Clear();

            foreach (DataGridViewColumn column in dataGridViewComputers_SNV.Columns)
                column.HeaderCell.SortGlyphDirection = SortOrder.None;

            var sortedColumn = GetColumnForSortField(_sortField);
            if (sortedColumn is not null)
                sortedColumn.HeaderCell.SortGlyphDirection = _sortAscending ? SortOrder.Ascending : SortOrder.Descending;

            foreach (var computer in _visibleComputers)
            {
                var rowIndex = dataGridViewComputers_SNV.Rows.Add(
                    computer.Id.ToString(CultureInfo.InvariantCulture),
                    computer.Manufacturer,
                    computer.Model,
                    computer.CpuType,
                    computer.ClockGHz.ToString("0.0##", _culture),
                    computer.RamGB.ToString(CultureInfo.InvariantCulture),
                    computer.StorageGB.ToString(CultureInfo.InvariantCulture),
                    computer.ReleaseDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture),
                    computer.PriceRub.ToString("N2", _culture),
                    computer.SellerName,
                    computer.SellerAddress,
                    computer.SellerPhone,
                    computer.SellerNote.ReplaceLineEndings(" "));

                dataGridViewComputers_SNV.Rows[rowIndex].Tag = computer;
            }

            if (dataGridViewComputers_SNV.Rows.Count > 0)
            {
                var rowIndex = 0;
                if (selectedId.HasValue)
                {
                    var found = _visibleComputers.FindIndex(computer => computer.Id == selectedId.Value);
                    if (found >= 0)
                        rowIndex = found;
                }

                dataGridViewComputers_SNV.CurrentCell = dataGridViewComputers_SNV.Rows[rowIndex].Cells[0];
                dataGridViewComputers_SNV.Rows[rowIndex].Selected = true;
            }
        }
        finally
        {
            _suppressViewEvents = false;
        }

        UpdateSelectionState();
    }

    private void UpdateStatus()
    {
        toolStripStatusLabelCount_SNV.Text = $"Показано: {_visibleComputers.Count} из {_allComputers.Count}";
        toolStripStatusLabelFile_SNV.Text = _currentFilePath ?? (_isDemoData ? "Демонстрационный набор" : "Файл не выбран");
        toolStripStatusLabelFile_SNV.ToolTipText = _currentFilePath
            ?? (_isDemoData
                ? Path.Combine(AppContext.BaseDirectory, "Data", "computers.csv")
                : "Откройте CSV-файл или добавьте записи.");

        var arrow = _sortAscending ? "↑" : "↓";
        toolStripStatusLabelSort_SNV.Text = $"Сортировка: {GetSortCaption(_sortField)} {arrow}";
    }

    private void UpdateWindowTitle()
    {
        var title = "Персональные ЭВМ — реестр ПК";
        if (_currentFilePath is not null)
            title += $" — {Path.GetFileName(_currentFilePath)}";
        if (_isDirty)
            title += " *";
        Text = title;
    }

    private void UpdateSelectionState()
    {
        var hasSelection = GetSelectedComputer() is not null;
        toolStripButtonEdit_SNV.Enabled = hasSelection;
        toolStripButtonDelete_SNV.Enabled = hasSelection;
        toolStripMenuItemEdit_SNV.Enabled = hasSelection;
        toolStripMenuItemDelete_SNV.Enabled = hasSelection;
    }

    private static string GetSortCaption(ComputerSortField field) => field switch
    {
        ComputerSortField.Id => "ID",
        ComputerSortField.Manufacturer => "Изготовитель",
        ComputerSortField.Model => "Модель",
        ComputerSortField.CpuType => "Тип процессора",
        ComputerSortField.ClockGHz => "Частота",
        ComputerSortField.RamGB => "ОЗУ",
        ComputerSortField.StorageGB => "Накопитель",
        ComputerSortField.ReleaseDate => "Дата выпуска",
        ComputerSortField.PriceRub => "Цена",
        ComputerSortField.SellerName => "Фирма-реализатор",
        ComputerSortField.SellerAddress => "Адрес",
        ComputerSortField.SellerPhone => "Телефон",
        ComputerSortField.SellerNote => "Примечание",
        _ => field.ToString()
    };

    private static ComputerSortField? GetSortFieldForColumn(string? columnName) => columnName switch
    {
        "dataGridViewTextBoxColumnId_SNV" => ComputerSortField.Id,
        "dataGridViewTextBoxColumnManufacturer_SNV" => ComputerSortField.Manufacturer,
        "dataGridViewTextBoxColumnModel_SNV" => ComputerSortField.Model,
        "dataGridViewTextBoxColumnCpuType_SNV" => ComputerSortField.CpuType,
        "dataGridViewTextBoxColumnClockGHz_SNV" => ComputerSortField.ClockGHz,
        "dataGridViewTextBoxColumnRamGB_SNV" => ComputerSortField.RamGB,
        "dataGridViewTextBoxColumnStorageGB_SNV" => ComputerSortField.StorageGB,
        "dataGridViewTextBoxColumnReleaseDate_SNV" => ComputerSortField.ReleaseDate,
        "dataGridViewTextBoxColumnPriceRub_SNV" => ComputerSortField.PriceRub,
        "dataGridViewTextBoxColumnSellerName_SNV" => ComputerSortField.SellerName,
        "dataGridViewTextBoxColumnSellerAddress_SNV" => ComputerSortField.SellerAddress,
        "dataGridViewTextBoxColumnSellerPhone_SNV" => ComputerSortField.SellerPhone,
        "dataGridViewTextBoxColumnSellerNote_SNV" => ComputerSortField.SellerNote,
        _ => null
    };

    private DataGridViewColumn? GetColumnForSortField(ComputerSortField field) => field switch
    {
        ComputerSortField.Id => dataGridViewTextBoxColumnId_SNV,
        ComputerSortField.Manufacturer => dataGridViewTextBoxColumnManufacturer_SNV,
        ComputerSortField.Model => dataGridViewTextBoxColumnModel_SNV,
        ComputerSortField.CpuType => dataGridViewTextBoxColumnCpuType_SNV,
        ComputerSortField.ClockGHz => dataGridViewTextBoxColumnClockGHz_SNV,
        ComputerSortField.RamGB => dataGridViewTextBoxColumnRamGB_SNV,
        ComputerSortField.StorageGB => dataGridViewTextBoxColumnStorageGB_SNV,
        ComputerSortField.ReleaseDate => dataGridViewTextBoxColumnReleaseDate_SNV,
        ComputerSortField.PriceRub => dataGridViewTextBoxColumnPriceRub_SNV,
        ComputerSortField.SellerName => dataGridViewTextBoxColumnSellerName_SNV,
        ComputerSortField.SellerAddress => dataGridViewTextBoxColumnSellerAddress_SNV,
        ComputerSortField.SellerPhone => dataGridViewTextBoxColumnSellerPhone_SNV,
        ComputerSortField.SellerNote => dataGridViewTextBoxColumnSellerNote_SNV,
        _ => null
    };

    private void dataGridViewComputers_SNV_SelectionChanged(object? sender, EventArgs e)
    {
        if (_suppressViewEvents)
            return;
        UpdateSelectionState();
    }

    private void dataGridViewComputers_SNV_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
    {
        if (e.ColumnIndex < 0 || e.ColumnIndex >= dataGridViewComputers_SNV.Columns.Count)
            return;

        var column = dataGridViewComputers_SNV.Columns[e.ColumnIndex];
        var field = GetSortFieldForColumn(column.Name);
        if (field is null)
            return;

        var selectedId = GetSelectedComputer()?.Id;
        if (_sortField == field.Value)
            _sortAscending = !_sortAscending;
        else
        {
            _sortField = field.Value;
            _sortAscending = true;
        }

        ApplyView(selectedId);
    }

    private void dataGridViewComputers_SNV_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= dataGridViewComputers_SNV.Rows.Count)
            return;

        if (dataGridViewComputers_SNV.Rows[e.RowIndex].Tag is Computer computer)
            EditComputer(computer);
    }

    

    private void textBoxSearch_SNV_TextChanged(object? sender, EventArgs e)
    {
        if (_suppressViewEvents)
            return;
        ApplyView(GetSelectedComputer()?.Id);
    }

    private void Search_Click(object? sender, EventArgs e)
    {
        ApplyView(GetSelectedComputer()?.Id);
        dataGridViewComputers_SNV.Focus();
    }

    private void ClearSearch_Click(object? sender, EventArgs e)
    {
        if (textBoxSearch_SNV.Text.Length > 0)
            textBoxSearch_SNV.Clear();
        else
            ApplyView(GetSelectedComputer()?.Id);
        dataGridViewComputers_SNV.Focus();
    }

    private void Filter_Click(object? sender, EventArgs e)
    {
        using var dialog = new FormFilter_SNV(_filter, _allComputers);
        if (dialog.ShowDialog(this) != DialogResult.OK || dialog.ResultFilter is null)
            return;

        _filter = dialog.ResultFilter;
        ApplyView(GetSelectedComputer()?.Id);
    }

    private void ResetFilter_Click(object? sender, EventArgs e)
    {
        _filter = new ComputerFilter();
        _sortField = ComputerSortField.Id;
        _sortAscending = true;

        _suppressViewEvents = true;
        try
        {
            textBoxSearch_SNV.Text = string.Empty;
        }
        finally
        {
            _suppressViewEvents = false;
        }

        ApplyView();
    }

    

    private void OpenFile_Click(object? sender, EventArgs e)
    {
        if (!ConfirmSaveChanges())
            return;

        var directory = _currentFilePath is not null ? Path.GetDirectoryName(_currentFilePath) : null;
        if (string.IsNullOrEmpty(directory) || !Directory.Exists(directory))
        {
            var dataDirectory = Path.Combine(AppContext.BaseDirectory, "Data");
            directory = Directory.Exists(dataDirectory)
                ? dataDirectory
                : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        }

        openFileDialogCsv_SNV.InitialDirectory = directory;
        if (openFileDialogCsv_SNV.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            var loaded = CsvStorage.Load(openFileDialogCsv_SNV.FileName);
            _allComputers = loaded;
            _currentFilePath = openFileDialogCsv_SNV.FileName;
            _isDemoData = false;
            _isDirty = false;
            _filter = new ComputerFilter();
            _sortField = ComputerSortField.Id;
            _sortAscending = true;

            _suppressViewEvents = true;
            try
            {
                textBoxSearch_SNV.Text = string.Empty;
            }
            finally
            {
                _suppressViewEvents = false;
            }

            ApplyView();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                this,
                $"Не удалось открыть файл.{Environment.NewLine}{ex.Message}",
                "Ошибка чтения CSV",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void SaveFile_Click(object? sender, EventArgs e)
    {
        SaveData();
    }

    private void SaveFileAs_Click(object? sender, EventArgs e)
    {
        SaveDataAs();
    }

    private bool SaveData()
    {
        if (_currentFilePath is null)
            return SaveDataAs();
        if (!SaveToFile(_currentFilePath))
            return false;
        UpdateStatus();
        UpdateWindowTitle();
        return true;
    }

    private bool SaveDataAs()
    {
        var directory = _currentFilePath is not null ? Path.GetDirectoryName(_currentFilePath) : null;
        if (string.IsNullOrEmpty(directory) || !Directory.Exists(directory))
        {
            var dataDirectory = Path.Combine(AppContext.BaseDirectory, "Data");
            directory = Directory.Exists(dataDirectory)
                ? dataDirectory
                : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        }

        saveFileDialogCsv_SNV.InitialDirectory = directory;
        saveFileDialogCsv_SNV.FileName = _currentFilePath is not null
            ? Path.GetFileName(_currentFilePath)
            : "computers.csv";

        if (saveFileDialogCsv_SNV.ShowDialog(this) != DialogResult.OK)
            return false;

        var path = saveFileDialogCsv_SNV.FileName;
        if (!SaveToFile(path))
            return false;

        _currentFilePath = path;
        _isDemoData = false;
        UpdateStatus();
        UpdateWindowTitle();
        return true;
    }

    private bool SaveToFile(string path)
    {
        try
        {
            CsvStorage.Save(path, _allComputers);
            _isDirty = false;
            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                this,
                $"Не удалось сохранить файл.{Environment.NewLine}{ex.Message}",
                "Ошибка сохранения CSV",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return false;
        }
    }

    private bool ConfirmSaveChanges()
    {
        if (!_isDirty)
            return true;

        var answer = MessageBox.Show(
            this,
            "В реестре есть несохранённые изменения. Сохранить их?",
            "Персональные ЭВМ",
            MessageBoxButtons.YesNoCancel,
            MessageBoxIcon.Question);

        if (answer == DialogResult.Cancel)
            return false;
        if (answer == DialogResult.Yes)
            return SaveData();
        return true;
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (_isDirty && !ConfirmSaveChanges())
        {
            e.Cancel = true;
            return;
        }

        base.OnFormClosing(e);
    }

    private void Exit_Click(object? sender, EventArgs e)
    {
        Close();
    }

    

    private void AddComputer_Click(object? sender, EventArgs e)
    {
        var nextId = _allComputers.Count == 0 ? 1 : _allComputers.Max(computer => computer.Id) + 1;
        using var dialog = new FormComputerEdit_SNV(nextId);
        if (dialog.ShowDialog(this) != DialogResult.OK || dialog.ResultComputer is null)
            return;

        var added = dialog.ResultComputer;
        _allComputers.Add(added);
        _isDirty = true;
        ApplyView(added.Id);

        if (!_visibleComputers.Any(computer => computer.Id == added.Id))
        {
            MessageBox.Show(
                this,
                "Запись добавлена, но не отображается из-за текущего поиска или фильтра.",
                "Добавление записи",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }

    private void EditComputer_Click(object? sender, EventArgs e)
    {
        var selected = GetSelectedComputer();
        if (selected is null)
        {
            ShowSelectionNeeded();
            return;
        }

        EditComputer(selected);
    }

    private void EditComputer(Computer computer)
    {
        using var dialog = new FormComputerEdit_SNV(computer);
        if (dialog.ShowDialog(this) != DialogResult.OK || dialog.ResultComputer is null)
            return;

        var edited = dialog.ResultComputer;
        var index = _allComputers.FindIndex(item => item.Id == computer.Id);
        if (index < 0)
            return;

        _allComputers[index] = edited;
        _isDirty = true;
        ApplyView(edited.Id);
    }

    private void DeleteComputer_Click(object? sender, EventArgs e)
    {
        var selected = GetSelectedComputer();
        if (selected is null)
        {
            ShowSelectionNeeded();
            return;
        }

        var answer = MessageBox.Show(
            this,
            $"Удалить запись «{selected.Manufacturer} {selected.Model}» (ID {selected.Id})?",
            "Удаление записи",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (answer != DialogResult.Yes)
            return;

        _allComputers.RemoveAll(computer => computer.Id == selected.Id);
        _isDirty = true;
        ApplyView();
    }

    private void ShowSelectionNeeded()
    {
        MessageBox.Show(
            this,
            "Сначала выберите запись в таблице.",
            "Персональные ЭВМ",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    

    private void ShowStatistics_Click(object? sender, EventArgs e)
    {
        if (_visibleComputers.Count == 0)
        {
            MessageBox.Show(
                this,
                "Нет записей для статистики. Загрузите данные или измените условия поиска и фильтра.",
                "Статистика и диаграмма",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        using var form = new FormStatistics_SNV(_visibleComputers);
        form.ShowDialog(this);
    }

    private void ShowUserGuide_Click(object? sender, EventArgs e)
    {
        using var form = new FormUserGuide_SNV();
        form.ShowDialog(this);
    }

    private void ShowAbout_Click(object? sender, EventArgs e)
    {
        using var form = new FormAbout_SNV();
        form.ShowDialog(this);
    }
}
