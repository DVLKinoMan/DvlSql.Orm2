namespace DvlSql.Orm;

public interface IRepositoryBase<T>
    where T : DvlSqlEntityBase
{
    Task<List<object>> Add(T entity);
    Task<List<object>> Add(T entity,
        Func<IIncludeExecutable<T>, IIncludeExecutable<T>> includesFunc);
    Task<List<object>> AddRange(IEnumerable<T> entities);
    Task<List<object>> Update(T entity);
    Task<List<object>> UpdateRange(IEnumerable<T> entities);
    Task<List<object>> Remove(T entity);
    Task<List<object>> RemoveRange(IEnumerable<T> entities);
}

public interface IRepositoryBase<T, TId> : IRepositoryBase<T>
    where T : DvlSqlEntityBase<TId>
{
    Task<T> GetByIdAsync(TId id);
    Task<T> GetByIdAsync(TId id, Func<IIncludable<T>, IIncludable<T>> includesFunc);
}