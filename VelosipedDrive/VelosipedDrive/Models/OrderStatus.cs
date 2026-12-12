namespace VelosipedDrive.Models;

/// <summary>Автоматически созданный класс (ADO.NET Entity Data Model).</summary>
public partial class OrderStatus
{
    public OrderStatus()
    {
        this.Orders = new HashSet<Order>();
    }

    public int IDStatus { get; set; }
    public string StatusName { get; set; }
    public virtual ICollection<Order> Orders { get; set; }
}
