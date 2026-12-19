using System;
using System.Data;
using System.Globalization;
using System.Text;
using DvlSql.Expressions;

namespace DvlSql.Orm.Tools.SqlServer;

/// <summary>Generates DvlSql source code for creating tables and their columns.</summary>
public static class DvlSqlTableCreationCodeGenerator
{
    private static readonly HashSet<string> Keywords = new(StringComparer.Ordinal)
    {
        "abstract", "as", "base", "bool", "break", "byte", "case", "catch", "char", "checked",
        "class", "const", "continue", "decimal", "default", "delegate", "do", "double", "else",
        "enum", "event", "explicit", "extern", "false", "finally", "fixed", "float", "for",
        "foreach", "goto", "if", "implicit", "in", "int", "interface", "internal", "is", "lock",
        "long", "namespace", "new", "null", "object", "operator", "out", "override", "params",
        "private", "protected", "public", "readonly", "ref", "return", "sbyte", "sealed", "short",
        "sizeof", "stackalloc", "static", "string", "struct", "switch", "this", "throw", "true",
        "try", "typeof", "uint", "ulong", "unchecked", "unsafe", "ushort", "using", "virtual",
        "void", "volatile", "while"
    };

    /// <summary>
    /// Generates code that creates tables in the supplied order. DvlSql's fluent API uses
    /// the connection's default schema because its table-creation builder has no schema argument.
    /// </summary>
    /// <param name="tables">Table expressions to create, in execution order.</param>
    /// <param name="entitiesNamespace">Namespace containing the entity classes referenced by nameof.</param>
    public static string Generate(
        List<DvlSqlCreateTableExpression> tables,
        string? entitiesNamespace = "DvlSql.Orm.Tools.SqlServer.Entities")
    {
        ArgumentNullException.ThrowIfNull(tables);

        var entityNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var usedEntityNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var table in tables)
        {
            var entityName = GetEntityName(table);
            if (!entityNames.TryAdd(table.Name, entityName))
                throw new ArgumentException($"Duplicate table name '{table.Name}'.", nameof(tables));
            if (!usedEntityNames.Add(entityName))
                throw new ArgumentException($"Multiple tables map to entity name '{entityName}'.", nameof(tables));
        }

        var source = new StringBuilder();
        source.AppendLine("using System;");
        source.AppendLine("using System.Collections.Generic;");
        source.AppendLine("using System.Data;");
        source.AppendLine("using System.Threading;");
        source.AppendLine("using System.Threading.Tasks;");
        source.AppendLine("using DvlSql;");
        source.AppendLine("using DvlSql.Expressions;");
        if (!string.IsNullOrWhiteSpace(entitiesNamespace))
            source.AppendLine($"using {entitiesNamespace};");
        source.AppendLine();
        source.AppendLine("public static class GeneratedTableCreation");
        source.AppendLine("{");

        if (tables.Count == 0)
        {
            source.AppendLine("    public static Task CreateTablesAsync(");
            source.AppendLine("        ITableBuilder dvlSql,");
            source.AppendLine("        CancellationToken cancellationToken = default)");
            source.AppendLine("    {");
            source.AppendLine("        ArgumentNullException.ThrowIfNull(dvlSql);");
            source.AppendLine("        return Task.CompletedTask;");
            source.AppendLine("    }");
            source.AppendLine();
            AppendCreateTableExpressionsMethod(source, tables, entityNames);
            source.AppendLine("}");
            return source.ToString();
        }

        source.AppendLine("    public static async Task CreateTablesAsync(");
        source.AppendLine("        IDvlSql dvlSql,");
        source.AppendLine("        CancellationToken cancellationToken = default)");
        source.AppendLine("    {");
        source.AppendLine("        ArgumentNullException.ThrowIfNull(dvlSql);");
        source.AppendLine("        var transaction = await dvlSql.BeginTransactionAsync(cancellationToken);");
        source.AppendLine("        try");
        source.AppendLine("        {");

        foreach (var table in tables)
        {
            if (table.ColumnExpressions.Count == 0)
                throw new ArgumentException($"Table '{table.Name}' has no columns.", nameof(tables));

            var entityName = entityNames[table.Name];
            source.AppendLine($"            await transaction.CreateTable(nameof({EscapeIdentifier(entityName)}), {ToStringLiteral(table.Name)})");

            foreach (var column in table.ColumnExpressions)
                AppendColumn(source, column, entityName);

            source.AppendLine("                .ExecuteAsync(cancellationToken: cancellationToken);");
            source.AppendLine();
        }

