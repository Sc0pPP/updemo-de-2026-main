using System.Data.Entity;
using System.Data.Entity.Infrastructure;

namespace VelosipedDrive.Models;

/// <summary>Автоматически созданный контекст (ADO.NET Entity Data Model).</summary>
public partial class VelosipedDriveDBEntities : DbContext
{
    public VelosipedDriveDBEntities()
        : base("name=VelosipedDriveDBEntities")
    {
    }

    public VelosipedDriveDBEntities(string connectionString)
        : base(connectionString)
    {
    }

    protected override void OnModelCreating(DbModelBuilder modelBuilder)
    {
        throw new UnintentionalCodeFirstException();
    }

        public virtual DbSet<Role> Roles { get; set; }
        public virtual DbSet<OrderStatus> OrderStatuses { get; set; }
        public virtual DbSet<Unit> Units { get; set; }
        public virtual DbSet<Category> Categories { get; set; }
        public virtual DbSet<Manufacturer> Manufacturers { get; set; }
        public virtual DbSet<Supplier> Suppliers { get; set; }
        public virtual DbSet<PickupPoint> PickupPoints { get; set; }
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<Order> Orders { get; set; }
        public virtual DbSet<OrderProduct> OrderProducts { get; set; }
}
