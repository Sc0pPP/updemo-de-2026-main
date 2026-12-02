namespace VelosipedDrive.Models;

/// <summary>Товар каталога (таблица Product).</summary>
public class Product
{
    /// <summary>Первичный ключ товара (артикул).</summary>
    public int ProductID { get; set; }

    /// <summary>Наименование товара.</summary>
    public string ProductName { get; set; } = "";

    /// <summary>Описание товара; в БД может быть NULL.</summary>
    public string ProductDescription { get; set; } = "";

    /// <summary>Относительный путь к файлу фотографии; в БД может быть NULL.</summary>
    public string ProductPhoto { get; set; } = "";

    /// <summary>Цена товара без учёта скидки.</summary>
    public decimal ProductPrice { get; set; }

    /// <summary>Текущая скидка в процентах (0–100).</summary>
    public int CurrentDiscount { get; set; }

    /// <summary>Количество товара на складе.</summary>
    public int QuantityInStock { get; set; }

    /// <summary>Ссылка на единицу измерения (таблица Unit).</summary>
    public int IDUnit { get; set; }

    /// <summary>Ссылка на категорию товара (таблица Category).</summary>
    public int IDCategory { get; set; }

    /// <summary>Ссылка на поставщика (таблица Supplier).</summary>
    public int IDSupplier { get; set; }

    /// <summary>Ссылка на производителя (таблица Manufacturer).</summary>
    public int IDManufacturer { get; set; }

    /// <summary>Название единицы измерения (заполняется JOIN-запросом).</summary>
    public string UnitName { get; set; } = "";

    /// <summary>Название категории (заполняется JOIN-запросом).</summary>
    public string CategoryName { get; set; } = "";

    /// <summary>Название поставщика (заполняется JOIN-запросом).</summary>
    public string SupplierName { get; set; } = "";

    /// <summary>Название производителя (заполняется JOIN-запросом).</summary>
    public string ManufacturerName { get; set; } = "";
}
