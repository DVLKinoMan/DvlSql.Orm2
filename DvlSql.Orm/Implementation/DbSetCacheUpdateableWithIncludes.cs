namespace DvlSql.Orm.Implementation;

internal class DbSetCacheUpdateableWithIncludes<T>(
    IDvlSql dvlSql,
    IDvlSqlCache dvlSqlCache,
    INameProvider nameProvider,
    List<Include> includes,
    DvlSqlDbContextOptions options,
    IDtoMapper dtoMapper)
    : DbSetCacheUpdateableBase<T>(dvlSql, dvlSqlCache, nameProvider, options, dtoMapper), IUpdateWithIncludable<T>,
        IAddRemoveExecutable //, IUpdateSettable<T>
    where T : DvlSqlEntityBase
{
    private List<T> _newValues = [];
    private List<T> _oldValues = [];
    private readonly List<Include> _includes = includes;

    public async Task<List<object>> ExecuteAsync(IDvlSqlConnection? dvlSqlConnection = null, int? timeout = default,
        CancellationToken cancellationToken = default)
    {
        bool needToCommit = false;
        if (dvlSqlConnection == null)
        {
            dvlSqlConnection = await DvlSql.BeginTransactionAsync(cancellationToken);
            needToCommit = true;
        }

        List<object> result = [];
        try
        {
            foreach (var executable in GetExecutableIncludes(_newValues, _oldValues, _includes))
                result.AddRange(await executable.ExecuteAsync(dvlSqlConnection, timeout, cancellationToken));

            if (needToCommit)
                await DvlSql.SetConnection(dvlSqlConnection)
                    .CommitAsync(cancellationToken);
        }
        catch
        {
            if (needToCommit)
                await DvlSql.SetConnection(dvlSqlConnection)
                    .RollbackAsync(cancellationToken);

            throw;
        }

        return result;
    }

    public IAddRemoveExecutable UpdateRange(IEnumerable<T> newValues, IEnumerable<T> oldValues)
    {
        _newValues = newValues.ToList();
        _oldValues = oldValues.ToList();

        return this;
    }
}