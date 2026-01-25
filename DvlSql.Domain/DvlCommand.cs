namespace DvlSql.Domain;

public class DvlCommand<TEntity>
    where TEntity : DvlSqlEntityBase
{
    public TEntity Entity { get; set; } = null!;
    public List<string> Includes { get; set; } = [];
}