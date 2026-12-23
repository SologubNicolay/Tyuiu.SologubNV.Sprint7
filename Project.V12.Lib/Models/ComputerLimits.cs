namespace Project.V12.Lib.Models
{
/// <summary>Допустимые границы характеристик персональной ЭВМ.</summary>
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
}
