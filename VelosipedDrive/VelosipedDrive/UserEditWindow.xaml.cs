using VelosipedDrive.Core;
using DbContext = VelosipedDrive.Core.DbContext;
using VelosipedDrive.Models;
using System.Windows;

namespace VelosipedDrive;

/// <summary>
/// Окно добавления нового пользователя (userId = 0) или редактирования
/// существующего. Логин проверяется на уникальность. Данные — сущность User.
/// </summary>
public partial class UserEditWindow : Window
{
    // Точный текст по КОД 09.02.07-5-2026 (дословно)
    private const string MsgLoginTaken = "Пользователь с таким логином уже существует";

    private readonly int _userId;
    private bool _loadFailed;

    /// <summary>Окно добавления нового пользователя (userId = 0) или редактирования существующего.</summary>
    public UserEditWindow(int userId)
    {
        InitializeComponent();
        _userId = userId;
        FillRoles();
        if (userId == 0)
        {
            Title = "Добавление пользователя — ООО «ВелосипедДрайв»";
        }
        else
        {
            Title = "Редактирование пользователя — ООО «ВелосипедДрайв»";
            LoadUser();
        }
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        if (_loadFailed)
        {
            DialogResult = false;
            Close();
        }
    }

    /// <summary>Список ролей (сущности Role) из справочника.</summary>
    private void FillRoles()
    {
        try
        {
            using VelosipedDriveDBEntities db = new VelosipedDriveDBEntities(DbContext.EntityConnectionString);
            cmbRole.ItemsSource = db.Roles.OrderBy(r => r.IDRole).ToList();
            cmbRole.DisplayMemberPath = "RoleName";
            cmbRole.SelectedValuePath = "IDRole";
            if (cmbRole.Items.Count > 0)
            {
                cmbRole.SelectedIndex = 0;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось загрузить список ролей.\nПодробности: " + ex.Message,
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>Подгружает данные редактируемого пользователя (сущность User) в поля формы.</summary>
    private void LoadUser()
    {
        try
        {
            using VelosipedDriveDBEntities db = new VelosipedDriveDBEntities(DbContext.EntityConnectionString);
            User user = db.Users.Find(_userId);
            if (user == null)
            {
                _loadFailed = true;
                MessageBox.Show("Пользователь не найден в базе данных.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            txtSurname.Text = user.UserSurname;
            txtName.Text = user.UserName;
            txtPatronymic.Text = user.UserPatronymic ?? "";
            txtLogin.Text = user.Login;
            txtPassword.Text = user.Password;
            cmbRole.SelectedValue = user.IDRole;
        }
        catch (Exception ex)
        {
            _loadFailed = true;
            MessageBox.Show("Не удалось загрузить данные пользователя.\nПодробности: " + ex.Message,
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void BtnSave_Click(object sender, RoutedEventArgs e)
    {
        if (_loadFailed)
        {
            return;
        }
        string surname = txtSurname.Text.Trim();
        string name = txtName.Text.Trim();
        string patronymic = txtPatronymic.Text.Trim();
        string login = txtLogin.Text.Trim();
        string password = txtPassword.Text;
        if (surname.Length == 0 || name.Length == 0)
        {
            ShowError("Укажите фамилию и имя пользователя.", txtSurname);
            return;
        }
        if (login.Length == 0)
        {
            ShowError("Укажите логин пользователя.", txtLogin);
            return;
        }
        if (password.Length == 0)
        {
            ShowError("Укажите пароль пользователя.", txtPassword);
            return;
        }
        if (cmbRole.SelectedValue == null)
        {
            ShowError("Выберите роль из выпадающего списка.", cmbRole);
            return;
        }
        try
        {
            using VelosipedDriveDBEntities db = new VelosipedDriveDBEntities(DbContext.EntityConnectionString);
            // Логин должен быть уникальным (при редактировании — кроме самого пользователя)
            if (db.Users.Any(u => u.Login == login && u.IDUser != _userId))
            {
                ShowError(MsgLoginTaken, txtLogin);
                return;
            }
            User user;
            if (_userId == 0)
            {
                user = db.Users.Add(new User());
            }
            else
            {
                user = db.Users.Find(_userId);
            }
            user.IDRole = (int)cmbRole.SelectedValue;
            user.UserSurname = surname;
            user.UserName = name;
            user.UserPatronymic = string.IsNullOrWhiteSpace(patronymic) ? null : patronymic;
            user.Login = login;
            user.Password = password;
            db.SaveChanges();
            MessageBox.Show("Данные пользователя успешно сохранены в базе данных.",
                "Сохранение", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось сохранить пользователя.\nПодробности: " + ex.Message,
                "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ShowError(string message, System.Windows.UIElement field)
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
