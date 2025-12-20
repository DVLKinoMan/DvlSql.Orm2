using Microsoft.Extensions.Logging;

namespace DvlSql.Orm.SqlServer.IntegrationTests.Models;

using System;
using Microsoft.Extensions.DependencyInjection;

public class DbFixture : IDisposable
{
    private const string ConnectionString =  false
        ? "Server=localhost;User ID=sa;Password=xxxxxxxxxxx;Database=TestDatabase;TrustServerCertificate=True;MultipleActiveResultSets=true"
        : "Server=xxxxxxxxxxxxxxx\\LOCALHOST;Database=TestDatabase;TrustServerCertificate=True;MultipleActiveResultSets=true; Integrated Security=True;";

    private readonly ServiceProvider _serviceProvider;

    public DbFixture()
    {
        var services = new ServiceCollection();
        
        services.AddLogging(builder =>
        {
            builder.AddConsole();
            builder.AddDebug();
            builder.SetMinimumLevel(LogLevel.Debug); // Set minimum level
        });
        
        services.AddDvlSqlMS<DbContext>(new DvlSqlDbContextOptions(ConnectionString),
            typeof(PersonDto).Assembly);

        _serviceProvider = services.BuildServiceProvider();

        // Optional: create DB and seed data once
        using var scope = _serviceProvider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DbContext>();
        Seed(db);
    }

    private void Seed(DbContext db)
    {
        
    }

    public DbContext CreateContext()
    {
        // Each call gives a fresh context, but all use the same underlying DB
        var scope = _serviceProvider.CreateScope();
        return scope.ServiceProvider.GetRequiredService<DbContext>();
    }

    public void Dispose()
    {
        _serviceProvider.Dispose();
    }
}
