using System.CommandLine;
using System.Diagnostics;
using System.Reflection;
using DvlSql.Expressions;
using DvlSql.Extensions;
using Dvali.Orm.Tools.SqlServer;
using Dvali.Orm.Tools.Shared;
using DvlSql.SqlServer;

var migrationNameArgument = new Argument<string>("migration-name", "Name of the migration to generate");
var projectOption = new Option<string?>("--project", "Project directory; defaults to the current project");

var addMigrationCommand = new Command("addmigration", "Generate a migration from the current entity model")
{
    migrationNameArgument,
    projectOption
};
addMigrationCommand.SetHandler(async context =>
{
    var projectDirectory = FindProjectDirectory(context.ParseResult.GetValueForOption(projectOption));
    var entitiesDirectory = FindEntitiesDirectory(projectDirectory);
    var generatedDirectory = Path.Combine(projectDirectory, "Generated");
    await GenerateMigrationSourceAsync(projectDirectory, entitiesDirectory, generatedDirectory,
        context.ParseResult.GetValueForArgument(migrationNameArgument));
});

var deleteEntityOption = new Option<string>(new[] { "--entityname", "-entityname" }, "Entity class name") { IsRequired = true };
var deletePropertyOption = new Option<string>(new[] { "--propertyname", "-propertyname" }, "Property to remove") { IsRequired = true };
var deleteProjectOption = new Option<string?>("--project", "Project directory; defaults to the current project");
var deleteColumnCommand = new Command("deletecolumnmigration", "Remove an entity property and generate a column-drop migration")
{
    deleteEntityOption, deletePropertyOption, deleteProjectOption
};
deleteColumnCommand.SetHandler(async context =>
{
    var projectDirectory = FindProjectDirectory(context.ParseResult.GetValueForOption(deleteProjectOption));
    await GenerateMigrationSourceAsync(projectDirectory, FindEntitiesDirectory(projectDirectory),
        Path.Combine(projectDirectory, "Generated"), "DeleteColumn",
        context.ParseResult.GetValueForOption(deleteEntityOption)!, context.ParseResult.GetValueForOption(deletePropertyOption)!);
});

var codeFirstCommand = new Command("codefirst", "Code-first database commands")
{
    addMigrationCommand, deleteColumnCommand
};

var migrationConnectionOption = new Option<string?>(new[] { "--connection", "-c" }, "SQL Server connection string; overrides application configuration");
var migrationConnectionNameOption = new Option<string?>("--connection-name", "Name in ConnectionStrings");
var migrationStartupOption = new Option<string?>("--startup-project", "Application project containing appsettings.json");
var migrationProjectOption = new Option<string?>("--project", "Project directory; defaults to the current project");
var migrationsCommand = new Command("migrations", "Apply pending database migrations")
{
    migrationConnectionOption,
    migrationConnectionNameOption,
    migrationStartupOption,
    migrationProjectOption
};
migrationsCommand.SetHandler(async context =>
{
    var projectDirectory = FindProjectDirectory(context.ParseResult.GetValueForOption(migrationProjectOption));
    var connection = ConnectionStringResolver.Resolve(context.ParseResult.GetValueForOption(migrationConnectionOption),
        context.ParseResult.GetValueForOption(migrationConnectionNameOption), projectDirectory,
        context.ParseResult.GetValueForOption(migrationStartupOption));
    await MigrationRunner.RunAsync(projectDirectory, connection);
});
var runCommand = new Command("run", "Run database operations")
{
    migrationsCommand
};

var connectionOption = new Option<string?>(new[] { "--connection", "-c" }, "SQL Server connection string; overrides application configuration");
var connectionNameOption = new Option<string?>("--connection-name", "Name in ConnectionStrings");
var startupOption = new Option<string?>("--startup-project", "Application project containing appsettings.json");
var outputOption = new Option<string?>(new[] { "--output", "-o" }, "Entity output directory; defaults to <project>/Entities");
var namespaceOption = new Option<string?>(new[] { "--namespace", "-n" }, "Namespace for generated entity classes");
var ignoredSchemasOption = new Option<string[]>("--ignore-schema", "Schema name to exclude")
{
    AllowMultipleArgumentsPerToken = true
};
var ignoredTablesOption = new Option<string[]>("--ignore-table", "Table name to exclude")
{
    AllowMultipleArgumentsPerToken = true
};
var dbFirstProjectOption = new Option<string?>("--project", "Project directory; defaults to the current project");

