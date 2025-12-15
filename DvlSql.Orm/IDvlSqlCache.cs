using System.Reflection;

namespace DvlSql.Orm;

public interface IDvlSqlCache
{
    string GetTableName<T>() where T : DvlSqlEntityBase;

    string GetTableName(Type type);

    void AddTableName(PropertyInfo property);

    void AddDto(Type dtoType, Type entityType);

    bool TryGetEntity(Type dtoType, out Type entityType);
    bool TryGetDtoEntityPrimitiveProperties(Type dtoType, out List<PropertyInfo> primitiveProperties);
    bool TryGetEntityProperty(Type dtoType, PropertyInfo dtoProperty, out PropertyInfo entityProperty);
    bool TryGetDtoProperty(Type dtoType, PropertyInfo entityProperty, out PropertyInfo dtoProperty);

    List<PropertyInfo> GetDtoEntityPrimitiveProperties<TDto>();
    PropertyInfo GetEntityProperty<TDto>(PropertyInfo dtoProperty);
    PropertyInfo GetDtoProperty<TDto>(PropertyInfo entityProperty);
    
    List<PropertyInfo> GetDtoEntityPrimitiveProperties(Type dtoType);
    PropertyInfo GetEntityProperty(Type dtoType, PropertyInfo dtoProperty);
    PropertyInfo GetDtoProperty(Type dtoType, PropertyInfo entityProperty);
}