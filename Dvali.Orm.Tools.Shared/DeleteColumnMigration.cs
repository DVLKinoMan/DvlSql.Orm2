using System.Text;
using DvlSql;
using DvlSql.Expressions;
using DvlSql.Extensions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Dvali.Orm.Tools.Shared;

internal static class DeleteColumnMigration
{
    internal sealed record FileChange(string Path, byte[] Original, Encoding Encoding, string Content);
    internal sealed record Plan(string EntityName, string PropertyName, string QualifiedEntityName,
        List<FileChange> Changes, DvlSqlCreateTableExpression PreviousTable, DvlSqlCreateColumnExpression PreviousColumn);

    public static Plan Prepare(string projectDirectory, string entitiesDirectory, string entityName, string propertyName,
        List<DvlSqlCreateTableExpression> previousTables, List<DvlSqlCreateTableExpression> currentTables)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(entityName);
        ArgumentException.ThrowIfNullOrWhiteSpace(propertyName);
        var files = Directory.GetFiles(projectDirectory, "*.cs", SearchOption.AllDirectories)
            .Where(path => !path.Split(Path.DirectorySeparatorChar).Any(part => part.Equals("bin", StringComparison.OrdinalIgnoreCase) || part.Equals("obj", StringComparison.OrdinalIgnoreCase)))
            .ToArray();
        var classes = files.SelectMany(path => CSharpSyntaxTree.ParseText(File.ReadAllText(path)).GetRoot()
                .DescendantNodes().OfType<ClassDeclarationSyntax>().Select(declaration => (Path: path, Declaration: declaration)))
            .Where(item => item.Declaration.Identifier.ValueText == entityName &&
                item.Declaration.BaseList?.Types.Any(type => type.Type.ToString().Split('.').Last().StartsWith("DvlSqlEntityBase", StringComparison.Ordinal)) == true)
            .ToArray();
        if (classes.Length != 1)
            throw new InvalidOperationException($"Expected exactly one entity class named '{entityName}', found {classes.Length}.");
        var (entityPath, entityClass) = classes[0];
        if (Path.GetRelativePath(entitiesDirectory, entityPath).Split(Path.DirectorySeparatorChar).First() == ".." ||
            Path.GetFileNameWithoutExtension(entityPath) != entityName)
            throw new InvalidOperationException($"Entity '{entityName}' must be in the entities directory and in a file named '{entityName}.cs'.");

        var properties = entityClass.Members.OfType<PropertyDeclarationSyntax>().Where(property => property.Identifier.ValueText == propertyName).ToArray();
        if (properties.Length != 1)
            throw new InvalidOperationException($"Expected exactly one declared property '{entityName}.{propertyName}', found {properties.Length}.");
        var currentTable = currentTables.SingleOrDefault(table => table.AssociatedName == entityName)
            ?? throw new InvalidOperationException($"Entity '{entityName}' was not found in the current database model.");
        var currentColumn = currentTable.ColumnExpressions.SingleOrDefault(column => (column.AssociatedName ?? column.Name) == propertyName)
            ?? throw new InvalidOperationException($"Property '{entityName}.{propertyName}' is not a mapped column.");
        var previousTable = previousTables.SingleOrDefault(table => table.AssociatedName == entityName)
            ?? throw new InvalidOperationException($"Entity '{entityName}' was not found in the database model snapshot.");
        var previousColumn = previousTable.ColumnExpressions.SingleOrDefault(column => (column.AssociatedName ?? column.Name) == propertyName)
            ?? throw new InvalidOperationException($"Property '{entityName}.{propertyName}' was not found in the database model snapshot.");
        if (previousColumn.PrimaryKeyExpression is not null)
            throw new InvalidOperationException("Deleting a primary key column is not supported.");
        if (previousColumn.IndexExpression is not null)
            throw new InvalidOperationException("Deleting an indexed column is not supported; remove the index in a separate migration first.");
        if (previousTables.SelectMany(table => table.ColumnExpressions).Any(column => column.ForeignKeyExpression is { } fk &&
            fk.ReferenceTableName == previousTable.Name && fk.ReferenceColumnName == previousColumn.Name))
            throw new InvalidOperationException("The column is referenced by a foreign key; remove the foreign key in a separate migration first.");
        if (previousTables.GenerateMigrationExpressions(currentTables).Any())
            throw new InvalidOperationException("The entity model has pending changes. Generate a migration for them before deleting a column.");

        var namespaceName = string.Join(".", entityClass.Ancestors().OfType<BaseNamespaceDeclarationSyntax>().Reverse().Select(node => node.Name.ToString()));
        var qualifiedName = string.IsNullOrEmpty(namespaceName) ? entityName : $"{namespaceName}.{entityName}";
        var changes = new List<FileChange>();
        var entityFile = ReadFile(entityPath);
        var root = CSharpSyntaxTree.ParseText(entityFile.Content).GetRoot();
        var propertyNode = root.DescendantNodes().OfType<ClassDeclarationSyntax>()
            .Single(node => node.Span == entityClass.Span).Members.OfType<PropertyDeclarationSyntax>()
            .Single(node => node.Identifier.ValueText == propertyName);
        var entityRoot = root.RemoveNode(propertyNode, SyntaxRemoveOptions.KeepExteriorTrivia)!;
        changes.Add(entityFile with { Content = RewriteNameofs(entityRoot, entityName, propertyName, qualifiedName, migrationsOnly: true) });

