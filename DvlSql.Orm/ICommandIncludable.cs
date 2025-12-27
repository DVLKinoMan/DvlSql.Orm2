namespace DvlSql.Orm;

public interface ICommandIncludable<TEntity>
    where TEntity : DvlSqlEntityBase
{
    static abstract Func<IIncludeExecutable<TEntity>, IIncludeExecutable<TEntity>>? CommandIncludesFunc { get; }
    static abstract Func<IUpdateIncludeExecutable<TEntity>, IUpdateIncludeExecutable<TEntity>>? UpdateIncludesFunc { get; }
}