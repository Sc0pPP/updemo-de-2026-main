using VelosipedDrive.Core;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace VelosipedDrive;

/// <summary>
/// Окно входа — первое окно, которое видит пользователь.
/// Проверяет логин и пароль по базе данных или открывает просмотр как гостю.
/// После неудачной попытки показывает капчу с текстовым кодом; после 3 неудачных
/// попыток подряд учётная запись блокируется (IsBlocked в таблице User).
/// </summary>
public partial class MainWindow : Window
{
    // ---- Точные тексты сообщений (КОД 09.02.07-5-2026, дословно) ----
    private const string MsgBadLogin = "Вы ввели неверный логин или пароль. Пожалуйста проверьте ещё раз введенные данные";
    private const string MsgSuccess = "Вы успешно авторизовались";
    private const string MsgBlocked = "Вы заблокированы. Обратитесь к администратору";

    /// <summary>Счётчик неудачных попыток по логину (неверный пароль).</summary>
    private readonly Dictionary<string, int> _failedAttempts = new Dictionary<string, int>();

    // ---- Состояние текстовой капчи ----
    private const string CaptchaChars = "ABCEHKMPTX23456789"; // без похожих символов (O/0, S/5)
    private const int CaptchaLength = 5;
    private readonly Random _random = new Random();
    private string _captchaCode = "";    // текущий показанный код
    private bool _captchaPassed;         // код введён верно

    /// <summary>Конструктор окна входа: инициализирует разметку и фокус на логине.</summary>
    public MainWindow()
    {
        InitializeComponent();
        txtLogin.Focus();
    }

