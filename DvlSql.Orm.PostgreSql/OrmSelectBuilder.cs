using System.Reflection;
using DvlSql.Expressions;
using DvlSql.Orm.Extensions;

namespace DvlSql.Orm.PostgreSql;

internal class OrmSelectBuilder<TEntity> : IOrmFilterVisitor<TEntity>
    where TEntity : DvlSqlEntityBase
{
    private DvlSqlBinaryExpression _binaryExpression = new DvlSqlBinaryEmptyExpression();
    private readonly Dictionary<Type, IReadOnlyDictionary<string, PropertyInfo>> _dictCache = [];
    private readonly IReadOnlyDictionary<string, PropertyInfo> _rootDict;
    private readonly DvlSqlDbContext _context;
    private readonly INameProvider _nameProvider;
    private readonly DvlEntityWrapper<TEntity> _entityWrapper;
    private readonly Dictionary<(PropertyInfo, PropertyInfo), DvlEntityWrapper> _wrappersDict = [];
    private readonly Dictionary<PropertyInfo, object> _propertyWrappersDict = [];
    private object _queryableWithoutAliasObject;
    private Type _queryableWithoutAliasObjectType;
    private readonly Dictionary<DvlFilter, PropertyInfo> _filterProps = [];

    public OrmSelectBuilder(DvlSqlDbContext context, INameProvider nameProvider)
    {
        _rootDict = GetDict(typeof(TEntity), _dictCache);
        _context = context;
        _nameProvider = nameProvider;
        var dbSet = _context.GetDbSet<TEntity>();
        _queryableWithoutAliasObject = dbSet.As(out _entityWrapper);
        _queryableWithoutAliasObjectType = typeof(TEntity);
    }

    private void AddToBinaryExpression(
        DvlFilterOperator filterOperator,
        bool not,
        DvlSqlBinaryExpression binaryExpression)
    {
        switch (filterOperator)
        {
            case DvlFilterOperator.None or DvlFilterOperator.And:
                _binaryExpression &= not ? !binaryExpression : binaryExpression;
                break;
            case DvlFilterOperator.Or:
                _binaryExpression |= not ? !binaryExpression : binaryExpression;
                break;
        }
    }

    public void Visit(DvlAndFilter andFilter)
    {
        var op = andFilter.Not ? DvlFilterOperator.Or : DvlFilterOperator.And;

        for (var i = 0; i < andFilter.InnerFilters.Count; i++)
        {
            var innerFilter = andFilter.InnerFilters[i];
            if (andFilter.Not)
                innerFilter.NotOnThis();
            if (i != 0)
                innerFilter.FilterOperator = op;
            innerFilter.Accept(this);
        }
    }

    public void Visit(DvlOrFilter orFilter)
    {
        var op = orFilter.Not ? DvlFilterOperator.And : DvlFilterOperator.Or;

        for (var i = 0; i < orFilter.InnerFilters.Count; i++)
        {
            var innerFilter = orFilter.InnerFilters[i];
            if (orFilter.Not)
                innerFilter.NotOnThis();
            if (i != 0)
                innerFilter.FilterOperator = op;
            innerFilter.Accept(this);
        }
    }

    public void Visit<TValue>(DvlContainsCollectionFilter<TValue> filter)
    {
        var entityWrapper = AddJoin(filter);

        if (!filter.ContainsAll)
            AddToBinaryExpression(
                filter.FilterOperator,
                filter.Not,
                ExpressionHelpers.InExp(_nameProvider.GetName(entityWrapper, _filterProps[filter]),
                    filter.ChooseFrom.Select(v => ExpressionHelpers.ConstantExp(v)).ToArray<DvlSqlExpression>()));
        // else
        //     _binaryExpression &= ExpressionHelpers.AllExp(_nameProvider.GetName(entityWrapper, _filterProps[filter]),
        //         filter.ChooseFrom.Select(v => ExpressionHelpers.ConstantExp(v)).ToArray<DvlSqlExpression>());
    }

    public void Visit<TValue>(DvlExactMatchFilter<TValue> filter)
    {
        var entityWrapper = AddJoin(filter);

        // if (filter.Exact != null)
        // {
        DvlSqlBinaryExpression binaryExp = filter.Exact switch
        {
            int intValue => ExpressionHelpers.MemberExpInt(_nameProvider.GetName(entityWrapper,
                _filterProps[filter])) == intValue,
            string stringValue => ExpressionHelpers.MemberExpString(_nameProvider.GetName(entityWrapper,
                _filterProps[filter])) == stringValue,
            long longValue => ExpressionHelpers.MemberExpLong(_nameProvider.GetName(entityWrapper,
                _filterProps[filter])) == longValue,
            double doubleValue => ExpressionHelpers.MemberExpDouble(_nameProvider.GetName(entityWrapper,
                _filterProps[filter])) == doubleValue,
            decimal decimalValue => ExpressionHelpers.MemberExpDecimal(_nameProvider.GetName(entityWrapper,
                _filterProps[filter])) == decimalValue,
            DateTime datetimeValue => ExpressionHelpers.MemberExpDateTime(_nameProvider.GetName(entityWrapper,
                _filterProps[filter])) == datetimeValue,
            bool booleanValue => ExpressionHelpers.MemberExpBool(_nameProvider.GetName(entityWrapper,
                _filterProps[filter])) == booleanValue,
            byte byteValue => ExpressionHelpers.MemberExpByte(_nameProvider.GetName(entityWrapper,
                _filterProps[filter])) == byteValue,
            _ => throw new NotImplementedException()
        };

        AddToBinaryExpression(filter.FilterOperator, filter.Not, binaryExp);
        //}
    }

    public void Visit<TValue>(DvlRangeFilter<TValue> filter) where TValue : struct
    {
        var entityWrapper = AddJoin(filter);

        if (filter.Exact != null)
        {
            DvlSqlBinaryExpression binaryExp = filter.Exact switch
            {
                int intValue => ExpressionHelpers.MemberExpInt(_nameProvider.GetName(entityWrapper,
                    _filterProps[filter])) == intValue,
                long longValue => ExpressionHelpers.MemberExpLong(_nameProvider.GetName(entityWrapper,
                    _filterProps[filter])) == longValue,
                double doubleValue => ExpressionHelpers.MemberExpDouble(_nameProvider.GetName(entityWrapper,
                    _filterProps[filter])) == doubleValue,
                decimal decimalValue => ExpressionHelpers.MemberExpDecimal(_nameProvider.GetName(entityWrapper,
                    _filterProps[filter])) == decimalValue,
                DateTime datetimeValue => ExpressionHelpers.MemberExpDateTime(_nameProvider.GetName(entityWrapper,
                    _filterProps[filter])) == datetimeValue,
                bool booleanValue => ExpressionHelpers.MemberExpBool(_nameProvider.GetName(entityWrapper,
                    _filterProps[filter])) == booleanValue,
                byte byteValue => ExpressionHelpers.MemberExpByte(_nameProvider.GetName(entityWrapper,
                    _filterProps[filter])) == byteValue,
                _ => throw new NotImplementedException()
            };
            AddToBinaryExpression(filter.FilterOperator, filter.Not, binaryExp);

            return;
        }

        if (filter.Start != null)
        {
            DvlSqlBinaryExpression binaryExp = (filter.Start, filter.IncludingEnds) switch
            {
                (int intValue, true) => ExpressionHelpers.MemberExpInt(_nameProvider.GetName(entityWrapper,
                    _filterProps[filter])) >= intValue,
                (int intValue, false) => ExpressionHelpers.MemberExpInt(_nameProvider.GetName(entityWrapper,
                    _filterProps[filter])) > intValue,
                (long longValue, true) => ExpressionHelpers.MemberExpLong(_nameProvider.GetName(entityWrapper,
                    _filterProps[filter])) >= longValue,
                (long longValue, false) => ExpressionHelpers.MemberExpLong(_nameProvider.GetName(entityWrapper,
                    _filterProps[filter])) > longValue,
                (double doubleValue, true) => ExpressionHelpers.MemberExpDouble(_nameProvider.GetName(entityWrapper,
                    _filterProps[filter])) >= doubleValue,
                (double doubleValue, false) => ExpressionHelpers.MemberExpDouble(_nameProvider.GetName(entityWrapper,
                    _filterProps[filter])) > doubleValue,
                (decimal decimalValue, true) => ExpressionHelpers.MemberExpDecimal(_nameProvider.GetName(entityWrapper,
                    _filterProps[filter])) >= decimalValue,
                (decimal decimalValue, false) => ExpressionHelpers.MemberExpDecimal(_nameProvider.GetName(entityWrapper,
                    _filterProps[filter])) > decimalValue,
                (DateTime datetimeValue, true) => ExpressionHelpers.MemberExpDateTime(_nameProvider.GetName(
                    entityWrapper,
                    _filterProps[filter])) >= datetimeValue,
                (DateTime datetimeValue, false) => ExpressionHelpers.MemberExpDateTime(_nameProvider.GetName(
                    entityWrapper,
                    _filterProps[filter])) > datetimeValue,
                (byte byteValue, true) => ExpressionHelpers.MemberExpByte(_nameProvider.GetName(entityWrapper,
                    _filterProps[filter])) >= byteValue,
                (byte byteValue, false) => ExpressionHelpers.MemberExpByte(_nameProvider.GetName(entityWrapper,
                    _filterProps[filter])) > byteValue,
                _ => throw new NotImplementedException()
            };

            AddToBinaryExpression(filter.FilterOperator, filter.Not, binaryExp);
        }

        if (filter.End != null)
        {
            DvlSqlBinaryExpression binaryExp = (filter.End, filter.IncludingEnds) switch
            {
                (int intValue, true) => ExpressionHelpers.MemberExpInt(_nameProvider.GetName(entityWrapper,
                    _filterProps[filter])) <= intValue,
                (int intValue, false) => ExpressionHelpers.MemberExpInt(_nameProvider.GetName(entityWrapper,
                    _filterProps[filter])) < intValue,
                (long longValue, true) => ExpressionHelpers.MemberExpLong(_nameProvider.GetName(entityWrapper,
                    _filterProps[filter])) <= longValue,
                (long longValue, false) => ExpressionHelpers.MemberExpLong(_nameProvider.GetName(entityWrapper,
                    _filterProps[filter])) < longValue,
                (double doubleValue, true) => ExpressionHelpers.MemberExpDouble(_nameProvider.GetName(entityWrapper,
                    _filterProps[filter])) <= doubleValue,
                (double doubleValue, false) => ExpressionHelpers.MemberExpDouble(_nameProvider.GetName(entityWrapper,
                    _filterProps[filter])) < doubleValue,
                (decimal decimalValue, true) => ExpressionHelpers.MemberExpDecimal(_nameProvider.GetName(entityWrapper,
                    _filterProps[filter])) <= decimalValue,
                (decimal decimalValue, false) => ExpressionHelpers.MemberExpDecimal(_nameProvider.GetName(entityWrapper,
                    _filterProps[filter])) < decimalValue,
                (DateTime datetimeValue, true) => ExpressionHelpers.MemberExpDateTime(_nameProvider.GetName(
                    entityWrapper,
                    _filterProps[filter])) <= datetimeValue,
                (DateTime datetimeValue, false) => ExpressionHelpers.MemberExpDateTime(_nameProvider.GetName(
                    entityWrapper,
                    _filterProps[filter])) < datetimeValue,
                (byte byteValue, true) => ExpressionHelpers.MemberExpByte(_nameProvider.GetName(entityWrapper,
                    _filterProps[filter])) <= byteValue,
                (byte byteValue, false) => ExpressionHelpers.MemberExpByte(_nameProvider.GetName(entityWrapper,
                    _filterProps[filter])) < byteValue,
                _ => throw new NotImplementedException()
            };

            AddToBinaryExpression(filter.FilterOperator, filter.Not, binaryExp);
        }
    }

    public IEntitySkipTakable<TEntity> GetExecutable()
    {
        return (IEntitySkipTakable<TEntity>)ReflectionHelpers.CallGenericMethod(this,
            nameof(SelectKey),
            _ => true,
            [
                _queryableWithoutAliasObjectType
            ],
            _queryableWithoutAliasObject)!;
    }

    public IEntitySkipTakable<TEntity> GetExecutable(List<string> includes)
    {
        return (IEntitySkipTakable<TEntity>)ReflectionHelpers.CallGenericMethod(this,
            nameof(SelectKeyWithIncludes),
            _ => true,
            [
                _queryableWithoutAliasObjectType
            ],
            _queryableWithoutAliasObject,
            includes)!;
    }

    public IEntitySkipTakable<TEntity> GetExecutable(
        Func<IIncludeGrouping<TEntity>, IIncludeGrouping<TEntity>> includes)
    {
        return (IEntitySkipTakable<TEntity>)ReflectionHelpers.CallGenericMethod(this,
            nameof(SelectKeyWithIncludesFunc),
            _ => true,
            [
                _queryableWithoutAliasObjectType
            ],
            _queryableWithoutAliasObject,
            includes)!;
    }

    private IEntitySkipTakable<TEntity> SelectKey<TCurrEntity>(
        IDvlQueryableWithoutAlias<TCurrEntity> queryableWithoutAlias)
        where TCurrEntity : DvlSqlEntityBase
    {
        return queryableWithoutAlias.Where(_binaryExpression)
            .GroupBy(_entityWrapper)
            .SelectKey();
    }

    private IEntitySkipTakable<TEntity> SelectKeyWithIncludes<TCurrEntity>(
        IDvlQueryableWithoutAlias<TCurrEntity> queryableWithoutAlias,
        List<string> includes)
        where TCurrEntity : DvlSqlEntityBase
    {
        var gr = queryableWithoutAlias.Where(_binaryExpression)
            .GroupBy(_entityWrapper);

        foreach (var include in includes)
            gr = gr.Include(include);

        return gr.SelectKey();
    }

    private IEntitySkipTakable<TEntity> SelectKeyWithIncludesFunc<TCurrEntity>(
        IDvlQueryableWithoutAlias<TCurrEntity> queryableWithoutAlias,
        Func<IIncludeGrouping<TEntity>, IIncludeGrouping<TEntity>> includesFunc)
        where TCurrEntity : DvlSqlEntityBase
    {
        var gr = queryableWithoutAlias.Where(_binaryExpression)
            .GroupBy(_entityWrapper);

        includesFunc(gr);

        return gr.SelectKey();
    }

    private DvlEntityWrapper AddJoin(DvlFilter filter)
    {
        if (filter.PropertyNames.Length < 2)
        {
            _filterProps[filter] = _rootDict[filter.PropertyNames[0]];
            return _entityWrapper.GetStruct();
        }

        // first hop from TEntity
        if (!_rootDict.TryGetValue(filter.PropertyNames[0], out var outer))
            throw new InvalidOperationException(
                $"Property with the name: {filter.PropertyNames[0]} was not found");

        var entityWrapper = (DvlEntityWrapper)ReflectionHelpers.CallGenericMethod(this,
            nameof(AddGenericJoin),
            _ => true,
            [
                _queryableWithoutAliasObjectType, typeof(TEntity), outer.GetRealType()
            ],
            _queryableWithoutAliasObject, _entityWrapper, null, outer,
            _propertyWrappersDict,
            _wrappersDict)!;

        for (int i = 1; i < filter.PropertyNames.Length - 1; i++)
        {
            var outerType = outer.GetRealType();
            var dict = GetDict(outerType, _dictCache);

            if (!dict.TryGetValue(filter.PropertyNames[i], out var inner))
                throw new InvalidOperationException(
                    $"Property with the name: {filter.PropertyNames[i]} was not found");

            entityWrapper = (DvlEntityWrapper)ReflectionHelpers.CallGenericMethod(this,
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
                _wrappersDict)!;
            outer = inner;
        }

        _filterProps[filter] = GetDict(outer.GetRealType(), _dictCache)[filter.PropertyNames[^1]];

        return entityWrapper;
    }

    private DvlEntityWrapper AddGenericJoin<TSelect, TOuter, TInner>(
        IDvlQueryableWithoutAlias<TSelect> select,
        DvlEntityWrapper<TOuter> outerEntityWrapper,
        PropertyInfo? outerProperty,
        PropertyInfo innerProperty,
        Dictionary<PropertyInfo, object> propertyWrappersDict,
        Dictionary<(PropertyInfo?, PropertyInfo), DvlEntityWrapper> wrappersDict)
        where TSelect : DvlSqlEntityBase
        where TOuter : DvlSqlEntityBase
        where TInner : DvlSqlEntityBase
    {
        var dbSet = _context.GetDbSet<TInner>();
        var dictKey = (outerProperty, innerProperty);
        if (!wrappersDict.TryGetValue(dictKey, out var eWrapper))
        {
            _queryableWithoutAliasObject = select.LeftJoin(outerEntityWrapper, dbSet, out var innerEntityWrapper);
            _queryableWithoutAliasObjectType = typeof(TInner);
            propertyWrappersDict[innerProperty] = innerEntityWrapper;
            return wrappersDict[dictKey] = innerEntityWrapper.GetStruct();
        }

        return eWrapper;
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