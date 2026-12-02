namespace VelosipedDrive.Models;

/// <summary>Статус заказа (таблица OrderStatus).</summary>
public class OrderStatus
{
    /// <summary>Первичный ключ статуса.</summary>
    public int IDStatus { get; set; }

    /// <summary>Название статуса: Новый или Завершен.</summary>
    public string StatusName { get; set; } = "";
}
