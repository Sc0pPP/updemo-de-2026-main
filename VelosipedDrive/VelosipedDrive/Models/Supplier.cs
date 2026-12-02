namespace VelosipedDrive.Models;

/// <summary>Поставщик товара (таблица Supplier).</summary>
public class Supplier
{
    /// <summary>Первичный ключ поставщика.</summary>
    public int IDSupplier { get; set; }

    /// <summary>Название поставщика.</summary>
    public string SupplierName { get; set; } = "";
}
