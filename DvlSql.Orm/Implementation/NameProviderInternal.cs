using System.Linq.Expressions;
using System.Reflection;
using DvlSql.Orm.Extensions;

namespace DvlSql.Orm.Implementation;

internal class NameProviderInternal : INameProvider
{
    private readonly Dictionary<Type, string> _tableNames = [];
    private Dictionary<Guid, string> _namesCache = [];
    private HashSet<string> _namesUsed = [];

    public NameProviderInternal()
    {
    }

    private NameProviderInternal(Dictionary<Type, string> tableNames)
    {
        _tableNames = tableNames;
    }

    public void Dispose()
    {
        _namesCache = [];
        _namesUsed = [];
    }

    public string GetName<T>(DvlEntityWrapper<T> entity) where T : DvlSqlEntityBase
    {
        return _namesCache.TryGetValue(entity.GetIdentifier(), out var name)
            ? name
            : CreateName<T>(entity.GetIdentifier());
    }

    public string GetName(DvlEntityWrapper entity)
    {
        if (!typeof(DvlSqlEntityBase).IsAssignableFrom(entity.Type))
            throw new ArgumentException("Entity.Type is not a DvlSqlEntityBase");

        return _namesCache.TryGetValue(entity.Identifier, out var name)
            ? name
            : CreateName(entity.Type, entity.Identifier);
    }

    public string GetName<T, TValue>(DvlEntityWrapper<T> entity, Expression<Func<T, TValue>> propertySelector)
        where T : DvlSqlEntityBase
    {
        return $"{GetName(entity)}.{INameProvider.GetPrimitiveMemberName(propertySelector)}";
    }

    public string GetName<T>(DvlEntityWrapper<T> entity, PropertyInfo propertyInfo)
        where T : DvlSqlEntityBase
    {
        return $"{GetName(entity)}.{INameProvider.GetPrimitiveMemberName(propertyInfo)}";
    }

    public string GetName(DvlEntityWrapper entity, PropertyInfo propertyInfo)
    {
        if (!typeof(DvlSqlEntityBase).IsAssignableFrom(entity.Type))
            throw new ArgumentException("Entity type is not derived from DvlSqlEntityBase");

        return $"{GetName(entity.Type, entity.Identifier)}.{INameProvider.GetPrimitiveMemberName(propertyInfo)}";
    }

    public string GetName<T>(Guid identifier) where T : DvlSqlEntityBase => GetName(typeof(T), identifier);

    public string GetName(Type type, Guid identifier)
    {
        if (!typeof(DvlSqlEntityBase).IsAssignableFrom(type))
            throw new ArgumentException("Type must be derived from DvlSqlEntityBase");

        return _namesCache.TryGetValue(identifier, out var name) ? name : CreateName(type, identifier);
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
        var attr = EntityRelationshipHelper.GetAttribute<NameAttribute>(property);
        _tableNames.Add(property.PropertyType.GenericTypeArguments[0], attr?.Name ?? property.Name);
    }

    public INameProvider Copy() => new NameProviderInternal(_tableNames);

    private string CreateName<T>(Guid identifier) => CreateName(typeof(T), identifier);

    private string CreateName(Type type, Guid identifier)
    {
        if (_namesCache.ContainsKey(identifier))
            throw new ArgumentException("identifier is already used", nameof(identifier));

        string firstSymbol = type.Name[0].ToString().ToLower();

        int i = 1;
        string name = firstSymbol + i;
        while (!_namesUsed.Add(name))
            name = firstSymbol + ++i;

        _namesCache[identifier] = name;

        return name;
    }
}