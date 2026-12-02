namespace VelosipedDrive.Models;

/// <summary>Роль пользователя (таблица Role).</summary>
public class Role
{
    /// <summary>Первичный ключ роли.</summary>
    public int IDRole { get; set; }

    /// <summary>Название роли: Администратор, Менеджер или Авторизированный клиент.</summary>
    public string RoleName { get; set; } = "";
}