        foreach (var path in files.Where(path => path != entityPath && Path.GetFileName(path) != "DatabaseModelSnapshot.cs"))
        {
            var file = ReadFile(path);
            var migrationRoot = CSharpSyntaxTree.ParseText(file.Content).GetRoot();
            if (!migrationRoot.DescendantNodes().OfType<ClassDeclarationSyntax>().Any(node => node.Identifier.ValueText.StartsWith("Migration_", StringComparison.Ordinal)))
                continue;
            var rewritten = RewriteNameofs(migrationRoot, entityName, propertyName, qualifiedName, migrationsOnly: true);
            if (rewritten != file.Content)
                changes.Add(file with { Content = rewritten });
        }
        currentTable.ColumnExpressions.Remove(currentColumn);
        return new Plan(entityName, propertyName, qualifiedName, changes, previousTable, previousColumn);
    }

    public static string GenerateBody(Plan plan, List<DvlSqlCreateTableExpression> previousTables,
        List<DvlSqlCreateTableExpression> currentTables, ICodeBuilder builder)
    {
        var column = plan.PreviousColumn;
        foreach (var constraint in new[] { column.ForeignKeyExpression?.Name, column.DefaultExpression?.Name, column.UniqueExpression?.Name }.Where(name => name is not null).Distinct())
            new DvlSqlAlterTableExpression(plan.PreviousTable.Name, plan.PreviousTable.AssociatedName)
                { DropConstraintExpression = new DvlSqlDropConstraintExpression(constraint!) }.Visit(builder);
        var body = previousTables.GetMigrationCode(currentTables, builder);
        return RewriteNameofs(CSharpSyntaxTree.ParseText(body).GetRoot(), plan.EntityName, plan.PropertyName, plan.QualifiedEntityName);
    }

    public static void Apply(Plan plan, string migrationPath, string migrationSource, string snapshotPath, string snapshotSource)
    {
        if (File.Exists(migrationPath))
            throw new IOException($"Migration file already exists: {migrationPath}");
        var snapshot = ReadFile(snapshotPath);
        var changes = plan.Changes.Append(snapshot with { Content = snapshotSource }).ToArray();
        foreach (var change in changes)
            if (!File.ReadAllBytes(change.Path).SequenceEqual(change.Original))
                throw new IOException($"File changed while preparing migration: {change.Path}");
        var written = new List<FileChange>();
        var migrationCreated = false;
        try
        {
            using (var stream = new FileStream(migrationPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            using (var writer = new StreamWriter(stream, new UTF8Encoding(false)))
            {
                migrationCreated = true;
                writer.Write(migrationSource);
            }
            foreach (var change in changes)
            {
                written.Add(change);
                File.WriteAllText(change.Path, change.Content, change.Encoding);
            }
        }
        catch (Exception error)
        {
            var errors = new List<Exception> { error };
            foreach (var change in written.AsEnumerable().Reverse())
                try { File.WriteAllBytes(change.Path, change.Original); } catch (Exception rollbackError) { errors.Add(rollbackError); }
            if (migrationCreated)
                try { File.Delete(migrationPath); } catch (Exception rollbackError) { errors.Add(rollbackError); }
            if (errors.Count > 1) throw new AggregateException("Migration creation failed and some files could not be restored.", errors);
            throw;
        }
    }

    private static FileChange ReadFile(string path)
    {
        var bytes = File.ReadAllBytes(path);
        using var stream = new MemoryStream(bytes);
        using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        var content = reader.ReadToEnd();
        var encoding = reader.CurrentEncoding;
        if (encoding.CodePage == Encoding.UTF8.CodePage)
            encoding = new UTF8Encoding(bytes.AsSpan().StartsWith(Encoding.UTF8.GetPreamble()));
        return new FileChange(path, bytes, encoding, content);
    }

    internal static string RewriteNameofs(SyntaxNode root, string entityName, string propertyName, string qualifiedEntityName, bool migrationsOnly = false)
    {
        var aliases = root.DescendantNodes().OfType<UsingDirectiveSyntax>().Where(item => item.Alias is not null && item.Name is not null)
            .GroupBy(item => item.Alias!.Name.Identifier.ValueText)
            .ToDictionary(group => group.Key, group => group.Select(item => item.Name!.ToString().Replace("global::", "")).Distinct().ToArray());
        var matches = root.DescendantNodes().OfType<InvocationExpressionSyntax>().Where(node =>
        {
            if (migrationsOnly && !node.Ancestors().OfType<ClassDeclarationSyntax>().Any(type => type.Identifier.ValueText.StartsWith("Migration_", StringComparison.Ordinal)))
                return false;
            if (node.Expression is not IdentifierNameSyntax name || name.Identifier.ValueText != "nameof" || node.ArgumentList.Arguments.Count != 1 ||
                node.ArgumentList.Arguments[0].Expression is not MemberAccessExpressionSyntax member || member.Name.Identifier.ValueText != propertyName)
                return false;
            var target = string.Concat(member.Expression.DescendantTokens().Select(token => token.Text)).Replace("global::", "").Replace("@", "");
            var parts = target.Split('.');
            if (aliases.TryGetValue(parts[0], out var values))
            {
                if (values.Length != 1) throw new InvalidOperationException($"Ambiguous using alias '{parts[0]}' in migration source.");
                target = values[0] + (parts.Length > 1 ? "." + string.Join(".", parts.Skip(1)) : "");
            }
            return target == entityName || target == qualifiedEntityName;
        }).ToArray();
        return root.ReplaceNodes(matches, (node, _) => SyntaxFactory.LiteralExpression(SyntaxKind.StringLiteralExpression,
            SyntaxFactory.Literal(propertyName)).WithTriviaFrom(node)).ToFullString();
    }
}
