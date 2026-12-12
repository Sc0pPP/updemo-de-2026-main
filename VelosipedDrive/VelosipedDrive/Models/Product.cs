namespace VelosipedDrive.Models;

/// <summary>Автоматически созданный класс (ADO.NET Entity Data Model).</summary>
public partial class Product
{
    public Product()
    {
        this.OrderProducts = new HashSet<OrderProduct>();
    }

    public int ProductID { get; set; }
    public string ProductName { get; set; }
    public string ProductDescription { get; set; }
    public string ProductPhoto { get; set; }
    public decimal ProductPrice { get; set; }
    public byte CurrentDiscount { get; set; }
    public int QuantityInStock { get; set; }
    public int IDUnit { get; set; }
    public int IDCategory { get; set; }
    public int IDSupplier { get; set; }
    public int IDManufacturer { get; set; }
    public virtual Category Category { get; set; }
    public virtual Manufacturer Manufacturer { get; set; }
    public virtual Supplier Supplier { get; set; }
    public virtual Unit Unit { get; set; }
    public virtual ICollection<OrderProduct> OrderProducts { get; set; }
}
