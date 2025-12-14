using System.Reflection;

namespace DvlSql.Orm;

public interface IDvlSqlCache
{
    string GetTableName<T>() where T : DvlSqlEntityBase;

    string GetTableName(Type type);

    void AddTableName(PropertyInfo property);
    
    void AddDto(Type dtoType, Type entityType);
    
    bool TryGetEntity(Type dtoType, out Type entityType);
}