namespace VelosipedDrive.Models;

/// <summary>Пользователь системы (таблица [User]).</summary>
public class User
{
    /// <summary>Первичный ключ пользователя.</summary>
    public int IDUser { get; set; }

    /// <summary>Ссылка на роль пользователя (таблица Role).</summary>
    public int IDRole { get; set; }

    /// <summary>Фамилия пользователя.</summary>
    public string UserSurname { get; set; } = "";

    /// <summary>Имя пользователя.</summary>
    public string UserName { get; set; } = "";

    /// <summary>Отчество пользователя; в БД может быть NULL.</summary>
    public string UserPatronymic { get; set; } = "";

    /// <summary>Логин пользователя для входа.</summary>
    public string Login { get; set; } = "";

    /// <summary>Пароль пользователя для входа.</summary>
    public string Password { get; set; } = "";

    /// <summary>True — учётная запись заблокирована (после 3 неудачных входов).</summary>
    public bool IsBlocked { get; set; }

    /// <summary>Название роли (заполняется JOIN-запросом — для отображения).</summary>
    public string RoleName { get; set; } = "";

    /// <summary>Статус для отображения: «Активен» или «Заблокирован».</summary>
    public string StatusName => IsBlocked ? "Заблокирован" : "Активен";

    /// <summary>ФИО целиком: фамилия, имя и (если есть) отчество.</summary>
    public string FullName =>
        UserSurname + " " + UserName +
        (string.IsNullOrWhiteSpace(UserPatronymic) ? "" : " " + UserPatronymic);
}
