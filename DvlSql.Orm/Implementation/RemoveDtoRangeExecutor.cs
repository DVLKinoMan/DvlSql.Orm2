namespace DvlSql.Orm.Implementation;

internal class RemoveDtoRangeExecutor<TDto, T>(IEnumerable<TDto> values, IRemovable<T> removable, Action<List<object>>? afterAction = null)
    : IAddRemoveExecutable
    where TDto : DvlCommandDtoBase<T>
    where T : DvlSqlEntityBase
{
    public IEnumerable<TDto> Values { get; } = values;
    private IRemovable<T> Removable { get; } = removable;
    private Action<List<object>>? AfterAction { get; } = afterAction;
    
    public async Task<List<object>> ExecuteAsync(IDvlSqlConnection? dvlSqlConnection = null, int? timeout = default,
        CancellationToken cancellationToken = default)
    {
        var result = await Removable.RemoveRange(Values).ExecuteAsync(dvlSqlConnection, timeout, cancellationToken);
        AfterAction?.Invoke(result);
        return result;
    }
}