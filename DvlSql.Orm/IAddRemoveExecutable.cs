namespace DvlSql.Orm;

public interface IAddRemoveExecutable
{
    Task<List<object>> ExecuteAsync(IDvlSql? dvlSql = null, int? timeout = default,
        CancellationToken cancellationToken = default);
}