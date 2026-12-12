using MirIgrushek.Core;
using DbContext = MirIgrushek.Core.DbContext;
using MirIgrushek.Models;
using System.Data.Entity;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace MirIgrushek;

/// <summary>
/// Окно списка товаров. Гость и клиент видят товары без фильтрации, сортировки
/// и поиска; менеджер получает поиск/сортировку/фильтрацию и просмотр заказов;
/// администратор — полное управление товарами и заказами.
/// Данные — сущности модели (Product), поиск/сортировка/фильтр — LINQ в памяти.
/// </summary>
public partial class CatalogWindow : Window
{
    // Все товары загружаются из базы один раз, поиск/сортировка/фильтр — в памяти,
    // поэтому всё работает в реальном времени.
    private List<Product> _allProducts = new List<Product>();

    /// <summary>Конструктор окна каталога: инициализирует разметку и видимость по роли.</summary>
    public CatalogWindow()
    {
        InitializeComponent();
        txtUser.Text = App.CurrentUserFullName;
        // Кнопка «Заказы» видна авторизованным: у клиента — свои заказы,
        // у менеджера и администратора — все; гость не идентифицирован — без заказов
        btnOrders.Visibility = App.IsGuest ? Visibility.Collapsed : Visibility.Visible;
        if (App.CanUseTools)
        {
            panelTools.Visibility = Visibility.Visible;
            FillFilter();
        }
        else
        {
            txtViewOnly.Visibility = Visibility.Visible;
        }
        if (App.IsAdmin)
        {
            btnAdd.Visibility = Visibility.Visible;
            btnDelete.Visibility = Visibility.Visible;
            btnUsers.Visibility = Visibility.Visible;
        }
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        LoadProducts();
    }