var dbFirstCommand = new Command("dbfirst", "Generate entity classes from a SQL Server database schema")
{
    connectionOption,
    connectionNameOption,
    startupOption,
    outputOption,
    namespaceOption,
    ignoredSchemasOption,
    ignoredTablesOption,
    dbFirstProjectOption
};
dbFirstCommand.SetHandler(async context =>
{
    var projectDirectory = FindProjectDirectory(context.ParseResult.GetValueForOption(dbFirstProjectOption));
    var outputDirectory = context.ParseResult.GetValueForOption(outputOption);
    outputDirectory = string.IsNullOrWhiteSpace(outputDirectory)
        ? Path.Combine(projectDirectory, "Entities")
        : Path.GetFullPath(outputDirectory, projectDirectory);
    var namespaceName = context.ParseResult.GetValueForOption(namespaceOption);
    namespaceName = string.IsNullOrWhiteSpace(namespaceName)
        ? $"{Path.GetFileName(projectDirectory)}.{Path.GetFileName(outputDirectory)}"
        : namespaceName;

    await RunScaffoldAsync(
        ConnectionStringResolver.Resolve(context.ParseResult.GetValueForOption(connectionOption),
            context.ParseResult.GetValueForOption(connectionNameOption), projectDirectory,
            context.ParseResult.GetValueForOption(startupOption)),
        outputDirectory,
        namespaceName,
        context.ParseResult.GetValueForOption(ignoredSchemasOption) ?? Array.Empty<string>(),
        (context.ParseResult.GetValueForOption(ignoredTablesOption) ?? Array.Empty<string>())
            .Select(table => ((string?)null, table)).ToArray());
});

var rootCommand = new RootCommand("DvlSql SQL Server code-first and database-first tools")
{
    codeFirstCommand,
    runCommand,
    dbFirstCommand
};
return await rootCommand.InvokeAsync(args.Length == 0 ? new[] { "--help" } : args);

static string FindProjectDirectory(string? requestedDirectory)
{
    var requestedPath = requestedDirectory ?? Environment.CurrentDirectory;
    var startDirectory = Path.GetFullPath(requestedPath);
    if (File.Exists(startDirectory) && Path.GetExtension(startDirectory).Equals(".csproj", StringComparison.OrdinalIgnoreCase))
        return Path.GetDirectoryName(startDirectory)!;
    if (!Directory.Exists(startDirectory))
        throw new DirectoryNotFoundException($"Project directory not found: {startDirectory}");

    for (var directory = new DirectoryInfo(startDirectory); directory is not null; directory = directory.Parent)
    {
        if (directory.GetFiles("*.csproj", SearchOption.TopDirectoryOnly).Length > 0)
            return directory.FullName;
    }

    var projectFiles = Directory.GetFiles(startDirectory, "*.csproj", SearchOption.AllDirectories)
        .Where(path => !path.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase)
                       && !path.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase))
        .ToArray();
    if (projectFiles.Length == 1)
        return Path.GetDirectoryName(projectFiles[0])!;
    if (projectFiles.Length > 1)
        throw new InvalidOperationException(
            $"Multiple projects were found under '{startDirectory}'. Specify the target project with --project.");

    throw new DirectoryNotFoundException(
        $"No project file was found in '{startDirectory}' or its parent directories. Run the command from a project directory or specify --project.");
}

static string FindEntitiesDirectory(string projectDirectory)
{
    var conventionalDirectory = Path.Combine(projectDirectory, "Entities");
    return Directory.Exists(conventionalDirectory) ? conventionalDirectory : projectDirectory;
}

