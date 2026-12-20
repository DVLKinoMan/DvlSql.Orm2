// EntityCodeGenerator.cs
//
// Generates C# entity model source files (matching the DvlSqlEntityBase<TId> convention)
// from a List<DvlSqlCreateTableExpression> such as the one returned by GetAllTablesAsync().
//
// ASSUMPTIONS (adjust if your actual types differ):
//   - DvlSqlCreateColumnExpression.Type            -> System.Data.SqlDbType
//   - DvlSqlCreateColumnExpression.PrimaryKeyExpression -> has ColumnName (and ConstraintName)
//   - DvlSqlCreateColumnExpression.ForeignKeyExpression -> has ColumnName, ReferenceTableName,
//                                                            ReferenceColumnName (and ConstraintName)
//   - DvlSqlCreateTableExpression -> has TableName, SchemaName, ColumnExpressions
//   - Attributes [ForeignKey(Type)], [RemoveCascade], [Ignore] live in a namespace you'll
//     substitute for "DvlSql.Orm.Attributes" below.
//
// USAGE:
//   var tables = await repository.GetAllTablesAsync();
//   var entities = EntityCodeGenerator.Generate(tables, new EntityGenerationOptions
//   {
//       Namespace = "MyApp.Entities"
//   });
//
//   foreach (var (tableName, sourceCode) in entities)
//       File.WriteAllText(Path.Combine(outputDir, $"{tableName}.cs"), sourceCode);

using System.Data;
using System.Text;
using DvlSql.Expressions;

namespace DvlSql.Orm.Tools.SqlServer;

public class EntityGenerationOptions
{
    /// <summary>Namespace emitted at the top of each generated file.</summary>
    public string Namespace { get; set; } = "MyProject.Entities";

    /// <summary>Name of the generic base class, e.g. "DvlSqlEntityBase" for DvlSqlEntityBase&lt;TId&gt;.</summary>
    public string EntityBaseTypeName { get; set; } = "DvlSqlEntityBase";

    /// <summary>Namespace containing [ForeignKey], [RemoveCascade], [Ignore] attributes.</summary>
    public string AttributesNamespace { get; set; } = "DvlSql.Domain";

    /// <summary>
    /// Table names that should NOT get a reverse collection navigation property generated
    /// on the table(s) they reference (e.g. pure join/lookup tables you handle manually).
    /// </summary>
    public HashSet<string> ExcludeFromReverseNavigation { get; set; } = new();
}

public static class EntityCodeGenerator
{
    /// <summary>
    /// Generates one entity class per table. Returns a dictionary keyed by table name,
    /// value is the full C# source file content.
    /// </summary>
    public static Dictionary<string, (string ClassName, string SourceCode)> Generate(
        List<DvlSqlCreateTableExpression> tables,
        EntityGenerationOptions? options = null)
    {
        options ??= new EntityGenerationOptions();

        // table name -> generated class name (PascalCase, singularized)
        var classNames = tables.ToDictionary(t => t.Name, t => ToClassName(t.Name));

        // referenced table -> list of (table that references it, fk column name)
        var reverseReferences = BuildReverseReferenceMap(tables);

        var result = new Dictionary<string, (string ClassName, string SourceCode)>();

        foreach (var table in tables)
            result[table.Name] = GenerateEntityClass(table, classNames, reverseReferences, options);

        return result;
    }

