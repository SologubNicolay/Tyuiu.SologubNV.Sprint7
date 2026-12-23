using System.Globalization;
using System.Text;
using Project.V12.Lib.Models;

namespace Project.V12.Lib.Data
{
/// <summary>
/// Чтение и запись реестра персональных ЭВМ в CSV (разделитель «;», кодировка UTF-8).
/// Поля с разделителем, кавычками или переводом строки заключаются в кавычки.
/// </summary>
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

    /// <summary>Загружает реестр из CSV-файла.</summary>
    /// <exception cref="FileNotFoundException">Файл не найден.</exception>
    /// <exception cref="InvalidDataException">Файл имеет неверный формат или содержит некорректные данные.</exception>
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

    /// <summary>Сохраняет реестр в CSV-файл. Файл перезаписывается.</summary>
    /// <exception cref="InvalidDataException">Среди записей есть некорректные или повторяются Id.</exception>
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

    /// <summary>Экранирует одно поле для CSV: удваивает кавычки и заключает поле в кавычки при необходимости.</summary>
    public static string EscapeField(string value)
    {
        value ??= string.Empty;
        var needsQuotes = value.IndexOfAny(new[] { Delimiter, '"', '\r', '\n' }) >= 0;
        if (!needsQuotes)
            return value;

        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }

    /// <summary>Разбирает CSV-текст на записи и поля. Поддерживает кавычки, удвоенные кавычки и переводы строк в кавычках.</summary>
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
}
