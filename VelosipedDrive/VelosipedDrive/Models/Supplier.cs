namespace VelosipedDrive.Models;

/// <summary>Автоматически созданный класс (ADO.NET Entity Data Model).</summary>
public partial class Supplier
{
    public Supplier()
    {
        this.Products = new HashSet<Product>();
    }

    public int IDSupplier { get; set; }
    public string SupplierName { get; set; }
    public virtual ICollection<Product> Products { get; set; }
}
