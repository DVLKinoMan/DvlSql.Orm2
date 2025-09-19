using System.Data;

namespace DvlSql.Orm;

public interface IExecutableDto<T> : ICountable where T : DvlSqlEntityBase
{
    Task<TDto?> FirstOrDefaultAsync<TDto>(int? timeout = null, CancellationToken token = default) where TDto : DvlDtoBase<T>;

    Task<TDto> FirstAsync<TDto>(int? timeout = null, CancellationToken token = default) where TDto : DvlDtoBase<T>;

    Task<List<TDto?>> ToListAsync<TDto>(int? timeout = null,
        CommandBehavior behavior = CommandBehavior.Default,
        CancellationToken token = default) where TDto : DvlDtoBase<T>;
}