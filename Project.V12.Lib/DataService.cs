using System.Globalization;
using System.Text;
namespace Project.V12.Lib
{
public class DataService
{
    public List<Computer> Load(string path) => CsvStorage.Load(path);

    public void Save(string path, IEnumerable<Computer> computers) => CsvStorage.Save(path, computers);

    public List<Computer> Search(IEnumerable<Computer> computers, string query) =>
        ComputerSearchService.Search(computers, query);

    public List<Computer> ApplyFilter(IEnumerable<Computer> computers, ComputerFilter filter) =>
        ComputerFilterService.Apply(computers, filter);

    public List<Computer> Sort(IEnumerable<Computer> computers, ComputerSortField field, bool ascending) =>
        ComputerSortService.Sort(computers, field, ascending);

    public int Count(IEnumerable<Computer> computers) => StatisticsService.Count(computers);

    public decimal SumPrice(IEnumerable<Computer> computers) => StatisticsService.SumPrice(computers);

    public decimal AveragePrice(IEnumerable<Computer> computers) => StatisticsService.AveragePrice(computers);

    public decimal MinPrice(IEnumerable<Computer> computers) => StatisticsService.MinPrice(computers);

    public decimal MaxPrice(IEnumerable<Computer> computers) => StatisticsService.MaxPrice(computers);

    public double AverageClockGHz(IEnumerable<Computer> computers) => StatisticsService.AverageClockGHz(computers);

    public double MinClockGHz(IEnumerable<Computer> computers) => StatisticsService.MinClockGHz(computers);

    public double MaxClockGHz(IEnumerable<Computer> computers) => StatisticsService.MaxClockGHz(computers);

    public double AverageRamGB(IEnumerable<Computer> computers) => StatisticsService.AverageRamGB(computers);

    public double AverageStorageGB(IEnumerable<Computer> computers) => StatisticsService.AverageStorageGB(computers);

    public List<ChartPoint> CountByManufacturer(IEnumerable<Computer> computers) =>
        ChartDataService.CountByManufacturer(computers);

    public List<ChartPoint> AveragePriceByManufacturer(IEnumerable<Computer> computers) =>
        ChartDataService.AveragePriceByManufacturer(computers);

    public List<ChartPoint> PriceHistogram(IEnumerable<Computer> computers, int bucketCount = 5) =>
        ChartDataService.PriceHistogram(computers, bucketCount);
}

public static class CsvStorage
{
    public const char Delimiter = ';';

    public static readonly string[] Columns =
    {
        "Id",
        "Manufacturer",
        "Model",
        "CpuType",
        "ClockGHz",
        "RamGB",
        "StorageGB",
        "ReleaseDate",
        "PriceRub",
        "SellerName",
        "SellerAddress",
        "SellerPhone",
        "SellerNote"
    };

