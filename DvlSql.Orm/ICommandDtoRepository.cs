namespace DvlSql.Orm;

public interface ICommandDtoRepository<TDto, TEntity>
    : IQueryDtoRepository<TDto, TEntity>
    where TDto : DvlCommandDtoBase<TEntity>
    where TEntity : DvlSqlEntityBase
{
    Task<List<object>> AddAsync(TDto dto);
    Task<List<object>> AddAsync(DvlCommandDto<TDto, TEntity> command);
    Task<List<object>> AddWithIncludesAsync<TInclude>(TInclude dto)
        where TInclude : DvlCommandDtoBaseIncludable<TEntity>;
    Task<List<object>> AddAsync(TDto dto, 
        Func<IIncludeExecutable<TEntity>, IIncludeExecutable<TEntity>> includesFunc);
    Task<List<object>> AddRangeAsync(IEnumerable<TDto> dtos);
    Task<List<object>> AddRangeAsync(DvlRangeCommandDto<TDto, TEntity> command);
    Task<List<object>> AddRangeWithIncludesAsync<TInclude>(IEnumerable<TInclude> dto)
        where TInclude : DvlCommandDtoBaseIncludable<TEntity>;
    Task<List<object>> AddRangeAsync(IEnumerable<TDto> dtos, 
        Func<IIncludeExecutable<TEntity>, IIncludeExecutable<TEntity>> includesFunc);
    
    Task<List<object>> UpdateAsync(TDto dto);
    Task<List<object>> UpdateAsync(DvlCommandDto<TDto, TEntity> command);
    Task<List<object>> UpdateWithIncludesAsync<TInclude>(TInclude dto)
        where TInclude : DvlCommandDtoBaseIncludable<TEntity>;
    Task<List<object>> UpdateAsync(TDto dto, 
        Func<IUpdateIncludeExecutable<TEntity>, IUpdateIncludeExecutable<TEntity>> includesFunc);
    Task<List<object>> UpdateRangeAsync(IEnumerable<TDto> dtos);
    Task<List<object>> UpdateRangeAsync(DvlRangeCommandDto<TDto, TEntity> command);
    Task<List<object>> UpdateRangeWithIncludesAsync<TInclude>(IEnumerable<TInclude> dtos)
        where TInclude : DvlCommandDtoBaseIncludable<TEntity>;
    Task<List<object>> UpdateRangeAsync(IEnumerable<TDto> dtos, 
        Func<IUpdateIncludeExecutable<TEntity>, IUpdateIncludeExecutable<TEntity>> includesFunc);
    
    Task<List<object>> RemoveAsync(TDto dto);
    Task<List<object>> RemoveAsync(DvlCommandDto<TDto, TEntity> command);
    Task<List<object>> RemoveWithIncludesAsync<TInclude>(TInclude dto)
        where TInclude : DvlCommandDtoBaseIncludable<TEntity>;
    Task<List<object>> RemoveAsync(TDto dto, 
        Func<IIncludeExecutable<TEntity>, IIncludeExecutable<TEntity>> includesFunc);
    Task<List<object>> RemoveRangeAsync(IEnumerable<TDto> dtos);
    Task<List<object>> RemoveRangeAsync(DvlRangeCommandDto<TDto, TEntity> command);
    Task<List<object>> RemoveRangeWithIncludesAsync<TInclude>(IEnumerable<TInclude> dtos)
        where TInclude : DvlCommandDtoBaseIncludable<TEntity>;
    Task<List<object>> RemoveRangeAsync(IEnumerable<TDto> dtos, 
        Func<IIncludeExecutable<TEntity>, IIncludeExecutable<TEntity>> includesFunc);
}

public interface ICommandDtoRepository<TDto, TEntity, TId>
    : ICommandDtoRepository<TDto, TEntity>, 
      IQueryDtoRepository<TDto, TEntity, TId>
    where TDto : DvlCommandDtoBase<TEntity>
    where TEntity : DvlSqlEntityBase<TId>
{
}