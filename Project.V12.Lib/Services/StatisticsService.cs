using Project.V12.Lib.Models;

namespace Project.V12.Lib.Services
{
/// <summary>Статистические показатели по набору персональных ЭВМ.</summary>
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
