namespace DvlSql.Orm;

public interface IQueryIncludable<TEntity>
    where TEntity : DvlSqlEntityBase
{
    static virtual Func<IIncludable<TEntity>, IIncludable<TEntity>>? QueryIncludesFunc { get; } = null;
}