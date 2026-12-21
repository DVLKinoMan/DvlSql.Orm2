namespace DvlSql.Domain;

[Name("_MigrationHistories")]
public sealed class MigrationHistory : DvlSqlEntityBase
{
    [PrimaryKey]
    public string Name { get; set; } = string.Empty;

    public MigrationHistoryStatus Status { get; set; } = MigrationHistoryStatus.Pending;
}

public enum MigrationHistoryStatus
{
    Applied,
    Roolbacked,
    Pending
}
