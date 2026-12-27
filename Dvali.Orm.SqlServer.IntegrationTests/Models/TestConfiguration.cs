using Microsoft.Extensions.Configuration;

namespace Dvali.Orm.SqlServer.IntegrationTests.Models;

/// <summary>
/// Reads the test database connection string from user secrets or environment variables,
/// so that it is never committed to source control.
/// </summary>
public static class TestConfiguration
{
    private static readonly string Key = $"{DvlSqlDbContextOptions.SectionName}:ConnectionString";

    public static string ConnectionString { get; } =
        new ConfigurationBuilder()
            .AddUserSecrets(typeof(TestConfiguration).Assembly, optional: true)
            .AddEnvironmentVariables()
            .Build()[Key]
        ?? throw new InvalidOperationException(
            $"The test connection string is not configured. Run: dotnet user-secrets set \"{Key}\" \"<connection string>\" " +
            $"--project Dvali.Orm.SqlServer.IntegrationTests, or set the {Key.Replace(":", "__")} environment variable.");
}
