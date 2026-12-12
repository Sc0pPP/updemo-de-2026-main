using System.Windows.Media;

namespace VelosipedDrive.Models;

/// <summary>Вычисляемые свойства сущностей для отображения в интерфейсе.</summary>
public partial class Product
{
    public decimal FinalPrice => Math.Round(ProductPrice * (100m - CurrentDiscount) / 100m, 2);
    public bool IsBigDiscount => CurrentDiscount > App.BigDiscountPercent;
    public string CategoryName => Category?.CategoryName ?? "";
    public string ManufacturerName => Manufacturer?.ManufacturerName ?? "";
    public string SupplierName => Supplier?.SupplierName ?? "";
    public string UnitName => Unit?.UnitName ?? "";
    public ImageSource PhotoImage { get; set; }

    public override string ToString() =>
        ProductID + " · " + ProductName + " — " + FinalPrice.ToString("0.00") + " ₽ (остаток " + QuantityInStock + ")";
}

public partial class User
{
    public string FullName =>
        UserSurname + " " + UserName + (string.IsNullOrEmpty(UserPatronymic) ? "" : " " + UserPatronymic);
    public string RoleName => Role?.RoleName ?? "";
    public string StatusName => IsBlocked ? "Заблокирован" : "Активен";
}

public partial class Order
{
    public string UserFullName => User?.FullName ?? "";
    public string Address => PickupPoint?.Address ?? "";
    public string StatusName => OrderStatus?.StatusName ?? "";
    public string Composition =>
        string.Join(", ", OrderProducts.Select(op => op.IDProduct + ", " + op.ProductCount));
}

public partial class OrderProduct
{
    public decimal Price => Product == null ? 0m :
        Math.Round(Product.ProductPrice * (100m - Product.CurrentDiscount) / 100m, 2);
    public string Display =>
        IDProduct + " · " + (Product?.ProductName ?? "") + " — " + Price.ToString("0.00") + " ₽/шт";
}
