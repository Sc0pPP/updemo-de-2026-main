namespace VelosipedDrive.Models;

/// <summary>Заказ покупателя (таблица [Order]).</summary>
public class Order
{
    /// <summary>Первичный ключ заказа.</summary>
    public int IDOrder { get; set; }

    /// <summary>Дата оформления заказа.</summary>
    public DateTime OrderDate { get; set; }

    /// <summary>Дата выдачи заказа (не раньше даты заказа).</summary>
    public DateTime OrderDeliveryDate { get; set; }

    /// <summary>Ссылка на пункт выдачи (таблица PickupPoint).</summary>
    public int IDPickupPoint { get; set; }

    /// <summary>Ссылка на пользователя; 0 — заказ без авторизации (NULL в БД).</summary>
    public int IDUser { get; set; }

    /// <summary>Код для получения заказа (уникальный номер).</summary>
    public int OrderCode { get; set; }

    /// <summary>Ссылка на статус заказа (таблица OrderStatus).</summary>
    public int IDStatus { get; set; }

    /// <summary>Название статуса (заполняется JOIN-запросом).</summary>
    public string StatusName { get; set; } = "";

    /// <summary>Адрес пункта выдачи (заполняется JOIN-запросом).</summary>
    public string PickupPointAddress { get; set; } = "";

    /// <summary>ФИО пользователя, оформившего заказ (заполняется JOIN-запросом).</summary>
    public string UserFullName { get; set; } = "";
}
