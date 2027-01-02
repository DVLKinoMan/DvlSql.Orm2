using DvlSql.Expressions;
using Dvali.Orm.Extensions;
using static DvlSql.ExpressionHelpers;
using static System.Exts.Extensions;

namespace Dvali.Orm.Implementation;

internal class FullSelectExpressionBuilder(
        string tableName,
        INameProvider nameProvider,
        IDvlSqlCache cache)
    // Dictionary<PropertyInfo, Include>? includes = null)
    : IFullSelectExpressionBuilder
{
    private DvlSqlFullSelectExpression _fullSelect = new(
        new DvlSqlFromWithTableExpression(tableName, true),
        new DvlSqlSelectExpression());

    private readonly INameProvider _nameProvider = nameProvider;

    // private readonly Dictionary<PropertyInfo, Include> _includes = includes ?? [];

    // public FullSelectExpressionBuilder(Type entityType, string tableName, DvlSqlFullSelectExpression fullSelect) :
    //     base()
    // {
    //     FullSelect = fullSelect;
    //     FullSelect.From ??= new DvlSqlFromWithTableExpression(AsExp(tableName, GetTableAlias(entityType)), true);
    // }

    public DvlSqlFullSelectExpression GetFullSelect() => _fullSelect;

    public void AddAliasToFrom(DvlSqlAsExpression alias)
    {
        _fullSelect.From.As = alias;
    }

    public void AddWhere(DvlSqlBinaryExpression binaryExpression)
    {
        _fullSelect.Where = WhereExp(binaryExpression);
    }

    public void AddGroupBy<TKey>(DvlSqlMemberExpression<TKey> member)
    {
        if (_fullSelect.GroupBy is null)
            _fullSelect.GroupBy = new DvlSqlGroupByExpression(GetMemberNames(member));
        else _fullSelect.GroupBy.ParameterNames.AddRange(GetMemberNames(member));
    }

    public void AddGroupByHaving(DvlSqlGroupByBinaryExpression binaryExpression)
    {
        if (_fullSelect.GroupBy is null)
            throw new InvalidOperationException("GroupBy has not been initialized.");

        _fullSelect.GroupBy.BinaryExpression =
            binaryExpression.WithParameters(binaryExpression.Parameters) as DvlSqlGroupByBinaryExpression;
    }

    public void AddJoin<TKey>(string tableName, string tableAliasName, DvlSqlComparisonExpression<TKey> comp)
    {
        _fullSelect.AddJoin(InnerJoinExp($"{tableName} {tableAliasName}", comp));

        // FullSelect.Select = SelectExp(CreateParameters<TResult>(resultSelector), top);
    }

    public void AddLeftJoin<TKey>(string tableName, string tableAliasName, DvlSqlComparisonExpression<TKey> comp)
    {
        _fullSelect.AddJoin(LeftJoinExp($"{tableName} {tableAliasName}", comp));

        // FullSelect.Select = SelectExp(CreateParameters<TResult>(resultSelector), top);
    }

    public void AddRightJoin<TKey>(string tableName, string tableAliasName, DvlSqlComparisonExpression<TKey> comp)
    {
        _fullSelect.AddJoin(RightJoinExp($"{tableName} {tableAliasName}", comp));

        // FullSelect.Select = SelectExp(CreateParameters<TResult>(resultSelector), top);
    }

    private IEnumerable<string> GetMemberNames<T>(DvlSqlMemberExpression<T> exp)
    {
        if (!typeof(DvlSqlEntityBase).IsAssignableFrom(typeof(T)))
        {
            yield return exp.MemberName;
            yield break;
        }

        foreach (var propertyInfo in PropertyHelpers.PrimitiveProperties<T>())
            yield return $"{exp.MemberName}.{_nameProvider.GetPrimitiveMemberName(propertyInfo)}";
    }

    // Unlike brackets, double quotes work in both SQL Server and PostgreSQL
    private static string WithAlias(string column, string alias) => $"{column} AS \"{alias}\"";

    private IEnumerable<string> GetMemberNames<T, TDto>(DvlSqlMemberExpression<T> exp)
        where T : DvlSqlEntityBase
        where TDto : DvlQueryDtoBase<T>
    {
        if (!typeof(DvlSqlEntityBase).IsAssignableFrom(typeof(T)))
        {
            yield return exp.MemberName;
            yield break;
        }

        foreach (var dtoPropertyInfo in PropertyHelpers.PrimitiveProperties<TDto>())
            if (cache.TryGetEntityProperty(typeof(TDto), dtoPropertyInfo, out var entityPropertyInfo))
                yield return WithAlias($"{exp.MemberName}.{_nameProvider.GetPrimitiveMemberName(entityPropertyInfo)}",
                    dtoPropertyInfo.GetPropertyName() ?? dtoPropertyInfo.Name);
    }

    private IEnumerable<string> GetMemberNames<T>(DvlSqlGroupBySelectableExpression<T> exp)
    {
        if (!typeof(DvlSqlEntityBase).IsAssignableFrom(typeof(T)))
        {
            yield return GetExpFunc(exp).Invoke(exp.MemberName);
            yield break;
        }

        foreach (var propertyInfo in PropertyHelpers.PrimitiveProperties<T>())
            yield return GetExpFunc(exp)
                .Invoke($"{exp.MemberName}.{_nameProvider.GetPrimitiveMemberName(propertyInfo)}");

        static Func<string, string> GetExpFunc(DvlSqlGroupBySelectableExpression<T> exp) =>
            exp switch
            {
                DvlSqlAverageExpression<T> => AvgExp,
                DvlSqlCountExpression => CountExp,
                DvlSqlMinExpression<T> => MinExp,
                DvlSqlMaxExpression<T> => MaxExp,
                DvlSqlSumExpression<T> => SumExp,
                DvlSqlGroupByMemberExpression<T> => member => member,
                _ => throw new NotImplementedException("Unknown aggregate function type")
            };
    }

    private IEnumerable<string> GetMemberNames(Include include)
    {
        var realType = include.PropertyInfo.PropertyType.GetRealType();
        if (!typeof(DvlSqlEntityBase).IsAssignableFrom(realType))
            throw new ArgumentException("Type must be derived from DvlSqlEntityBase");

        //todo maybe don't need nameprovider here
        foreach (var propertyInfo in realType.PrimitiveProperties())
            yield return _nameProvider.GetName(include.Entity, propertyInfo);

        foreach (var nextInclude in include.NextIncludes.Where(inc => !inc.IsRoot))
        foreach (var memberName in GetMemberNames(nextInclude))
            yield return memberName;
    }

    private IEnumerable<string> GetMemberNamesForDto(Type dtoPropertyRealType, Include include)
    {
        var entityRealType = include.PropertyInfo.PropertyType.GetRealType();
        if (!typeof(DvlSqlEntityBase).IsAssignableFrom(entityRealType))
            throw new ArgumentException("Type must be derived from DvlSqlEntityBase");

        //todo maybe don't need nameprovider here
        foreach (var dtoPropertyInfo in dtoPropertyRealType.PrimitiveProperties())
            if (cache.TryGetEntityProperty(dtoPropertyRealType, dtoPropertyInfo, out var entityPropertyInfo))
                yield return WithAlias(_nameProvider.GetName(include.Entity, entityPropertyInfo),
                    dtoPropertyInfo.GetPropertyName() ?? dtoPropertyInfo.Name);

        foreach (var nextInclude in include.NextIncludes.Where(inc => !inc.IsRoot))
            if (cache.TryGetDtoProperty(dtoPropertyRealType, nextInclude.PropertyInfo, out var dtoProperty) && dtoProperty.GetRealType() is
                { } nextIncludeRealType)
                foreach (var memberName in GetMemberNamesForDto(nextIncludeRealType, nextInclude))
                    yield return memberName;
    }

    public void AddSelect<TResult>(DvlSqlMemberExpression<TResult> result)
    {
        _fullSelect.Select.AddRange(GetMemberNames(result));
    }

    public void AddSelect<TResult1, TResult2>(DvlSqlMemberExpression<TResult1> result1,
        DvlSqlMemberExpression<TResult2> result2)
    {
        var memberNames = new[]
            {
                GetMemberNames(result1),
                GetMemberNames(result2)
            }
            .SelectMany(member => member);
        _fullSelect.Select.AddRange(memberNames);
    }

    public void AddSelect<TResult1, TResult2, TResult3>(DvlSqlMemberExpression<TResult1> result1,
        DvlSqlMemberExpression<TResult2> result2,
        DvlSqlMemberExpression<TResult3> result3)
    {
        var memberNames = new[]
            {
                GetMemberNames(result1),
                GetMemberNames(result2),
                GetMemberNames(result3)
            }
            .SelectMany(member => member);
        _fullSelect.Select.AddRange(memberNames);
    }

    public void AddSelect<TResult1, TResult2, TResult3, TResult4>(DvlSqlMemberExpression<TResult1> result1,
        DvlSqlMemberExpression<TResult2> result2,
        DvlSqlMemberExpression<TResult3> result3, DvlSqlMemberExpression<TResult4> result4)
    {
        var memberNames = new[]
            {
                GetMemberNames(result1),
                GetMemberNames(result2),
                GetMemberNames(result3),
                GetMemberNames(result4)
            }
            .SelectMany(member => member);
        _fullSelect.Select.AddRange(memberNames);
    }

    public void AddSelect<TResult1, TResult2, TResult3, TResult4, TResult5>(DvlSqlMemberExpression<TResult1> result1,
        DvlSqlMemberExpression<TResult2> result2, DvlSqlMemberExpression<TResult3> result3,
        DvlSqlMemberExpression<TResult4> result4,
        DvlSqlMemberExpression<TResult5> result5)
    {
        //todo AddRange method with params
        var memberNames = new[]
            {
                GetMemberNames(result1),
                GetMemberNames(result2),
                GetMemberNames(result3),
                GetMemberNames(result4),
                GetMemberNames(result5)
            }
            .SelectMany(member => member);
        _fullSelect.Select.AddRange(memberNames);
    }

    public void AddSelect<TResult>(DvlSqlGroupBySelectableExpression<TResult> result)
    {
        _fullSelect.Select.AddRange(GetMemberNames(result));
    }

    public void AddSelect<TResult1, TResult2>(DvlSqlGroupBySelectableExpression<TResult1> result1,
        DvlSqlGroupBySelectableExpression<TResult2> result2)
    {
        var memberNames = new[]
            {
                GetMemberNames(result1),
                GetMemberNames(result2)
            }
            .SelectMany(member => member);
        _fullSelect.Select.AddRange(memberNames);
    }

    public void AddSelect<TResult1, TResult2, TResult3>(DvlSqlGroupBySelectableExpression<TResult1> result1,
        DvlSqlGroupBySelectableExpression<TResult2> result2, DvlSqlGroupBySelectableExpression<TResult3> result3)
    {
        var memberNames = new[]
            {
                GetMemberNames(result1),
                GetMemberNames(result2),
                GetMemberNames(result3)
            }
            .SelectMany(member => member);
        _fullSelect.Select.AddRange(memberNames);
    }

    public void AddSelect<TResult1, TResult2, TResult3, TResult4>(DvlSqlGroupBySelectableExpression<TResult1> result1,
        DvlSqlGroupBySelectableExpression<TResult2> result2, DvlSqlGroupBySelectableExpression<TResult3> result3,
        DvlSqlGroupBySelectableExpression<TResult4> result4)
    {
        var memberNames = new[]
            {
                GetMemberNames(result1),
                GetMemberNames(result2),
                GetMemberNames(result3),
                GetMemberNames(result4)
            }
            .SelectMany(member => member);
        _fullSelect.Select.AddRange(memberNames);
    }

    public void AddSelect<TResult1, TResult2, TResult3, TResult4, TResult5>(
        DvlSqlGroupBySelectableExpression<TResult1> result1,
        DvlSqlGroupBySelectableExpression<TResult2> result2, DvlSqlGroupBySelectableExpression<TResult3> result3,
        DvlSqlGroupBySelectableExpression<TResult4> result4, DvlSqlGroupBySelectableExpression<TResult5> result5)
    {
        var memberNames = new[]
            {
                GetMemberNames(result1),
                GetMemberNames(result2),
                GetMemberNames(result3),
                GetMemberNames(result4),
                GetMemberNames(result5)
            }
            .SelectMany(member => member);
        _fullSelect.Select.AddRange(memberNames);
    }

    public void AddSelect(params Include[] includes)
    {
        _fullSelect.Select.AddRange(includes.SelectMany(inc => GetMemberNames(inc).ToArray()));
    }

    public void AddSelect(List<Include> includes)
    {
        _fullSelect.Select.AddRange(includes.SelectMany(inc => GetMemberNames(inc).ToArray()));
    }

    public void AddSelect<TDto>(List<Include> includes)
    {
        AddSelectForDto(typeof(TDto), includes);
    }

    public void AddSelectForDto(Type dtoType, List<Include> includes)
    {
        _fullSelect.Select.AddRange(includes.SelectMany(inc =>
        {
            var dtoPropertyRealType = cache.TryGetDtoProperty(dtoType, inc.PropertyInfo, out var dtoProperty)
                  ? dtoProperty.GetRealType()
                  : throw new InvalidOperationException("Property was not found in dto");
            return GetMemberNamesForDto(dtoPropertyRealType, inc).ToArray();
        }));
    }
    
    public void AddSelectForDto(Type dtoPropertyRealType, Include include)
    {
        _fullSelect.Select.AddRange(GetMemberNamesForDto(dtoPropertyRealType, include).ToArray());
    }

    public void InitiateBeforeExecuting<T>(DvlSqlMemberExpression<T> exp) where T : DvlSqlEntityBase
    {
        if (_fullSelect.Select.ParameterNames.Count == 0)
            _fullSelect.Select.AddRange(GetMemberNames(exp));
    }

    public void InitiateBeforeExecuting<T, TDto>(DvlSqlMemberExpression<T> exp)
        where T : DvlSqlEntityBase
        where TDto : DvlQueryDtoBase<T>
    {
        if (_fullSelect.Select.ParameterNames.Count == 0)
            _fullSelect.Select.AddRange(GetMemberNames<T, TDto>(exp));
    }

    public void RemoveSelect()
    {
        _fullSelect.Select = SelectExp();
    }

    public void AddOrderBy<TKey>(DvlSqlMemberExpression<TKey> memberExpression, bool nullValuesFirst = false)
    {
        if (_fullSelect.OrderBy is null)
            _fullSelect.OrderBy = OrderByExp((GetOrder(), Ordering.ASC));
        else _fullSelect.OrderBy.Add((GetOrder(), Ordering.ASC));

        return;

        string GetOrder() => !nullValuesFirst && Nullable.GetUnderlyingType(typeof(TKey)) is not null
            ? CoalesceExp(memberExpression.MemberName, GetMaxValue<TKey>())
            : memberExpression.MemberName;
    }

    public void AddOrderByDescending<TKey>(DvlSqlMemberExpression<TKey> memberExpression, bool nullValuesLast = true)
    {
        if (_fullSelect.OrderBy is null)
            _fullSelect.OrderBy = OrderByExp((GetOrder(), Ordering.DESC));
        else _fullSelect.OrderBy.Add((GetOrder(), Ordering.DESC));

        return;

        string GetOrder() => !nullValuesLast && Nullable.GetUnderlyingType(typeof(TKey)) is not null
            ? CoalesceExp(memberExpression.MemberName, GetMaxValue<TKey>())
            : memberExpression.MemberName;
    }

    public void AddOrderBy<TKey>(DvlSqlGroupBySelectableExpression<TKey> memberExpression, bool nullValuesFirst = false)
    {
        if (_fullSelect.OrderBy is null)
            _fullSelect.OrderBy = OrderByExp((GetOrder(), Ordering.ASC));
        else _fullSelect.OrderBy.Add((GetOrder(), Ordering.ASC));

        return;

        string GetOrder() => !nullValuesFirst && Nullable.GetUnderlyingType(typeof(TKey)) is not null
            ? CoalesceExp(memberExpression.MemberName, GetMaxValue<TKey>())
            : memberExpression.MemberName;
    }

    public void AddOrderByDescending<TKey>(DvlSqlGroupBySelectableExpression<TKey> memberExpression,
        bool nullValuesLast = true)
    {
        if (_fullSelect.OrderBy is null)
            _fullSelect.OrderBy = OrderByExp((GetOrder(), Ordering.DESC));
        else _fullSelect.OrderBy.Add((GetOrder(), Ordering.DESC));

        return;

        string GetOrder() => !nullValuesLast && Nullable.GetUnderlyingType(typeof(TKey)) is not null
            ? CoalesceExp(memberExpression.MemberName, GetMaxValue<TKey>())
            : memberExpression.MemberName;
    }

    public void ClearOrdering()
    {
        _fullSelect.OrderBy = null;
    }

    public void ReverseOrdering(string orderByIsNullExceptionMessage = "OrderBy is null.")
    {
        if (_fullSelect.OrderBy is null)
            throw new InvalidOperationException(orderByIsNullExceptionMessage);

        _fullSelect.OrderBy.ReverseOrdering();
    }

    public void AddTake(int count)
    {
        if (count <= 0)
            throw new InvalidOperationException("Count must be greater than 0");

        if (_fullSelect.Skip != null)
            _fullSelect.Skip.FetchNextRows = count;
        else
            _fullSelect.Select.Top = count;
    }

    public void AddSkip(int offsetRows, int? nextFetchRows)
    {
        int? top = null;
        if (_fullSelect.Select.Top != null)
        {
            top = _fullSelect.Select.Top;
            _fullSelect.Select.Top = null;
        }

        _fullSelect.Skip = new DvlSqlSkipExpression(offsetRows, nextFetchRows ?? top);
        _fullSelect.OrderBy ??= new DvlSqlOrderByExpression(("(SELECT 1)", Ordering.ASC));
    }

    public void AddCount()
    {
        _fullSelect.Select = new DvlSqlSelectExpression(CountExp());
    }
}