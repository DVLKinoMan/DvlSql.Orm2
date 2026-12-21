using System.Xml.Linq;
using Microsoft.Extensions.Configuration;

namespace Dvali.Orm.Tools.Shared;

internal static class ConnectionStringResolver
{
    public static string Resolve(string? connection, string? connectionName, string projectDirectory, string? startupProject)
    {
        if (connection is not null)
        {
            if (string.IsNullOrWhiteSpace(connection))
                throw new ArgumentException("The --connection value cannot be empty.");
            if (connectionName is not null)
                throw new ArgumentException("Specify either --connection or --connection-name, not both.");
            return connection;
        }

        var startupDirectory = startupProject is not null
            ? GetProjectDirectory(startupProject)
            : FindStartupDirectory(projectDirectory);
        var environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT")
            ?? Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
            ?? "Production";
        var configuration = new ConfigurationBuilder()
            .SetBasePath(startupDirectory)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile($"appsettings.{environment}.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        if (connectionName is not null)
        {
            if (string.IsNullOrWhiteSpace(connectionName))
                throw new ArgumentException("The --connection-name value cannot be empty.");
            return NonEmpty(configuration.GetConnectionString(connectionName))
                ?? throw new InvalidOperationException($"Connection string '{connectionName}' was not found in the configuration for '{startupDirectory}'.");
        }

        var connections = configuration.GetSection("ConnectionStrings").GetChildren()
            .Where(section => !string.IsNullOrWhiteSpace(section.Value)).ToArray();
        if (connections.Length == 1)
            return connections[0].Value!;
        if (connections.Length > 1)
            throw new InvalidOperationException("Multiple connection strings were found. Specify one with --connection-name.");

        return NonEmpty(configuration["DvlContextOptions:ConnectionString"])
            ?? throw new InvalidOperationException($"No connection string was found in the configuration for '{startupDirectory}'. Specify --connection or configure ConnectionStrings (or DvlContextOptions:ConnectionString). Use --startup-project to select the application project.");
    }

    private static string? NonEmpty(string? value) => string.IsNullOrWhiteSpace(value) ? null : value;

    private static string GetProjectDirectory(string path)
    {
        var fullPath = Path.GetFullPath(path);
        if (File.Exists(fullPath) && Path.GetExtension(fullPath).Equals(".csproj", StringComparison.OrdinalIgnoreCase))
            return Path.GetDirectoryName(fullPath)!;
        if (Directory.Exists(fullPath) && Directory.GetFiles(fullPath, "*.csproj").Length == 1)
            return fullPath;
        throw new InvalidOperationException($"Startup project '{fullPath}' must be a project file or a directory containing exactly one project file.");
    }

    private static string FindStartupDirectory(string projectDirectory)
    {
        var current = Path.GetFullPath(Environment.CurrentDirectory);
        if (Directory.GetFiles(current, "*.csproj").Any(IsWebProject))
            return current;
        if (Directory.GetFiles(projectDirectory, "*.csproj").Any(IsWebProject))
            return projectDirectory;

        var solutionDirectory = new DirectoryInfo(projectDirectory);
        while (solutionDirectory is not null && !solutionDirectory.EnumerateFiles("*.sln").Any() && !solutionDirectory.EnumerateFiles("*.slnx").Any())
            solutionDirectory = solutionDirectory.Parent;
        if (solutionDirectory is null)
            return projectDirectory;

        var projects = EnumerateProjects(solutionDirectory.FullName).ToArray();
        var targets = Directory.GetFiles(projectDirectory, "*.csproj").Select(Path.GetFullPath).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var candidates = projects.Where(IsWebProject)
            .Where(project => ReferencesTarget(project, targets, new HashSet<string>(StringComparer.OrdinalIgnoreCase)))
            .ToArray();
        return candidates.Length switch
        {
            0 => projectDirectory,
            1 => Path.GetDirectoryName(candidates[0])!,
            _ => throw new InvalidOperationException("Multiple startup projects reference the target project. Specify one with --startup-project.")
        };
    }

    private static IEnumerable<string> EnumerateProjects(string directory)
    {
        foreach (var project in Directory.EnumerateFiles(directory, "*.csproj"))
            yield return project;
        foreach (var child in Directory.EnumerateDirectories(directory))
        {
            var name = Path.GetFileName(child);
            if (name.Equals("bin", StringComparison.OrdinalIgnoreCase) || name.Equals("obj", StringComparison.OrdinalIgnoreCase) || name.StartsWith('.'))
                continue;
            foreach (var project in EnumerateProjects(child))
                yield return project;
        }
    }

    private static bool IsWebProject(string project)
    {
        var root = XDocument.Load(project).Root;
        return root?.Attribute("Sdk")?.Value.Split(';').Any(sdk => sdk.Trim().Equals("Microsoft.NET.Sdk.Web", StringComparison.OrdinalIgnoreCase)) == true
            || root?.Elements().Any(element => element.Name.LocalName == "Sdk" && element.Attribute("Name")?.Value.Equals("Microsoft.NET.Sdk.Web", StringComparison.OrdinalIgnoreCase) == true) == true;
    }

    private static bool ReferencesTarget(string project, HashSet<string> targets, HashSet<string> visited)
    {
        project = Path.GetFullPath(project);
        if (targets.Contains(project)) return true;
        if (!visited.Add(project) || !File.Exists(project)) return false;
        return XDocument.Load(project).Descendants()
            .Where(element => element.Name.LocalName == "ProjectReference")
            .Select(element => (string?)element.Attribute("Include"))
            .Where(path => !string.IsNullOrWhiteSpace(path) && !path.Contains('$'))
            .Select(path => Path.GetFullPath(path!, Path.GetDirectoryName(project)!))
            .Any(path => ReferencesTarget(path, targets, visited));
    }
}
