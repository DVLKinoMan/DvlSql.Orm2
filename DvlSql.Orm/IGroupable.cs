using System.Linq.Expressions;
using DvlSql.Expressions;

namespace DvlSql.Orm;

public interface IGroupable<T> : IGroupablePrimitive<T>
    where T : DvlSqlEntityBase
{
    IIncludeGrouping<TKey> GroupBy<TKey>(DvlEntityWrapper<TKey> wrapper) where TKey : DvlSqlEntityBase;
}

public interface IIncludeGrouping<T> : IGroupingPrimitiveSelectable<T>, IGroupingFilterable<T>, IGroupingSelectable<T>
    where T : DvlSqlEntityBase
{
    IThenIncludeGrouping<T, TThen> Include<TThen>(
        Expression<Func<T, TThen>> propertyExpression)
        where TThen : DvlSqlEntityBase;

    IThenIncludeGrouping<T, TThen> Include<TThen>(
        Expression<Func<T, IEnumerable<TThen>>> propertyExpression)
        where TThen : DvlSqlEntityBase;

    IIncludeGrouping<T> Include(string include);
}

public interface IThenIncludeGrouping<T1, T2> : IIncludeGrouping<T1>
    where T1 : DvlSqlEntityBase
    where T2 : DvlSqlEntityBase
{
    IThenIncludeGrouping<T1, TThen> ThenInclude<TThen>(
        Expression<Func<T2, TThen>> propertyExpression)
        where TThen : DvlSqlEntityBase;

    IThenIncludeGrouping<T1, TThen> ThenInclude<TThen>(
        Expression<Func<T2, IEnumerable<TThen>>> propertyExpression)
        where TThen : DvlSqlEntityBase;
}

public interface IGroupingSelectable<T> : IGroupingPrimitiveSelectable<T>
    where T : DvlSqlEntityBase
{
    IEntitySkipTakable<T> SelectKey();

    ISkipTakable<(T, TResult)> SelectWithKey<TResult>(DvlSqlGroupBySelectableExpression<TResult> result);

    ISkipTakable<(T, TResult1, TResult2)> SelectWithKey<TResult1, TResult2>(
        DvlSqlGroupBySelectableExpression<TResult1> result1,
        DvlSqlGroupBySelectableExpression<TResult2> result2);

    ISkipTakable<(T, TResult1, TResult2, TResult3)> SelectWithKey<TResult1, TResult2, TResult3>(
        DvlSqlGroupBySelectableExpression<TResult1> result1,
        DvlSqlGroupBySelectableExpression<TResult2> result2,
        DvlSqlGroupBySelectableExpression<TResult3> result3);

    ISkipTakable<(T, TResult1, TResult2, TResult3, TResult4)> SelectWithKey<TResult1, TResult2, TResult3, TResult4>(
        DvlSqlGroupBySelectableExpression<TResult1> result1,
        DvlSqlGroupBySelectableExpression<TResult2> result2,
        DvlSqlGroupBySelectableExpression<TResult3> result3,
        DvlSqlGroupBySelectableExpression<TResult4> result4);

    ISkipTakable<(T, TResult1, TResult2, TResult3, TResult4, TResult5)>
        SelectWithKey<TResult1, TResult2, TResult3, TResult4, TResult5>(
            DvlSqlGroupBySelectableExpression<TResult1> result1,
            DvlSqlGroupBySelectableExpression<TResult2> result2,
            DvlSqlGroupBySelectableExpression<TResult3> result3,
            DvlSqlGroupBySelectableExpression<TResult4> result4,
            DvlSqlGroupBySelectableExpression<TResult5> result5);
}