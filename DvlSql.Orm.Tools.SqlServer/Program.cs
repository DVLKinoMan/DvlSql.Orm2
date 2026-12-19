using System.CommandLine;
using System.Reflection;
using DvlSql.Expressions;
using DvlSql.Orm.Tools.SqlServer;
using DvlSql.SqlServer;

// var connectionOption = new Option<string>(new[] { "--connection", "-c" }, "Database connection string")
//     { IsRequired = true };
// var outputOption = new Option<string>(new[] { "--output", "-o" }, "Folder to write entity classes into")
//     { IsRequired = true };
// var namespaceOption =
//     new Option<string>(new[] { "--namespace", "-n" }, () => "Entities", "Namespace for generated classes");
// var providerOption = new Option<string>(new[] { "--provider", "-p" }, () => "postgres", "postgres | sqlserver");
// var schemaOption = new Option<string[]>(new[] { "--schema", "-sc" }, "Ignore specific schema(s)")
//     { AllowMultipleArgumentsPerToken = true };
//
// var scaffoldCommand = new Command("scaffold", "Generate entity classes from the database schema")
// {
//     connectionOption, outputOption, namespaceOption, providerOption, schemaOption
// };
//
// scaffoldCommand.SetHandler(async ctx =>
// {
//     await RunScaffoldAsync(
//         ctx.ParseResult.GetValueForOption(connectionOption)!,
//         ctx.ParseResult.GetValueForOption(outputOption)!,
//         ctx.ParseResult.GetValueForOption(namespaceOption)!,
//         ctx.ParseResult.GetValueForOption(providerOption)!,
//         ctx.ParseResult.GetValueForOption(schemaOption) ?? Array.Empty<string>(),
//         []);
// });
//
// var rootCommand = new RootCommand("dvlsql - schema-to-entity generator") { scaffoldCommand };
// return await rootCommand.InvokeAsync(args);
var type = typeof(DvlSqlInnerJoinExpression);
var assembly = type.Assembly;

Console.WriteLine($"Assembly: {assembly.FullName}");
Console.WriteLine($"DLL path: {assembly.Location}");

Console.WriteLine("Available constructors:");

string projectPath = Path.GetFullPath(
        Path.Combine(AppContext.BaseDirectory, "..", "..", "..")
    );
string entitiesFolder = Path.Combine(projectPath, "Entities");
string generatedFolder = Path.Combine(projectPath, "Generated");
await GenerateTableCreationSourceAsync(entitiesFolder, generatedFolder);

//foreach (var ctor in type.GetConstructors(
//             BindingFlags.Public |
//             BindingFlags.NonPublic |
//             BindingFlags.Instance))
//{
//    Console.WriteLine(ctor);
//}
//await RunScaffoldAsync("Server=xxxxxxxxxxxxxxx\\LOCALHOST;Database=TestDatabase;TrustServerCertificate=True;MultipleActiveResultSets=true;Integrated Security=True;",
//    "Entities",
//    "sqlserver",
//    [],[]);

static async Task GenerateTableCreationSourceAsync(string entitiesFolder, string outputFolder)
{
    var tables = EntityCodeGenerator.GetOrderedTablesByDependencies(entitiesFolder);
    var source = DvlSqlTableCreationCodeGenerator.Generate(tables);

    Directory.CreateDirectory(outputFolder);
    var outputPath = Path.Combine(outputFolder, "GeneratedTableCreation.cs");
    await File.WriteAllTextAsync(outputPath, source);
    Console.WriteLine($"  wrote {outputPath}");
}

static async Task RunScaffoldAsync(
    string connectionString,
    string outputFolder,
    string provider,
    string[] ignoredSchemas,
    (string? SchemaName, string TableName)[] ignoredTables)
{
    Console.WriteLine($"Reading schema ({provider})...");

    // Wire this up to your actual repository class/constructor
    var dvlSql = new DvlSqlMs(new() { ConnectionString = connectionString });
    var tables = await dvlSql.GetAllTablesAsync();

    if (ignoredSchemas.Length > 0)
    {
        var filter = new HashSet<string>(ignoredSchemas, StringComparer.OrdinalIgnoreCase);
        tables = tables.Where(t => !filter.Contains(t.Name)).ToList();
    }
    
    if (ignoredTables.Length > 0)
    {
        var filter = new HashSet<(string? SchemaName, string TableName)>(ignoredTables);
        tables = tables
            .Where(t => !filter.Contains((t.SchemaName, t.Name)) &&
                        !filter.Contains((null, t.Name)))
            .ToList();
    }
    
    string projectPath = Path.GetFullPath(
        Path.Combine(AppContext.BaseDirectory, "..", "..", "..")
    );
    string namespaceName = $"{Path.GetFileName(projectPath)!}.{outputFolder}";
    string folderPath = Path.Combine(projectPath, outputFolder);
    var entities = EntityCodeGenerator.Generate(tables, new EntityGenerationOptions { Namespace = namespaceName });
    Directory.CreateDirectory(folderPath);

    foreach (var (tableName, (className, source)) in entities)
    {
        var filePath = Path.Combine(folderPath, $"{className}.cs");

        await File.WriteAllTextAsync(filePath, source);
        Console.WriteLine($"  wrote {filePath}");
    }
}