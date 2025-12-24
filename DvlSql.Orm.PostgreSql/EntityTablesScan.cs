using System.Reflection;

namespace DvlSql.Orm.PostgreSql;

internal static class EntityTablesScan
{
    public static bool InheritsFromDbContext(Type type)
    {
        for (var cur = type; cur != null && cur != typeof(object); cur = cur.BaseType)
            if (cur == typeof(DvlSqlDbContext))
                return true;
        return false;
    }

    public static IEnumerable<PropertyInfo> GetDvlSqlDbSetProperties(Type type) =>
        type.GetProperties().Where(prop => prop.PropertyType.BaseType == typeof(DvlSqlDbSet));

    public static IEnumerable<PropertyInfo> GetDvlSqlDbSetProperties<T>() =>
        typeof(T).GetProperties().Where(prop => prop.PropertyType.BaseType == typeof(DvlSqlDbSet));
}