namespace DvlSql.Orm;

public class DvlSqlDbContextOptions(string connString)
{
    public string ConnectionString { get; } = connString;
    public string? PrimaryKeyPattern { get; set; }
    public string? ForeignKeyPattern { get; set; }
    public string? ForeignKeyTypeReplacer { get; set; }
    public bool BracketsForNames { get; set; }
}

public class DvlSqlDbContextOptions<TContext>(string connString)
    : DvlSqlDbContextOptions(connString) where TContext : DvlSqlDbContext
{
}