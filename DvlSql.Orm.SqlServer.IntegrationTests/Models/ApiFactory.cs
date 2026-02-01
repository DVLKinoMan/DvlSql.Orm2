using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestPlatform.TestHost;

namespace DvlSql.Orm.SqlServer.IntegrationTests.Models;

public class ApiFactory : WebApplicationFactory<Program>
{
    private const string ConnectionString = false
        ? "Server=localhost;User ID=sa;Password=xxxxxxxxxxx;Database=TestDatabase;TrustServerCertificate=True;MultipleActiveResultSets=true"
        : "Server=xxxxxxxxxxxxxxx\\LOCALHOST;Database=TestDatabase;TrustServerCertificate=True;MultipleActiveResultSets=true;Integrated Security=True;";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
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
        });
    }
}
