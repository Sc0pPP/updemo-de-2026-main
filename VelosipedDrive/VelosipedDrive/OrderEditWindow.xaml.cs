using VelosipedDrive.Core;
using DbContext = VelosipedDrive.Core.DbContext;
using VelosipedDrive.Models;
using System.Data.Entity;
using System.Windows;
using System.Windows.Controls;

namespace VelosipedDrive;

/// <summary>
/// Окно добавления нового заказа (orderId = 0) или редактирования
/// существующего. Состав собирается кнопками из списка товаров —
/// несколько позиций с изменением количества («корзина»).
/// Оформить заказ могут клиент и администратор, редактировать — только администратор.
/// Данные — сущности Order, OrderProduct, Product, User, OrderStatus, PickupPoint.
/// </summary>
public partial class OrderEditWindow : Window
{
    private readonly int _orderId;
    private readonly List<OrderProduct> _items = new List<OrderProduct>();
    private readonly List<Product> _products = new List<Product>();
    private readonly Dictionary<int, int> _oldItems = new Dictionary<int, int>();
    private bool _loadFailed;

    /// <summary>Окно добавления нового заказа (orderId = 0) или редактирования существующего.</summary>
    public OrderEditWindow(int orderId)
    {
        InitializeComponent();
        _orderId = orderId;
        FillProducts();
        FillLookups();
        if (orderId == 0)
        {
            Title = "Добавление заказа — ООО «ВелосипедДрайв»";
            rowId.Visibility = Visibility.Collapsed;
            dpOrderDate.SelectedDate = DateTime.Today;
            dpDeliveryDate.SelectedDate = DateTime.Today.AddDays(3);
            txtCode.Text = GetNextCode().ToString(); // код вычисляется +1 к максимальному
            cmbUser.SelectedValue = App.IsClient ? App.CurrentUserID : 0;
            // Клиент оформляет покупку на себя: статус «Новый» и клиент фиксированы
            if (App.IsClient)
            {
                cmbStatus.SelectedValue = 2;
                cmbStatus.IsEnabled = false;
                cmbUser.IsEnabled = false;
            }
        }
        else
        {
            Title = "Редактирование заказа — ООО «ВелосипедДрайв»";
            LoadOrder();
        }
        RefreshItems();
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        if (_loadFailed)
        {
            DialogResult = false;
            Close();
        }
    }

