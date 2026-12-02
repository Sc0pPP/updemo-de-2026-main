namespace VelosipedDrive.Models;

/// <summary>Позиция состава заказа (таблица OrderProduct).</summary>
public class OrderProduct
{
    /// <summary>Заказ, которому принадлежит позиция (часть составного PK).</summary>
    public int IDOrder { get; set; }

    /// <summary>Товар в позиции заказа (часть составного PK).</summary>
    public int IDProduct { get; set; }

    /// <summary>Количество товара в позиции (больше нуля).</summary>
    public int ProductCount { get; set; }

    /// <summary>Название товара (заполняется JOIN-запросом).</summary>
    public string ProductName { get; set; } = "";
}
