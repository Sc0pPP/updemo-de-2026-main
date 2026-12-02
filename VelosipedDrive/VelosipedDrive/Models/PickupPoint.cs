namespace VelosipedDrive.Models;

/// <summary>Пункт выдачи заказов (таблица PickupPoint).</summary>
public class PickupPoint
{
    /// <summary>Первичный ключ пункта выдачи.</summary>
    public int IDPickupPoint { get; set; }

    /// <summary>Адрес пункта выдачи.</summary>
    public string Address { get; set; } = "";
}