        source.AppendLine("            await transaction.CommitAsync(cancellationToken);");
        source.AppendLine("        }");
        source.AppendLine("        catch");
        source.AppendLine("        {");
        source.AppendLine("            await transaction.RollbackAsync(cancellationToken);");
        source.AppendLine("            throw;");
        source.AppendLine("        }");
        source.AppendLine("    }");
        source.AppendLine();
        AppendCreateTableExpressionsMethod(source, tables, entityNames);
        source.AppendLine("}");
        return source.ToString();
    }

    private static void AppendCreateTableExpressionsMethod(
        StringBuilder source,
        List<DvlSqlCreateTableExpression> tables,
        Dictionary<string, string> entityNames)
    {
        source.AppendLine("    public static List<DvlSqlCreateTableExpression> GetCreateTableExpressions()");
        source.AppendLine("    {");
        source.AppendLine("        var tables = new List<DvlSqlCreateTableExpression>();");

        for (var tableIndex = 0; tableIndex < tables.Count; tableIndex++)
        {
            var table = tables[tableIndex];
            var entityName = entityNames[table.Name];
            var entityIdentifier = EscapeIdentifier(entityName);
            var tableVariable = $"table{tableIndex}";
            source.AppendLine(
                $"        var {tableVariable} = new DvlSqlCreateTableExpression({ToStringLiteral(table.Name)}, nameof({entityIdentifier}), {ToNullableStringLiteral(table.SchemaName)});");

            for (var columnIndex = 0; columnIndex < table.ColumnExpressions.Count; columnIndex++)
            {
                var column = table.ColumnExpressions[columnIndex];
                var memberName = string.IsNullOrWhiteSpace(column.AssociatedName)
                    ? ToPascalCase(column.Name)
                    : column.AssociatedName;
                var memberIdentifier = EscapeIdentifier(memberName);
                var columnVariable = $"column{tableIndex}_{columnIndex}";

                source.AppendLine(
                    $"        var {columnVariable} = new DvlSqlCreateColumnExpression({ToStringLiteral(column.Name)}, nameof({entityIdentifier}.{memberIdentifier}))");
                source.AppendLine("        {");
                source.AppendLine($"            Type = {(column.Type.HasValue ? $"SqlDbType.{column.Type.Value}" : "null")},");
                source.AppendLine($"            Size = {FormatNullable(column.Size)},");
                source.AppendLine($"            Precision = {FormatNullable(column.Precision)},");
                source.AppendLine($"            Scale = {FormatNullable(column.Scale)},");
                source.AppendLine($"            IsNull = {column.IsNull.ToString().ToLowerInvariant()}");
                source.AppendLine("        };");

                if (column.PrimaryKeyExpression is not null)
                {
                    var primaryKey = column.PrimaryKeyExpression;
                    source.AppendLine(
                        $"        {columnVariable}.PrimaryKeyExpression = new DvlSqlPrimaryKeyExpression({ToStringLiteral(primaryKey.Name)}, {ToStringLiteral(primaryKey.ColumnName)});");
                }

                if (column.DefaultExpression is not null)
                {
                    var defaultExpression = column.DefaultExpression;
                    source.AppendLine(
                        $"        {columnVariable}.DefaultExpression = new DvlSqlDefaultExpression({ToStringLiteral(defaultExpression.Name)}, {ToStringLiteral(defaultExpression.Value)}, {ToStringLiteral(defaultExpression.ColumnName)});");
                }

                if (column.ForeignKeyExpression is not null)
                {
                    var foreignKey = column.ForeignKeyExpression;
                    var associatedColumnName = string.IsNullOrWhiteSpace(foreignKey.AssociatedColumnName)
                        ? memberIdentifier
                        : EscapeIdentifier(foreignKey.AssociatedColumnName);
                    source.AppendLine(
                        $"        {columnVariable}.ForeignKeyExpression = new DvlSqlForeignKeyExpression({ToStringLiteral(foreignKey.Name)}, nameof({entityIdentifier}), {ToStringLiteral(foreignKey.ColumnName)}, {ToStringLiteral(foreignKey.ReferenceTableName)}, nameof({entityIdentifier}.{associatedColumnName}), {ToStringLiteral(foreignKey.ReferenceColumnName)});");
                }

                if (column.UniqueExpression is not null)
                {
                    var unique = column.UniqueExpression;
                    source.AppendLine(
                        $"        {columnVariable}.UniqueExpression = new DvlSqlUniqueExpression({ToStringLiteral(unique.Name)}, {ToStringLiteral(unique.ColumnName)});");
                }

                if (column.IndexExpression is not null)
                {
                    var index = column.IndexExpression;
                    source.AppendLine(
                        $"        {columnVariable}.IndexExpression = new DvlSqlIndexExpression({ToStringLiteral(index.Name)}, {ToStringLiteral(index.TableName)}, {ToStringLiteral(index.ColumnName)}, {index.IsUnique.ToString().ToLowerInvariant()});");
                }

                source.AppendLine($"        {tableVariable}.ColumnExpressions.Add({columnVariable});");
            }

            source.AppendLine($"        tables.Add({tableVariable});");
        }

        source.AppendLine("        return tables;");
        source.AppendLine("    }");
    }

    private static void AppendColumn(
        StringBuilder source,
        DvlSqlCreateColumnExpression column,
        string entityName)
    {
        var memberName = string.IsNullOrWhiteSpace(column.AssociatedName)
            ? ToPascalCase(column.Name)
            : column.AssociatedName;

        source.AppendLine(
            $"            .WithColumn(nameof({EscapeIdentifier(entityName)}.{EscapeIdentifier(memberName)}), {ToStringLiteral(column.Name)})");

        if (column.Type.HasValue)
        {
            source.AppendLine(
                $"            .AsType(SqlDbType.{column.Type.Value}, {FormatNullable(column.Size)}, {FormatNullable(column.Precision)}, {FormatNullable(column.Scale)})");
        }

        source.AppendLine(column.IsNull ? "            .AsNull()" : "            .AsNotNull()");

        if (column.PrimaryKeyExpression is not null)
            source.AppendLine($"            .AsPrimaryKey({ToStringLiteral(column.PrimaryKeyExpression.Name)})");

        if (column.DefaultExpression is not null)
            source.AppendLine(
                $"            .AsDefault({ToStringLiteral(column.DefaultExpression.Name)}, {ToStringLiteral(column.DefaultExpression.Value)})");

        if (column.ForeignKeyExpression is not null)
        {
            var foreignKey = column.ForeignKeyExpression;
            source.AppendLine(
                $"            .AsForeignKey({ToStringLiteral(foreignKey.Name)}, nameof({EscapeIdentifier(entityName)}), {ToStringLiteral(foreignKey.ReferenceTableName)}, nameof({EscapeIdentifier(entityName)}.{EscapeIdentifier(memberName)}), {ToStringLiteral(foreignKey.ReferenceColumnName)})");
        }

        if (column.UniqueExpression is not null)
            source.AppendLine($"            .AsUnique({ToStringLiteral(column.UniqueExpression.Name)})");

        if (column.IndexExpression is not null)
        {
            if (column.IndexExpression.IsUnique)
                source.AppendLine($"            .AsUnique({ToStringLiteral(column.IndexExpression.Name)})");
            else
                source.AppendLine($"            .HasIndex({ToStringLiteral(column.IndexExpression.Name)})");
        }
    }

    private static string GetEntityName(DvlSqlCreateTableExpression table)
    {
        var name = string.IsNullOrWhiteSpace(table.AssociatedName)
            ? Singularize(ToPascalCase(table.Name))
            : table.AssociatedName;

        ValidateIdentifier(name, $"Entity name for table '{table.Name}'");
        return name;
    }

    private static void ValidateIdentifier(string identifier, string description)
    {
        if (identifier.Length == 0 || !(char.IsLetter(identifier[0]) || identifier[0] == '_') ||
            identifier.Skip(1).Any(c => !(char.IsLetterOrDigit(c) || c == '_')))
        {
            throw new ArgumentException($"{description} '{identifier}' is not a valid C# identifier.");
        }
    }

    private static string EscapeIdentifier(string identifier)
    {
        ValidateIdentifier(identifier, "Identifier");
        return Keywords.Contains(identifier) ? $"@{identifier}" : identifier;
    }

    private static string ToStringLiteral(string value)
    {
        var literal = new StringBuilder(value.Length + 2).Append('"');
        foreach (var character in value)
        {
            literal.Append(character switch
            {
                '\\' => "\\\\",
                '"' => "\\\"",
                '\0' => "\\0",
                '\a' => "\\a",
                '\b' => "\\b",
                '\f' => "\\f",
                '\n' => "\\n",
                '\r' => "\\r",
                '\t' => "\\t",
                '\v' => "\\v",
                _ when char.IsControl(character) => $"\\u{(int)character:x4}",
                _ => character.ToString()
            });
        }

        return literal.Append('"').ToString();
    }

    private static string ToNullableStringLiteral(string? value) =>
        value is null ? "null" : ToStringLiteral(value);

    private static string FormatNullable<T>(T? value) where T : struct, IFormattable =>
        value?.ToString(null, CultureInfo.InvariantCulture) ?? "null";

    private static string ToPascalCase(string name)
    {
        var parts = name.Split(new[] { '_', '-', ' ' }, StringSplitOptions.RemoveEmptyEntries);
        var result = new StringBuilder();
        foreach (var part in parts)
            result.Append(char.ToUpperInvariant(part[0])).Append(part.Length > 1 ? part[1..] : string.Empty);
        return result.ToString();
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
}