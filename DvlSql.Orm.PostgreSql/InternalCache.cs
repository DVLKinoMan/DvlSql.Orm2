using System.Collections.Concurrent;
using System.Reflection;
using DvlSql.Orm.Extensions;

namespace DvlSql.Orm.PostgreSql;

internal class InternalCache(DvlSqlDbContextOptions options) : IDvlSqlCache
{
    private readonly ConcurrentDictionary<Type, string> _tableNames = [];

    // dtoType -> entityType
    private readonly ConcurrentDictionary<Type, Type> _dtoToEntity = new();

    // dtoType -> entityProp
    private readonly ConcurrentDictionary<Type, List<PropertyInfo>> _dtoEntityPrimitiveProperties = new();

    // dtoType -> dtoProp, entityProp
    private readonly ConcurrentDictionary<Type, Dictionary<PropertyInfo, PropertyInfo>> _dtoPropertyToEntityProperties =
        new();

    // dtoType -> entityProp, dtoProp
    private readonly ConcurrentDictionary<Type, Dictionary<PropertyInfo, PropertyInfo>> _entityPropertyToDtoProperties =
        new();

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

    public void AddDto(Type dtoType, Type entityType)
    {
        _dtoToEntity.TryAdd(dtoType, entityType);
        // _entityToDto.TryAdd(entityType, dtoType);

        var (dtoPrimitiveProperties, dtoNotPrimitiveProperties) = PropertyHelpers.AllProperties(dtoType)
            .PartitionByPredicate(PropertyHelpers.IsPrimitive);

        _dtoPropertyToEntityProperties.TryAdd(dtoType, []);
        _entityPropertyToDtoProperties.TryAdd(dtoType, []);

        var entityPropNames = entityType.GetPropertyNamesDictionary();

        List<PropertyInfo> entityPrimitiveProperties = [];
        foreach (var dtoPrimitiveProperty in dtoPrimitiveProperties)
        {
            if (!entityPropNames.TryGetValue(dtoPrimitiveProperty.GetPropertyName() ?? dtoPrimitiveProperty.Name,
                    out var entityPrimitiveProp))
                throw new InvalidOperationException(
                    $"Property {dtoPrimitiveProperty.Name} was not found in entity {entityType.Name}");

            _dtoPropertyToEntityProperties[dtoType].TryAdd(dtoPrimitiveProperty, entityPrimitiveProp);
            _entityPropertyToDtoProperties[dtoType].TryAdd(entityPrimitiveProp, dtoPrimitiveProperty);
            entityPrimitiveProperties.Add(entityPrimitiveProp);
        }

        _dtoEntityPrimitiveProperties.TryAdd(dtoType, entityPrimitiveProperties);

        foreach (var dtoNotPrimitiveProperty in dtoNotPrimitiveProperties)
        {
            if (!entityPropNames.TryGetValue(dtoNotPrimitiveProperty.GetPropertyName() ?? dtoNotPrimitiveProperty.Name,
                    out var entityNotPrimitiveProp))
                throw new InvalidOperationException(
                    $"Property {dtoNotPrimitiveProperty.Name} was not found in entity {entityType.Name}");

            _dtoPropertyToEntityProperties[dtoType].TryAdd(dtoNotPrimitiveProperty, entityNotPrimitiveProp);
            _entityPropertyToDtoProperties[dtoType].TryAdd(entityNotPrimitiveProp, dtoNotPrimitiveProperty);
            entityPrimitiveProperties.Add(entityNotPrimitiveProp);
        }
    }

    public bool TryGetEntity(Type dtoType, out Type entityType) =>
        _dtoToEntity.TryGetValue(dtoType, out entityType!);
    
    public bool TryGetDtoEntityPrimitiveProperties(Type dtoType, out List<PropertyInfo> primitiveProperties) =>
        _dtoEntityPrimitiveProperties.TryGetValue(dtoType, out primitiveProperties!);
    
    public bool TryGetEntityProperty(Type dtoType, PropertyInfo dtoProperty, out PropertyInfo entityProperty) =>
        _dtoPropertyToEntityProperties[dtoType].TryGetValue(dtoProperty, out entityProperty!);
    
    public bool TryGetDtoProperty(Type dtoType, PropertyInfo entityProperty, out PropertyInfo dtoProperty) =>
        _entityPropertyToDtoProperties[dtoType].TryGetValue(entityProperty, out dtoProperty!);

    private string WrapInBracketsIfNeeded(string name, bool? forceBrackets = null) =>
        forceBrackets == false
            ? name
            : (forceBrackets ?? false) || options.BracketsForNames
                ? $"\"{name}\""
                : name;
}