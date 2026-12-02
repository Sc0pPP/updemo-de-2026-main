using System.Data.SqlClient;

namespace VelosipedDrive.Core;

/// <summary>
/// Точка входа приложения к базе данных (ADO.NET, без EF и без NuGet).
/// Хранит строку подключения и выдаёт готовое соединение; все окна
/// получают SqlConnection только через <see cref="CreateConnection"/>.
/// </summary>
public static class DbContext
{
    /// <summary>Строка подключения к SQL Server (локальный экземпляр по умолчанию).</summary>
    public const string ConnectionString =
        @"Data Source=(local);Initial Catalog=VelosipedDriveDB;Integrated Security=True";

    /// <summary>Создаёт новое соединение с базой данных. Вызывающий код
    /// обязан использовать using — соединение закроется само.</summary>
    public static SqlConnection CreateConnection()
    {
        return new SqlConnection(ConnectionString);
    }
}
