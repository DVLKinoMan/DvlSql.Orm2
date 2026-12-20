namespace Dvali.Orm;

public interface ICountable
{
    Task<int> CountAsync(CancellationToken cancellationToken = default);
}