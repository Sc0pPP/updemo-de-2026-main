namespace VelosipedDrive.Models;

/// <summary>Автоматически созданный класс (ADO.NET Entity Data Model).</summary>
public partial class Category
{
    public Category()
    {
        this.Products = new HashSet<Product>();
    }

    public int IDCategory { get; set; }
    public string CategoryName { get; set; }
    public virtual ICollection<Product> Products { get; set; }
}
