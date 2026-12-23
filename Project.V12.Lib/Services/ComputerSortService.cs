using Project.V12.Lib.Models;

namespace Project.V12.Lib.Services
{
/// <summary>Сортировка записей по выбранному полю. При равенстве ключей порядок определяется по Id.</summary>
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
}
