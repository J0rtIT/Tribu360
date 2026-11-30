using Microsoft.EntityFrameworkCore;

namespace Tribu360.Web.Data;

public static class DatabaseSetup
{
    /// <summary>
    /// Registra <see cref="AppDbContext"/> con el proveedor configurado en Database:Provider.
    /// Desarrollo usa SQLite; producción, SQL Server con reintentos ante fallos transitorios.
    /// </summary>
    public static IServiceCollection AddTribuDatabase(this IServiceCollection services, IConfiguration config, IHostEnvironment env)
    {
        var provider = config["Database:Provider"] ?? (env.IsDevelopment() ? DbProviders.Sqlite : DbProviders.SqlServer);
        var connection = config.GetConnectionString("Default");

        switch (provider)
        {
            case DbProviders.Sqlite:
                services.AddDbContext<AppDbContext, SqliteAppDbContext>(o =>
                    o.UseSqlite(string.IsNullOrWhiteSpace(connection) ? "Data Source=tribu360.db" : connection));
                break;

            case DbProviders.SqlServer:
                if (string.IsNullOrWhiteSpace(connection))
                    throw new InvalidOperationException(
                        "Falta ConnectionStrings:Default para SQL Server. Defínela con la variable de entorno " +
                        "ConnectionStrings__Default o en la configuración del servidor (nunca en el repositorio).");
                if (connection.Contains("YOUR_DB_PASSWORD", StringComparison.Ordinal) || connection.Contains("__PON_AQUI", StringComparison.Ordinal))
                    throw new InvalidOperationException(
                        "La cadena de conexión de producción aún tiene el marcador de contraseña. " +
                        "Escribe la contraseña real en appsettings.Production.json (archivo excluido de Git).");
                services.AddDbContext<AppDbContext, SqlServerAppDbContext>(o =>
                    o.UseSqlServer(connection, sql => sql.EnableRetryOnFailure(maxRetryCount: 5, maxRetryDelay: TimeSpan.FromSeconds(10), errorNumbersToAdd: null)));
                break;

            default:
                throw new InvalidOperationException($"Proveedor de base de datos no soportado: '{provider}'. Usa '{DbProviders.Sqlite}' o '{DbProviders.SqlServer}'.");
        }
        return services;
    }
}
