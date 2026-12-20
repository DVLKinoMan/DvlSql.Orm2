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
//     substitute for "Dvali.Orm.Attributes" below.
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

namespace Dvali.Orm.CodeGen;

public class EntityGenerationOptions
{
    /// <summary>Namespace emitted at the top of each generated file.</summary>
    public string Namespace { get; set; } = "MyProject.Entities";

    /// <summary>Name of the generic base class, e.g. "DvlSqlEntityBase" for DvlSqlEntityBase&lt;TId&gt;.</summary>
    public string EntityBaseTypeName { get; set; } = "DvlSqlEntityBase";

    /// <summary>Namespace containing [ForeignKey], [RemoveCascade], [Ignore] attributes.</summary>
    public string AttributesNamespace { get; set; } = "Dvali.Orm.Attributes";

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
    public static Dictionary<string, string> Generate(
        List<DvlSqlCreateTableExpression> tables,
        EntityGenerationOptions? options = null)
    {
        options ??= new EntityGenerationOptions();

        // table name -> generated class name (PascalCase, singularized)
        var classNames = tables.ToDictionary(t => t.Name, t => ToClassName(t.Name));

        // referenced table -> list of (table that references it, fk column name)
        var reverseReferences = BuildReverseReferenceMap(tables);

        var result = new Dictionary<string, string>();

        foreach (var table in tables)
            result[table.Name] = GenerateEntityClass(table, classNames, reverseReferences, options);

        return result;
    }

    public static List<DvlSqlCreateTableExpression> GetOrderedTablesByDependencies(string entitiesFolder)
    {
        if (!Directory.Exists(entitiesFolder))
            throw new DirectoryNotFoundException($"Entities folder not found: {entitiesFolder}");

        var entityData = Directory.GetFiles(entitiesFolder, "*.cs", SearchOption.AllDirectories)
            .Select(path => (Path: path, Content: File.ReadAllText(path)))
            .Where(item => System.Text.RegularExpressions.Regex.IsMatch(item.Content,
                @"\bclass\s+\w+\s*:\s*(?:[\w.]+\.)?DvlSqlEntityBase(?:\s*<[^>]+>)?(?=\s|,|\{)"))
            .ToDictionary(item => Path.GetFileNameWithoutExtension(item.Path), item => item.Content,
                StringComparer.OrdinalIgnoreCase);
        if (entityData.Count == 0)
            throw new InvalidOperationException($"No classes deriving from DvlSqlEntityBase were found under '{entitiesFolder}'.");

        var dependencies = entityData.Keys.ToDictionary(name => name, _ => new HashSet<string>(), StringComparer.OrdinalIgnoreCase);
        foreach (var (tableName, content) in entityData)
        {
            foreach (System.Text.RegularExpressions.Match match in System.Text.RegularExpressions.Regex.Matches(
                         content, @"\[ForeignKey\(typeof\(([^)]+)\)\)\]"))
            {
                var target = match.Groups[1].Value.Trim().Split('.').Last();
                if (dependencies.ContainsKey(target))
                    dependencies[tableName].Add(target);
            }
        }

        var inDegree = dependencies.ToDictionary(pair => pair.Key, pair => pair.Value.Count, StringComparer.OrdinalIgnoreCase);
        var dependents = entityData.Keys.ToDictionary(name => name, _ => new List<string>(), StringComparer.OrdinalIgnoreCase);
        foreach (var (table, refs) in dependencies)
            foreach (var reference in refs)
                dependents[reference].Add(table);

        var queue = new Queue<string>(inDegree.Where(pair => pair.Value == 0).Select(pair => pair.Key));
        var ordered = new List<DvlSqlCreateTableExpression>();
        while (queue.TryDequeue(out var tableName))
        {
            ordered.Add(ParseEntityClassToTableExpression(tableName, entityData[tableName]));
            foreach (var dependent in dependents[tableName])
                if (--inDegree[dependent] == 0)
                    queue.Enqueue(dependent);
        }

        if (ordered.Count != entityData.Count)
            throw new InvalidOperationException("Circular dependency detected in entity foreign keys.");
        return ordered;
    }

