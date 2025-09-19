namespace DvlSql.Orm.Implementation;

internal class AddRangeExecutor<T>(IEnumerable<T> values, IAddable<T> addable, Action<List<object>>? afterAction = null)
    : IAddRemoveExecutable where T : DvlSqlEntityBase
{
    public IEnumerable<T> Values { get; } = values;
    private IAddable<T> Addable { get; } = addable;
    private Action<List<object>>? AfterAction { get; } = afterAction;

    public async Task<List<object>> ExecuteAsync(IDvlSqlConnection? dvlSqlConnection = null, int? timeout = default, CancellationToken cancellationToken = default)
    {
        var result = await Addable.AddRange(Values).ExecuteAsync(dvlSqlConnection, timeout, cancellationToken);
        AfterAction?.Invoke(result);
        return result;
    }
}