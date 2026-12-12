using System.Data.Entity.Core.EntityClient;
using System.Data.SqlClient;

namespace VelosipedDrive.Core;

/// <summary>
/// Точка входа приложения к базе данных. Хранит строку подключения к SQL Server
/// и выдаёт готовое соединение; все окна получают SqlConnection только через
/// <see cref="CreateConnection"/>. Контекст Entity Data Model (Models) создаётся
/// через <see cref="EntityConnectionString"/>.
/// </summary>
public static class DbContext
{
    /// <summary>Строка подключения к SQL Server (локальный экземпляр по умолчанию).</summary>
    public const string ConnectionString =
        @"Data Source=(local);Initial Catalog=VelosipedDriveDB;Integrated Security=True";

    /// <summary>
    /// Строка подключения EntityClient: метаданные EDM (файлы .csdl/.ssdl/.msl рядом с .exe) + провайдер SQL Server
    /// + строка подключения из <see cref="ConnectionString"/>.
    /// </summary>
    public static string EntityConnectionString
    {
        get
        {
            var builder = new EntityConnectionStringBuilder
            {
                Metadata = "Models/VelosipedDriveModel.csdl|Models/VelosipedDriveModel.ssdl|Models/VelosipedDriveModel.msl",
                Provider = "System.Data.SqlClient",
                ProviderConnectionString = ConnectionString
            };
            return builder.ConnectionString;
        }
    }

    /// <summary>Создаёт новое соединение с базой данных. Вызывающий код
    /// обязан использовать using — соединение закроется само.</summary>
    public static SqlConnection CreateConnection()
    {
        return new SqlConnection(ConnectionString);
    }
}
