using System.Linq.Expressions;
using System.Reflection;
using DvlSql.Orm.Extensions;
using DvlSql.Orm.Implementation;
using static DvlSql.Orm.Extensions.PropertyHelpers;

namespace DvlSql.Orm;

public interface INameProvider : IDisposable
{
    static INameProvider CreateDefault() => new NameProviderInternal();
    
    string GetName<T>(DvlEntityWrapper<T> entity) where T : DvlSqlEntityBase;

    string GetName(DvlEntityWrapper entity);

    string GetName(DvlEntityWrapper entity, PropertyInfo propertyInfo);

    string GetName<T, TValue>(DvlEntityWrapper<T> entity, Expression<Func<T, TValue>> propertySelector)
        where T : DvlSqlEntityBase;

    string GetName<T>(DvlEntityWrapper<T> entity, PropertyInfo propertyInfo)
        where T : DvlSqlEntityBase;

    string GetName<T>(Guid identifier) where T : DvlSqlEntityBase;

    string GetName(Type type, Guid identifier);

    string GetTableName<T>() where T : DvlSqlEntityBase;

    string GetTableName(Type type);

    // string GetTableName(Type type);

    // string? GetForeignKeyName<T1, T2>(DvlEntityWrapper<T1> entity1, DvlEntityWrapper<T2> entity2)
    //     where T1 : DvlSqlEntityBase
    //     where T2 : DvlSqlEntityBase;
    //
    // string GetForeignKeyName<T1, T2>() where T1 : DvlSqlEntityBase where T2 : DvlSqlEntityBase;

    void AddTableName(PropertyInfo property);

    INameProvider Copy();

    static string GetPrimitiveMemberName<T, TValue>(Expression<Func<T, TValue>> propertySelector)
    {
        var propertyInfo = GetPropertyInfo(propertySelector);
        return GetPrimitiveMemberName(propertyInfo);
    }

    static string GetPrimitiveMemberName(PropertyInfo propertyInfo)
    {
        if (!propertyInfo.PropertyType.IsPrimitive())
            throw new ArgumentException("The expression does not select a member with primitive type.");

        return propertyInfo.GetAttribute<NameAttribute>()?.Name ?? propertyInfo.Name;
    }
}