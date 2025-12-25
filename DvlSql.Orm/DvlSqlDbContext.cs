using System.Collections.Concurrent;
using DvlSql.Orm.Implementation;

namespace DvlSql.Orm;

public class DvlSqlDbContext(
    DvlSqlDbContextOptions options,
    IDvlSql dvlSql,
    IDvlSqlCache dvlSqlCache,
    INameProvider nameProvider,
    IDtoMapper dtoMapper)
{
    private readonly ConcurrentDictionary<Type, DvlSqlDbSet> _dbSetCaches = [];

    public DvlSqlDbSet<T> GetDbSet<T>() where T : DvlSqlEntityBase
        => Set<T>();

    protected DvlSqlDbSet<T> Set<T>() where T : DvlSqlEntityBase =>
        (DvlSqlDbSet<T>)_dbSetCaches.GetOrAdd(
            typeof(T),
            _ => new DbSetCache<T>(dvlSql, dvlSqlCache, nameProvider, options, dtoMapper)
        );
}