namespace VelosipedDrive.Models;

/// <summary>Автоматически созданный класс (ADO.NET Entity Data Model).</summary>
public partial class Order
{
    public Order()
    {
        this.OrderProducts = new HashSet<OrderProduct>();
    }

    public int IDOrder { get; set; }
    public DateTime OrderDate { get; set; }
    public DateTime OrderDeliveryDate { get; set; }
    public int IDPickupPoint { get; set; }
    public int? IDUser { get; set; }
    public int OrderCode { get; set; }
    public int IDStatus { get; set; }
    public virtual User User { get; set; }
    public virtual PickupPoint PickupPoint { get; set; }
    public virtual OrderStatus OrderStatus { get; set; }
    public virtual ICollection<OrderProduct> OrderProducts { get; set; }
}
