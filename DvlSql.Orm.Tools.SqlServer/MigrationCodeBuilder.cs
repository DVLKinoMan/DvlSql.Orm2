using System.Globalization;
using System.Text;
using DvlSql;
using DvlSql.Expressions;
using DvlSql.SqlServer;

namespace DvlSql.Orm.Tools.SqlServer;

internal sealed class MigrationCodeBuilder(string variableName = "_sql") : ICodeBuilder
{
    private readonly StringBuilder _source = new();
    private readonly string _variableName = variableName;

    public void Visit(DvlSqlAlterTableExpression expression)
    {
        if (expression.DropConstraintExpression is { } dropConstraint)
            AppendExecution($"{AlterTable(expression)}.DropConstraint({Literal(dropConstraint.Name)})");

        if (expression.DropIndexExpression is { } dropIndex)
            AppendExecution($"{AlterTable(expression)}.DropIndex({Literal(dropIndex.Name)})");

        if (expression.DropColumnExpression is { } dropColumn)
            AppendExecution($"{AlterTable(expression)}.DropColumn({Literal(dropColumn.Name)})");

        if (expression.RenameColumnExpression is { } renameColumn)
            AppendExecution($"{AlterTable(expression)}.RenameColumn({Literal(renameColumn.OldColumnName)}, {Literal(renameColumn.NewColumnName)})");

        if (expression.AddColumnExpression is { } addColumn)
            AppendColumnChange(expression, addColumn, false);

        if (expression.AlterColumnExpression is { } alterColumn)
            AppendColumnChange(expression, alterColumn, true);
    }

    public void Visit(DvlSqlDropTableExpression expression) =>
        AppendExecution($"{_variableName}.DropTable({TableName(expression.AssociatedName, expression.Name)})");

    public void Visit(DvlSqlRenameTableExpression expression) =>
        AppendExecution($"{_variableName}.RenameTable({AssociatedName(expression.AssociatedName)}, {Literal(expression.OldTableName)}, {Literal(expression.NewTableName)})");

    public void Visit(DvlSqlCreateTableExpression expression)
    {
        var builder = new StringBuilder($"{_variableName}.CreateTable({TableName(expression.AssociatedName, expression.Name)})");
        foreach (var column in expression.ColumnExpressions)
            AppendColumn(builder, column);
        AppendExecution(builder.ToString());
    }

    public override string ToString() => _source.ToString();

    private void AppendColumnChange(DvlSqlAlterTableExpression table, DvlSqlColumnExpression column, bool alter)
    {
        var call = alter
            ? $"{AlterTable(table)}.AlterColumn({Literal(column.Name)})"
            : $"{AlterTable(table)}.WithColumn({Literal(column.Name)})";
        _source.Append("await ");
        AppendColumn(_source, call, column);
        _source.AppendLine("    .ExecuteAsync();");
    }

    private static void AppendColumn(StringBuilder builder, DvlSqlColumnExpression column)
    {
        builder.Append($".WithColumn({Literal(column.Name)})");
        AppendColumnMetadata(builder, column);
    }

    private static void AppendColumn(StringBuilder builder, string call, DvlSqlColumnExpression column)
    {
        builder.Append(call);
        AppendColumnMetadata(builder, column);
    }

    private static void AppendColumnMetadata(StringBuilder builder, DvlSqlColumnExpression column)
    {
        if (column.Type.HasValue)
            builder.Append($"\n    .AsType(SqlDbType.{column.Type.Value}, {FormatNullable(column.Size)}, {FormatNullable(column.Precision)}, {FormatNullable(column.Scale)})");
        builder.Append(column.IsNull ? "\n    .AsNull()" : "\n    .AsNotNull()");

        if (column.DefaultExpression is { } defaultExpression)
            builder.Append($"\n    .AsDefault({Literal(defaultExpression.Name)}, {Literal(defaultExpression.Value)})");
        if (column.PrimaryKeyExpression is { } primaryKey)
            builder.Append($"\n    .AsPrimaryKey({Literal(primaryKey.Name)})");
        if (column.ForeignKeyExpression is { } foreignKey)
            builder.Append(string.IsNullOrWhiteSpace(foreignKey.AssociatedTableName)
                ? $"\n    .AsForeignKey({Literal(foreignKey.Name)}, {Literal(foreignKey.ReferenceTableName)}, {Literal(foreignKey.ReferenceColumnName)})"
                : $"\n    .AsForeignKey({Literal(foreignKey.Name)}, nameof({foreignKey.AssociatedTableName}), {Literal(foreignKey.ReferenceTableName)}, nameof({foreignKey.AssociatedColumnName ?? column.Name}), {Literal(foreignKey.ReferenceColumnName)})");
        if (column.UniqueExpression is { } unique)
            builder.Append($"\n    .AsUnique({Literal(unique.Name)})");
        if (column.IndexExpression is { } index)
            builder.Append(index.IsUnique
                ? $"\n    .AsUnique({Literal(index.Name)})"
                : $"\n    .HasIndex({Literal(index.Name)})");
    }

    private void AppendExecution(string call) =>
        _source.Append("await ").Append(call).AppendLine(".ExecuteAsync();");

    private string AlterTable(DvlSqlAlterTableExpression expression) =>
        $"{_variableName}.AlterTable({TableName(expression.AssociatedName, expression.Name)})";

    private static string TableName(string? associatedName, string tableName) =>
        associatedName is null ? Literal(tableName) : $"nameof({associatedName}), {Literal(tableName)}";

    private static string AssociatedName(string? associatedName) =>
        associatedName is null ? "null" : $"nameof({associatedName})";

    private static string FormatNullable<T>(T? value) where T : struct, IFormattable =>
        value?.ToString(null, CultureInfo.InvariantCulture) ?? "null";

    private static string Literal(string value) =>
        "\"" + value.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", "\\r").Replace("\n", "\\n") + "\"";
}
