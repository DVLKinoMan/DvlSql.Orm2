using System.Reflection;
using DvlSql.Expressions;
using Dvali.Orm.Extensions;
using ExpressionHelpers = DvlSql.ExpressionHelpers;

namespace Dvali.Orm.PostgreSql;

internal enum DvlFilterOperator
{
    And,
    Or
}

internal partial class OrmSelectBuilder<TEntity> : IOrmFilterVisitor<TEntity>
    where TEntity : DvlSqlEntityBase
{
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

    private DvlSqlBinaryExpression GetBinaryExpression(
        bool not,
        DvlSqlBinaryExpression binaryExpression) =>
        not ? !binaryExpression : binaryExpression;

    private DvlSqlBinaryExpression GetBinaryExpression(
        DvlFilterOperator filterOperator,
        DvlSqlBinaryExpression exp1,
        DvlSqlBinaryExpression exp2) =>
        filterOperator switch
        {
            DvlFilterOperator.Or => exp1 | exp2,
            DvlFilterOperator.And => exp1 & exp2,
            _ => throw new NotImplementedException()
        };

    public DvlSqlBinaryExpression Visit(DvlAndFilter andFilter)
    {
        var op = andFilter.Not ? DvlFilterOperator.Or : DvlFilterOperator.And;
        DvlSqlBinaryExpression binaryExp = new DvlSqlBinaryEmptyExpression();

        for (var i = 0; i < andFilter.InnerFilters.Count; i++)
        {
            var innerFilter = andFilter.InnerFilters[i];
            if (andFilter.Not)
                innerFilter.NotOnThis();
            if (i == 0)
                binaryExp &= innerFilter.Accept(this);
            else binaryExp = GetBinaryExpression(op, binaryExp, innerFilter.Accept(this));
        }

        return binaryExp;
    }

    public DvlSqlBinaryExpression Visit(DvlOrFilter orFilter)
    {
        var op = orFilter.Not ? DvlFilterOperator.And : DvlFilterOperator.Or;
        DvlSqlBinaryExpression binaryExp = new DvlSqlBinaryEmptyExpression();

        for (var i = 0; i < orFilter.InnerFilters.Count; i++)
        {
            var innerFilter = orFilter.InnerFilters[i];
            if (orFilter.Not)
                innerFilter.NotOnThis();
            if (i == 0)
                binaryExp &= innerFilter.Accept(this);
            else binaryExp = GetBinaryExpression(op, binaryExp, innerFilter.Accept(this));
        }

        return binaryExp;
    }

    public DvlSqlBinaryExpression Visit<TValue>(DvlContainsCollectionFilter<TValue> filter)
    {
        var entityWrapper = AddJoin(filter);

        if (!filter.ContainsAll)
            return GetBinaryExpression(
                filter.Not,
                ExpressionHelpers.InExp(_nameProvider.GetName(entityWrapper, _filterProps[filter]),
                    filter.ChooseFrom.Select(v => ExpressionHelpers.ConstantExp(v)).ToArray<DvlSqlExpression>()));
        // else
        //     _binaryExpression &= ExpressionHelpers.AllExp(_nameProvider.GetName(entityWrapper, _filterProps[filter]),
        //         filter.ChooseFrom.Select(v => ExpressionHelpers.ConstantExp(v)).ToArray<DvlSqlExpression>());
        throw new NotImplementedException();
    }

    public DvlSqlBinaryExpression Visit<TValue>(DvlExactMatchFilter<TValue> filter)
    {
        var entityWrapper = AddJoin(filter);

        // if (filter.Exact != null)
        // {
        DvlSqlBinaryExpression binaryExp = filter.Exact switch
        {
            int intValue => ExpressionHelpers.MemberExpInt(_nameProvider.GetName(entityWrapper,
                _filterProps[filter])) == intValue,
            Guid guidValue => ExpressionHelpers.MemberExpGuid(_nameProvider.GetName(entityWrapper,
                _filterProps[filter])) == guidValue,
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

        return GetBinaryExpression(filter.Not, binaryExp);
        //}
    }

    public DvlSqlBinaryExpression Visit(DvlPatternStringFilter filter)
    {
        if (filter.Pattern == null)
            return Visit<string>(filter);

        var entityWrapper = AddJoin(filter);

        return GetBinaryExpression(
            filter.Not,
            ExpressionHelpers.LikeExp(_nameProvider.GetName(entityWrapper, _filterProps[filter]), filter.Pattern));
    }

    public DvlSqlBinaryExpression Visit<TValue>(DvlRangeFilter<TValue> filter) where TValue : struct
    {
        var entityWrapper = AddJoin(filter);

        DvlSqlBinaryExpression binaryExp = new DvlSqlBinaryEmptyExpression();

        if (filter.Exact != null)
        {
            binaryExp = filter.Exact switch
            {
                int intValue => ExpressionHelpers.MemberExpInt(_nameProvider.GetName(entityWrapper,
                    _filterProps[filter])) == intValue,
                Guid guidValue => ExpressionHelpers.MemberExpGuid(_nameProvider.GetName(entityWrapper,
                    _filterProps[filter])) == guidValue,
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

            return GetBinaryExpression(filter.Not, binaryExp);
        }

        if (filter.Start != null)
            binaryExp = (filter.Start, filter.IncludingEnds) switch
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

        if (filter.End != null)
        {
            DvlSqlBinaryExpression binaryExpEnd = (filter.End, filter.IncludingEnds) switch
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

            binaryExp &= binaryExpEnd;
        }
        
        binaryExp = GetBinaryExpression(filter.Not, binaryExp);

        return binaryExp;
    }

    public IEntitySkipTakable<TEntity> GetExecutable(DvlSqlBinaryExpression binaryExp)
    {
        return (IEntitySkipTakable<TEntity>)ReflectionHelpers.CallGenericMethod(this,
            nameof(SelectKey),
            _ => true,
            [
                _queryableWithoutAliasObjectType
            ],
            binaryExp,
            _queryableWithoutAliasObject)!;
    }

    public IEntitySkipTakable<TEntity> GetExecutable(DvlSqlBinaryExpression binaryExp,
        List<string> includes)
    {
        return (IEntitySkipTakable<TEntity>)ReflectionHelpers.CallGenericMethod(this,
            nameof(SelectKeyWithIncludes),
            _ => true,
            [
                _queryableWithoutAliasObjectType
            ],
            binaryExp,
            _queryableWithoutAliasObject,
            includes)!;
    }

    public IEntitySkipTakable<TEntity> GetExecutable(DvlSqlBinaryExpression binaryExp,
        Func<IIncludeGrouping<TEntity>, IIncludeGrouping<TEntity>> includes)
    {
        return (IEntitySkipTakable<TEntity>)ReflectionHelpers.CallGenericMethod(this,
            nameof(SelectKeyWithIncludesFunc),
            _ => true,
            [
                _queryableWithoutAliasObjectType
            ],
            binaryExp,
            _queryableWithoutAliasObject,
            includes)!;
    }

    private IEntitySkipTakable<TEntity> SelectKey<TCurrEntity>(
        DvlSqlBinaryExpression binaryExp,
        IDvlQueryableWithoutAlias<TCurrEntity> queryableWithoutAlias)
        where TCurrEntity : DvlSqlEntityBase
    {
        return queryableWithoutAlias.Where(binaryExp)
            .GroupBy(_entityWrapper)
            .SelectKey();
    }

    private IEntitySkipTakable<TEntity> SelectKeyWithIncludes<TCurrEntity>(
        DvlSqlBinaryExpression binaryExp,
        IDvlQueryableWithoutAlias<TCurrEntity> queryableWithoutAlias,
        List<string> includes)
        where TCurrEntity : DvlSqlEntityBase
    {
        var gr = queryableWithoutAlias.Where(binaryExp)
            .GroupBy(_entityWrapper);

        foreach (var include in includes)
            gr = gr.Include(include);

        return gr.SelectKey();
    }

    private IEntitySkipTakable<TEntity> SelectKeyWithIncludesFunc<TCurrEntity>(
        DvlSqlBinaryExpression binaryExp,
        IDvlQueryableWithoutAlias<TCurrEntity> queryableWithoutAlias,
        Func<IIncludeGrouping<TEntity>, IIncludeGrouping<TEntity>> includesFunc)
        where TCurrEntity : DvlSqlEntityBase
    {
        var gr = queryableWithoutAlias.Where(binaryExp)
            .GroupBy(_entityWrapper);

        includesFunc(gr);

        return gr.SelectKey();
    }

    private DvlEntityWrapper AddJoin(DvlFilter filter)
    {
        var (entityWrapper, property) = AddJoin(filter.PropertyNames);
        _filterProps[filter] = property;

        return entityWrapper;
    }

    private (DvlEntityWrapper EntityWrapper, PropertyInfo Property) AddJoin(string[] propertyNames)
    {
        if (propertyNames.Length < 2)
            return (_entityWrapper.GetStruct(), GetProperty(_rootDict, propertyNames[0]));

        // first hop from TEntity
        var outer = GetProperty(_rootDict, propertyNames[0]);

        var entityWrapper = (DvlEntityWrapper)ReflectionHelpers.CallGenericMethod(this,
            nameof(AddGenericJoin),
            _ => true,
            [
                _queryableWithoutAliasObjectType, typeof(TEntity), outer.GetRealType()
            ],
            _queryableWithoutAliasObject, _entityWrapper, null, outer,
            _propertyWrappersDict,
            _wrappersDict)!;

        for (int i = 1; i < propertyNames.Length - 1; i++)
        {
            var outerType = outer.GetRealType();
            var inner = GetProperty(GetDict(outerType, _dictCache), propertyNames[i]);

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

        return (entityWrapper, GetProperty(GetDict(outer.GetRealType(), _dictCache), propertyNames[^1]));
    }

    private static PropertyInfo GetProperty(IReadOnlyDictionary<string, PropertyInfo> properties, string name) =>
        properties.TryGetValue(name, out var property)
            ? property
            : throw new InvalidOperationException($"Property with the name: {name} was not found");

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