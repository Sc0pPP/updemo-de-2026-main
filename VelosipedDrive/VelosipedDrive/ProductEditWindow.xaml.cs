using VelosipedDrive.Core;
using DbContext = VelosipedDrive.Core.DbContext;
using VelosipedDrive.Models;
using System.Data.Entity;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace VelosipedDrive;

/// <summary>
/// Окно добавления нового товара (productId = 0) или редактирования
/// существующего. Доступно только администратору. Данные — сущность Product.
/// </summary>
public partial class ProductEditWindow : Window
{
    private readonly int _productId;
    private string _oldPhoto = "";
    private string _pickedPhotoPath = "";
    private bool _loadFailed;

    /// <summary>Окно добавления нового товара (productId = 0) или редактирования существующего.</summary>
    public ProductEditWindow(int productId)
    {
        InitializeComponent();
        _productId = productId;
        FillLookups();
        if (productId == 0)
        {
            Title = "Добавление товара — ООО «ВелосипедДрайв»";
            rowId.Visibility = Visibility.Collapsed; // ID при добавлении не отображается
            imgPhoto.Source = App.LoadPhoto(null);
            txtDiscount.Text = "0";
            txtStock.Text = "0";
        }
        else
        {
            Title = "Редактирование товара — ООО «ВелосипедДрайв»";
            LoadProduct();
        }
    }

