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