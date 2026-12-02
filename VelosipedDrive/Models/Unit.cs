namespace VelosipedDrive.Models;

/// <summary>Единица измерения товара (таблица Unit).</summary>
public class Unit
{
    /// <summary>Первичный ключ единицы измерения.</summary>
    public int IDUnit { get; set; }

    /// <summary>Название единицы измерения, например «шт.».</summary>
    public string UnitName { get; set; } = "";
}
