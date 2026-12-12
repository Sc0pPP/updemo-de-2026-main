namespace VelosipedDrive.Models;

/// <summary>Автоматически созданный класс (ADO.NET Entity Data Model).</summary>
public partial class User
{
    public User()
    {
        this.Orders = new HashSet<Order>();
    }

    public int IDUser { get; set; }
    public int IDRole { get; set; }
    public string UserSurname { get; set; }
    public string UserName { get; set; }
    public string UserPatronymic { get; set; }
    public string Login { get; set; }
    public string Password { get; set; }
    public bool IsBlocked { get; set; }
    public virtual Role Role { get; set; }
    public virtual ICollection<Order> Orders { get; set; }
}
