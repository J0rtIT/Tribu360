using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Hosting.Internal;
using Tribu360.Web.Data;

namespace Tribu360.Tests;

public class ProviderTests
{
    private static ServiceProvider Build(string env, Dictionary<string, string?> settings)
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
        var services = new ServiceCollection();
        services.AddTribuDatabase(config, new HostingEnvironment { EnvironmentName = env });
        return services.BuildServiceProvider();
    }

    [Fact]
    public void Development_uses_sqlite_and_production_uses_sql_server()
    {
        using var dev = Build(Environments.Development, new() { ["ConnectionStrings:Default"] = "Data Source=:memory:" });
        using var devScope = dev.CreateScope();
        Assert.IsType<SqliteAppDbContext>(devScope.ServiceProvider.GetRequiredService<AppDbContext>());

        using var prod = Build(Environments.Production, new() { ["ConnectionStrings:Default"] = "Server=.;Database=Tribu360;Trusted_Connection=True" });
        using var prodScope = prod.CreateScope();
        var ctx = prodScope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.IsType<SqlServerAppDbContext>(ctx);
        Assert.True(ctx.Database.IsSqlServer());
    }

    [Fact]
    public void Production_without_connection_string_fails_fast()
    {
        var ex = Assert.Throws<InvalidOperationException>(() => Build(Environments.Production, new()));
        Assert.Contains("ConnectionStrings", ex.Message);
    }

    [Fact]
    public void Each_provider_has_migrations_matching_its_model()
    {
        using var sqlite = new SqliteDesignFactory().CreateDbContext([]);
        using var sql = new SqlServerDesignFactory().CreateDbContext([]);

        Assert.NotEmpty(sqlite.Database.GetMigrations());
        Assert.NotEmpty(sql.Database.GetMigrations());
        Assert.False(sqlite.Database.HasPendingModelChanges(), "Faltan migraciones de SQLite");
        Assert.False(sql.Database.HasPendingModelChanges(), "Faltan migraciones de SQL Server");
        Assert.Contains("CREATE TABLE [ClassBookings]", sql.Database.GenerateCreateScript());
    }
}
