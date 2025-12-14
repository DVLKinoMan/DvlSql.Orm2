using System.Reflection;

namespace DvlSql.Orm.SqlServer;

public static class DtoScan
{
    public static bool InheritsFromDtoBase(Type type)
    {
        for (var cur = type; cur != null && cur != typeof(object); cur = cur.BaseType)
            if (cur.IsGenericType && cur.GetGenericTypeDefinition() == typeof(DvlDtoBase<>))
                return true;
        return false;
    }

    public static Type GetEntityType(Type dtoType)
    {
        for (var cur = dtoType; cur != null && cur != typeof(object); cur = cur.BaseType)
            if (cur.IsGenericType && cur.GetGenericTypeDefinition() == typeof(DvlDtoBase<>))
                return cur.GetGenericArguments()[0];

        throw new InvalidOperationException($"{dtoType.FullName} does not inherit DtoBase<>");
    }
}