    /// <summary>Список товаров (сущности Product) для выпадающего списка с ценой и остатком.</summary>
    private void FillProducts()
    {
        try
        {
            using VelosipedDriveDBEntities db = new VelosipedDriveDBEntities(DbContext.EntityConnectionString);
            _products.AddRange(db.Products.OrderBy(p => p.ProductID).ToList());
            cmbProduct.ItemsSource = _products;
            if (_products.Count > 0)
            {
                cmbProduct.SelectedIndex = 0;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось загрузить список товаров из базы данных.\nПодробности: "
                + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>Справочники заказа: статусы, пункты выдачи, пользователи (сущности модели).</summary>
    private void FillLookups()
    {
        try
        {
            using VelosipedDriveDBEntities db = new VelosipedDriveDBEntities(DbContext.EntityConnectionString);
            cmbStatus.ItemsSource = db.OrderStatuses.OrderBy(s => s.IDStatus).ToList();
            cmbStatus.DisplayMemberPath = "StatusName";
            cmbStatus.SelectedValuePath = "IDStatus";
            cmbPickupPoint.ItemsSource = db.PickupPoints.OrderBy(p => p.IDPickupPoint).ToList();
            cmbPickupPoint.DisplayMemberPath = "Address";
            cmbPickupPoint.SelectedValuePath = "IDPickupPoint";
            List<User> users = new List<User> { new User { IDUser = 0, UserSurname = "— Не указан —" } };
            users.AddRange(db.Users.OrderBy(u => u.IDUser).ToList());
            cmbUser.ItemsSource = users;
            cmbUser.DisplayMemberPath = "FullName";
            cmbUser.SelectedValuePath = "IDUser";
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось загрузить справочники из базы данных.\nПодробности: "
                + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>Лимит склада для позиции: остаток в БД плюс старый состав заказа
    /// (при редактировании он возвращается на склад при сохранении).</summary>
    private int CapFor(int productId)
    {
        Product product = _products.Find(p => p.ProductID == productId);
        if (product == null)
        {
            return 0;
        }
        int oldCount = _oldItems.TryGetValue(productId, out int count) ? count : 0;
        return product.QuantityInStock + oldCount;
    }

    /// <summary>Добавляет выбранный товар в состав (корзину) с контролем остатка.</summary>
    private void BtnAddItem_Click(object sender, RoutedEventArgs e)
    {
        if (cmbProduct.SelectedItem is not Product product)
        {
            ShowError("Выберите товар из выпадающего списка.", cmbProduct);
            return;
        }
        if (!int.TryParse(txtCount.Text.Trim(), out int count) || count <= 0)
        {
            ShowError("Количество должно быть целым положительным числом.", txtCount);
            return;
        }
        int cap = CapFor(product.ProductID);
        OrderProduct existing = _items.Find(line => line.IDProduct == product.ProductID);
        int already = existing == null ? 0 : existing.ProductCount;
        if (already + count > cap)
        {
            ShowError("Товара недостаточно на складе: доступно " + cap +
                ", уже добавлено " + already + ", добавить можно не более " +
                (cap - already) + ".", txtCount);
            return;
        }
        if (existing == null)
        {
            _items.Add(new OrderProduct
            {
                IDProduct = product.ProductID,
                Product = product,
                ProductCount = count
            });
        }
        else
        {
            existing.ProductCount += count;
        }
        txtCount.Text = "1";
        RefreshItems();
    }

    private void BtnMinus_Click(object sender, RoutedEventArgs e)
    {
        if (((Button)sender).Tag is not OrderProduct line)
        {
            return;
        }
        line.ProductCount--;
        if (line.ProductCount <= 0)
        {
            _items.Remove(line);
        }
        RefreshItems();
    }

    private void BtnPlus_Click(object sender, RoutedEventArgs e)
    {
        if (((Button)sender).Tag is not OrderProduct line)
        {
            return;
        }
        if (line.ProductCount >= CapFor(line.IDProduct))
        {
            ShowError("Больше товара на складе нет: максимум " + CapFor(line.IDProduct) + " шт.", cmbProduct);
            return;
        }
        line.ProductCount++;
        RefreshItems();
    }

    private void BtnRemove_Click(object sender, RoutedEventArgs e)
    {
        if (((Button)sender).Tag is OrderProduct line)
        {
            _items.Remove(line);
            RefreshItems();
        }
    }

    /// <summary>Перерисовывает состав и итоговую сумму заказа.</summary>
    private void RefreshItems()
    {
        listItems.ItemsSource = null;
        listItems.ItemsSource = _items;
        decimal total = _items.Sum(line => line.Price * line.ProductCount);
        txtTotal.Text = total.ToString("0.00") + " ₽";
    }

    /// <summary>Подгружает выбранный заказ (сущность Order) и заполняет состав его позициями.</summary>
    private void LoadOrder()
    {
        try
        {
            using VelosipedDriveDBEntities db = new VelosipedDriveDBEntities(DbContext.EntityConnectionString);
            Order order = db.Orders
                .Include("OrderProducts")
                .Include("OrderProducts.Product")
                .FirstOrDefault(o => o.IDOrder == _orderId);
            if (order == null)
            {
                _loadFailed = true;
                MessageBox.Show("Заказ не найден в базе данных.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            txtId.Text = order.IDOrder.ToString();
            txtCode.Text = order.OrderCode.ToString();
            cmbStatus.SelectedValue = order.IDStatus;
            cmbPickupPoint.SelectedValue = order.IDPickupPoint;
            cmbUser.SelectedValue = order.IDUser ?? 0;
            dpOrderDate.SelectedDate = order.OrderDate;
            dpDeliveryDate.SelectedDate = order.OrderDeliveryDate;
            foreach (OrderProduct line in order.OrderProducts)
            {
                _oldItems[line.IDProduct] = line.ProductCount;
                _items.Add(new OrderProduct
                {
                    IDProduct = line.IDProduct,
                    Product = line.Product,
                    ProductCount = line.ProductCount
                });
            }
        }
        catch (Exception ex)
        {
            _loadFailed = true;
            MessageBox.Show("Не удалось загрузить данные заказа.\nПодробности: " + ex.Message,
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>Следующий код для получения: на 1 больше максимального в базе.</summary>
    private int GetNextCode()
    {
        try
        {
            using VelosipedDriveDBEntities db = new VelosipedDriveDBEntities(DbContext.EntityConnectionString);
            return db.Orders.Select(o => (int?)o.OrderCode).Max() + 1 ?? 901;
        }
        catch (Exception)
        {
            return 901;
        }
    }

    private void BtnSave_Click(object sender, RoutedEventArgs e)
    {
        if (_loadFailed)
        {
            return;
        }
        // ---- Состав заказа не должен быть пустым ----
        if (_items.Count == 0)
        {
            ShowError("Добавьте в состав заказа хотя бы один товар (кнопка «+ Добавить товар»).",
                cmbProduct);
            return;
        }
        if (cmbStatus.SelectedValue == null)
        {
            ShowError("Выберите статус заказа из выпадающего списка.", cmbStatus);
            return;
        }
        if (cmbPickupPoint.SelectedValue == null)
        {
            ShowError("Выберите адрес пункта выдачи из выпадающего списка.", cmbPickupPoint);
            return;
        }
        if (dpOrderDate.SelectedDate == null || dpDeliveryDate.SelectedDate == null)
        {
            ShowError("Укажите дату заказа и дату выдачи.", dpOrderDate);
            return;
        }
        if (dpDeliveryDate.SelectedDate.Value < dpOrderDate.SelectedDate.Value)
        {
            ShowError("Дата выдачи не может быть раньше даты заказа. Исправьте даты.", dpDeliveryDate);
            return;
        }
        int code = int.Parse(txtCode.Text);
        try
        {
            using VelosipedDriveDBEntities db = new VelosipedDriveDBEntities(DbContext.EntityConnectionString);
            // ---- Код для получения должен быть уникальным ----
            if (db.Orders.Any(o => o.OrderCode == code && o.IDOrder != _orderId))
            {
                ShowError("Код для получения «" + txtCode.Text +
                    "» уже используется другим заказом. Укажите другой код.", txtCode);
                return;
            }
            // ---- Сохранение заказа и его состава одной транзакцией ----
            using System.Data.Entity.DbContextTransaction transaction = db.Database.BeginTransaction();
            try
            {
                Order order;
                if (_orderId == 0)
                {
                    order = db.Orders.Add(new Order());
                }
                else
                {
                    order = db.Orders
                        .Include("OrderProducts")
                        .First(o => o.IDOrder == _orderId);
                    // Возвращаем старый состав на склад
                    foreach (OrderProduct old in order.OrderProducts)
                    {
                        Product product = db.Products.Find(old.IDProduct);
                        product.QuantityInStock += old.ProductCount;
                    }
                    db.OrderProducts.RemoveRange(order.OrderProducts);
                }
                order.OrderDate = dpOrderDate.SelectedDate.Value;
                order.OrderDeliveryDate = dpDeliveryDate.SelectedDate.Value;
                order.IDPickupPoint = (int)cmbPickupPoint.SelectedValue;
                // Клиент заказа выбран в форме (0 — без привязки, NULL в БД)
                int userId = cmbUser.SelectedValue == null ? 0 : (int)cmbUser.SelectedValue;
                order.IDUser = userId == 0 ? (int?)null : userId;
                order.OrderCode = code;
                order.IDStatus = (int)cmbStatus.SelectedValue;
                db.SaveChanges();
                // Записываем новый состав и списываем товар со склада
                foreach (OrderProduct line in _items)
                {
                    db.OrderProducts.Add(new OrderProduct
                    {
                        IDOrder = order.IDOrder,
                        IDProduct = line.IDProduct,
                        ProductCount = line.ProductCount
                    });
                    Product product = db.Products.Find(line.IDProduct);
                    product.QuantityInStock -= line.ProductCount;
                }
                db.SaveChanges();
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
            MessageBox.Show("Данные заказа успешно сохранены в базе данных.",
                "Сохранение", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось сохранить заказ.\n" +
                "Проверьте корректность введённых данных и повторите попытку.\n" +
                "Подробности: " + ex.Message,
                "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ShowError(string message, UIElement field)
    {
        MessageBox.Show(message, "Ошибка ввода данных",
            MessageBoxButton.OK, MessageBoxImage.Warning);
        field.Focus();
    }

    private void BtnCancel_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
