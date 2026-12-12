namespace VelosipedDrive.Models;

/// <summary>Автоматически созданный класс (ADO.NET Entity Data Model).</summary>
public partial class PickupPoint
{
    public PickupPoint()
    {
        this.Orders = new HashSet<Order>();
    }

    public int IDPickupPoint { get; set; }
    public string Address { get; set; }
    public virtual ICollection<Order> Orders { get; set; }
}
