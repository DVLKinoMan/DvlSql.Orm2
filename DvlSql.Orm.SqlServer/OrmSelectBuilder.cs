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
    private readonly Queue<(PropertyInfo? Outer, PropertyInfo Inner)> _joins = [];
    private readonly DvlSqlDbContext _context;
    private readonly DvlEntityWrapper<TEntity> _entityWrapper;
    private IAliasResult<TEntity> _aliasResult;

    public OrmSelectBuilder(DvlSqlDbContext context)
    {
        _rootDict = GetDict(typeof(TEntity), _dictCache);
        _context = context;
        var dbSet = _context.GetDbSet<TEntity>();
        _aliasResult = dbSet.As(out _entityWrapper);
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
            _binaryExpression&=
        }
    }

    public ISkipTakable<TEntity> GetExecutable()
    {
        Dictionary<(PropertyInfo, PropertyInfo), object> wrappersDict = [];
        Dictionary<PropertyInfo, object> propertyWrappersDict = [];
        
        if (_joins.TryDequeue(out var nextJoin))
            _aliasResult = (IAliasResult<TEntity>)ReflectionHelpers.CallGenericMethod(this,
                nameof(AddJoins),
                _ => true,
                [
                    typeof(TEntity), typeof(TEntity),
                    nextJoin.Inner.GetRealType(), _joins.Last().Outer!.GetRealType()
                ],
                _aliasResult, _entityWrapper, null, nextJoin.Inner,
                propertyWrappersDict,
                wrappersDict)!;

        return _aliasResult.Where(_binaryExpression)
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

        _joins.Enqueue((null, outer));
        _aliasResult.LeftJoin(outerEntityWrapper, dbSet, out var innerEntityWrapper);

        for (int i = 1; i < filter.PropertyNames.Length; i++)
        {
            var outerType = outer.GetRealType();
            var dict = GetDict(outerType, _dictCache);

            if (!dict.TryGetValue(filter.PropertyNames[i], out var inner))
                throw new InvalidOperationException(
                    $"Property with the name: {filter.PropertyNames[i]} was not found");

            _joins.Enqueue((outer, inner));
            outer = inner;
        }
    }
    
    private IFilterable<TFilterable> AddJoins<TSelect, TOuter, TInner, TFilterable>(
        IDvlQueryableWithoutAlias<TSelect> select,
        DvlEntityWrapper<TOuter> outerEntityWrapper,
        PropertyInfo? outerProperty,
        PropertyInfo innerProperty,
        Dictionary<PropertyInfo, object> propertyWrappersDict,
        Dictionary<(PropertyInfo?, PropertyInfo), object> wrappersDict)
        where TOuter : DvlSqlEntityBase
        where TInner : DvlSqlEntityBase
        where TFilterable : DvlSqlEntityBase
        where TSelect : DvlSqlEntityBase
    {
        var dbSet = _context.GetDbSet<TInner>();
        var dictKey = (outerProperty, innerProperty);
        if (!wrappersDict.ContainsKey(dictKey))
        {
            var result = select.LeftJoin(outerEntityWrapper, dbSet, out var innerEntityWrapper);
            wrappersDict[dictKey] = innerEntityWrapper;
            propertyWrappersDict[innerProperty] = innerEntityWrapper;

            if (!_joins.TryDequeue(out var nextJoin))
                return (IFilterable<TFilterable>)result;

            var (nextJoinOuterProp, nextJoinInnerProp) = nextJoin;

            return (IFilterable<TFilterable>)ReflectionHelpers.CallGenericMethod(this,
                nameof(AddJoins),
                _ => true,
                [
                    typeof(TInner), nextJoinOuterProp?.GetRealType() ?? typeof(TEntity),
                    nextJoinInnerProp.GetRealType(), typeof(TFilterable)
                ],
                result, innerEntityWrapper, nextJoinOuterProp, nextJoinInnerProp, propertyWrappersDict,
                wrappersDict)!;
        }
        else
        {
            if (!_joins.TryDequeue(out var nextJoin))
                return (IFilterable<TFilterable>)select;

            var (nextJoinOuterProp, nextJoinInnerProp) = nextJoin;

            return (IFilterable<TFilterable>)ReflectionHelpers.CallGenericMethod(this,
                nameof(AddJoins),
                _ => true,
                [
                    typeof(TSelect), nextJoinOuterProp?.GetRealType() ?? typeof(TEntity),
                    nextJoinInnerProp.GetRealType(), typeof(TFilterable)
                ],
                select,
                nextJoinOuterProp == null ? _entityWrapper : propertyWrappersDict[nextJoinOuterProp],
                nextJoinOuterProp,
                nextJoinInnerProp,
                propertyWrappersDict, wrappersDict)!;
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