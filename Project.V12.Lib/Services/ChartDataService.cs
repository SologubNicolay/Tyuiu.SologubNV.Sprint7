using System.Globalization;
using Project.V12.Lib.Models;

namespace Project.V12.Lib.Services
{
/// <summary>Подготовка данных для столбчатой диаграммы и гистограммы.</summary>
public static class ChartDataService
{
    /// <summary>Количество персональных ЭВМ по фирмам-изготовителям (по убыванию количества).</summary>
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

    /// <summary>Средняя цена персональных ЭВМ по фирмам-изготовителям (по убыванию средней цены).</summary>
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

    /// <summary>
    /// Гистограмма цен: весь диапазон цен делится на <paramref name="bucketCount"/> равных интервалов.
    /// Возвращает количество записей в каждом интервале.
    /// </summary>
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
}