    /// <summary>
    /// Loads entity class files from a folder, parses them to extract table and column metadata,
    /// and returns a topologically sorted list of DvlSqlCreateTableExpressions 
    /// where tables without dependencies are created first.
    /// </summary>
    /// <param name="entitiesFolder">Path to folder containing generated entity class files</param>
    /// <returns>Ordered list of DvlSqlCreateTableExpressions sorted by dependencies</returns>
    public static List<DvlSqlCreateTableExpression> GetOrderedTablesByDependencies(string entitiesFolder)
    {
        if (!Directory.Exists(entitiesFolder))
            throw new DirectoryNotFoundException($"Entities folder not found: {entitiesFolder}");

        var entityFiles = Directory.GetFiles(entitiesFolder, "*.cs", SearchOption.AllDirectories)
            .Where(filePath => System.Text.RegularExpressions.Regex.IsMatch(
                File.ReadAllText(filePath),
                @"\bclass\s+\w+\s*:\s*(?:[\w.]+\.)?DvlSqlEntityBase(?:\s*<[^>]+>)?(?=\s|,|\{)"))
            .ToArray();
        if (entityFiles.Length == 0)
            throw new InvalidOperationException($"No classes deriving from DvlSqlEntityBase were found under '{entitiesFolder}'.");
        var entityDataByTableName = new Dictionary<string, (string ClassName, string Content)>(StringComparer.OrdinalIgnoreCase);
        var dependencies = new Dictionary<string, HashSet<string>>();

        // First pass: collect all entity names and their content
        foreach (var filePath in entityFiles)
        {
            var content = File.ReadAllText(filePath);
            var className = Path.GetFileNameWithoutExtension(filePath);
            var tableName = className; // File name is typically the singularized table name

            entityDataByTableName[tableName] = (className, content);
            dependencies[tableName] = new HashSet<string>();
        }

        // Second pass: extract dependencies from foreign key attributes
        foreach (var (tableName, (className, content)) in entityDataByTableName)
        {
            var fkPattern = @"\[ForeignKey\(typeof\(([^\)]+)\)\)\]";
            var matches = System.Text.RegularExpressions.Regex.Matches(content, fkPattern);

            foreach (System.Text.RegularExpressions.Match match in matches)
            {
                var referencedClassName = match.Groups[1].Value.Trim();
                referencedClassName = referencedClassName.Split('.').Last();

                var referencedTableName = entityDataByTableName.Keys.FirstOrDefault(
                    name => string.Equals(name, referencedClassName, StringComparison.OrdinalIgnoreCase));

                if (referencedTableName is not null)
                    dependencies[tableName].Add(referencedTableName);
            }
        }

        // Topological sort using Kahn's algorithm
        var inDegree = new Dictionary<string, int>();
        var adjList = new Dictionary<string, List<string>>();

        foreach (var tableName in entityDataByTableName.Keys)
        {
            inDegree[tableName] = dependencies[tableName].Count;
            adjList[tableName] = new List<string>();
        }

        foreach (var (tableName, deps) in dependencies)
        {
            foreach (var dependencyTable in deps)
            {
                adjList[dependencyTable].Add(tableName);
            }
        }

        var queue = new Queue<string>();
        foreach (var tableName in entityDataByTableName.Keys.Where(t => inDegree[t] == 0))
            queue.Enqueue(tableName);

        var sortedTableNames = new List<string>();
        while (queue.Count > 0)
        {
            var tableName = queue.Dequeue();
            sortedTableNames.Add(tableName);

            foreach (var dependent in adjList[tableName])
            {
                inDegree[dependent]--;
                if (inDegree[dependent] == 0)
                    queue.Enqueue(dependent);
            }
        }

        // Check for circular dependencies
        if (sortedTableNames.Count != entityDataByTableName.Count)
            throw new InvalidOperationException("Circular dependency detected in entity foreign keys.");

        // Create DvlSqlCreateTableExpressions with parsed metadata
        var result = new List<DvlSqlCreateTableExpression>();
        foreach (var tableName in sortedTableNames)
        {
            var (className, content) = entityDataByTableName[tableName];
            var tableExpr = ParseEntityClassToTableExpression(tableName, className, content);
            result.Add(tableExpr);
        }

        return result;
    }

