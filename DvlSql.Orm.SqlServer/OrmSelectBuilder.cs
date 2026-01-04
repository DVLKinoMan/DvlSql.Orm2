using System.Reflection;
using DvlSql.Expressions;
using DvlSql.Orm.Extensions;

namespace DvlSql.Orm.SqlServer;

internal class OrmSelectBuilder<TEntity> : IOrmFilterVisitor<TEntity>
    where TEntity : DvlSqlEntityBase
{
    private readonly DvlSqlBinaryExpression _binaryExpression = new DvlSqlBinaryEmptyExpression();
    private readonly Dictionary<Type, IReadOnlyDictionary<string, PropertyInfo>> _dictCache = [];
    private readonly IReadOnlyDictionary<string, PropertyInfo> _rootDict;
    private readonly DvlSqlDbContext _context;
    private readonly DvlEntityWrapper<TEntity> _entityWrapper;
    private readonly Dictionary<(PropertyInfo, PropertyInfo), object> _wrappersDict = [];
    private readonly Dictionary<PropertyInfo, object> _propertyWrappersDict = [];
    private object _queryableWithoutAliasObject;
    private Type _queryableWithoutAliasObjectType;

    public OrmSelectBuilder(DvlSqlDbContext context)
    {
        _rootDict = GetDict(typeof(TEntity), _dictCache);
        _context = context;
        var dbSet = _context.GetDbSet<TEntity>();
        _queryableWithoutAliasObject = dbSet.As(out _entityWrapper);
        _queryableWithoutAliasObjectType = typeof(TEntity);
    }

    public void Visit<TValue>(DvlContainsCollectionFilter<TValue> filter)
    {
        AddJoin(filter);
        throw new NotImplementedException();
    }

    public void Visit<TValue>(DvlExactMatchFilter<TValue> filter)
    {
        AddJoin(filter);
        throw new NotImplementedException();
    }

    public void Visit<TValue>(DvlRangeFilter<TValue> filter) where TValue : struct
    {
        AddJoin(filter);

        if (filter.Exact != null)
        {
            _binaryExpression &=
        }
    }

    public ISkipTakable<TEntity> GetExecutable()
    {
        return (ISkipTakable<TEntity>)ReflectionHelpers.CallGenericMethod(this,
            nameof(SelectKey),
            _ => true,
            [
                _queryableWithoutAliasObjectType
            ],
            _queryableWithoutAliasObject)!;
    }

    private ISkipTakable<TEntity> SelectKey<TCurrEntity>(IDvlQueryableWithoutAlias<TCurrEntity> queryableWithoutAlias)
        where TCurrEntity : DvlSqlEntityBase
    {
        return queryableWithoutAlias.Where(_binaryExpression)
            .GroupBy(_entityWrapper)
            .SelectKey();
    }

    private void AddJoin(DvlFilter filter)
    {
        if (filter.PropertyNames.Length < 2)
            return;

        // first hop from TEntity
        if (!_rootDict.TryGetValue(filter.PropertyNames[0], out var outer))
            throw new InvalidOperationException(
                $"Property with the name: {filter.PropertyNames[0]} was not found");

        ReflectionHelpers.CallGenericMethod(this,
            nameof(AddGenericJoin),
            _ => true,
            [
                _queryableWithoutAliasObjectType, typeof(TEntity), outer.GetRealType()
            ],
            _queryableWithoutAliasObject, _entityWrapper, null, outer,
            _propertyWrappersDict,
            _wrappersDict);

        for (int i = 1; i < filter.PropertyNames.Length; i++)
        {
            var outerType = outer.GetRealType();
            var dict = GetDict(outerType, _dictCache);

            if (!dict.TryGetValue(filter.PropertyNames[i], out var inner))
                throw new InvalidOperationException(
                    $"Property with the name: {filter.PropertyNames[i]} was not found");

            ReflectionHelpers.CallGenericMethod(this,
                nameof(AddGenericJoin),
                _ => true,
                [
                    _queryableWithoutAliasObjectType, outerType, inner.GetRealType()
                ],
                _queryableWithoutAliasObject,
                _propertyWrappersDict[outer],
                outer,
                inner,
                _propertyWrappersDict,
                _wrappersDict);
            outer = inner;
        }
    }

    private void AddGenericJoin<TSelect, TOuter, TInner>(
        IDvlQueryableWithoutAlias<TSelect> select,
        DvlEntityWrapper<TOuter> outerEntityWrapper,
        PropertyInfo? outerProperty,
        PropertyInfo innerProperty,
        Dictionary<PropertyInfo, object> propertyWrappersDict,
        Dictionary<(PropertyInfo?, PropertyInfo), object> wrappersDict)
        where TSelect : DvlSqlEntityBase
        where TOuter : DvlSqlEntityBase
        where TInner : DvlSqlEntityBase
    {
        var dbSet = _context.GetDbSet<TInner>();
        var dictKey = (outerProperty, innerProperty);
        if (!wrappersDict.ContainsKey(dictKey))
        {
            _queryableWithoutAliasObject = select.LeftJoin(outerEntityWrapper, dbSet, out var innerEntityWrapper);
            _queryableWithoutAliasObjectType = typeof(TInner);
            wrappersDict[dictKey] = innerEntityWrapper;
            propertyWrappersDict[innerProperty] = innerEntityWrapper;
        }
    }

    private static IReadOnlyDictionary<string, PropertyInfo> GetDict(
        Type type,
        Dictionary<Type, IReadOnlyDictionary<string, PropertyInfo>> cache)
    {
        if (cache.TryGetValue(type, out var dict))
            return dict;
        dict = PropertyHelpers.GetPropertyNamesDictionary(type);
        cache[type] = dict;
        return dict;
    }
}