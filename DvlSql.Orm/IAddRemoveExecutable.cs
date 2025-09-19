namespace DvlSql.Orm;

public interface IAddRemoveExecutable
{
    Task<List<object>> ExecuteAsync(IDvlSqlConnection? dvlSqlConnection = null, int? timeout = default,
        CancellationToken cancellationToken = default);
}