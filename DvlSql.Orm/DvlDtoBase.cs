namespace DvlSql.Orm;

public abstract class DvlDtoBase<T>
    where T : DvlSqlEntityBase
{
    protected T Entity { get; set; }
}