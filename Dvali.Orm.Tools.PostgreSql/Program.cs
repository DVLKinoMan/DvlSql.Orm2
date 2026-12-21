using System.CommandLine;
using System.Diagnostics;
using System.Reflection;
using DvlSql.Extensions;
using DvlSql.Expressions;
using DvlSql.PostgreSql;
using Dvali.Orm.CodeGen;
using Dvali.Orm.Tools.Shared;

var migrationNameArgument = new Argument<string>("migration-name", "Name of the migration to generate");
var projectOption = new Option<string?>("--project", "Project directory; defaults to the current project");
var addMigration = new Command("addmigration", "Generate a migration from the current entity model") { migrationNameArgument, projectOption };
addMigration.SetHandler(async context =>
{
    var projectDirectory = FindProjectDirectory(context.ParseResult.GetValueForOption(projectOption));
    await GenerateMigrationSourceAsync(projectDirectory, FindEntitiesDirectory(projectDirectory),
        Path.Combine(projectDirectory, "Generated"), context.ParseResult.GetValueForArgument(migrationNameArgument));
});
var deleteEntityOption = new Option<string>(new[] { "--entityname", "-entityname" }, "Entity class name") { IsRequired = true };
var deletePropertyOption = new Option<string>(new[] { "--propertyname", "-propertyname" }, "Property to remove") { IsRequired = true };
var deleteProjectOption = new Option<string?>("--project", "Project directory; defaults to the current project");
var deleteColumn = new Command("deletecolumnmigration", "Remove an entity property and generate a column-drop migration")
    { deleteEntityOption, deletePropertyOption, deleteProjectOption };
deleteColumn.SetHandler(async context =>
{
    var projectDirectory = FindProjectDirectory(context.ParseResult.GetValueForOption(deleteProjectOption));
    await GenerateMigrationSourceAsync(projectDirectory, FindEntitiesDirectory(projectDirectory),
        Path.Combine(projectDirectory, "Generated"), "DeleteColumn",
        context.ParseResult.GetValueForOption(deleteEntityOption)!, context.ParseResult.GetValueForOption(deletePropertyOption)!);
});
var codeFirst = new Command("codefirst", "Code-first database commands") { addMigration, deleteColumn };

var migrationConnectionOption = new Option<string?>(new[] { "--connection", "-c" }, "PostgreSQL connection string; overrides application configuration");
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
var runCommand = new Command("run", "Run database operations") { migrationsCommand };

var connectionOption = new Option<string?>(new[] { "--connection", "-c" }, "PostgreSQL connection string; overrides application configuration");
var connectionNameOption = new Option<string?>("--connection-name", "Name in ConnectionStrings");
var startupOption = new Option<string?>("--startup-project", "Application project containing appsettings.json");
var outputOption = new Option<string?>(new[] { "--output", "-o" }, "Entity output directory; defaults to <project>/Entities");
var namespaceOption = new Option<string?>(new[] { "--namespace", "-n" }, "Namespace for generated entity classes");
var ignoredSchemasOption = new Option<string[]>("--ignore-schema", "Schema name to exclude") { AllowMultipleArgumentsPerToken = true };
var ignoredTablesOption = new Option<string[]>("--ignore-table", "Table name to exclude") { AllowMultipleArgumentsPerToken = true };
var dbFirstProjectOption = new Option<string?>("--project", "Project directory; defaults to the current project");
var dbFirst = new Command("dbfirst", "Generate entity classes from a PostgreSQL database schema")
{
    connectionOption, connectionNameOption, startupOption, outputOption, namespaceOption, ignoredSchemasOption, ignoredTablesOption, dbFirstProjectOption
};
dbFirst.SetHandler(async context =>
{
    var projectDirectory = FindProjectDirectory(context.ParseResult.GetValueForOption(dbFirstProjectOption));
    var outputDirectory = context.ParseResult.GetValueForOption(outputOption);
    outputDirectory = string.IsNullOrWhiteSpace(outputDirectory) ? Path.Combine(projectDirectory, "Entities") : Path.GetFullPath(outputDirectory, projectDirectory);
    var namespaceName = context.ParseResult.GetValueForOption(namespaceOption);
    namespaceName = string.IsNullOrWhiteSpace(namespaceName) ? $"{Path.GetFileName(projectDirectory)}.{Path.GetFileName(outputDirectory)}" : namespaceName;
    await RunScaffoldAsync(ConnectionStringResolver.Resolve(context.ParseResult.GetValueForOption(connectionOption),
            context.ParseResult.GetValueForOption(connectionNameOption), projectDirectory,
            context.ParseResult.GetValueForOption(startupOption)), outputDirectory, namespaceName,
        context.ParseResult.GetValueForOption(ignoredSchemasOption) ?? Array.Empty<string>(),
        (context.ParseResult.GetValueForOption(ignoredTablesOption) ?? Array.Empty<string>()).Select(table => ((string?)null, table)).ToArray());
});
var root = new RootCommand("Dvali PostgreSQL code-first and database-first tools") { codeFirst, runCommand, dbFirst };
return await root.InvokeAsync(args.Length == 0 ? new[] { "--help" } : args);

