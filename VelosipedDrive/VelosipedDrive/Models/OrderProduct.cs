namespace VelosipedDrive.Models;

/// <summary>Автоматически созданный класс (ADO.NET Entity Data Model).</summary>
public partial class OrderProduct
{
    public int IDOrder { get; set; }
    public int IDProduct { get; set; }
    public int ProductCount { get; set; }
    public virtual Order Order { get; set; }
    public virtual Product Product { get; set; }
}