    /// <summary>Если запись не загрузилась, форма закрывается, чтобы не перезаписать товар пустыми полями.</summary>
    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        if (_loadFailed)
        {
            DialogResult = false;
            Close();
        }
    }

    /// <summary>Заполняет выпадающие списки справочниками из базы данных (сущности модели).</summary>
    private void FillLookups()
    {
        try
        {
            using VelosipedDriveDBEntities db = new VelosipedDriveDBEntities(DbContext.EntityConnectionString);
            cmbCategory.ItemsSource = db.Categories.OrderBy(c => c.IDCategory).ToList();
            cmbSupplier.ItemsSource = db.Suppliers.OrderBy(s => s.IDSupplier).ToList();
            cmbUnit.ItemsSource = db.Units.OrderBy(u => u.IDUnit).ToList();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось загрузить справочники из базы данных.\nПодробности: "
                + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>Подгружает данные выбранного товара (сущность Product) в поля формы.</summary>
    private void LoadProduct()
    {
        try
        {
            using VelosipedDriveDBEntities db = new VelosipedDriveDBEntities(DbContext.EntityConnectionString);
            Product product = db.Products
                .Include("Manufacturer")
                .FirstOrDefault(p => p.ProductID == _productId);
            if (product == null)
            {
                _loadFailed = true;
                MessageBox.Show("Товар не найден в базе данных.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            txtId.Text = product.ProductID.ToString(); // ID только для чтения
            txtName.Text = product.ProductName;
            cmbCategory.SelectedValue = product.IDCategory;
            txtManufacturer.Text = product.Manufacturer?.ManufacturerName ?? "";
            cmbSupplier.SelectedValue = product.IDSupplier;
            txtPrice.Text = product.ProductPrice.ToString("0.00");
            cmbUnit.SelectedValue = product.IDUnit;
            txtStock.Text = product.QuantityInStock.ToString();
            txtDiscount.Text = product.CurrentDiscount.ToString();
            txtDescription.Text = product.ProductDescription;
            _oldPhoto = product.ProductPhoto ?? "";
            imgPhoto.Source = App.LoadPhoto(_oldPhoto);
        }
        catch (Exception ex)
        {
            _loadFailed = true;
            MessageBox.Show("Не удалось загрузить данные товара.\nПодробности: " + ex.Message,
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void BtnPickPhoto_Click(object sender, RoutedEventArgs e)
    {
        OpenFileDialog dialog = new OpenFileDialog
        {
            Title = "Выбор фотографии товара",
            Filter = "Изображения (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png"
        };
        if (dialog.ShowDialog() != true)
        {
            return;
        }
        try
        {
            BitmapImage preview = new BitmapImage();
            preview.BeginInit();
            preview.CacheOption = BitmapCacheOption.OnLoad;
            preview.UriSource = new Uri(dialog.FileName, UriKind.Absolute);
            preview.EndInit();
            _pickedPhotoPath = dialog.FileName;
            imgPhoto.Source = preview;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось открыть выбранный файл как изображение.\n" +
                "Выберите корректный файл JPG или PNG.\nПодробности: " + ex.Message,
                "Ошибка изображения", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void BtnSave_Click(object sender, RoutedEventArgs e)
    {
        if (_loadFailed)
        {
            return;
        }
        // ---- Проверка полей формы ----
        string name = txtName.Text.Trim();
        if (name.Length == 0)
        {
            ShowError("Введите наименование товара.", txtName);
            return;
        }
        if (cmbCategory.SelectedValue == null)
        {
            ShowError("Выберите категорию товара из выпадающего списка.", cmbCategory);
            return;
        }
        string manufacturer = txtManufacturer.Text.Trim();
        if (manufacturer.Length == 0)
        {
            ShowError("Введите название производителя.", txtManufacturer);
            return;
        }
        if (cmbSupplier.SelectedValue == null)
        {
            ShowError("Выберите поставщика из выпадающего списка.", cmbSupplier);
            return;
        }
        string priceText = txtPrice.Text.Trim().Replace(".", ",");
        if (!decimal.TryParse(priceText, out decimal price) || price < 0)
        {
            ShowError("Цена указана неверно. Введите неотрицательное число " +
                "(допускаются сотые части, например 1999,99).", txtPrice);
            return;
        }
        if (cmbUnit.SelectedValue == null)
        {
            ShowError("Выберите единицу измерения из выпадающего списка.", cmbUnit);
            return;
        }
        if (!int.TryParse(txtStock.Text.Trim(), out int stock) || stock < 0)
        {
            ShowError("Количество на складе указано неверно. Введите целое неотрицательное число.", txtStock);
            return;
        }
        if (!int.TryParse(txtDiscount.Text.Trim(), out int discount) || discount < 0 || discount > 100)
        {
            ShowError("Скидка указана неверно. Введите целое число от 0 до 100.", txtDiscount);
            return;
        }
        string savedPhoto = null;
        try
        {
            string newPhoto;
            // Новое фото сохраняется в папку приложения (не более 300x200);
            // при ошибке записи в БД удаляется в catch, чтобы не остался мусорный файл
            if (_pickedPhotoPath.Length > 0)
            {
                savedPhoto = App.SavePhoto(_pickedPhotoPath);
                newPhoto = savedPhoto;
            }
            else
            {
                newPhoto = _oldPhoto;
            }
            using VelosipedDriveDBEntities db = new VelosipedDriveDBEntities(DbContext.EntityConnectionString);
            // Производителя при необходимости добавляем в справочник
            Manufacturer maker = db.Manufacturers
                .FirstOrDefault(m => m.ManufacturerName == manufacturer);
            if (maker == null)
            {
                maker = db.Manufacturers.Add(new Manufacturer { ManufacturerName = manufacturer });
                db.SaveChanges();
            }
            Product product;
            if (_productId == 0)
            {
                // ID товара вычисляется автоматически (+1 к имеющемуся в БД)
                product = db.Products.Add(new Product());
            }
            else
            {
                product = db.Products.Find(_productId);
            }
            product.ProductName = name;
            product.ProductDescription = string.IsNullOrWhiteSpace(txtDescription.Text) ? null : txtDescription.Text.Trim();
            product.ProductPhoto = string.IsNullOrWhiteSpace(newPhoto) ? null : newPhoto;
            product.ProductPrice = price;
            product.CurrentDiscount = (byte)discount;
            product.QuantityInStock = stock;
            product.IDUnit = (int)cmbUnit.SelectedValue;
            product.IDCategory = (int)cmbCategory.SelectedValue;
            product.IDSupplier = (int)cmbSupplier.SelectedValue;
            product.IDManufacturer = maker.IDManufacturer;
            db.SaveChanges();
            // При замене изображения старое фото удаляется из папки приложения
            if (newPhoto != _oldPhoto)
            {
                App.DeletePhoto(_oldPhoto);
            }
            MessageBox.Show("Данные товара успешно сохранены в базе данных.",
                "Сохранение", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
        }
        catch (Exception ex)
        {
            if (savedPhoto != null && savedPhoto != _oldPhoto)
            {
                // Откатываем мусорный файл при ошибке записи в БД
                App.DeletePhoto(savedPhoto);
            }
            MessageBox.Show("Не удалось сохранить товар.\n" +
                "Проверьте корректность введённых данных и повторите попытку.\n" +
                "Подробности: " + ex.Message,
                "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ShowError(string message, System.Windows.UIElement field)
    {
        MessageBox.Show(message + "\nИсправьте выделенное поле и повторите сохранение.",
            "Ошибка ввода данных", MessageBoxButton.OK, MessageBoxImage.Warning);
        field.Focus();
    }

    private void BtnCancel_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
