using Project.V12.Lib.Models;

namespace Project.V12.Lib.Services
{
/// <summary>Отбор записей по набору критериев (диапазоны включительные).</summary>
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
}
