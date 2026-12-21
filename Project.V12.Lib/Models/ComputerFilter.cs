namespace Project.V12.Lib.Models;

/// <summary>
/// Критерии отбора записей. <c>null</c> в строковых полях означает «любое значение».
/// Границы диапазонов включительные.
/// </summary>
public sealed class ComputerFilter
{
    public string? Manufacturer { get; set; }
    public string? CpuType { get; set; }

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
