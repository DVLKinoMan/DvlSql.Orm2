namespace DvlSql.Orm;

public interface IOrmFilterVisitor<TEntity> : IOrmFilterVisitor
    where TEntity : DvlSqlEntityBase
{
    IEntitySkipTakable<TEntity> GetExecutable();
    IEntitySkipTakable<TEntity> GetExecutable(List<string> includes);
    IEntitySkipTakable<TEntity> GetExecutable(Func<IIncludeGrouping<TEntity>, IIncludeGrouping<TEntity>> includes);
}