static string FindProjectDirectory(string? requested)
{
    var start = Path.GetFullPath(requested ?? Environment.CurrentDirectory);
    if (File.Exists(start) && Path.GetExtension(start).Equals(".csproj", StringComparison.OrdinalIgnoreCase)) return Path.GetDirectoryName(start)!;
    if (!Directory.Exists(start)) throw new DirectoryNotFoundException($"Project directory not found: {start}");
    for (var directory = new DirectoryInfo(start); directory is not null; directory = directory.Parent)
        if (directory.GetFiles("*.csproj", SearchOption.TopDirectoryOnly).Length > 0) return directory.FullName;
    var projects = Directory.GetFiles(start, "*.csproj", SearchOption.AllDirectories)
        .Where(path => !path.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase)
                    && !path.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase)).ToArray();
    return projects.Length switch
    {
        1 => Path.GetDirectoryName(projects[0])!,
        > 1 => throw new InvalidOperationException($"Multiple projects were found under '{start}'. Specify --project."),
        _ => throw new DirectoryNotFoundException($"No project file was found under '{start}'. Specify --project.")
    };
}
static string FindEntitiesDirectory(string projectDirectory)
{
    var entities = Path.Combine(projectDirectory, "Entities");
    return Directory.Exists(entities) ? entities : projectDirectory;
}
static async Task GenerateMigrationSourceAsync(string projectDirectory, string entitiesFolder, string outputFolder, string migrationName,
    string? deleteEntity = null, string? deleteProperty = null)
{
    ArgumentException.ThrowIfNullOrWhiteSpace(migrationName);
    var currentTables = EntityCodeGenerator.GetOrderedTablesByDependencies(entitiesFolder);
    var snapshotPath = Path.Combine(outputFolder, "DatabaseModelSnapshot.cs");
    if (deleteEntity is not null && !File.Exists(snapshotPath))
        throw new InvalidOperationException("A database model snapshot is required to delete a column.");
    var previousTables = File.Exists(snapshotPath) ? await LoadSnapshotExpressionsAsync(projectDirectory) : new List<DvlSqlCreateTableExpression>();
    var entityNamespace = GetEntityNamespace(entitiesFolder);
    var plan = deleteEntity is null ? null : DeleteColumnMigration.Prepare(projectDirectory, entitiesFolder, deleteEntity, deleteProperty!, previousTables, currentTables);
    var builder = new DvlSqlPostgreCodeBuilder("_transaction");
    var body = plan is null ? previousTables.GetMigrationCode(currentTables, builder) : DeleteColumnMigration.GenerateBody(plan, previousTables, currentTables, builder);
    var timestamp = DateTime.UtcNow;
    var className = $"Migration_{timestamp:yyyyMMddHHmmss}_{ToIdentifier(migrationName)}";
    var source = $$"""
                 {{Header(timestamp)}}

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
                 {{Indent(body, 12)}}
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
    var snapshot = DvlSqlTableCreationCodeGenerator.Generate(currentTables, entityNamespace);
    var snapshotSource = $"{Header(timestamp)}{Environment.NewLine}{snapshot}";
    if (plan is null)
    {
        await File.WriteAllTextAsync(outputPath, source);
        await File.WriteAllTextAsync(snapshotPath, snapshotSource);
    }
    else
        DeleteColumnMigration.Apply(plan, outputPath, source, snapshotPath, snapshotSource);
    Console.WriteLine($"  wrote {outputPath}");
    Console.WriteLine($"  wrote {snapshotPath}");
}
static async Task<List<DvlSqlCreateTableExpression>> LoadSnapshotExpressionsAsync(string projectDirectory)
{
    var projectFile = Directory.GetFiles(projectDirectory, "*.csproj", SearchOption.TopDirectoryOnly).FirstOrDefault()
        ?? throw new FileNotFoundException($"No project file found under '{projectDirectory}'.");
    var build = new Process { StartInfo = new ProcessStartInfo("dotnet", $"build \"{projectFile}\" --nologo")
    { WorkingDirectory = projectDirectory, RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false } };
    build.Start();
    var stdout = build.StandardOutput.ReadToEndAsync();
    var stderr = build.StandardError.ReadToEndAsync();
    await build.WaitForExitAsync();
    if (build.ExitCode != 0) throw new InvalidOperationException($"Building project '{projectFile}' failed.{Environment.NewLine}{await stdout}{Environment.NewLine}{await stderr}");
    var assemblyName = Path.GetFileNameWithoutExtension(projectFile);
    var assemblyPath = Directory.GetFiles(Path.Combine(projectDirectory, "bin"), $"{assemblyName}.dll", SearchOption.AllDirectories).OrderByDescending(File.GetLastWriteTimeUtc).FirstOrDefault()
        ?? throw new FileNotFoundException($"Built assembly '{assemblyName}.dll' was not found.");
    var assembly = Assembly.LoadFrom(assemblyPath);
    var method = assembly.GetType("DatabaseModelSnapshot")?.GetMethod("GetCreateTableExpressions", BindingFlags.Public | BindingFlags.Static);
    return method?.Invoke(null, null) as List<DvlSqlCreateTableExpression>
        ?? throw new InvalidOperationException("DatabaseModelSnapshot.GetCreateTableExpressions() was not found in the built project.");
}
static string? GetEntityNamespace(string folder)
{
    foreach (var file in Directory.GetFiles(folder, "*.cs", SearchOption.AllDirectories))
    {
        var match = System.Text.RegularExpressions.Regex.Match(File.ReadAllText(file), @"\bnamespace\s+([\w.]+)\s*[;{]");
        if (match.Success) return match.Groups[1].Value;
    }
    return null;
}
static string ToIdentifier(string value)
{
    var identifier = new string(value.Where(char.IsLetterOrDigit).ToArray());
    return identifier.Length == 0 || !char.IsLetter(identifier[0]) && identifier[0] != '_' ? $"Migration{identifier}" : identifier;
}
static string ToFileName(string value)
{
    var invalid = Path.GetInvalidFileNameChars().ToHashSet();
    var name = new string(value.Select(character => invalid.Contains(character) ? '_' : character).ToArray());
    return string.IsNullOrWhiteSpace(name) ? "Migration" : name;
}
static string Indent(string value, int spaces)
{
    var indent = new string(' ', spaces);
    return string.Join(Environment.NewLine, value.Split('\n').Select(line => line.Length == 0 ? line : indent + line.TrimEnd('\r')));
}
static string Header(DateTime utc)
{
    var version = Assembly.GetEntryAssembly()?.GetName().Version?.ToString(3) ?? "unknown";
    return $"// <auto-generated />{Environment.NewLine}// Generated by Dvali.Orm.Tools.PostgreSql (PostgreSQL CLI) version {version}.{Environment.NewLine}// Generated at {utc.ToUniversalTime():yyyy-MM-dd HH:mm:ss} UTC.{Environment.NewLine}// Changes to this file may be overwritten when the tool is run.";
}
static async Task RunScaffoldAsync(string connectionString, string outputFolder, string namespaceName,
    string[] ignoredSchemas, (string? SchemaName, string TableName)[] ignoredTables)
{
    Console.WriteLine("Reading schema (postgres)...");
    var dvlSql = new DvlPostgreSql(new() { ConnectionString = connectionString });
    var tables = await dvlSql.GetAllTablesAsync();
    if (ignoredSchemas.Length > 0)
    {
        var ignored = new HashSet<string>(ignoredSchemas, StringComparer.OrdinalIgnoreCase);
        tables = tables.Where(table => !ignored.Contains(table.SchemaName ?? string.Empty)).ToList();
    }
    if (ignoredTables.Length > 0)
    {
        var ignored = new HashSet<(string? SchemaName, string TableName)>(ignoredTables);
        tables = tables.Where(table => !ignored.Contains((table.SchemaName, table.Name)) && !ignored.Contains((null, table.Name))).ToList();
    }
    var entities = EntityCodeGenerator.Generate(tables, new EntityGenerationOptions { Namespace = namespaceName });
    Directory.CreateDirectory(outputFolder);
    var header = Header(DateTime.UtcNow);
    foreach (var (tableName, source) in entities)
    {
        var file = Path.Combine(outputFolder, $"{tableName}.cs");
        await File.WriteAllTextAsync(file, $"{header}{Environment.NewLine}{source}");
        Console.WriteLine($"  wrote {file}");
    }
}
