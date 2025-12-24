namespace DvlSql.Orm.Implementation;

internal class UpdateDtoRangeExecutor<TDto, T>(
    IEnumerable<TDto> newValues,
    IEnumerable<TDto> oldValues,
    IUpdateDtoWithIncludable<TDto, T> updateWithIncludable) //, Action<object>? afterAction = null)
    : IAddRemoveExecutable
    where TDto : DvlCommandDtoBase<T>
    where T : DvlSqlEntityBase
{
    private IEnumerable<TDto> NewValues { get; } = newValues;
    private IEnumerable<TDto> OldValues { get; } = oldValues;
    private IUpdateDtoWithIncludable<TDto, T> UpdateWithIncludable { get; } = updateWithIncludable;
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