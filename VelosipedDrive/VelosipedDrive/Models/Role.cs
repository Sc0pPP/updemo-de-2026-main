namespace VelosipedDrive.Models;

/// <summary>Автоматически созданный класс (ADO.NET Entity Data Model).</summary>
public partial class Role
{
    public Role()
    {
        this.Users = new HashSet<User>();
    }

    public int IDRole { get; set; }
    public string RoleName { get; set; }
    public virtual ICollection<User> Users { get; set; }
}
