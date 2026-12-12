using VelosipedDrive.Core;
using DbContext = VelosipedDrive.Core.DbContext;
using VelosipedDrive.Models;
using System.Data.Entity;
using System.Windows;

namespace VelosipedDrive;

/// <summary>
/// Окно управления пользователями: список всех учётных записей (сущности User),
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

    /// <summary>Загружает всех пользователей (сущности User) из базы данных вместе с ролями и статусом.</summary>
    private void LoadUsers()
    {
        try
        {
            using VelosipedDriveDBEntities db = new VelosipedDriveDBEntities(DbContext.EntityConnectionString);
            gridUsers.ItemsSource = db.Users
                .Include("Role")
                .OrderBy(u => u.IDUser)
                .ToList();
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
        if (gridUsers.SelectedItem is not User selected)
        {
            MessageBox.Show("Выберите пользователя в списке, которого необходимо изменить.",
                "Изменение пользователя", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (new UserEditWindow(selected.IDUser).ShowDialog() == true)
        {
            LoadUsers();
        }
    }

    /// <summary>Переключает блокировку учётной записи: заблокировать или разблокировать.</summary>
    private void BtnToggleBlock_Click(object sender, RoutedEventArgs e)
    {
        if (gridUsers.SelectedItem is not User selected)
        {
            MessageBox.Show("Выберите пользователя в списке.",
                "Блокировка", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (selected.IDUser == App.CurrentUserID)
        {
            MessageBox.Show("Нельзя заблокировать собственную учётную запись.",
                "Блокировка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        bool block = !selected.IsBlocked;
        try
        {
            using VelosipedDriveDBEntities db = new VelosipedDriveDBEntities(DbContext.EntityConnectionString);
            User user = db.Users.Find(selected.IDUser);
            user.IsBlocked = block;
            db.SaveChanges();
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
