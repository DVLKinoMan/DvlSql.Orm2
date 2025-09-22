using System.Collections.Concurrent;
using System.Reflection;
using DvlSql.Orm.Extensions;

namespace DvlSql.Orm.PostgreSql;

internal class InternalCache : IDvlSqlCache
{
    private readonly ConcurrentDictionary<Type, string> _tableNames = [];
    private readonly DvlSqlDbContextOptions _options;
    
    public InternalCache(DvlSqlDbContextOptions options)
    {
        _options = options;
    }
    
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
            WrapInBracketsIfNeeded(PropertyHelpers.GetPropertyName(property) ?? property.Name));
    }

    private string WrapInBracketsIfNeeded(string name, bool? forceBrackets = null) =>
        forceBrackets == false
            ? name
            : (forceBrackets ?? false) || _options.BracketsForNames
                ? $"\"{name}\""
                : name;
}