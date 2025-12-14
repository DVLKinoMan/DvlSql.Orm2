using System.Collections.Concurrent;
using System.Reflection;
using DvlSql.Orm.Extensions;

namespace DvlSql.Orm.SqlServer;

internal sealed class InternalCache : IDvlSqlCache
{
    private readonly ConcurrentDictionary<Type, string> _tableNames = [];
    
    // dtoType -> entityType
    private readonly ConcurrentDictionary<Type, Type> _dtoToEntity = new();
    
    // dtoType -> entityProp
    private readonly ConcurrentDictionary<Type, List<PropertyInfo>> _dtoEntityPrimitiveProperties = new();

    // dtoType -> dtoProp, entityProp
    private readonly ConcurrentDictionary<Type, Dictionary<PropertyInfo, PropertyInfo>> _dtoPropertyToEntityProperties = new();
    
    // dtoType -> entityProp, dtoProp
    private readonly ConcurrentDictionary<Type, Dictionary<PropertyInfo, PropertyInfo>> _entityPropertyToDtoProperties = new();
    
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

    public void AddDto(Type dtoType, Type entityType)
    {
        _dtoToEntity.TryAdd(dtoType, entityType);
        // _entityToDto.TryAdd(entityType, dtoType);
    }

    public bool TryGetEntity(Type dtoType, out Type entityType) =>
        _dtoToEntity.TryGetValue(dtoType, out entityType!);
}