    private void BtnLogin_Click(object sender, RoutedEventArgs e)
    {
        string login = txtLogin.Text.Trim();
        string password = txtPassword.Password;
        if (login.Length == 0 || password.Length == 0)
        {
            MessageBox.Show("Введите логин и пароль. Оба поля обязательны для входа.",
                "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        int userId = 0;
        string fullName = "";
        string role = "";
        try
        {
            using SqlConnection connection = DbContext.CreateConnection();
            connection.Open();
            // 1. Блокировка проверяется ДО проверки пароля
            using (SqlCommand findUser = new SqlCommand(
                "SELECT IDUser, IsBlocked FROM [User] WHERE Login = @Login;", connection))
            {
                findUser.Parameters.AddWithValue("@Login", login);
                using SqlDataReader reader = findUser.ExecuteReader();
                if (reader.Read())
                {
                    userId = (int)reader["IDUser"];
                    if (Convert.ToBoolean(reader["IsBlocked"]))
                    {
                        MessageBox.Show(MsgBlocked, "Ошибка авторизации",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                }
            }
            // 2. Капча показана — вход только с верно введённым кодом
            if (captchaPanel.Visibility == Visibility.Visible && !_captchaPassed)
            {
                string entered = txtCaptcha.Text.Trim().ToUpperInvariant();
                if (entered.Length == 0)
                {
                    MessageBox.Show("Введите контрольный код с картинки, чтобы продолжить.",
                        "Контрольная проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (entered != _captchaCode)
                {
                    MessageBox.Show("Неверный код. Попробуйте ещё раз.",
                        "Контрольная проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    GenerateCaptcha();
                    return;
                }
                _captchaPassed = true;
            }
            // 3. Проверка логина и пароля
            using (SqlCommand command = new SqlCommand(
                "SELECT u.UserSurname + ' ' + u.UserName + " +
                "ISNULL(' ' + u.UserPatronymic, ''), r.RoleName " +
                "FROM [User] u INNER JOIN Role r ON r.IDRole = u.IDRole " +
                "WHERE u.Login = @Login AND u.[Password] = @Password;", connection))
            {
                command.Parameters.AddWithValue("@Login", login);
                command.Parameters.AddWithValue("@Password", password);
                using SqlDataReader reader = command.ExecuteReader();
                if (!reader.Read())
                {
                    MessageBox.Show(MsgBadLogin, "Ошибка авторизации",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    txtPassword.Clear();
                    RegisterFailure(login, userId);
                    return;
                }
                fullName = reader.GetString(0);
                role = reader.GetString(1);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось подключиться к базе данных.\n" +
                "Проверьте, что сервер MS SQL Server запущен, база данных создана " +
                "скриптом db/schema.sql, а строка подключения в Core/DbContext.cs указана верно.\n" +
                "Подробности: " + ex.Message,
                "Ошибка подключения", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        // Успех: сброс счётчика неудач, приветственное сообщение, переход в каталог
        _failedAttempts.Remove(login);
        App.CurrentUserFullName = fullName;
        App.CurrentRole = role;
        App.CurrentUserID = userId;
        MessageBox.Show(MsgSuccess, "Авторизация",
            MessageBoxButton.OK, MessageBoxImage.Information);
        OpenCatalog();
    }

    /// <summary>Регистрирует неудачную попытку; после третьей подряд — блокировка.</summary>
    private void RegisterFailure(string login, int userId)
    {
        _failedAttempts.TryGetValue(login, out int count);
        count++;
        _failedAttempts[login] = count;
        if (count >= 3 && userId > 0)
        {
            try
            {
                using SqlConnection connection = DbContext.CreateConnection();
                using SqlCommand block = new SqlCommand(
                    "UPDATE [User] SET IsBlocked = 1 WHERE IDUser = @Id;", connection);
                block.Parameters.AddWithValue("@Id", userId);
                connection.Open();
                block.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить блокировку в базе данных.\nПодробности: " + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            MessageBox.Show(MsgBlocked, "Ошибка авторизации",
                MessageBoxButton.OK, MessageBoxImage.Error);
            captchaPanel.Visibility = Visibility.Collapsed;
            Height = 500;
        }
        else
        {
            ShowCaptcha();
        }
    }

    /// <summary>Смена логина сбрасывает пройденную капчу: код нужно ввести заново.</summary>
    private void TxtLogin_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (captchaPanel != null && captchaPanel.Visibility == Visibility.Visible)
        {
            GenerateCaptcha();
        }
    }

    private void BtnGuest_Click(object sender, RoutedEventArgs e)
    {
        App.CurrentUserFullName = "Гость";
        App.CurrentRole = "";
        App.CurrentUserID = 0;
        OpenCatalog();
    }

    private void OpenCatalog()
    {
        CatalogWindow catalog = new CatalogWindow();
        catalog.Closed += (s, args) =>
        {
            // Выход из учётной записи: сброс пользователя, капчи и возврат к окну входа
            App.CurrentUserFullName = "";
            App.CurrentRole = "";
            App.CurrentUserID = 0;
            txtPassword.Clear();
            captchaPanel.Visibility = Visibility.Collapsed;
            _captchaPassed = false;
            Height = 500;
            Top = (SystemParameters.WorkArea.Height - Height) / 2;
            Left = (SystemParameters.WorkArea.Width - Width) / 2;
            Show();
            Activate();
        };
        catalog.Show();
        Hide();
    }

    // =================== Текстовая капча ===================

    /// <summary>Показывает капчу: новый код при каждом показе.</summary>
    private void ShowCaptcha()
    {
        captchaPanel.Visibility = Visibility.Visible;
        Height = 600;
        Top = (SystemParameters.WorkArea.Height - Height) / 2;
        Left = (SystemParameters.WorkArea.Width - Width) / 2;
        GenerateCaptcha();
    }

    /// <summary>Генерирует новый код капчи и очищает поле ввода.</summary>
    private void GenerateCaptcha()
    {
        char[] code = new char[CaptchaLength];
        for (int i = 0; i < CaptchaLength; i++)
        {
            code[i] = CaptchaChars[_random.Next(CaptchaChars.Length)];
        }
        _captchaCode = new string(code);
        _captchaPassed = false;
        captchaCodeText.Text = _captchaCode;
        if (txtCaptcha != null)
        {
            txtCaptcha.Clear();
        }
    }
}
