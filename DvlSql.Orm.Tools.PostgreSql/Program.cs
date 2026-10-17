using System.CommandLine;
using DvlSql.Orm.CodeGen;
using DvlSql.PostgreSql;
using Microsoft.Extensions.Logging;
using static DvlSql.ExpressionHelpers;
// var connectionOption = new Option<string>(new[] { "--connection", "-c" }, "Database connection string")
//     { IsRequired = true };
// var outputOption = new Option<string>(new[] { "--output", "-o" }, "Folder to write entity classes into")
//     { IsRequired = true };
// var namespaceOption =
//     new Option<string>(new[] { "--namespace", "-n" }, () => "Entities", "Namespace for generated classes");
// var providerOption = new Option<string>(new[] { "--provider", "-p" }, () => "postgres", "postgres | sqlserver");
// var tablesOption = new Option<string[]>(new[] { "--table", "-t" }, "Restrict to specific table(s)")
//     { AllowMultipleArgumentsPerToken = true };
// var forceOption = new Option<bool>(new[] { "--force", "-f" }, () => false, "Overwrite existing files");
// var dryRunOption = new Option<bool>("--dry-run", () => false, "Preview without writing files");
//
// var scaffoldCommand = new Command("scaffold", "Generate entity classes from the database schema")
// {
//     connectionOption, outputOption, namespaceOption, providerOption, tablesOption, forceOption, dryRunOption
// };
//
// scaffoldCommand.SetHandler(async ctx =>
// {
//     await RunScaffoldAsync(
//         ctx.ParseResult.GetValueForOption(connectionOption)!,
//         ctx.ParseResult.GetValueForOption(outputOption)!,
//         ctx.ParseResult.GetValueForOption(namespaceOption)!,
//         ctx.ParseResult.GetValueForOption(providerOption)!,
//         ctx.ParseResult.GetValueForOption(tablesOption) ?? Array.Empty<string>(),
//         ctx.ParseResult.GetValueForOption(forceOption),
//         ctx.ParseResult.GetValueForOption(dryRunOption));
// });
//
// var rootCommand = new RootCommand("dvlsql - schema-to-entity generator") { scaffoldCommand };
// return await rootCommand.InvokeAsync(args);


await RunScaffoldAsync("Server=localhost;Port=5432;Database=DvlListsDb;Username=postgres;Password=xxxxxxxxx"
    ,"/Entities",
    "DvlSql.Orm",
    "sqlserver",
    [], true, true);

static async Task RunScaffoldAsync(
    string connectionString, string outputFolder, string namespaceName,
    string provider, string[] tableFilter, bool force, bool dryRun)
{
    Console.WriteLine($"Connection string received: {connectionString.Replace("devpassword", "****")}");
    Console.WriteLine($"Reading schema ({provider})...");
    using var loggerFactory = LoggerFactory.Create(builder => builder
            .AddConsole()
            .SetMinimumLevel(LogLevel.Information));
    ILogger<Program> logger = loggerFactory.CreateLogger<Program>();
    // Wire this up to your actual repository class/constructor
    var dvlSql = new DvlPostgreSql(new() { ConnectionString = connectionString }, logger);

    var tables = await dvlSql.GetAllTablesAsync();

    if (tableFilter.Length > 0)
    {
        var filter = new HashSet<string>(tableFilter, StringComparer.OrdinalIgnoreCase);
        tables = tables.Where(t => filter.Contains(t.Name)).ToList();
    }

    var entities = EntityCodeGenerator.Generate(tables, new EntityGenerationOptions { Namespace = namespaceName });
    Directory.CreateDirectory(outputFolder);

    foreach (var (tableName, source) in entities)
    {
        var filePath = Path.Combine(outputFolder, $"{tableName}.cs");

        if (dryRun)
        {
            Console.WriteLine($"  [dry-run] {filePath}");
            continue;
        }

        if (File.Exists(filePath) && !force)
        {
            Console.WriteLine($"  skipped {filePath} (exists)");
            continue;
        }

        await File.WriteAllTextAsync(filePath, source);
        Console.WriteLine($"  wrote {filePath}");
    }
}