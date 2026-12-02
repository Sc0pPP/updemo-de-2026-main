using VelosipedDrive.Core;
using System.Data;
using System.Data.SqlClient;
using System.Windows;

namespace VelosipedDrive;

/// <summary>
/// Окно управления пользователями: список всех учётных записей,
/// добавление, редактирование, блокировка/разблокировка.
/// Доступно только администратору.
/// </summary>
public partial class UsersWindow : Window
{
    /// <summary>Конструктор окна пользователей: инициализирует разметку.</summary>
    public UsersWindow()
    {
        InitializeComponent();
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        LoadUsers();
    }

    /// <summary>Загружает всех пользователей из базы данных вместе с ролями и статусом.</summary>
    private void LoadUsers()
    {
        try
        {
            DataTable users = new DataTable();
            using SqlConnection connection = DbContext.CreateConnection();
            using SqlDataAdapter adapter = new SqlDataAdapter(
                "SELECT u.IDUser, " +
                "u.UserSurname + ' ' + u.UserName + ISNULL(' ' + u.UserPatronymic, '') AS FullName, " +
                "u.Login, r.RoleName, " +
                "CASE WHEN u.IsBlocked = 1 THEN N'Заблокирован' ELSE N'Активен' END AS StatusName, " +
                "u.IsBlocked " +
                "FROM [User] u INNER JOIN Role r ON r.IDRole = u.IDRole " +
                "ORDER BY u.IDUser;", connection);
            adapter.Fill(users);
            gridUsers.ItemsSource = users.DefaultView;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось загрузить список пользователей из базы данных.\n" +
                "Подробности: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void BtnAddUser_Click(object sender, RoutedEventArgs e)
    {
        if (new UserEditWindow(0).ShowDialog() == true)
        {
            LoadUsers();
        }
    }

    private void BtnEditUser_Click(object sender, RoutedEventArgs e)
    {
        if (gridUsers.SelectedItem is not DataRowView selected)
        {
            MessageBox.Show("Выберите пользователя в списке, которого необходимо изменить.",
                "Изменение пользователя", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (new UserEditWindow(Convert.ToInt32(selected["IDUser"])).ShowDialog() == true)
        {
            LoadUsers();
        }
    }

    /// <summary>Переключает блокировку учётной записи: заблокировать или разблокировать.</summary>
    private void BtnToggleBlock_Click(object sender, RoutedEventArgs e)
    {
        if (gridUsers.SelectedItem is not DataRowView selected)
        {
            MessageBox.Show("Выберите пользователя в списке.",
                "Блокировка", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        int userId = Convert.ToInt32(selected["IDUser"]);
        if (userId == App.CurrentUserID)
        {
            MessageBox.Show("Нельзя заблокировать собственную учётную запись.",
                "Блокировка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        bool block = !Convert.ToBoolean(selected["IsBlocked"]);
        try
        {
            using SqlConnection connection = DbContext.CreateConnection();
            using SqlCommand command = new SqlCommand(
                "UPDATE [User] SET IsBlocked = @Blocked WHERE IDUser = @Id;", connection);
            command.Parameters.AddWithValue("@Blocked", block);
            command.Parameters.AddWithValue("@Id", userId);
            connection.Open();
            command.ExecuteNonQuery();
            LoadUsers();
            MessageBox.Show(block ? "Учётная запись пользователя заблокирована."
                : "Учётная запись пользователя разблокирована.",
                "Блокировка", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось изменить блокировку.\nПодробности: " + ex.Message,
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void BtnClose_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
