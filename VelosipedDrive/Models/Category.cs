namespace VelosipedDrive.Models;

/// <summary>Категория товара (таблица Category).</summary>
public class Category
{
    /// <summary>Первичный ключ категории.</summary>
    public int IDCategory { get; set; }

    /// <summary>Название категории товара.</summary>
    public string CategoryName { get; set; } = "";
}
