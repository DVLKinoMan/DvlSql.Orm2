namespace DvlSql.Domain;

public class DvlRangeCommand<TEntity>
    where TEntity : DvlSqlEntityBase
{
    public List<TEntity> Entities { get; set; } = [];
    public List<string> Includes { get; set; } = [];
}