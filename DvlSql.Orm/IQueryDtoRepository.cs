namespace DvlSql.Orm;

public interface IQueryDtoRepository<TDto, TEntity>
    where TDto : DvlQueryDtoBase<TEntity>
    where TEntity : DvlSqlEntityBase
{
    Task<List<TDto>> GetByQueryAsync(DvlQueryList query);
}

public interface IQueryDtoRepository<TDto, TEntity, TId>
    where TDto : DvlQueryDtoBase<TEntity>
    where TEntity : DvlSqlEntityBase<TId>
{
    Task<TDto> GetByIdAsync(TId id, bool withIncludes = false);
    Task<List<TDto?>> GetByIdsAsync(IEnumerable<TId> ids, bool withIncludes = false);
    Task<TDto?> GetByIdOrDefaultAsync(TId id, bool withIncludes = false);
    Task<TDto> GetByIdAsync(TId id, Func<IIncludable<TEntity>, IIncludable<TEntity>> includesFunc);
    Task<List<TDto?>> GetByIdsAsync(IEnumerable<TId> ids, Func<IIncludable<TEntity>, IIncludable<TEntity>> includesFunc);
    Task<TDto?> GetByIdOrDefaultAsync(TId id, Func<IIncludable<TEntity>, IIncludable<TEntity>> includesFunc);
}