namespace DvlSql.Orm;

public interface IQueryDtoRepositoryBase<TDto, TEntity>
    where TDto : DvlQueryDtoBase<TEntity>
    where TEntity : DvlSqlEntityBase
{
}

public interface IQueryDtoRepositoryBase<TDto, TEntity, TId>
    where TDto : DvlQueryDtoBase<TEntity>
    where TEntity : DvlSqlEntityBase<TId>
{
    Task<TDto> GetByIdAsync(TId id, bool withIncludes = false);
    Task<TDto> GetByIdAsync(TId id, Func<IIncludable<TEntity>, IIncludable<TEntity>> includesFunc);
}