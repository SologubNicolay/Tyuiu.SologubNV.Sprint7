namespace Project.V12.Lib.Models
{
/// <summary>
/// Запись реестра персональных ЭВМ вместе со сведениями о фирме-реализаторе.
/// </summary>
public sealed class Computer
{
    public int Id { get; set; }

    /// <summary>Фирма-изготовитель.</summary>
    public string Manufacturer { get; set; } = string.Empty;

    /// <summary>Модель персонального компьютера.</summary>
    public string Model { get; set; } = string.Empty;

    /// <summary>Тип (модель) процессора.</summary>
    public string CpuType { get; set; } = string.Empty;

    /// <summary>Тактовая частота, ГГц.</summary>
    public double ClockGHz { get; set; }

    /// <summary>Объём оперативного запоминающего устройства, ГБ.</summary>
    public int RamGB { get; set; }

    /// <summary>Объём накопителя (жёсткого диска), ГБ.</summary>
    public int StorageGB { get; set; }

    /// <summary>Дата выпуска.</summary>
    public DateTime ReleaseDate { get; set; }

    /// <summary>Цена, рублей.</summary>
    public decimal PriceRub { get; set; }

    /// <summary>Наименование фирмы-реализатора.</summary>
    public string SellerName { get; set; } = string.Empty;

    /// <summary>Адрес фирмы-реализатора.</summary>
    public string SellerAddress { get; set; } = string.Empty;

    /// <summary>Телефон фирмы-реализатора.</summary>
    public string SellerPhone { get; set; } = string.Empty;

    /// <summary>Примечание к сведениям о реализаторе.</summary>
    public string SellerNote { get; set; } = string.Empty;

    /// <summary>Создаёт независимую копию записи.</summary>
    public Computer Clone() => (Computer)MemberwiseClone();
}
}
