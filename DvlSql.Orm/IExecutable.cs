using System.Data;

namespace DvlSql.Orm;

public interface IExecutable<T> : ICountable
{
    Task<T?> FirstOrDefaultAsync(int? timeout = null, CancellationToken token = default);

    Task<T> FirstAsync(int? timeout = null, CancellationToken token = default);

    Task<List<T?>> ToListAsync(int? timeout = null,
        CommandBehavior behavior = CommandBehavior.Default,
        CancellationToken token = default);
}

public interface IEntityExecutable<T> : IExecutable<T>
    where T : DvlSqlEntityBase
{
    Task<List<TDto?>> ToListAsync<TDto>(int? timeout = null,
        CommandBehavior behavior = CommandBehavior.Default,
        CancellationToken token = default)
        where TDto : DvlQueryDtoBase<T>;

    Task<TDto?> FirstOrDefaultAsync<TDto>(int? timeout = null, CancellationToken token = default)
        where TDto : DvlQueryDtoBase<T>;

    Task<TDto> FirstAsync<TDto>(int? timeout = null, CancellationToken token = default)
        where TDto : DvlQueryDtoBase<T>;
}