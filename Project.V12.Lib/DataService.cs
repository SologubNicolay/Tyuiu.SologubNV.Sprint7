using Project.V12.Lib.Data;
using Project.V12.Lib.Models;
using Project.V12.Lib.Services;

namespace Project.V12.Lib
{
/// <summary>Точка входа в функционал библиотеки: короткие методы-обёртки над сервисами.</summary>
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
}
