using VelosipedDrive.Core;
using System.Data;
using System.Data.SqlClient;
using System.Windows;

namespace VelosipedDrive;

/// <summary>
/// Окно добавления нового пользователя (userId = 0) или редактирования
/// существующего. Логин проверяется на уникальность.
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

    /// <summary>Список ролей из справочника Role.</summary>
    private void FillRoles()
    {
        try
        {
            DataTable roles = new DataTable();
            using SqlConnection connection = DbContext.CreateConnection();
            using SqlDataAdapter adapter = new SqlDataAdapter(
                "SELECT IDRole, RoleName FROM Role ORDER BY IDRole;", connection);
            adapter.Fill(roles);
            cmbRole.ItemsSource = roles.DefaultView;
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

    /// <summary>Подгружает данные редактируемого пользователя в поля формы.</summary>
    private void LoadUser()
    {
        try
        {
            using SqlConnection connection = DbContext.CreateConnection();
            using SqlCommand command = new SqlCommand(
                "SELECT IDRole, UserSurname, UserName, UserPatronymic, Login, [Password] " +
                "FROM [User] WHERE IDUser = @Id;", connection);
            command.Parameters.AddWithValue("@Id", _userId);
            connection.Open();
            using SqlDataReader reader = command.ExecuteReader();
            if (!reader.Read())
            {
                _loadFailed = true;
                MessageBox.Show("Пользователь не найден в базе данных.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            txtSurname.Text = (string)reader["UserSurname"];
            txtName.Text = (string)reader["UserName"];
            txtPatronymic.Text = reader["UserPatronymic"] as string ?? "";
            txtLogin.Text = (string)reader["Login"];
            txtPassword.Text = (string)reader["Password"];
            cmbRole.SelectedValue = reader["IDRole"];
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
            using SqlConnection connection = DbContext.CreateConnection();
            connection.Open();
            // Логин должен быть уникальным (при редактировании — кроме самого пользователя)
            using (SqlCommand check = new SqlCommand(
                "SELECT COUNT(*) FROM [User] WHERE Login = @Login AND IDUser <> @Id;", connection))
            {
                check.Parameters.AddWithValue("@Login", login);
                check.Parameters.AddWithValue("@Id", _userId);
                if ((int)check.ExecuteScalar() > 0)
                {
                    ShowError(MsgLoginTaken, txtLogin);
                    return;
                }
            }
            if (_userId == 0)
            {
                using SqlCommand command = new SqlCommand(@"
                    INSERT INTO [User] (IDRole, UserSurname, UserName, UserPatronymic, Login, [Password])
                    VALUES (@Role, @Surname, @Name, @Patronymic, @Login, @Password);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);", connection);
                FillParameters(command, surname, name, patronymic, login, password);
                command.ExecuteScalar();
            }
            else
            {
                using SqlCommand command = new SqlCommand(@"
                    UPDATE [User] SET IDRole = @Role, UserSurname = @Surname, UserName = @Name,
                        UserPatronymic = @Patronymic, Login = @Login, [Password] = @Password
                    WHERE IDUser = @Id;", connection);
                FillParameters(command, surname, name, patronymic, login, password);
                command.Parameters.AddWithValue("@Id", _userId);
                command.ExecuteNonQuery();
            }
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

    private void FillParameters(SqlCommand command, string surname, string name,
        string patronymic, string login, string password)
    {
        command.Parameters.AddWithValue("@Role", cmbRole.SelectedValue);
        command.Parameters.AddWithValue("@Surname", surname);
        command.Parameters.AddWithValue("@Name", name);
        command.Parameters.AddWithValue("@Patronymic",
            string.IsNullOrWhiteSpace(patronymic) ? (object)DBNull.Value : patronymic);
        command.Parameters.AddWithValue("@Login", login);
        command.Parameters.AddWithValue("@Password", password);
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
