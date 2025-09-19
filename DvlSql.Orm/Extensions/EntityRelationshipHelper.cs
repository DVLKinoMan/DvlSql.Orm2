using System.Reflection;
using System.Text.RegularExpressions;

namespace DvlSql.Orm.Extensions;

public static class EntityRelationshipHelper
{
    /// <summary>
    /// Get's the property from entity1 which is pointing towards entity2
    /// </summary>
    /// <param name="entity1"></param>
    /// <param name="entity2"></param>
    /// <param name="pattern"></param>
    /// <param name="typeReplacer"></param>
    /// <typeparam name="TOuter"></typeparam>
    /// <typeparam name="TInner"></typeparam>
    /// <returns></returns>
    public static PropertyInfo? GetForeignKeyProperty<TOuter, TInner>(this DvlEntityWrapper<TOuter> entity1,
        DvlEntityWrapper<TInner> entity2, string? pattern = null, string? typeReplacer = null)
        where TOuter : DvlSqlEntityBase
        where TInner : DvlSqlEntityBase =>
        GetForeignKeyProperty<TOuter, TInner>(pattern ?? Defaults.ForeignKeyPattern,
            typeReplacer ?? Defaults.ForeignKeyTypeReplacer);

    public static PropertyInfo? GetForeignKeyProperty<TOuter, TInner>(string? pattern = null,
        string? typeReplacer = null)
        where TOuter : DvlSqlEntityBase
        where TInner : DvlSqlEntityBase => GetForeignKeyProperty(typeof(TOuter), typeof(TInner), pattern, typeReplacer);

    public static PropertyInfo? GetForeignKeyProperty(Type outerType, Type innerType, string? pattern = null,
        string? typeReplacer = null) =>
        outerType.GetPropertyWithAttribute<ForeignKeyAttribute>(attr => attr.Type == innerType,
            prop => Regex.IsMatch(prop.Name,
                (pattern ?? Defaults.ForeignKeyPattern).Replace(typeReplacer ?? Defaults.ForeignKeyTypeReplacer,
                    innerType.Name))) ??
        outerType.GetProperties()
            .FirstOrDefault(prop => Regex.IsMatch(prop.Name,
                (pattern ?? Defaults.ForeignKeyPattern).Replace(typeReplacer ?? Defaults.ForeignKeyTypeReplacer,
                    innerType.Name)));

    public static PropertyInfo GetPrimaryKeyProperty<T>(this DvlEntityWrapper<T> _, string? pattern = null)
        where T : DvlSqlEntityBase =>
        GetPrimaryKeyProperty<T>(pattern ?? Defaults.PrimaryKeyPattern);

    public static PropertyInfo GetPrimaryKeyProperty<T>(string? pattern = null)
        where T : DvlSqlEntityBase => GetPrimaryKeyProperty(typeof(T), pattern);

    public static PropertyInfo GetPrimaryKeyProperty(Type type, string? pattern = null) =>
        type.GetPropertyWithAttribute<PrimaryKeyAttribute>() ??
        type.GetProperties()
            .FirstOrDefault(prop => Regex.IsMatch(prop.Name, pattern ?? Defaults.PrimaryKeyPattern)) ??
        throw new InvalidOperationException("Could not find primary key");

    /// <summary>
    /// Tries to find foreign and primary keys for types and returns both of them
    /// </summary>
    /// <param name="type1"></param>
    /// <param name="type2"></param>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    public static (PropertyInfo Type1PropertyInfo, PropertyInfo Type2PropertyInfo) GetRelationshipProperties(Type type1,
        Type type2)
        => GetForeignKeyProperty(type2, type1) is { } foreignKeyProp
            ? (GetPrimaryKeyProperty(type1), foreignKeyProp)
            : GetForeignKeyProperty(type1, type2) is { } foreignKeyProp2
                ? (foreignKeyProp2, GetPrimaryKeyProperty(type2))
                : throw new InvalidOperationException("Foreign key was not found");

    public static PropertyInfo? GetPropertyWithAttribute<TAttribute>(this Type type,
        Func<TAttribute, bool>? predicate1 = null, Func<PropertyInfo, bool>? predicate2 = null)
        where TAttribute : Attribute =>
        type.GetProperties()
            .FirstOrDefault(prop => prop.GetAttribute<TAttribute>() is { } attr &&
                                    (predicate1 is null || predicate1(attr)) &&
                                    (predicate2 is null || predicate2(prop)));

    public static TAttribute? GetAttribute<TAttribute>(this PropertyInfo propertyInfo)
        where TAttribute : Attribute =>
        propertyInfo.GetCustomAttribute<TAttribute>();
}