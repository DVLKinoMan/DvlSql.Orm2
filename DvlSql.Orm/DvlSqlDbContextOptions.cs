using System.ComponentModel.DataAnnotations;

namespace DvlSql.Orm;

public class DvlSqlDbContextOptions
{
    public DvlSqlDbContextOptions(string connString)
    {
        ConnectionString = connString;
    }

    public DvlSqlDbContextOptions()
    {
    }

    [Required]
    public string ConnectionString { get; set; } = null!;
    public string? PrimaryKeyPattern { get; set; }
    public string? ForeignKeyPattern { get; set; }
    public string? ForeignKeyTypeReplacer { get; set; }
    public bool BracketsForNames { get; set; }

    /// <summary>
    /// Add to your configuration with this section name to read it
    /// </summary>
    public static string SectionName => "DvlContextOptions";
}

public class DvlSqlDbContextOptions<TContext>(string connString)
    : DvlSqlDbContextOptions(connString) where TContext : DvlSqlDbContext
{
}