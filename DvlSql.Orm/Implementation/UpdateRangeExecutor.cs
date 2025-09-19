namespace DvlSql.Orm.Implementation;

internal class UpdateRangeExecutor<T>(
    IEnumerable<T> newValues,
    IEnumerable<T> oldValues,
    IUpdateWithIncludable<T> updateWithIncludable) //, Action<object>? afterAction = null)
    : IAddRemoveExecutable where T : DvlSqlEntityBase
{
    private IEnumerable<T> NewValues { get; } = newValues;
    private IEnumerable<T> OldValues { get; } = oldValues;
    private IUpdateWithIncludable<T> UpdateWithIncludable { get; } = updateWithIncludable;
    // private Action<List<object>>? AfterAction { get; } = afterAction;

    public async Task<List<object>> ExecuteAsync(IDvlSqlConnection? dvlSqlConnection = null, int? timeout = default,
        CancellationToken cancellationToken = default)
    {
        var result = await UpdateWithIncludable.UpdateRange(NewValues, OldValues)
            .ExecuteAsync(dvlSqlConnection, timeout, cancellationToken);

        // AfterAction?.Invoke(EnumerableHelpers.ConvertToObjectList(NewValues));
        return result;
    }
}