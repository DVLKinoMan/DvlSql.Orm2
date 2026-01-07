namespace DvlSql.Orm;

public interface IQueryIncludable<TEntity>
    where TEntity : DvlSqlEntityBase
{
    static abstract Func<IIncludable<TEntity>, IIncludable<TEntity>>? QueryIncludesFunc { get; }
    static abstract Func<IIncludeGrouping<TEntity>, IIncludeGrouping<TEntity>>? QueryGroupedIncludesFunc { get; }
}