    private static DvlSqlCreateTableExpression ParseEntityClassToTableExpression(string tableName, string fileContent)
    {
        var className = System.Text.RegularExpressions.Regex.Match(fileContent, @"\bclass\s+(\w+)").Groups[1].Value;
        var columns = new List<DvlSqlCreateColumnExpression>();
        var baseType = System.Text.RegularExpressions.Regex.Match(fileContent,
            @"class\s+\w+\s*:\s*(?:[\w.]+\.)?DvlSqlEntityBase\s*<\s*([^>]+)\s*>");
        if (baseType.Success)
        {
            var keyType = baseType.Groups[1].Value.Trim();
            if (!TryMapClrTypeToSqlType(keyType, out var keySqlType))
                throw new InvalidOperationException($"Unsupported entity key type '{keyType}' in '{className}'.");
            columns.Add(new DvlSqlCreateColumnExpression("Id", "Id")
            {
                Type = keySqlType,
                IsNull = false,
                PrimaryKeyExpression = new DvlSqlPrimaryKeyExpression($"PK_{tableName}", "Id")
            });
        }

        string? pendingForeignKey = null;
        foreach (var sourceLine in fileContent.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None))
        {
            var line = sourceLine.Trim();
            var foreignKeyMatch = System.Text.RegularExpressions.Regex.Match(line, @"\[ForeignKey\(typeof\(([^)]+)\)\)\]");
            if (foreignKeyMatch.Success)
                pendingForeignKey = foreignKeyMatch.Groups[1].Value.Trim().Split('.').Last();

            var property = System.Text.RegularExpressions.Regex.Match(line,
                @"public\s+([\w?.\[\]]+)\s+(\w+)\s*\{\s*get;\s*set;\s*\}");
            if (!property.Success)
                continue;

            var clrType = property.Groups[1].Value;
            var propertyName = property.Groups[2].Value;
            if (!TryMapClrTypeToSqlType(clrType, out var sqlType))
            {
                pendingForeignKey = null;
                continue;
            }

            var existing = columns.FirstOrDefault(column => string.Equals(column.Name, propertyName, StringComparison.OrdinalIgnoreCase));
            if (existing is not null)
            {
                existing.Type = sqlType;
                existing.IsNull = clrType.EndsWith("?", StringComparison.Ordinal);
                pendingForeignKey = null;
                continue;
            }

            var column = new DvlSqlCreateColumnExpression(propertyName, propertyName)
            {
                Type = sqlType,
                IsNull = clrType.EndsWith("?", StringComparison.Ordinal)
            };
            if (pendingForeignKey is not null)
                column.ForeignKeyExpression = new DvlSqlForeignKeyExpression(
                    $"FK_{tableName}_{propertyName}_{pendingForeignKey}", className, propertyName,
                    pendingForeignKey, propertyName, "Id");
            columns.Add(column);
            pendingForeignKey = null;
        }

        var table = new DvlSqlCreateTableExpression(tableName, className);
        table.ColumnExpressions.AddRange(columns);
        return table;
    }

    private static bool TryMapClrTypeToSqlType(string clrType, out SqlDbType sqlType)
    {
        var baseType = clrType.Trim().TrimEnd('?').Split('.').Last();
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

    private static string GenerateEntityClass(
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

        if (pkColumn is not null)
        {
            var altName = ToPascalCase(pkColumn.Name);
            sb.AppendLine($"    // Id ({pkClrType}) is inherited from {options.EntityBaseTypeName}<{pkClrType}>");
            if (!string.Equals(altName, "Id", StringComparison.Ordinal))
                sb.AppendLine($"    // public {pkClrType} {altName} {{ get; set; }}");
            sb.AppendLine();
        }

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
        return sb.ToString();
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