static async Task GenerateMigrationSourceAsync(
    string projectDirectory,
    string entitiesFolder,
    string outputFolder,
    string migrationName,
    string? deleteEntity = null,
    string? deleteProperty = null)
{
    ArgumentException.ThrowIfNullOrWhiteSpace(migrationName);

    var currentTables = EntityCodeGenerator.GetOrderedTablesByDependencies(entitiesFolder);
    var snapshotPath = Path.Combine(outputFolder, "DatabaseModelSnapshot.cs");
    if (deleteEntity is not null && !File.Exists(snapshotPath))
        throw new InvalidOperationException("A database model snapshot is required to delete a column.");
    var previousTables = File.Exists(snapshotPath)
        ? await LoadSnapshotExpressionsAsync(projectDirectory)
        : new List<DvlSqlCreateTableExpression>();
    var entityNamespace = GetEntityNamespace(entitiesFolder);
    var plan = deleteEntity is null ? null : DeleteColumnMigration.Prepare(projectDirectory, entitiesFolder, deleteEntity, deleteProperty!, previousTables, currentTables);
    var codeBuilder = new DvlSqlMsCodeBuilder("_transaction");
    var migrationBody = plan is null ? previousTables.GetMigrationCode(currentTables, codeBuilder) : DeleteColumnMigration.GenerateBody(plan, previousTables, currentTables, codeBuilder);
    var timestamp = DateTime.UtcNow;
    var className = $"Migration_{timestamp:yyyyMMddHHmmss}_{ToIdentifier(migrationName)}";
    var source = $$"""
                 {{GetGeneratedFileHeader(timestamp)}}

                 using System.Threading;
                 using System.Threading.Tasks;
                 using System.Data;
                 using DvlSql;
                 using DvlSql.Expressions;
                 {{(string.IsNullOrWhiteSpace(entityNamespace) ? "" : $"using {entityNamespace};")}}

                 public static class {{className}}
                 {
                     public static async Task ApplyAsync(IDvlSql _sql, CancellationToken cancellationToken = default)
                     {
                         var _transaction = await _sql.BeginTransactionAsync(cancellationToken);
                         try
                         {
                 {{Indent(migrationBody, 12)}}
                         }
                         catch (System.Exception migrationException)
                         {
                             try
                             {
                                 await _transaction.RollbackAsync(CancellationToken.None);
                             }
                             catch (System.Exception rollbackException)
                             {
                                 throw new System.AggregateException(migrationException, rollbackException);
                             }
                             throw;
                         }
                         await _transaction.CommitAsync(cancellationToken);
                     }
                 }
                 """;

    Directory.CreateDirectory(outputFolder);
    var outputPath = Path.Combine(outputFolder, $"{timestamp:yyyyMMddHHmmss}_{ToFileName(migrationName)}.cs");
    var snapshotSource = DvlSqlTableCreationCodeGenerator.Generate(currentTables, entityNamespace);
    var snapshotFile = $"{GetGeneratedFileHeader(timestamp)}{Environment.NewLine}{snapshotSource}";
    if (plan is null)
    {
        await File.WriteAllTextAsync(outputPath, source);
        await File.WriteAllTextAsync(snapshotPath, snapshotFile);
    }
    else
        DeleteColumnMigration.Apply(plan, outputPath, source, snapshotPath, snapshotFile);
    Console.WriteLine($"  wrote {outputPath}");
    Console.WriteLine($"  wrote {snapshotPath}");
}

static async Task<List<DvlSqlCreateTableExpression>> LoadSnapshotExpressionsAsync(string projectDirectory)
{
    var projectFile = Directory.GetFiles(projectDirectory, "*.csproj", SearchOption.TopDirectoryOnly).FirstOrDefault();
    if (projectFile is null)
        throw new FileNotFoundException($"No project file found under '{projectDirectory}'.");

    var build = new Process
    {
        StartInfo = new ProcessStartInfo("dotnet", $"build \"{projectFile}\" --nologo")
        {
            WorkingDirectory = projectDirectory,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        }
    };
    build.Start();
    var standardOutput = build.StandardOutput.ReadToEndAsync();
    var standardError = build.StandardError.ReadToEndAsync();
    await build.WaitForExitAsync();
    if (build.ExitCode != 0)
        throw new InvalidOperationException($"Building project '{projectFile}' failed.{Environment.NewLine}{await standardOutput}{Environment.NewLine}{await standardError}");

    var assemblyName = Path.GetFileNameWithoutExtension(projectFile);
    var assemblyPath = Directory.GetFiles(Path.Combine(projectDirectory, "bin"), $"{assemblyName}.dll", SearchOption.AllDirectories)
        .OrderByDescending(File.GetLastWriteTimeUtc)
        .FirstOrDefault() ?? throw new FileNotFoundException($"Built assembly '{assemblyName}.dll' was not found.");
    var assembly = Assembly.LoadFrom(assemblyPath);
    var snapshotType = assembly?.GetType("DatabaseModelSnapshot");
    var method = snapshotType?.GetMethod("GetCreateTableExpressions", BindingFlags.Public | BindingFlags.Static);
    if (method?.Invoke(null, null) is List<DvlSqlCreateTableExpression> expressions)
        return expressions;

    throw new InvalidOperationException(
        "DatabaseModelSnapshot.cs exists, but its compiled DatabaseModelSnapshot.GetCreateTableExpressions() method was not found. Build the project and run the tool again.");
}