    private static DvlSqlCreateTableExpression ParseEntityClassToTableExpression(
        string tableName,
        string className,
        string fileContent)
    {
        var lines = fileContent.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
        var columns = new List<DvlSqlCreateColumnExpression>();
        var baseTypeMatch = System.Text.RegularExpressions.Regex.Match(
            fileContent,
            @"class\s+\w+\s*:\s*(?:[\w.]+\.)?DvlSqlEntityBase\s*<\s*([^>]+)\s*>");

        if (baseTypeMatch.Success)
        {
            var idTypeName = baseTypeMatch.Groups[1].Value.Trim();
            if (!TryMapClrTypeToSqlType(idTypeName, out var idSqlType))
                throw new InvalidOperationException($"Unsupported entity key type '{idTypeName}' in '{className}'.");

            columns.Add(new DvlSqlCreateColumnExpression("Id", "Id")
            {
                Type = idSqlType,
                IsNull = false,
                PrimaryKeyExpression = new DvlSqlPrimaryKeyExpression($"PK_{tableName}", "Id")
            });
        }

        string? pendingForeignKeyClass = null;
        var pendingPrimaryKey = false;

        foreach (var sourceLine in lines)
        {
            var line = sourceLine.Trim();
            var foreignKeyMatch = System.Text.RegularExpressions.Regex.Match(
                line,
                @"\[ForeignKey\(typeof\(([^)]+)\)\)\]");
            if (foreignKeyMatch.Success)
                pendingForeignKeyClass = foreignKeyMatch.Groups[1].Value.Trim().Split('.').Last();

            if (line.Contains("[PrimaryKey]", StringComparison.Ordinal))
                pendingPrimaryKey = true;

            var propertyMatch = System.Text.RegularExpressions.Regex.Match(
                line,
                @"public\s+([\w?.\[\]]+)\s+(\w+)\s*\{\s*get;\s*set;\s*\}");
            if (!propertyMatch.Success)
                continue;

            var clrType = propertyMatch.Groups[1].Value;
            var propertyName = propertyMatch.Groups[2].Value;
            if (!TryMapClrTypeToSqlType(clrType, out var sqlType))
            {
                pendingForeignKeyClass = null;
                pendingPrimaryKey = false;
                continue;
            }

            var existingColumn = columns.FirstOrDefault(
                column => string.Equals(column.Name, propertyName, StringComparison.OrdinalIgnoreCase));
            if (existingColumn is not null)
            {
                existingColumn.Type = sqlType;
                existingColumn.IsNull = clrType.EndsWith("?", StringComparison.Ordinal);
                pendingForeignKeyClass = null;
                pendingPrimaryKey = false;
                continue;
            }

            var column = new DvlSqlCreateColumnExpression(propertyName, propertyName)
            {
                Type = sqlType,
                IsNull = clrType.EndsWith("?", StringComparison.Ordinal)
            };

            if (pendingPrimaryKey)
                column.PrimaryKeyExpression = new DvlSqlPrimaryKeyExpression($"PK_{tableName}", propertyName);

            if (pendingForeignKeyClass is not null)
            {
                column.ForeignKeyExpression = new DvlSqlForeignKeyExpression(
                    $"FK_{tableName}_{propertyName}_{pendingForeignKeyClass}",
                    className,
                    propertyName,
                    pendingForeignKeyClass,
                    propertyName,
                    "Id");
            }

            columns.Add(column);
            pendingForeignKeyClass = null;
            pendingPrimaryKey = false;
        }

        var tableExpr = new DvlSqlCreateTableExpression(tableName, className);
        tableExpr.ColumnExpressions.AddRange(columns);
        return tableExpr;
    }

    private static bool TryMapClrTypeToSqlType(string clrType, out SqlDbType sqlType)
    {
        var baseType = clrType.Trim().TrimEnd('?');
        if (baseType.StartsWith("global::", StringComparison.Ordinal))
            baseType = baseType["global::".Length..];
        baseType = baseType.Split('.').Last();

        sqlType = baseType switch
        {
            "int" or "Int32" => SqlDbType.Int,
            "long" or "Int64" => SqlDbType.BigInt,
            "short" or "Int16" => SqlDbType.SmallInt,
            "byte" or "Byte" => SqlDbType.TinyInt,
            "bool" or "Boolean" => SqlDbType.Bit,
            "decimal" or "Decimal" => SqlDbType.Decimal,
            "double" or "Double" => SqlDbType.Float,
            "float" or "Single" => SqlDbType.Real,
            "Guid" => SqlDbType.UniqueIdentifier,
            "DateTime" => SqlDbType.DateTime2,
            "DateTimeOffset" => SqlDbType.DateTimeOffset,
            "TimeSpan" => SqlDbType.Time,
            "byte[]" or "Byte[]" => SqlDbType.VarBinary,
            "string" or "String" => SqlDbType.NVarChar,
            _ => default
        };

        return baseType is "int" or "Int32" or "long" or "Int64" or "short" or "Int16" or "byte" or "Byte"
            or "bool" or "Boolean" or "decimal" or "Decimal" or "double" or "Double" or "float" or "Single"
            or "Guid" or "DateTime" or "DateTimeOffset" or "TimeSpan" or "byte[]" or "Byte[]" or "string" or "String";
    }

