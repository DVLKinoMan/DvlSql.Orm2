using DvlSql.Orm.Implementation;

namespace DvlSql.Orm;

public class DvlSqlDbContext
{
    private readonly DvlSqlDbContextOptions? _options;

    public DvlSqlDbContext(DvlSqlDbContextOptions options, IDvlSql dvlSql, IDvlSqlCache dvlSqlCache,
        INameProvider nameProvider, IDtoMapper dtoMapper)
    {
        _options = options;
        foreach (var prop in this.GetType().GetProperties())
        {
            if (prop.PropertyType.BaseType != typeof(DvlSqlDbSet))
                continue;

            var tp = typeof(DbSetCache<>);
            var type = prop.PropertyType.GenericTypeArguments[0];
            dvlSqlCache.AddTableName(prop);
            var generic = tp.MakeGenericType(type);
            var cache = Activator.CreateInstance(generic, dvlSql, dvlSqlCache, nameProvider, options, dtoMapper, null,
                null, null, null);
            prop.SetValue(this, cache);
        }
    }
}