static string? GetEntityNamespace(string entitiesFolder)
{
    foreach (var filePath in Directory.GetFiles(entitiesFolder, "*.cs", SearchOption.AllDirectories))
    {
        var source = File.ReadAllText(filePath);
        var namespaceMatch = System.Text.RegularExpressions.Regex.Match(
            source,
            @"\bnamespace\s+([\w.]+)\s*[;{]");
        if (namespaceMatch.Success)
            return namespaceMatch.Groups[1].Value;
    }

    return null;
}

static string ToIdentifier(string value)
{
    var identifier = new string(value.Where(char.IsLetterOrDigit).ToArray());
    if (identifier.Length == 0 || !char.IsLetter(identifier[0]) && identifier[0] != '_')
        identifier = $"Migration{identifier}";
    return identifier;
}

static string ToFileName(string value)
{
    var invalidCharacters = Path.GetInvalidFileNameChars().ToHashSet();
    var fileName = new string(value.Select(character => invalidCharacters.Contains(character) ? '_' : character).ToArray());
    return string.IsNullOrWhiteSpace(fileName) ? "Migration" : fileName;
}

static string Indent(string value, int spaces)
{
    var indentation = new string(' ', spaces);
    return string.Join(Environment.NewLine, value.Split('\n').Select(line => line.Length == 0 ? line : indentation + line.TrimEnd('\r')));
}

static string GetGeneratedFileHeader(DateTime generatedAtUtc)
{
    var version = Assembly.GetEntryAssembly()?.GetName().Version?.ToString(3) ?? "unknown";
    return $"// <auto-generated />{Environment.NewLine}" +
           $"// Generated by Dvali.Orm.Tools.SqlServer (DvlSql SQL Server CLI) version {version}.{Environment.NewLine}" +
           $"// Generated at {generatedAtUtc.ToUniversalTime():yyyy-MM-dd HH:mm:ss} UTC.{Environment.NewLine}" +
           "// Changes to this file may be overwritten when the tool is run.";
}

static async Task RunScaffoldAsync(
    string connectionString,
    string outputFolder,
    string namespaceName,
    string[] ignoredSchemas,
    (string? SchemaName, string TableName)[] ignoredTables)
{
    Console.WriteLine("Reading schema (sqlserver)...");
    var dvlSql = new DvlSqlMs(new() { ConnectionString = connectionString });
    var tables = await dvlSql.GetAllTablesAsync();

    if (ignoredSchemas.Length > 0)
    {
        var filter = new HashSet<string>(ignoredSchemas, StringComparer.OrdinalIgnoreCase);
        tables = tables.Where(table => !filter.Contains(table.SchemaName ?? string.Empty)).ToList();
    }

    if (ignoredTables.Length > 0)
    {
        var filter = new HashSet<(string? SchemaName, string TableName)>(ignoredTables);
        tables = tables
            .Where(table => !filter.Contains((table.SchemaName, table.Name)) && !filter.Contains((null, table.Name)))
            .ToList();
    }

    var entities = EntityCodeGenerator.Generate(tables, new EntityGenerationOptions { Namespace = namespaceName });
    Directory.CreateDirectory(outputFolder);

    foreach (var (_, (className, source)) in entities)
    {
        var filePath = Path.Combine(outputFolder, $"{className}.cs");
        await File.WriteAllTextAsync(filePath, $"{GetGeneratedFileHeader(DateTime.UtcNow)}{Environment.NewLine}{source}");
        Console.WriteLine($"  wrote {filePath}");
    }
}