    private static readonly string[] DateFormats = { "yyyy-MM-dd", "dd.MM.yyyy" };
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    public static List<Computer> Load(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        if (!File.Exists(path))
            throw new FileNotFoundException("Файл CSV не найден.", path);

        var text = File.ReadAllText(path, Encoding.UTF8).TrimStart('\uFEFF');
        var records = Parse(text)
            .Where(record => record.Any(field => !string.IsNullOrWhiteSpace(field)))
            .ToList();

        if (records.Count == 0)
            throw new InvalidDataException("Файл пуст. Ожидается строка заголовков и хотя бы одна запись.");

        var header = records[0].Select(column => column.Trim()).ToArray();
        if (header.Length != Columns.Length)
            throw new InvalidDataException(
                $"Неверный заголовок CSV: ожидается {Columns.Length} столбцов ({string.Join(Delimiter, Columns)}).");

        for (var i = 0; i < Columns.Length; i++)
        {
            if (!string.Equals(header[i], Columns[i], StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException(
                    $"Неверный заголовок CSV в столбце {i + 1}: ожидается «{Columns[i]}», получено «{header[i]}».");
        }
        var result = new List<Computer>();
        var ids = new HashSet<int>();

        for (var recordIndex = 1; recordIndex < records.Count; recordIndex++)
        {
            var fields = records[recordIndex];
            var lineNumber = recordIndex + 1;
            if (fields.Length != Columns.Length)
                throw new InvalidDataException(
                    $"Строка {lineNumber}: ожидается {Columns.Length} значений, найдено {fields.Length}.");

            var computer = new Computer
            {
                Id = ParseInt(fields[0], "Id", lineNumber),
                Manufacturer = fields[1].Trim(),
                Model = fields[2].Trim(),
                CpuType = fields[3].Trim(),
                ClockGHz = ParseDouble(fields[4], "ClockGHz", lineNumber),
                RamGB = ParseInt(fields[5], "RamGB", lineNumber),
                StorageGB = ParseInt(fields[6], "StorageGB", lineNumber),
                ReleaseDate = ParseDate(fields[7], lineNumber),
                PriceRub = ParseDecimal(fields[8], "PriceRub", lineNumber),
                SellerName = fields[9].Trim(),
                SellerAddress = fields[10].Trim(),
                SellerPhone = fields[11].Trim(),
                SellerNote = fields[12].Trim()
            };

            var errors = ComputerValidator.Validate(computer);
            if (errors.Count > 0)
                throw new InvalidDataException($"Строка {lineNumber}: {string.Join(" ", errors)}");

            if (!ids.Add(computer.Id))
                throw new InvalidDataException($"Строка {lineNumber}: повторяющийся Id = {computer.Id}.");

            result.Add(computer);
        }

        return result;
    }
    public static void Save(string path, IEnumerable<Computer> computers)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentNullException.ThrowIfNull(computers);

        var list = computers.ToList();
        var ids = new HashSet<int>();
        for (var i = 0; i < list.Count; i++)
        {
            var errors = ComputerValidator.Validate(list[i]);
            if (errors.Count > 0)
                throw new InvalidDataException($"Запись {i + 1} (Id = {list[i].Id}): {string.Join(" ", errors)}");
            if (!ids.Add(list[i].Id))
                throw new InvalidDataException($"Запись {i + 1}: повторяющийся Id = {list[i].Id}.");
        }

        var builder = new StringBuilder();
        builder.Append(string.Join(Delimiter.ToString(), Columns)).Append("\r\n");

        foreach (var computer in list)
        {
            var fields = new[]
            {
                computer.Id.ToString(Invariant),
                EscapeField(computer.Manufacturer),
                EscapeField(computer.Model),
                EscapeField(computer.CpuType),
                computer.ClockGHz.ToString("0.############", Invariant),
                computer.RamGB.ToString(Invariant),
                computer.StorageGB.ToString(Invariant),
                computer.ReleaseDate.ToString("yyyy-MM-dd", Invariant),
                computer.PriceRub.ToString("0.00", Invariant),
                EscapeField(computer.SellerName),
                EscapeField(computer.SellerAddress),
                EscapeField(computer.SellerPhone),
                EscapeField(computer.SellerNote)
            };
            builder.Append(string.Join(Delimiter.ToString(), fields)).Append("\r\n");
        }

        File.WriteAllText(path, builder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
    }
    public static string EscapeField(string value)
    {
        value ??= string.Empty;
        var needsQuotes = value.IndexOfAny(new[] { Delimiter, '"', '\r', '\n' }) >= 0;
        if (!needsQuotes)
            return value;

        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }
    public static List<string[]> Parse(string text, char delimiter = Delimiter)
    {
        ArgumentNullException.ThrowIfNull(text);

        var records = new List<string[]>();
        var fields = new List<string>();
        var field = new StringBuilder();
        var inQuotes = false;

        for (var i = 0; i < text.Length; i++)
        {
            var c = text[i];

            if (inQuotes)
            {
                if (c == '"')
                {
                    if (i + 1 < text.Length && text[i + 1] == '"')
                    {
                        field.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    field.Append(c);
                }

                continue;
            }

            if (c == '"')
            {
                if (field.Length > 0)
                    throw new InvalidDataException($"Некорректная кавычка в позиции {i + 1}.");
                inQuotes = true;
            }
            else if (c == delimiter)
            {
                fields.Add(field.ToString());
                field.Clear();
            }
            else if (c == '\r' || c == '\n')
            {
                if (c == '\r' && i + 1 < text.Length && text[i + 1] == '\n')
                    i++;

                fields.Add(field.ToString());
                field.Clear();
                records.Add(fields.ToArray());
                fields.Clear();
            }
            else
            {
                field.Append(c);
            }
        }

        if (inQuotes)
            throw new InvalidDataException("Незакрытая кавычка в CSV-файле.");

        if (field.Length > 0 || fields.Count > 0)
        {
            fields.Add(field.ToString());
            records.Add(fields.ToArray());
        }

        return records;
    }
    private static int ParseInt(string raw, string column, int lineNumber)
    {
        if (!int.TryParse(raw.Trim(), NumberStyles.Integer, Invariant, out var value))
            throw new InvalidDataException(
                $"Строка {lineNumber}: поле «{column}» должно быть целым числом, получено «{raw}».");
        return value;
    }
    private static double ParseDouble(string raw, string column, int lineNumber)
    {
        var text = raw.Trim();
        if (double.TryParse(text, NumberStyles.Float, Invariant, out var value) ||
            double.TryParse(text.Replace(',', '.'), NumberStyles.Float, Invariant, out value))
            return value;

        throw new InvalidDataException(
            $"Строка {lineNumber}: поле «{column}» должно быть числом, получено «{raw}».");
    }
    private static decimal ParseDecimal(string raw, string column, int lineNumber)
    {
        var text = raw.Trim();
        if (decimal.TryParse(text, NumberStyles.Float, Invariant, out var value) ||
            decimal.TryParse(text.Replace(',', '.'), NumberStyles.Float, Invariant, out value))
            return value;

        throw new InvalidDataException(
            $"Строка {lineNumber}: поле «{column}» должно быть числом, получено «{raw}».");
    }

    private static DateTime ParseDate(string raw, int lineNumber)
    {
        if (DateTime.TryParseExact(raw.Trim(), DateFormats, Invariant, DateTimeStyles.None, out var date))
            return date.Date;

        throw new InvalidDataException(
            $"Строка {lineNumber}: поле «ReleaseDate» должно быть датой в формате ГГГГ-ММ-ДД, получено «{raw}».");
    }
}
public sealed class ChartPoint
{
    public ChartPoint()
    {
    }

    public ChartPoint(string label, double value)
    {
        Label = label;
        Value = value;
    }

    public string Label { get; set; } = string.Empty;
    public double Value { get; set; }
}
public sealed class Computer
{
    public int Id { get; set; }

    public string Manufacturer { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;
    public string CpuType { get; set; } = string.Empty;
    public double ClockGHz { get; set; }
    public int RamGB { get; set; }
    public int StorageGB { get; set; }
    public DateTime ReleaseDate { get; set; }
    public decimal PriceRub { get; set; }
    public string SellerName { get; set; } = string.Empty;
    public string SellerAddress { get; set; } = string.Empty;
    public string SellerPhone { get; set; } = string.Empty;
    public string SellerNote { get; set; } = string.Empty;
    public Computer Clone() => (Computer)MemberwiseClone();
}
public sealed class ComputerFilter
{
    public string Manufacturer { get; set; }
    public string CpuType { get; set; }

    public double ClockFrom { get; set; } = 0;
    public double ClockTo { get; set; } = ComputerLimits.MaxClockGHz;

    public int RamFrom { get; set; } = 0;
    public int RamTo { get; set; } = ComputerLimits.MaxRamGB;

    public int StorageFrom { get; set; } = 0;
    public int StorageTo { get; set; } = ComputerLimits.MaxStorageGB;

    public decimal PriceFrom { get; set; } = 0;
    public decimal PriceTo { get; set; } = ComputerLimits.MaxPriceRub;

    public DateTime? ReleaseFrom { get; set; }
    public DateTime? ReleaseTo { get; set; }

    public ComputerFilter Clone() => (ComputerFilter)MemberwiseClone();
}
public static class ComputerLimits
{
    public const double MinClockGHz = 0.1;
    public const double MaxClockGHz = 10.0;

    public const int MinRamGB = 1;
    public const int MaxRamGB = 1024;

    public const int MinStorageGB = 1;
    public const int MaxStorageGB = 100_000;

    public const decimal MinPriceRub = 0.01m;
    public const decimal MaxPriceRub = 100_000_000m;

    public static readonly DateTime MinReleaseDate = new(1970, 1, 1);
    public static readonly DateTime MaxReleaseDate = new(2100, 12, 31);
}
public enum ComputerSortField
{
    Id,
    Manufacturer,
    Model,
    CpuType,
    ClockGHz,
    RamGB,
    StorageGB,
    ReleaseDate,
    PriceRub,
    SellerName,
    SellerAddress,
    SellerPhone,
    SellerNote
}
public static class ComputerValidator
{
    public static List<string> Validate(Computer computer)
    {
        ArgumentNullException.ThrowIfNull(computer);

        var errors = new List<string>();
        var ru = CultureInfo.GetCultureInfo("ru-RU");

        if (computer.Id <= 0)
            errors.Add("ID должен быть положительным целым числом.");
        if (string.IsNullOrWhiteSpace(computer.Manufacturer))
            errors.Add("Укажите фирму-изготовителя.");
        if (string.IsNullOrWhiteSpace(computer.Model))
            errors.Add("Укажите модель персонального компьютера.");
        if (string.IsNullOrWhiteSpace(computer.CpuType))
            errors.Add("Укажите тип процессора.");
        if (computer.ClockGHz < ComputerLimits.MinClockGHz || computer.ClockGHz > ComputerLimits.MaxClockGHz)
            errors.Add($"Тактовая частота должна быть от {ComputerLimits.MinClockGHz:0.0} до {ComputerLimits.MaxClockGHz:0.0} ГГц.");
        if (computer.RamGB < ComputerLimits.MinRamGB || computer.RamGB > ComputerLimits.MaxRamGB)
            errors.Add($"Объём ОЗУ должен быть от {ComputerLimits.MinRamGB} до {ComputerLimits.MaxRamGB} ГБ.");
        if (computer.StorageGB < ComputerLimits.MinStorageGB || computer.StorageGB > ComputerLimits.MaxStorageGB)
            errors.Add($"Объём накопителя должен быть от {ComputerLimits.MinStorageGB} до {ComputerLimits.MaxStorageGB} ГБ.");
        if (computer.ReleaseDate.Date < ComputerLimits.MinReleaseDate.Date || computer.ReleaseDate.Date > ComputerLimits.MaxReleaseDate.Date)
            errors.Add("Дата выпуска должна быть в диапазоне с 01.01.1970 по 31.12.2100.");
        if (computer.PriceRub < ComputerLimits.MinPriceRub || computer.PriceRub > ComputerLimits.MaxPriceRub)
            errors.Add($"Цена должна быть от {ComputerLimits.MinPriceRub.ToString("N2", ru)} до {ComputerLimits.MaxPriceRub.ToString("N0", ru)} руб.");
        if (string.IsNullOrWhiteSpace(computer.SellerName))
            errors.Add("Укажите наименование фирмы-реализатора.");
        if (string.IsNullOrWhiteSpace(computer.SellerAddress))
            errors.Add("Укажите адрес фирмы-реализатора.");
        if (string.IsNullOrWhiteSpace(computer.SellerPhone))
            errors.Add("Укажите телефон фирмы-реализатора.");

        return errors;
    }

    public static bool IsValid(Computer computer) => Validate(computer).Count == 0;
}
public static class ChartDataService
{
    public static List<ChartPoint> CountByManufacturer(IEnumerable<Computer> computers)
    {
        ArgumentNullException.ThrowIfNull(computers);

        return computers
            .GroupBy(computer => computer.Manufacturer.Trim(), StringComparer.CurrentCultureIgnoreCase)
            .Select(group => new ChartPoint(group.Key, group.Count()))
            .OrderByDescending(point => point.Value)
            .ThenBy(point => point.Label, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }
    public static List<ChartPoint> AveragePriceByManufacturer(IEnumerable<Computer> computers)
    {
        ArgumentNullException.ThrowIfNull(computers);

        return computers
            .GroupBy(computer => computer.Manufacturer.Trim(), StringComparer.CurrentCultureIgnoreCase)
            .Select(group => new ChartPoint(group.Key, (double)group.Average(computer => computer.PriceRub)))
            .OrderByDescending(point => point.Value)
            .ThenBy(point => point.Label, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }
    public static List<ChartPoint> PriceHistogram(IEnumerable<Computer> computers, int bucketCount = 5)
    {
        ArgumentNullException.ThrowIfNull(computers);
        if (bucketCount < 1)
            throw new ArgumentOutOfRangeException(nameof(bucketCount), "Количество интервалов должно быть положительным.");

        var list = computers.ToList();
        if (list.Count == 0)
            return new List<ChartPoint>();

        var min = list.Min(computer => computer.PriceRub);
        var max = list.Max(computer => computer.PriceRub);

        if (min == max)
            return new List<ChartPoint> { new(min.ToString("0", CultureInfo.InvariantCulture), list.Count) };

        var counts = new int[bucketCount];
        var width = (max - min) / bucketCount;

        foreach (var computer in list)
        {
            var index = (int)((computer.PriceRub - min) / width);
            if (index >= bucketCount)
                index = bucketCount - 1;
            if (index < 0)
                index = 0;
            counts[index]++;
        }

        var result = new List<ChartPoint>(bucketCount);
        for (var i = 0; i < bucketCount; i++)
        {
            var from = min + width * i;
            var to = i == bucketCount - 1 ? max : min + width * (i + 1);
            var label = string.Format(
                CultureInfo.InvariantCulture,
                "{0:0}–{1:0}",
                from,
                to);
            result.Add(new ChartPoint(label, counts[i]));
        }

        return result;
    }
}
public static class ComputerFilterService
{
    public static List<Computer> Apply(IEnumerable<Computer> computers, ComputerFilter filter)
    {
        ArgumentNullException.ThrowIfNull(computers);
        ArgumentNullException.ThrowIfNull(filter);

        return computers.Where(computer => Matches(computer, filter)).ToList();
    }

    public static bool Matches(Computer computer, ComputerFilter filter)
    {
        ArgumentNullException.ThrowIfNull(computer);
        ArgumentNullException.ThrowIfNull(filter);

        if (!string.IsNullOrWhiteSpace(filter.Manufacturer) &&
            !string.Equals(computer.Manufacturer, filter.Manufacturer, StringComparison.CurrentCultureIgnoreCase))
            return false;

        if (!string.IsNullOrWhiteSpace(filter.CpuType) &&
            !string.Equals(computer.CpuType, filter.CpuType, StringComparison.CurrentCultureIgnoreCase))
            return false;

        if (computer.ClockGHz < filter.ClockFrom || computer.ClockGHz > filter.ClockTo)
            return false;
        if (computer.RamGB < filter.RamFrom || computer.RamGB > filter.RamTo)
            return false;
        if (computer.StorageGB < filter.StorageFrom || computer.StorageGB > filter.StorageTo)
            return false;
        if (computer.PriceRub < filter.PriceFrom || computer.PriceRub > filter.PriceTo)
            return false;

        if (filter.ReleaseFrom.HasValue && computer.ReleaseDate.Date < filter.ReleaseFrom.Value.Date)
            return false;
        if (filter.ReleaseTo.HasValue && computer.ReleaseDate.Date > filter.ReleaseTo.Value.Date)
            return false;

        return true;
    }
}
public static class ComputerSearchService
{
    public static List<Computer> Search(IEnumerable<Computer> computers, string query)
    {
        ArgumentNullException.ThrowIfNull(computers);

        if (string.IsNullOrWhiteSpace(query))
            return computers.ToList();

        var text = query.Trim();
        return computers.Where(computer => Matches(computer, text)).ToList();
    }

    public static bool Matches(Computer computer, string query)
    {
        ArgumentNullException.ThrowIfNull(computer);
        if (string.IsNullOrWhiteSpace(query))
            return true;

        const StringComparison comparison = StringComparison.CurrentCultureIgnoreCase;
        return computer.Manufacturer.Contains(query, comparison)
            || computer.Model.Contains(query, comparison)
            || computer.CpuType.Contains(query, comparison)
            || computer.SellerName.Contains(query, comparison)
            || computer.SellerAddress.Contains(query, comparison)
            || computer.SellerPhone.Contains(query, comparison)
            || computer.SellerNote.Contains(query, comparison);
    }
}
public static class ComputerSortService
{
    private static readonly StringComparer TextComparer = StringComparer.CurrentCultureIgnoreCase;

    public static List<Computer> Sort(IEnumerable<Computer> computers, ComputerSortField field, bool ascending)
    {
        ArgumentNullException.ThrowIfNull(computers);
        var list = computers.ToList();

        return field switch
        {
            ComputerSortField.Id => SortBy(list, computer => computer.Id, ascending),
            ComputerSortField.Manufacturer => SortBy(list, computer => computer.Manufacturer, ascending, TextComparer),
            ComputerSortField.Model => SortBy(list, computer => computer.Model, ascending, TextComparer),
            ComputerSortField.CpuType => SortBy(list, computer => computer.CpuType, ascending, TextComparer),
            ComputerSortField.ClockGHz => SortBy(list, computer => computer.ClockGHz, ascending),
            ComputerSortField.RamGB => SortBy(list, computer => computer.RamGB, ascending),
            ComputerSortField.StorageGB => SortBy(list, computer => computer.StorageGB, ascending),
            ComputerSortField.ReleaseDate => SortBy(list, computer => computer.ReleaseDate, ascending),
            ComputerSortField.PriceRub => SortBy(list, computer => computer.PriceRub, ascending),
            ComputerSortField.SellerName => SortBy(list, computer => computer.SellerName, ascending, TextComparer),
            ComputerSortField.SellerAddress => SortBy(list, computer => computer.SellerAddress, ascending, TextComparer),
            ComputerSortField.SellerPhone => SortBy(list, computer => computer.SellerPhone, ascending, TextComparer),
            ComputerSortField.SellerNote => SortBy(list, computer => computer.SellerNote, ascending, TextComparer),
            _ => throw new ArgumentOutOfRangeException(nameof(field), field, "Неизвестное поле сортировки.")
        };
    }

    private static List<Computer> SortBy<TKey>(
        IEnumerable<Computer> computers,
        Func<Computer, TKey> keySelector,
        bool ascending,
        IComparer<TKey> comparer = null)
    {
        var ordered = ascending
            ? computers.OrderBy(keySelector, comparer)
            : computers.OrderByDescending(keySelector, comparer);

        return ordered.ThenBy(computer => computer.Id).ToList();
    }
}
public static class StatisticsService
{
    public static int Count(IEnumerable<Computer> computers)
    {
        ArgumentNullException.ThrowIfNull(computers);
        return computers.Count();
    }

    public static decimal SumPrice(IEnumerable<Computer> computers)
    {
        ArgumentNullException.ThrowIfNull(computers);
        return computers.Sum(computer => computer.PriceRub);
    }

    public static decimal AveragePrice(IEnumerable<Computer> computers)
    {
        ArgumentNullException.ThrowIfNull(computers);
        return computers.Average(computer => computer.PriceRub);
    }

    public static decimal MinPrice(IEnumerable<Computer> computers)
    {
        ArgumentNullException.ThrowIfNull(computers);
        return computers.Min(computer => computer.PriceRub);
    }

    public static decimal MaxPrice(IEnumerable<Computer> computers)
    {
        ArgumentNullException.ThrowIfNull(computers);
        return computers.Max(computer => computer.PriceRub);
    }

    public static double AverageClockGHz(IEnumerable<Computer> computers)
    {
        ArgumentNullException.ThrowIfNull(computers);
        return computers.Average(computer => computer.ClockGHz);
    }

    public static double MinClockGHz(IEnumerable<Computer> computers)
    {
        ArgumentNullException.ThrowIfNull(computers);
        return computers.Min(computer => computer.ClockGHz);
    }

    public static double MaxClockGHz(IEnumerable<Computer> computers)
    {
        ArgumentNullException.ThrowIfNull(computers);
        return computers.Max(computer => computer.ClockGHz);
    }

    public static double AverageRamGB(IEnumerable<Computer> computers)
    {
        ArgumentNullException.ThrowIfNull(computers);
        return computers.Average(computer => computer.RamGB);
    }

    public static double AverageStorageGB(IEnumerable<Computer> computers)
    {
        ArgumentNullException.ThrowIfNull(computers);
        return computers.Average(computer => computer.StorageGB);
    }
}
}
