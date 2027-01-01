using DvlSql.Expressions;
using Dvali.Orm.Implementation;

namespace Dvali.Orm;

public interface IFullSelectExpressionBuilder
{
    static IFullSelectExpressionBuilder GetDefaultImpl(Type type, IDvlSqlCache cache, INameProvider nameProvider, IDtoMapper mapper) =>
        new FullSelectExpressionBuilder(cache.GetTableName(type), nameProvider, cache);

    DvlSqlFullSelectExpression GetFullSelect();
    void AddAliasToFrom(DvlSqlAsExpression alias);
    void AddWhere(DvlSqlBinaryExpression binaryExpression);

    void AddJoin<TKey>(string tableName, string tableAliasName, DvlSqlComparisonExpression<TKey> comp);
    void AddLeftJoin<TKey>(string tableName, string tableAliasName, DvlSqlComparisonExpression<TKey> comp);
    void AddRightJoin<TKey>(string tableName, string tableAliasName, DvlSqlComparisonExpression<TKey> comp);

    void AddSelect<TResult>(DvlSqlMemberExpression<TResult> result);

    void AddSelect<TResult1, TResult2>(DvlSqlMemberExpression<TResult1> result1,
        DvlSqlMemberExpression<TResult2> result2);

    void AddSelect<TResult1, TResult2, TResult3>(DvlSqlMemberExpression<TResult1> result1,
        DvlSqlMemberExpression<TResult2> result2, DvlSqlMemberExpression<TResult3> result3);

    void AddSelect<TResult1, TResult2, TResult3, TResult4>(DvlSqlMemberExpression<TResult1> result1,
        DvlSqlMemberExpression<TResult2> result2, DvlSqlMemberExpression<TResult3> result3,
        DvlSqlMemberExpression<TResult4> result4);

    void AddSelect<TResult1, TResult2, TResult3, TResult4, TResult5>(DvlSqlMemberExpression<TResult1> result1,
        DvlSqlMemberExpression<TResult2> result2, DvlSqlMemberExpression<TResult3> result3,
        DvlSqlMemberExpression<TResult4> result4, DvlSqlMemberExpression<TResult5> result5);

    void AddSelect<TResult>(DvlSqlGroupBySelectableExpression<TResult> result);

    void AddSelect<TResult1, TResult2>(
        DvlSqlGroupBySelectableExpression<TResult1> result1,
        DvlSqlGroupBySelectableExpression<TResult2> result2);

    void AddSelect<TResult1, TResult2, TResult3>(
        DvlSqlGroupBySelectableExpression<TResult1> result1,
        DvlSqlGroupBySelectableExpression<TResult2> result2,
        DvlSqlGroupBySelectableExpression<TResult3> result3);

    void AddSelect<TResult1, TResult2, TResult3, TResult4>(
        DvlSqlGroupBySelectableExpression<TResult1> result1,
        DvlSqlGroupBySelectableExpression<TResult2> result2,
        DvlSqlGroupBySelectableExpression<TResult3> result3,
        DvlSqlGroupBySelectableExpression<TResult4> result4);

    void AddSelect<TResult1, TResult2, TResult3, TResult4, TResult5>(
        DvlSqlGroupBySelectableExpression<TResult1> result1,
        DvlSqlGroupBySelectableExpression<TResult2> result2,
        DvlSqlGroupBySelectableExpression<TResult3> result3,
        DvlSqlGroupBySelectableExpression<TResult4> result4,
        DvlSqlGroupBySelectableExpression<TResult5> result5);

    void InitiateBeforeExecuting<T>(DvlSqlMemberExpression<T> exp) where T : DvlSqlEntityBase;

    void InitiateBeforeExecuting<T, TDto>(DvlSqlMemberExpression<T> exp)
        where T : DvlSqlEntityBase
        where TDto : DvlQueryDtoBase<T>;

    void AddSelect(params Include[] includes);

    void AddSelect(List<Include> includes);
    
    void AddSelect<TDto>(List<Include> includes);

    void AddSelectForDto(Type dtoType, List<Include> includes);
    
    void AddSelectForDto(Type dtoPropertyRealType, Include include);

    void RemoveSelect();

    void AddOrderBy<TKey>(DvlSqlMemberExpression<TKey> memberExpression, bool nullValuesFirst = false);

    void AddOrderByDescending<TKey>(DvlSqlMemberExpression<TKey> memberExpression, bool nullValuesLast = true);

    void AddOrderBy<TKey>(DvlSqlGroupBySelectableExpression<TKey> memberExpression, bool nullValuesFirst = false);

    void AddOrderByDescending<TKey>(DvlSqlGroupBySelectableExpression<TKey> memberExpression,
        bool nullValuesLast = true);

    void ClearOrdering();

    void ReverseOrdering(string orderByIsNullExceptionMessage = "OrderBy is null.");

    // bool AddInclude(PropertyInfo propertyInfo, DvlEntityWrapper entityWrapper);
    // DvlEntityWrapper? GetEntityWrapperFromInclude(PropertyInfo propertyInfo);

    void AddTake(int count);

    void AddSkip(int offsetRows, int? nextFetchRows);

    void AddCount();

    void AddGroupBy<TKey>(DvlSqlMemberExpression<TKey> member);

    void AddGroupByHaving(DvlSqlGroupByBinaryExpression binaryExpression);
}