    private static Dictionary<string, List<(string ReferencingTable, string FkColumn)>> BuildReverseReferenceMap(
        List<DvlSqlCreateTableExpression> tables)
    {
        var map = new Dictionary<string, List<(string, string)>>();

        foreach (var table in tables)
        {
            foreach (var column in table.ColumnExpressions)
            {
                var fk = column.ForeignKeyExpression;
                if (fk is null)
                    continue;

                var refTable = FirstToken(fk.ReferenceTableName);
                if (string.IsNullOrEmpty(refTable))
                    continue;

                if (!map.TryGetValue(refTable, out var list))
                {
                    list = new List<(string, string)>();
                    map[refTable] = list;
                }

                list.Add((table.Name, column.Name));
            }
        }

        return map;
    }

    private static (string ClassName, string SourceCode) GenerateEntityClass(
        DvlSqlCreateTableExpression table,
        Dictionary<string, string> classNames,
        Dictionary<string, List<(string ReferencingTable, string FkColumn)>> reverseReferences,
        EntityGenerationOptions options)
    {
        var className = classNames[table.Name];

        var pkColumn = table.ColumnExpressions.FirstOrDefault(c => c.PrimaryKeyExpression is not null);
        var pkClrType = pkColumn is not null ? MapSqlTypeToClr(pkColumn.Type!.Value, isNullable: false) : "int";

        var sb = new StringBuilder();
        sb.AppendLine("using System;");
        sb.AppendLine("using System.Collections.Generic;");
        sb.AppendLine($"using {options.AttributesNamespace};");
        sb.AppendLine();
        sb.AppendLine($"namespace {options.Namespace};");
        sb.AppendLine();
        sb.AppendLine($"public class {className} : {options.EntityBaseTypeName}<{pkClrType}>");
        sb.AppendLine("{");

        var navProperties = new List<(string Type, string Name)>();

        foreach (var column in table.ColumnExpressions)
        {
            if (column == pkColumn)
                continue;

            var propName = ToPascalCase(column.Name);
            var fk = column.ForeignKeyExpression;

            if (fk is not null)
            {
                var refTable = FirstToken(fk.ReferenceTableName);
                if (refTable is not null && classNames.TryGetValue(refTable, out var refClassName))
                {
                    var fkClrType = MapSqlTypeToClr(column.Type!.Value, column.IsNull);

                    sb.AppendLine($"    [ForeignKey(typeof({refClassName}))]");
                    sb.AppendLine($"    public {fkClrType} {propName} {{ get; set; }}");
                    sb.AppendLine();

                    // Derive nav property name by stripping trailing "Id" from the FK column
                    // (PersonDetailId -> PersonDetail, CountryId -> Country, BillingAddressId -> BillingAddress)
                    var navName = propName.EndsWith("Id", StringComparison.Ordinal) && propName.Length > 2
                        ? propName[..^2]
                        : refClassName;

                    navProperties.Add((refClassName, navName));
                    continue;
                }
            }

            var scalarType = MapSqlTypeToClr(column.Type!.Value, column.IsNull);
            if (column.DefaultExpression is not null)
            {
                sb.AppendLine("    [AutoGenerated]");
            }
            sb.AppendLine($"    public {scalarType} {propName} {{ get; set; }}");
        }

        if (navProperties.Count > 0)
        {
            sb.AppendLine();
            foreach (var nav in navProperties)
                sb.AppendLine($"    public {nav.Type}? {nav.Name} {{ get; set; }}");
        }

        if (reverseReferences.TryGetValue(table.Name, out var referencing))
        {
            var seenPropertyNames = new HashSet<string>();
            sb.AppendLine();

            foreach (var (referencingTable, _) in referencing)
            {
                if (options.ExcludeFromReverseNavigation.Contains(referencingTable))
                    continue;

                if (!classNames.TryGetValue(referencingTable, out var refClassName))
                    continue;

                var collectionPropName = Pluralize(refClassName);
                if (!seenPropertyNames.Add(collectionPropName))
                    continue; // avoid duplicate property if multiple FK columns hit the same table

                sb.AppendLine("    [RemoveCascade]");
                sb.AppendLine($"    public List<{refClassName}> {collectionPropName} {{ get; set; }} = new();");
            }
        }

        sb.AppendLine("}");
        return (className, sb.ToString());
    }

