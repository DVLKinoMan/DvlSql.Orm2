using Dvali.Orm.Tools.Shared;

namespace Dvali.Orm.SqlServer.IntegrationTests;

[CollectionDefinition("Configuration environment", DisableParallelization = true)]
public class ConfigurationEnvironmentCollection;

[Collection("Configuration environment")]
public class ConnectionStringResolverTests : IDisposable
{
    private readonly string root = Path.Combine(Path.GetTempPath(), "DvaliToolsTests", Guid.NewGuid().ToString("N"));

    [Fact]
    public void FindsReferencingStartupProjectFromPersistenceProject()
    {
        Directory.CreateDirectory(root);
        File.WriteAllText(Path.Combine(root, "test.sln"), "");
        var persistence = Project("Persistence", "Microsoft.NET.Sdk");
        Project("Intermediate", "Microsoft.NET.Sdk", "..\\Persistence\\Persistence.csproj");
        var api = Project("Api", "Microsoft.NET.Sdk.Web", "..\\Intermediate\\Intermediate.csproj");
        File.WriteAllText(Path.Combine(api, "appsettings.json"), "{\"ConnectionStrings\":{\"Database\":\"from-api\"}}");

        Assert.Equal("from-api", ConnectionStringResolver.Resolve(null, null, persistence, null));
    }

    [Fact]
    public void UsesExplicitStartupAndConnectionNameAndRespectsOverride()
    {
        var persistence = Project("Persistence", "Microsoft.NET.Sdk");
        var api = Project("Api", "Microsoft.NET.Sdk.Web");
        File.WriteAllText(Path.Combine(api, "appsettings.json"), "{\"ConnectionStrings\":{\"First\":\"one\",\"Second\":\"two\"}}");

        Assert.Equal("two", ConnectionStringResolver.Resolve(null, "Second", persistence, api));
        Assert.Equal("literal", ConnectionStringResolver.Resolve("literal", null, persistence, "missing"));
        Assert.Throws<InvalidOperationException>(() => ConnectionStringResolver.Resolve(null, null, persistence, api));
        Assert.Throws<InvalidOperationException>(() => ConnectionStringResolver.Resolve(null, "Missing", persistence, api));
    }

    [Fact]
    public void AppliesEnvironmentSettingsAndEnvironmentVariables()
    {
        var api = Project("Api", "Microsoft.NET.Sdk.Web");
        File.WriteAllText(Path.Combine(api, "appsettings.json"), "{\"ConnectionStrings\":{\"DvaliResolverTest\":\"base\"}}");
        File.WriteAllText(Path.Combine(api, "appsettings.DvaliResolverTest.json"), "{\"ConnectionStrings\":{\"DvaliResolverTest\":\"environment\"}}");
        var previousEnvironment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT");
        var previousConnection = Environment.GetEnvironmentVariable("ConnectionStrings__DvaliResolverTest");
        try
        {
            Environment.SetEnvironmentVariable("DOTNET_ENVIRONMENT", "DvaliResolverTest");
            Environment.SetEnvironmentVariable("ConnectionStrings__DvaliResolverTest", null);
            Assert.Equal("environment", ConnectionStringResolver.Resolve(null, "DvaliResolverTest", api, api));
            Environment.SetEnvironmentVariable("ConnectionStrings__DvaliResolverTest", "variable");
            Assert.Equal("variable", ConnectionStringResolver.Resolve(null, "DvaliResolverTest", api, api));
        }
        finally
        {
            Environment.SetEnvironmentVariable("DOTNET_ENVIRONMENT", previousEnvironment);
            Environment.SetEnvironmentVariable("ConnectionStrings__DvaliResolverTest", previousConnection);
        }
    }

    [Fact]
    public void SupportsDvlContextOptionsAndRejectsAmbiguousStartupProjects()
    {
        Directory.CreateDirectory(root);
        File.WriteAllText(Path.Combine(root, "test.sln"), "");
        var persistence = Project("Persistence", "Microsoft.NET.Sdk");
        var api = Project("Api", "Microsoft.NET.Sdk.Web", "..\\Persistence\\Persistence.csproj");
        File.WriteAllText(Path.Combine(api, "appsettings.json"), "{\"DvlContextOptions\":{\"ConnectionString\":\"context\"}}");
        Assert.Equal("context", ConnectionStringResolver.Resolve(null, null, persistence, api));
        Project("OtherApi", "Microsoft.NET.Sdk.Web", "..\\Persistence\\Persistence.csproj");
        Assert.Throws<InvalidOperationException>(() => ConnectionStringResolver.Resolve(null, null, persistence, null));
    }

    private string Project(string name, string sdk, string? reference = null)
    {
        var directory = Path.Combine(root, name);
        Directory.CreateDirectory(directory);
        var item = reference is null ? "" : $"<ItemGroup><ProjectReference Include=\"{reference}\" /></ItemGroup>";
        File.WriteAllText(Path.Combine(directory, name + ".csproj"), $"<Project Sdk=\"{sdk}\">{item}</Project>");
        return directory;
    }

    public void Dispose()
    {
        if (Directory.Exists(root)) Directory.Delete(root, recursive: true);
    }
}
