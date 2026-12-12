using VelosipedDrive.Core;
using DbContext = VelosipedDrive.Core.DbContext;
using VelosipedDrive.Models;
using System.Data.Entity;
using System.Windows;
using System.Windows.Input;

namespace VelosipedDrive;

/// <summary>
/// Окно списка заказов: менеджер просматривает, администратор
/// дополнительно добавляет, редактирует и удаляет заказы.
/// Данные — сущности Order с составом OrderProduct.
/// </summary>
public partial class OrdersWindow : Window
{
    /// <summary>Конструктор окна заказов: инициализирует разметку и видимость по роли.</summary>
    public OrdersWindow()
    {
        InitializeComponent();
        txtUser.Text = App.CurrentUserFullName;
        // Оформить новый заказ может клиент (своя покупка) и администратор
        if (App.IsAdmin || App.IsClient)
        {
            btnAdd.Visibility = Visibility.Visible;
        }
        // Удалять заказы может только администратор
        if (App.IsAdmin)
        {
            btnDelete.Visibility = Visibility.Visible;
        }
        else if (App.IsClient)
        {
            txtHint.Text = "Отображаются только ваши заказы.";
        }
        else
        {
            txtHint.Text = "Режим просмотра: изменение заказов доступно только администратору.";
        }
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        LoadOrders();
    }

    /// <summary>Загружает заказы (сущности Order) с клиентами, пунктами выдачи, статусами и составом.</summary>
    private void LoadOrders()
    {
        try
        {
            using VelosipedDriveDBEntities db = new VelosipedDriveDBEntities(DbContext.EntityConnectionString);
            IQueryable<Order> query = db.Orders
                .Include("User").Include("PickupPoint").Include("OrderStatus").Include("OrderProducts");
            // Клиент видит только свои заказы; менеджер и администратор — все
            if (App.IsClient)
            {
                query = query.Where(o => o.IDUser == App.CurrentUserID);
            }
            listOrders.ItemsSource = query.OrderBy(o => o.IDOrder).ToList();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось загрузить список заказов из базы данных.\nПодробности: "
                + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void BtnBack_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void BtnAdd_Click(object sender, RoutedEventArgs e)
    {
        // orderId = 0 означает добавление нового заказа
        OrderEditWindow editWindow = new OrderEditWindow(0);
        if (editWindow.ShowDialog() == true)
        {
            LoadOrders();
        }
    }

    private void ListOrders_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (!App.IsAdmin || listOrders.SelectedItem is not Order selected)
        {
            return;
        }
        OrderEditWindow editWindow = new OrderEditWindow(selected.IDOrder);
        if (editWindow.ShowDialog() == true)
        {
            LoadOrders();
        }
    }

    private void BtnDelete_Click(object sender, RoutedEventArgs e)
    {
        if (listOrders.SelectedItem is not Order selected)
        {
            MessageBox.Show("Выберите заказ в списке, который необходимо удалить.",
                "Удаление заказа", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        int orderId = selected.IDOrder;
        MessageBoxResult answer = MessageBox.Show(
            "Вы собираетесь безвозвратно удалить заказ №" + orderId + ".\n" +
            "Это действие нельзя отменить. Продолжить?",
            "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (answer != MessageBoxResult.Yes)
        {
            return;
        }
        try
        {
            using VelosipedDriveDBEntities db = new VelosipedDriveDBEntities(DbContext.EntityConnectionString);
            using System.Data.Entity.DbContextTransaction transaction = db.Database.BeginTransaction();
            try
            {
                // Возвращаем товары из состава заказа на склад
                db.Database.ExecuteSqlCommand(
                    "UPDATE p SET p.QuantityInStock = p.QuantityInStock + op.ProductCount " +
                    "FROM Product p INNER JOIN OrderProduct op ON op.IDProduct = p.ProductID " +
                    "WHERE op.IDOrder = @p0;", orderId);
                // Сначала удаляем состав заказа, затем сам заказ — одной транзакцией
                db.OrderProducts.RemoveRange(db.OrderProducts.Where(op => op.IDOrder == orderId));
                db.Orders.Remove(db.Orders.Find(orderId));
                db.SaveChanges();
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
            MessageBox.Show("Заказ №" + orderId + " успешно удалён.",
                "Удаление завершено", MessageBoxButton.OK, MessageBoxImage.Information);
            LoadOrders();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось удалить заказ.\nПодробности: " + ex.Message,
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
