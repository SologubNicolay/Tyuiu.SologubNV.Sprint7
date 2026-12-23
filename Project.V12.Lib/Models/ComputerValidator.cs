using System.Globalization;

namespace Project.V12.Lib.Models
{
/// <summary>Проверка корректности записи перед сохранением.</summary>
public static class ComputerValidator
{
    /// <summary>Возвращает список сообщений об ошибках; пустой список — запись корректна.</summary>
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
}
