namespace VelosipedDrive.Models;

/// <summary>Производитель товара (таблица Manufacturer).</summary>
public class Manufacturer
{
    /// <summary>Первичный ключ производителя.</summary>
    public int IDManufacturer { get; set; }

    /// <summary>Название производителя.</summary>
    public string ManufacturerName { get; set; } = "";
}
