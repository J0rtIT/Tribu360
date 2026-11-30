using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Tribu360.Web.Data;

/// <summary>Proveedores de base de datos soportados (clave Database:Provider).</summary>
public static class DbProviders
{
    public const string Sqlite = "Sqlite";
    public const string SqlServer = "SqlServer";
}

/// <summary>SQLite para desarrollo local (Visual Studio). Migraciones en Data/Migrations/Sqlite.</summary>
public sealed class SqliteAppDbContext(DbContextOptions<SqliteAppDbContext> options) : AppDbContext(options);

/// <summary>SQL Server para producción. Migraciones en Data/Migrations/SqlServer.</summary>
public sealed class SqlServerAppDbContext(DbContextOptions<SqlServerAppDbContext> options) : AppDbContext(options);

// Fábricas de diseño: permiten generar migraciones de cada proveedor sin conectarse a una base real.
public sealed class SqliteDesignFactory : IDesignTimeDbContextFactory<SqliteAppDbContext>
{
    public SqliteAppDbContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<SqliteAppDbContext>().UseSqlite("Data Source=design.db").Options);
}

public sealed class SqlServerDesignFactory : IDesignTimeDbContextFactory<SqlServerAppDbContext>
{
    public SqlServerAppDbContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<SqlServerAppDbContext>()
            .UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=Tribu360_Design;Trusted_Connection=True").Options);
}
