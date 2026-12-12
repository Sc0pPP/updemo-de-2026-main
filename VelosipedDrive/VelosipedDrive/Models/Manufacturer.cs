namespace VelosipedDrive.Models;

/// <summary>Автоматически созданный класс (ADO.NET Entity Data Model).</summary>
public partial class Manufacturer
{
    public Manufacturer()
    {
        this.Products = new HashSet<Product>();
    }

    public int IDManufacturer { get; set; }
    public string ManufacturerName { get; set; }
    public virtual ICollection<Product> Products { get; set; }
}
