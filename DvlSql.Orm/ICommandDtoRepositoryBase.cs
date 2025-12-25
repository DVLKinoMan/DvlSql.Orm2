namespace DvlSql.Orm;

public interface ICommandDtoRepositoryBase<TDto, TEntity>
    : IQueryDtoRepositoryBase<TDto, TEntity>
    where TDto : DvlCommandDtoBase<TEntity>
    where TEntity : DvlSqlEntityBase
{
    Task<List<object>> Add(TDto dto);
    Task<List<object>> Add(TDto dto, 
        Func<IIncludeExecutable<TEntity>, IIncludeExecutable<TEntity>> includesFunc);
    Task<List<object>> AddRange(IEnumerable<TDto> dtos);
    Task<List<object>> Update(TDto dto);
    Task<List<object>> UpdateRange(IEnumerable<TDto> dtos);
    Task<List<object>> Remove(TDto dto);
    Task<List<object>> RemoveRange(IEnumerable<TDto> dtos);
}

public interface ICommandDtoRepositoryBase<TDto, TEntity, TId>
    : ICommandDtoRepositoryBase<TDto, TEntity>, 
      IQueryDtoRepositoryBase<TDto, TEntity, TId>
    where TDto : DvlCommandDtoBase<TEntity>
    where TEntity : DvlSqlEntityBase<TId>
{
}