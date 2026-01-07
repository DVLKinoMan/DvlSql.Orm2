namespace DvlSql.Orm;

public interface IOrmFilterVisitor<TEntity> : IOrmFilterVisitor
    where TEntity : DvlSqlEntityBase
{
    ISkipTakable<TEntity> GetExecutable();
    ISkipTakable<TEntity> GetExecutable(List<string> includes);
}