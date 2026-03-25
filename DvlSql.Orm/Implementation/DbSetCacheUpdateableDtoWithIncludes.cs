namespace DvlSql.Orm.Implementation;

internal class DbSetCacheUpdateableDtoWithIncludes<TDto, T>( 
        IDvlSql dvlSql,
        IDvlSqlCache dvlSqlCache,
        INameProvider nameProvider,
        List<Include> includes,
        DvlSqlDbContextOptions options,
        IDtoMapper dtoMapper)
    : DbSetCacheDtoUpdateableBase<TDto, T>(dvlSql, dvlSqlCache, nameProvider, options, dtoMapper), 
        IAddRemoveExecutable, IUpdateDtoWithIncludable<TDto,T> 
    where TDto : DvlCommandDtoBase<T>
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

    public async Task<List<object>> ExecuteAsync(IDvlSql? dvlSql = null, int? timeout = default,
        CancellationToken cancellationToken = default)
    {
        bool needToCommit = false;
        if (dvlSql == null)
        {
            dvlSql = await DvlSql.BeginTransactionAsync(cancellationToken);
            needToCommit = true;
        }

        List<object> result = [];
        try
        {
            foreach (var executable in GetExecutableIncludes(_newValues, _oldValues, _includes))
                result.AddRange(await executable.ExecuteAsync(dvlSql, timeout, cancellationToken));

            if (needToCommit)
                await dvlSql.CommitAsync(cancellationToken);
        }
        catch
        {
            if (needToCommit)
                await dvlSql.RollbackAsync(cancellationToken);

            throw;
        }

        return result;
    }
}