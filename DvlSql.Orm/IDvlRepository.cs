namespace DvlSql.Orm;

public interface IDvlRepository<T>
    where T : DvlSqlEntityBase
{
    Task<List<object>> AddAsync(T entity);

    Task<List<object>> AddAsync(DvlCommand<T> command);

    Task<List<object>> AddAsync(T entity,
        Func<IIncludeExecutable<T>, IIncludeExecutable<T>> includesFunc);

    Task<List<object>> AddRangeAsync(IEnumerable<T> entities);

    Task<List<object>> AddRangeAsync(DvlRangeCommand<T> command);

    Task<List<object>> AddRangeAsync(IEnumerable<T> entities,
        Func<IIncludeExecutable<T>, IIncludeExecutable<T>> includesFunc);

    Task<List<object>> UpdateAsync(T entity);
    Task<List<object>> UpdateAsync(DvlCommand<T> command);
    Task<List<object>> UpdateRangeAsync(IEnumerable<T> entities);
    Task<List<object>> UpdateRangeAsync(DvlRangeCommand<T> command);
    Task<List<object>> RemoveAsync(T entity);
    Task<List<object>> RemoveAsync(DvlCommand<T> command);
    Task<List<object>> RemoveRangeAsync(IEnumerable<T> entities);
    Task<List<object>> RemoveRangeAsync(DvlRangeCommand<T> command);
    Task<List<T>> GetByQueryListAsync(DvlQueryList query);
}

public interface IDvlRepository<T, TId> : IDvlRepository<T>
    where T : DvlSqlEntityBase<TId>
{
    Task<T> GetByIdAsync(TId id);
    Task<T> GetByQueryIdAsync(DvlQueryById<TId> query);
    Task<List<T?>> GetByIdsAsync(IEnumerable<TId> ids);
    Task<List<T?>> GetByQueryIdsAsync(DvlQueryByIds<TId> query);
    Task<T?> GetByIdOrDefaultAsync(TId id);
    Task<T> GetByIdAsync(TId id, Func<IIncludable<T>, IIncludable<T>> includesFunc);
    Task<List<T?>> GetByIdsAsync(IEnumerable<TId> ids, Func<IIncludable<T>, IIncludable<T>> includesFunc);
    Task<T?> GetByIdOrDefaultAsync(TId id, Func<IIncludable<T>, IIncludable<T>> includesFunc);
}