    /// <summary>Загружает все товары (сущности Product) из базы данных вместе со справочными названиями.</summary>
    private void LoadProducts()
    {
        try
        {
            using MirIgrushekDBEntities db = new MirIgrushekDBEntities(DbContext.EntityConnectionString);
            _allProducts = db.Products
                .Include("Category").Include("Supplier").Include("Manufacturer").Include("Unit")
                .OrderBy(p => p.ProductID)
                .ToList();
            // Фото (или заглушка) подгружается в вычисляемое свойство сущности
            foreach (Product product in _allProducts)
            {
                product.PhotoImage = App.LoadPhoto(product.ProductPhoto);
            }
            ApplyView();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось загрузить список товаров из базы данных.\n" +
                "Проверьте подключение и повторите попытку.\nПодробности: " + ex.Message,
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>Применяет фильтр, поиск и сортировку в реальном времени.</summary>
    private void ApplyView()
    {
        // Событие выбора сортировки приходит ещё при разборе XAML-разметки,
        // когда элементы панели (txtSearch и др.) не созданы — ждём загрузки окна
        if (!IsLoaded || txtSearch == null || cmbSort == null || cmbFilter == null)
        {
            return;
        }
        IEnumerable<Product> items = _allProducts;
        items = ApplyFilter(items);
        string query = txtSearch.Text.Trim();
        if (query.Length > 0)
        {
            // Поиск по всем текстовым полям, не зависящий от регистра
            items = items.Where(p =>
                (p.ProductName ?? "").IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                (p.ProductDescription ?? "").IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                p.CategoryName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                p.ManufacturerName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                p.SupplierName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                p.UnitName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0);
        }
        items = ApplySort(items);
        listProducts.ItemsSource = items.ToList();
    }

    /// <summary>Фильтр по поставщику (первый элемент списка сбрасывает фильтр).</summary>
    private IEnumerable<Product> ApplyFilter(IEnumerable<Product> items)
    {
        if (cmbFilter.SelectedItem is Supplier supplier && supplier.IDSupplier > 0)
        {
            return items.Where(p => p.IDSupplier == supplier.IDSupplier);
        }
        return items;
    }

    /// <summary>Сортировка по выбранному полю и направлению.</summary>
    private IEnumerable<Product> ApplySort(IEnumerable<Product> items)
    {
        switch (cmbSort.SelectedIndex)
        {
            case 1:
                return items.OrderBy(p => p.ProductPrice);
            case 2:
                return items.OrderByDescending(p => p.ProductPrice);
            case 3:
                return items.OrderBy(p => p.QuantityInStock);
            case 4:
                return items.OrderByDescending(p => p.QuantityInStock);
            default:
                return items;
        }
    }

    /// <summary>Заполняет выпадающий список фильтра поставщиками (первый элемент сбрасывает фильтр).</summary>
    private void FillFilter()
    {
        try
        {
            using MirIgrushekDBEntities db = new MirIgrushekDBEntities(DbContext.EntityConnectionString);
            List<Supplier> suppliers = new List<Supplier>
            {
                new Supplier { IDSupplier = 0, SupplierName = "Все поставщики" }
            };
            suppliers.AddRange(db.Suppliers.OrderBy(s => s.IDSupplier).ToList());
            cmbFilter.ItemsSource = suppliers;
            cmbFilter.DisplayMemberPath = "SupplierName";
            cmbFilter.SelectedValuePath = "IDSupplier";
            cmbFilter.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось загрузить список поставщиков из базы данных.\nПодробности: "
                + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
    {
        ApplyView();
    }

    private void CmbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        ApplyView();
    }

    private void CmbFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        ApplyView();
    }

    private void BtnBack_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void BtnOrders_Click(object sender, RoutedEventArgs e)
    {
        OrdersWindow ordersWindow = new OrdersWindow();
        ordersWindow.ShowDialog();
        // Создание, изменение или удаление заказа меняет остатки на складе
        LoadProducts();
    }

    /// <summary>Управление пользователями: список, добавление, блокировка (администратор).</summary>
    private void BtnUsers_Click(object sender, RoutedEventArgs e)
    {
        UsersWindow usersWindow = new UsersWindow();
        usersWindow.ShowDialog();
    }

    /// <summary>Проверяет, что окно редактирования товара ещё не открыто:
    /// одновременно допускается только одно такое окно.</summary>
    private bool EditWindowAlreadyOpen()
    {
        bool open = Application.Current.Windows.OfType<ProductEditWindow>().Any();
        if (open)
        {
            MessageBox.Show("Окно добавления/редактирования товара уже открыто.\n" +
                "Завершите работу с текущим товаром, чтобы открыть другое окно.",
                "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        return open;
    }

    private void BtnAdd_Click(object sender, RoutedEventArgs e)
    {
        if (EditWindowAlreadyOpen())
        {
            return;
        }
        // productId = 0 означает добавление нового товара
        ProductEditWindow editWindow = new ProductEditWindow(0);
        if (editWindow.ShowDialog() == true)
        {
            LoadProducts();
        }
    }

    private void ListProducts_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (!App.IsAdmin || listProducts.SelectedItem is not Product selected)
        {
            return;
        }
        if (EditWindowAlreadyOpen())
        {
            return;
        }
        ProductEditWindow editWindow = new ProductEditWindow(selected.ProductID);
        if (editWindow.ShowDialog() == true)
        {
            LoadProducts();
        }
    }

    private void BtnDelete_Click(object sender, RoutedEventArgs e)
    {
        if (listProducts.SelectedItem is not Product selected)
        {
            MessageBox.Show("Выберите товар в списке, который необходимо удалить.",
                "Удаление товара", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        int productId = selected.ProductID;
        string productName = selected.ProductName;
        MessageBoxResult answer = MessageBox.Show(
            "Вы собираетесь безвозвратно удалить товар:\n«" + productName + "».\n" +
            "Это действие нельзя отменить. Продолжить?",
            "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (answer != MessageBoxResult.Yes)
        {
            return;
        }
        try
        {
            using MirIgrushekDBEntities db = new MirIgrushekDBEntities(DbContext.EntityConnectionString);
            // Товар, который присутствует в заказе, удалить нельзя
            if (db.OrderProducts.Any(op => op.IDProduct == productId))
            {
                MessageBox.Show("Товар «" + productName +
                    "» присутствует хотя бы в одном заказе и не может быть удалён.\n" +
                    "Чтобы удалить товар, сначала удалите связанные с ним заказы.",
                    "Удаление невозможно", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            Product product = db.Products.Find(productId);
            db.Products.Remove(product);
            db.SaveChanges();
            App.DeletePhoto(product.ProductPhoto);
            MessageBox.Show("Товар «" + productName + "» успешно удалён.",
                "Удаление завершено", MessageBoxButton.OK, MessageBoxImage.Information);
            LoadProducts();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось удалить товар.\nПодробности: " + ex.Message,
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
