using System.Data;
using Dvali.Orm.Tools.Shared;
using DvlSql.Expressions;
using DvlSql.SqlServer;

namespace Dvali.Orm.SqlServer.IntegrationTests;

public class DeleteColumnMigrationTests : IDisposable
{
    private readonly string root = Path.Combine(Path.GetTempPath(), "DvaliDeleteColumnTests", Guid.NewGuid().ToString("N"));

    [Fact]
    public void RemovesPropertyAndRewritesMigrationsAndDrop()
    {
        var entities = Path.Combine(root, "Entities");
        var generated = Path.Combine(root, "Generated");
        Directory.CreateDirectory(entities);
        Directory.CreateDirectory(generated);
        var entity = Path.Combine(entities, "Person.cs");
        var oldMigration = Path.Combine(generated, "Old.cs");
        var snapshot = Path.Combine(generated, "DatabaseModelSnapshot.cs");
        File.WriteAllText(entity, "namespace Example; public class Person : DvlSqlEntityBase<int> { [Something] public int Age { get; set; } public int Other { get; set; } }");
        File.WriteAllText(oldMigration, "using P = Example.Person; public class Migration_Old { string A = nameof(Person.Age); string B = nameof(P.Age); string C = nameof(Other.Age); string D = \"nameof(Person.Age)\"; string E = nameof(global::Example . Person . Age); } public class OtherClass { string Value = nameof(Person.Age); }");
        File.WriteAllText(snapshot, "old snapshot");
        var previous = Model();
        var current = Model();
        var plan = DeleteColumnMigration.Prepare(root, entities, "Person", "Age", previous, current);
        var body = DeleteColumnMigration.GenerateBody(plan, previous, current, new DvlSqlMsCodeBuilder("_transaction"));
        var migration = Path.Combine(generated, "New.cs");
        DeleteColumnMigration.Apply(plan, migration, body, snapshot, "new snapshot");

        Assert.DoesNotContain("public int Age", File.ReadAllText(entity));
        Assert.DoesNotContain("[Something]", File.ReadAllText(entity));
        Assert.Contains("public int Other", File.ReadAllText(entity));
        var old = File.ReadAllText(oldMigration);
        Assert.Contains("string A = \"Age\"", old);
        Assert.Contains("string B = \"Age\"", old);
        Assert.Contains("nameof(Other.Age)", old);
        Assert.Contains("\"nameof(Person.Age)\"", old);
        Assert.Contains("string E = \"Age\"", old);
        Assert.Contains("string Value = nameof(Person.Age)", old);
        Assert.Contains(".DropColumn(\"Age\", \"Age\")", File.ReadAllText(migration));
        Assert.DoesNotContain("nameof(Person.Age)", File.ReadAllText(migration));
        Assert.Equal("new snapshot", File.ReadAllText(snapshot));
        Assert.DoesNotContain(current[0].ColumnExpressions, column => column.Name == "Age");
    }

    [Fact]
    public void RejectsPendingModelChangesWithoutModifyingFiles()
    {
        var entities = Path.Combine(root, "Entities");
        Directory.CreateDirectory(entities);
        var entity = Path.Combine(entities, "Person.cs");
        const string source = "public class Person : DvlSqlEntityBase<int> { public int Age { get; set; } }";
        File.WriteAllText(entity, source);
        var previous = Model();
        var current = Model();
        current[0].ColumnExpressions.Add(new DvlSqlCreateColumnExpression("Extra", "Extra") { Type = SqlDbType.Int });
        Assert.Throws<InvalidOperationException>(() => DeleteColumnMigration.Prepare(root, entities, "Person", "Age", previous, current));
        Assert.Equal(source, File.ReadAllText(entity));
    }

    [Fact]
    public void DropsForeignKeyBeforeColumnAndDoesNotOverwriteExistingMigration()
    {
        var entities = Path.Combine(root, "Entities");
        var generated = Path.Combine(root, "Generated");
        Directory.CreateDirectory(entities);
        Directory.CreateDirectory(generated);
        var entity = Path.Combine(entities, "Person.cs");
        const string source = "public class Person : DvlSqlEntityBase<int> { public int Age { get; set; } }";
        File.WriteAllText(entity, source);
        var snapshot = Path.Combine(generated, "DatabaseModelSnapshot.cs");
        File.WriteAllText(snapshot, "snapshot");
        var existingMigration = Path.Combine(generated, "New.cs");
        File.WriteAllText(existingMigration, "existing");
        var previous = Model();
        var current = Model();
        foreach (var model in new[] { previous, current })
            model[0].ColumnExpressions[0].ForeignKeyExpression = new DvlSqlForeignKeyExpression("FK_Person_Age", "Person", "Age", "Other", "Age", "Id");
        var plan = DeleteColumnMigration.Prepare(root, entities, "Person", "Age", previous, current);
        var body = DeleteColumnMigration.GenerateBody(plan, previous, current, new DvlSqlMsCodeBuilder("_transaction"));
        Assert.Contains(".DropConstraint(\"FK_Person_Age\", \"FK_Person_Age\")", body);
        Assert.True(body.IndexOf(".DropConstraint(", StringComparison.Ordinal) < body.IndexOf(".DropColumn(", StringComparison.Ordinal));
        Assert.Throws<IOException>(() => DeleteColumnMigration.Apply(plan, existingMigration, body, snapshot, "new snapshot"));
        Assert.Equal(source, File.ReadAllText(entity));
        Assert.Equal("snapshot", File.ReadAllText(snapshot));
        Assert.Equal("existing", File.ReadAllText(existingMigration));
    }

    private static List<DvlSqlCreateTableExpression> Model()
    {
        var table = new DvlSqlCreateTableExpression("Person", "Person");
        table.ColumnExpressions.Add(new DvlSqlCreateColumnExpression("Age", "Age") { Type = SqlDbType.Int });
        table.ColumnExpressions.Add(new DvlSqlCreateColumnExpression("Other", "Other") { Type = SqlDbType.Int });
        return new List<DvlSqlCreateTableExpression> { table };
    }

    public void Dispose()
    {
        if (Directory.Exists(root)) Directory.Delete(root, recursive: true);
    }
}
