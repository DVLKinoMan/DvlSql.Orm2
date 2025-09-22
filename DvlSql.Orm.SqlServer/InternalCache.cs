using System.Collections.Concurrent;
using System.Reflection;
using DvlSql.Orm.Extensions;

namespace DvlSql.Orm.SqlServer;

internal class InternalCache : IDvlSqlCache
{
    private readonly ConcurrentDictionary<Type, string> _tableNames = [];
    
    public string GetTableName<T>() where T : DvlSqlEntityBase => GetTableName(typeof(T));

    public string GetTableName(Type type)
    {
        if (!typeof(DvlSqlEntityBase).IsAssignableFrom(type))
            throw new ArgumentException("Type must be derived from DvlSqlEntityBase");

        return _tableNames.TryGetValue(type, out var tableName)
            ? tableName
            : throw new ArgumentException("Table name was not found");
    }

    public void AddTableName(PropertyInfo property)
    {
        _tableNames.TryAdd(property.PropertyType.GenericTypeArguments[0],
            PropertyHelpers.GetPropertyName(property) ?? property.Name);
    }
}