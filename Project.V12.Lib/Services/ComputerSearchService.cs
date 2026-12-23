using Project.V12.Lib.Models;

namespace Project.V12.Lib.Services
{
/// <summary>Поиск записей по тексту в строковых характеристиках.</summary>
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
}
