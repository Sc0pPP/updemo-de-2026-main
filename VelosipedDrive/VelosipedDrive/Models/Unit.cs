namespace VelosipedDrive.Models;

/// <summary>Автоматически созданный класс (ADO.NET Entity Data Model).</summary>
public partial class Unit
{
    public Unit()
    {
        this.Products = new HashSet<Product>();
    }

    public int IDUnit { get; set; }
    public string UnitName { get; set; }
    public virtual ICollection<Product> Products { get; set; }
}
