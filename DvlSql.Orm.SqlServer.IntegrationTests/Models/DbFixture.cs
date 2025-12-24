using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace DvlSql.Orm.SqlServer.IntegrationTests.Models;

public class DbFixture : IDisposable
{
    private const string ConnectionString = false
        ? "Server=localhost;User ID=sa;Password=xxxxxxxxxxx;Database=TestDatabase;TrustServerCertificate=True;MultipleActiveResultSets=true"
        : "Server=xxxxxxxxxxxxxxx\\LOCALHOST;Database=TestDatabase;TrustServerCertificate=True;MultipleActiveResultSets=true;Integrated Security=True;";

    private readonly IHost _host;

    public DbFixture()
    {
        _host = Host.CreateDefaultBuilder()
            .ConfigureServices(services =>
            {
                services.AddLogging(builder =>
                {
                    builder.AddConsole();
                    builder.AddDebug();
                    builder.SetMinimumLevel(LogLevel.Debug);
                });

                services.AddDvlSqlMS<DbContext>(
                    new DvlSqlDbContextOptions(ConnectionString),
                    typeof(PersonCommandDto).Assembly);
            })
            .Build();

        // Start host so any IHostedService / BackgroundService etc. can run
        _host.Start();

        // Optional: create DB and seed data once
        using var scope = _host.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DbContext>();
        Seed(db);
    }

    private void Seed(DbContext db)
    {
        // seed if needed
        // db.Database.EnsureCreated();
        // db.SomeSet.Add(...);
        // db.SaveChanges();
    }

    public DbContext CreateContext()
    {
        // Each call gives a fresh context, from the host's ServiceProvider
        var scope = _host.Services.CreateScope();
        return scope.ServiceProvider.GetRequiredService<DbContext>();
    }

    public void Dispose()
    {
        _host.Dispose();
    }
}