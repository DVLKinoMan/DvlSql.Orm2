using System.Data;
using System.Globalization;
using System.Text;
using DvlSql.Expressions;

namespace Dvali.Orm.CodeGen;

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

    public static string Generate(List<DvlSqlCreateTableExpression> tables, string? entitiesNamespace = null)
    {
        ArgumentNullException.ThrowIfNull(tables);
        var entityNames = tables.ToDictionary(table => table.Name, GetEntityName, StringComparer.OrdinalIgnoreCase);
        if (entityNames.Values.Distinct(StringComparer.OrdinalIgnoreCase).Count() != entityNames.Count)
            throw new ArgumentException("Multiple tables map to the same entity name.", nameof(tables));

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
        source.AppendLine("public static class DatabaseModelSnapshot");
        source.AppendLine("{");
        source.AppendLine("    public static async Task CreateTablesAsync(IDvlSql dvlSql, CancellationToken cancellationToken = default)");
        source.AppendLine("    {");
        source.AppendLine("        ArgumentNullException.ThrowIfNull(dvlSql);");
        if (tables.Count > 0)
        {
            source.AppendLine("        var transaction = await dvlSql.BeginTransactionAsync(cancellationToken);");
            source.AppendLine("        try");
            source.AppendLine("        {");
            foreach (var table in tables)
            {
                if (table.ColumnExpressions.Count == 0)
                    throw new ArgumentException($"Table '{table.Name}' has no columns.", nameof(tables));
                var entityName = EscapeIdentifier(entityNames[table.Name]);
                source.AppendLine($"            await transaction.CreateTable(nameof({entityName}), {Literal(table.Name)})");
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
        }
        source.AppendLine("    }");
        source.AppendLine();
        AppendExpressions(source, tables, entityNames);
        source.AppendLine("}");
        return source.ToString();
    }

    private static void AppendExpressions(StringBuilder source, List<DvlSqlCreateTableExpression> tables,
        Dictionary<string, string> entityNames)
    {
        source.AppendLine("    public static List<DvlSqlCreateTableExpression> GetCreateTableExpressions()");
        source.AppendLine("    {");
        source.AppendLine("        var tables = new List<DvlSqlCreateTableExpression>();");
        for (var tableIndex = 0; tableIndex < tables.Count; tableIndex++)
        {
            var table = tables[tableIndex];
            var entity = EscapeIdentifier(entityNames[table.Name]);
            var tableVar = $"table{tableIndex}";
            source.AppendLine($"        var {tableVar} = new DvlSqlCreateTableExpression({Literal(table.Name)}, nameof({entity}), {NullableLiteral(table.SchemaName)});");
            for (var columnIndex = 0; columnIndex < table.ColumnExpressions.Count; columnIndex++)
            {
                var column = table.ColumnExpressions[columnIndex];
                var memberName = string.IsNullOrWhiteSpace(column.AssociatedName) ? ToPascalCase(column.Name) : column.AssociatedName;
                var member = EscapeIdentifier(memberName);
                var columnVar = $"column{tableIndex}_{columnIndex}";
                source.AppendLine($"        var {columnVar} = new DvlSqlCreateColumnExpression({Literal(column.Name)}, nameof({entity}.{member}))");
                source.AppendLine("        {");
                source.AppendLine($"            Type = {(column.Type.HasValue ? $"SqlDbType.{column.Type.Value}" : "null")},");
                source.AppendLine($"            Size = {FormatNullable(column.Size)},");
                source.AppendLine($"            Precision = {FormatNullable(column.Precision)},");
                source.AppendLine($"            Scale = {FormatNullable(column.Scale)},");
                source.AppendLine($"            IsNull = {column.IsNull.ToString().ToLowerInvariant()}");
                source.AppendLine("        };");
                if (column.PrimaryKeyExpression is { } pk)
                    source.AppendLine($"        {columnVar}.PrimaryKeyExpression = new DvlSqlPrimaryKeyExpression({Literal(pk.Name)}, {Literal(pk.ColumnName)});");
                if (column.DefaultExpression is { } defaultExpression)
                    source.AppendLine($"        {columnVar}.DefaultExpression = new DvlSqlDefaultExpression({Literal(defaultExpression.Name)}, {Literal(defaultExpression.Value)}, {Literal(defaultExpression.ColumnName)});");
                if (column.ForeignKeyExpression is { } fk)
                    source.AppendLine($"        {columnVar}.ForeignKeyExpression = new DvlSqlForeignKeyExpression({Literal(fk.Name)}, nameof({entity}), {Literal(fk.ColumnName)}, {Literal(fk.ReferenceTableName)}, nameof({entity}.{member}), {Literal(fk.ReferenceColumnName)});");
                if (column.UniqueExpression is { } unique)
                    source.AppendLine($"        {columnVar}.UniqueExpression = new DvlSqlUniqueExpression({Literal(unique.Name)}, {Literal(unique.ColumnName)});");
                if (column.IndexExpression is { } index)
                    source.AppendLine($"        {columnVar}.IndexExpression = new DvlSqlIndexExpression({Literal(index.Name)}, {Literal(index.TableName)}, {Literal(index.ColumnName)}, {index.IsUnique.ToString().ToLowerInvariant()});");
                source.AppendLine($"        {tableVar}.ColumnExpressions.Add({columnVar});");
            }
            source.AppendLine($"        tables.Add({tableVar});");
        }
        source.AppendLine("        return tables;");
        source.AppendLine("    }");
    }

    private static void AppendColumn(StringBuilder source, DvlSqlCreateColumnExpression column, string entityName)
    {
        var member = EscapeIdentifier(string.IsNullOrWhiteSpace(column.AssociatedName) ? ToPascalCase(column.Name) : column.AssociatedName);
        source.AppendLine($"                .WithColumn(nameof({entityName}.{member}), {Literal(column.Name)})");
        if (column.Type.HasValue)
            source.AppendLine($"                .AsType(SqlDbType.{column.Type.Value}, {FormatNullable(column.Size)}, {FormatNullable(column.Precision)}, {FormatNullable(column.Scale)})");
        source.AppendLine(column.IsNull ? "                .AsNull()" : "                .AsNotNull()");
        if (column.PrimaryKeyExpression is { } pk)
            source.AppendLine($"                .AsPrimaryKey({Literal(pk.Name)})");
        if (column.DefaultExpression is { } defaultExpression)
            source.AppendLine($"                .AsDefault({Literal(defaultExpression.Name)}, {Literal(defaultExpression.Value)})");
        if (column.ForeignKeyExpression is { } fk)
            source.AppendLine($"                .AsForeignKey({Literal(fk.Name)}, nameof({entityName}), {Literal(fk.ReferenceTableName)}, nameof({entityName}.{member}), {Literal(fk.ReferenceColumnName)})");
        if (column.UniqueExpression is { } unique)
            source.AppendLine($"                .AsUnique({Literal(unique.Name)})");
        if (column.IndexExpression is { } index)
            source.AppendLine(index.IsUnique
                ? $"                .HasUniqueIndex({Literal(index.Name)})"
                : $"                .HasIndex({Literal(index.Name)})");
    }

    private static string GetEntityName(DvlSqlCreateTableExpression table)
    {
        var name = string.IsNullOrWhiteSpace(table.AssociatedName) ? Singularize(ToPascalCase(table.Name)) : table.AssociatedName;
        ValidateIdentifier(name);
        return name;
    }

    private static void ValidateIdentifier(string value)
    {
        if (value.Length == 0 || !(char.IsLetter(value[0]) || value[0] == '_') ||
            value.Skip(1).Any(character => !(char.IsLetterOrDigit(character) || character == '_')))
            throw new ArgumentException($"'{value}' is not a valid C# identifier.");
    }

    private static string EscapeIdentifier(string value)
    {
        ValidateIdentifier(value);
        return Keywords.Contains(value) ? $"@{value}" : value;
    }

    private static string Literal(string value)
    {
        var builder = new StringBuilder(value.Length + 2).Append('"');
        foreach (var character in value)
            builder.Append(character switch
            {
                '\\' => "\\\\", '"' => "\\\"", '\0' => "\\0", '\a' => "\\a", '\b' => "\\b",
                '\f' => "\\f", '\n' => "\\n", '\r' => "\\r", '\t' => "\\t", '\v' => "\\v",
                _ when char.IsControl(character) => $"\\u{(int)character:x4}", _ => character.ToString()
            });
        return builder.Append('"').ToString();
    }

    private static string NullableLiteral(string? value) => value is null ? "null" : Literal(value);
    private static string FormatNullable<T>(T? value) where T : struct, IFormattable => value?.ToString(null, CultureInfo.InvariantCulture) ?? "null";

    private static string ToPascalCase(string name)
    {
        var result = new StringBuilder();
        foreach (var part in name.Split(new[] { '_', '-', ' ' }, StringSplitOptions.RemoveEmptyEntries))
            result.Append(char.ToUpperInvariant(part[0])).Append(part.Length > 1 ? part[1..] : string.Empty);
        return result.ToString();
    }

    private static string Singularize(string name) => name.EndsWith("ies", StringComparison.Ordinal) ? name[..^3] + "y"
        : name.EndsWith("ses", StringComparison.Ordinal) || name.EndsWith("xes", StringComparison.Ordinal) ? name[..^2]
        : name.EndsWith("s", StringComparison.Ordinal) && !name.EndsWith("ss", StringComparison.Ordinal) ? name[..^1]
        : name;
}
