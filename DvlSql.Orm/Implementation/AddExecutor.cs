namespace DvlSql.Orm.Implementation;

internal class AddExecutor<T>(T value, IAddable<T> addable, Action<object>? afterAction = null)
    : IAddRemoveExecutable where T : DvlSqlEntityBase
{
    public T Value { get; } = value;
    private IAddable<T> Addable { get; } = addable;
    private Action<object>? AfterAction { get; } = afterAction;

    public async Task<List<object>> ExecuteAsync(IDvlSql? dvlSql = null, int? timeout = default,
        CancellationToken cancellationToken = default)
    {
        var result = await Addable.Add(Value).ExecuteAsync(dvlSql, timeout, cancellationToken);
        AfterAction?.Invoke(Value);
        return result;
    }
}