    // ---------------- Naming helpers ----------------

    private static string ToClassName(string tableName) => Singularize(ToPascalCase(tableName));

    private static string ToPascalCase(string name)
    {
        var parts = name.Split(new[] { '_', '-', ' ' }, StringSplitOptions.RemoveEmptyEntries);
        var sb = new StringBuilder();
        foreach (var part in parts)
            sb.Append(char.ToUpperInvariant(part[0])).Append(part.Length > 1 ? part[1..] : string.Empty);
        return sb.ToString();
    }

    private static string Singularize(string name)
    {
        if (name.EndsWith("ies", StringComparison.Ordinal))
            return name[..^3] + "y";
        if (name.EndsWith("ses", StringComparison.Ordinal) || name.EndsWith("xes", StringComparison.Ordinal))
            return name[..^2];
        if (name.EndsWith("s", StringComparison.Ordinal) && !name.EndsWith("ss", StringComparison.Ordinal))
            return name[..^1];
        return name;
    }

    private static string Pluralize(string name)
    {
        if (name.EndsWith("y", StringComparison.Ordinal) && name.Length > 1 &&
            !"aeiouAEIOU".Contains(name[^2]))
            return name[..^1] + "ies";

        if (name.EndsWith("s", StringComparison.Ordinal) || name.EndsWith("x", StringComparison.Ordinal) ||
            name.EndsWith("ch", StringComparison.Ordinal) || name.EndsWith("sh", StringComparison.Ordinal))
            return name + "es";

        return name + "s";
    }

    private static string? FirstToken(string? commaSeparated) =>
        string.IsNullOrWhiteSpace(commaSeparated)
            ? null
            : commaSeparated.Split(", ", StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();

    // ---------------- Type mapping ----------------

    private static string MapSqlTypeToClr(SqlDbType type, bool isNullable)
    {
        var clr = type switch
        {
            SqlDbType.Int => "int",
            SqlDbType.BigInt => "long",
            SqlDbType.SmallInt => "short",
            SqlDbType.TinyInt => "byte",
            SqlDbType.Bit => "bool",
            SqlDbType.Decimal or SqlDbType.Money or SqlDbType.SmallMoney => "decimal",
            SqlDbType.Float => "double",
            SqlDbType.Real => "float",
            SqlDbType.UniqueIdentifier => "Guid",
            SqlDbType.DateTime or SqlDbType.DateTime2 or SqlDbType.SmallDateTime or SqlDbType.Date => "DateTime",
            SqlDbType.DateTimeOffset => "DateTimeOffset",
            SqlDbType.Time => "TimeSpan",
            SqlDbType.VarBinary or SqlDbType.Binary or SqlDbType.Image => "byte[]",
            SqlDbType.Char or SqlDbType.VarChar or SqlDbType.NChar or SqlDbType.NVarChar
                or SqlDbType.Text or SqlDbType.NText => "string",
            _ => "string"
        };

        var isReferenceType = clr is "string" or "byte[]";

        if (!isReferenceType && isNullable)
            return clr + "?";

        if (isReferenceType && clr == "string" && isNullable)
            return "string?";

        return clr;
    }
}