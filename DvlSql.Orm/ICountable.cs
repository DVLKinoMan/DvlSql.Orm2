namespace DvlSql.Orm;

public interface ICountable
{
    Task<int> CountAsync(CancellationToken cancellationToken = default);
}