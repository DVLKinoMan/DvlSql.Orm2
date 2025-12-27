namespace DvlSql.Orm;

public interface ICommandDtoRepository<TDto, TEntity>
    : IQueryDtoRepository<TDto, TEntity>
    where TDto : DvlCommandDtoBase<TEntity>
    where TEntity : DvlSqlEntityBase
{
    Task<List<object>> AddAsync(TDto dto);
    Task<List<object>> AddWithIncludesAsync<TInclude>(TInclude dto)
        where TInclude : DvlCommandDtoBaseIncludable<TEntity>;
    Task<List<object>> AddAsync(TDto dto, 
        Func<IIncludeExecutable<TEntity>, IIncludeExecutable<TEntity>> includesFunc);
    Task<List<object>> AddRangeAsync(IEnumerable<TDto> dtos);
    Task<List<object>> UpdateAsync(TDto dto);
    Task<List<object>> UpdateRangeAsync(IEnumerable<TDto> dtos);
    Task<List<object>> RemoveAsync(TDto dto);
    Task<List<object>> RemoveRangeAsync(IEnumerable<TDto> dtos);
}

public interface ICommandDtoRepository<TDto, TEntity, TId>
    : ICommandDtoRepository<TDto, TEntity>, 
      IQueryDtoRepository<TDto, TEntity, TId>
    where TDto : DvlCommandDtoBase<TEntity>
    where TEntity : DvlSqlEntityBase<TId>
{
}