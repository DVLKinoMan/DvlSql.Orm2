using System.Collections.Concurrent;
using System.Reflection;
using Dvali.Orm.Extensions;
using DvlSql.Domain;

namespace Dvali.Orm.PostgreSql;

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
        var entityType = property.PropertyType.GenericTypeArguments[0];
        var tableName = PropertyHelpers.GetPropertyName(property)
                        ?? entityType.GetCustomAttribute<NameAttribute>()?.Name
                        ?? property.Name;
        _tableNames.TryAdd(entityType, WrapInBracketsIfNeeded(tableName));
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

    public List<PropertyInfo> GetDtoEntityPrimitiveProperties<TDto>() =>
        GetDtoEntityPrimitiveProperties(typeof(TDto));

    public PropertyInfo GetEntityProperty<TDto>(PropertyInfo dtoProperty) =>
        GetEntityProperty(typeof(TDto), dtoProperty);
    
    public PropertyInfo GetDtoProperty<TDto>(PropertyInfo entityProperty) =>
        GetDtoProperty(typeof(TDto), entityProperty);
    
    public List<PropertyInfo> GetDtoEntityPrimitiveProperties(Type dtoType) =>
        TryGetDtoEntityPrimitiveProperties(dtoType, out var primitiveProperties)
            ? primitiveProperties
            : throw new InvalidOperationException(
                $"Entity Primitive properties for dto - {dtoType} was not found");

    public PropertyInfo GetEntityProperty(Type dtoType, PropertyInfo dtoProperty) =>
        TryGetEntityProperty(dtoType, dtoProperty, out var entityProperty)
            ? entityProperty
            : throw new InvalidOperationException(
                $"Entity Property for dto property - {dtoProperty.Name} was not found");
    
    public PropertyInfo GetDtoProperty(Type dtoType, PropertyInfo entityProperty) =>
        TryGetDtoProperty(dtoType, entityProperty, out var dtoProperty)
            ? dtoProperty
            : throw new InvalidOperationException(
                $"Dto Property for dto property - {entityProperty.Name} was not found");

    private string WrapInBracketsIfNeeded(string name, bool? forceBrackets = null) =>
        forceBrackets == false
            ? name
            : (forceBrackets ?? false) || options.BracketsForNames
                ? $"\"{name}\""
                : name;
}