namespace DvlSql.Orm.Implementation;

internal class DbSetCacheUpdateableDtoWithIncludes<TDto, T>( 
        IDvlSql dvlSql,
        IDvlSqlCache dvlSqlCache,
        INameProvider nameProvider,
        List<Include> includes,
        DvlSqlDbContextOptions options,
        IDtoMapper dtoMapper)
    : DbSetCacheDtoUpdateableBase<TDto, T>(dvlSql, dvlSqlCache, nameProvider, options, dtoMapper), 
        IAddRemoveExecutable //, IUpdateSettable<T> IUpdateDtoWithIncludable<TDto,T> 
    where TDto : DvlDtoBase<T>
    where T : DvlSqlEntityBase

{
    private List<TDto> _newValues = [];
    private List<TDto> _oldValues = [];
    private readonly List<Include> _includes = includes;
    
    public IAddRemoveExecutable UpdateRange(IEnumerable<TDto> newValues, IEnumerable<TDto> oldValues)
    {
        _newValues = newValues.ToList();
        _oldValues = oldValues.ToList();

        return this;
    }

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
}