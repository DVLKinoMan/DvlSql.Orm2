using DvlSql.Expressions;

namespace DvlSql.Orm;

public interface IGroupablePrimitive<T> where T : DvlSqlEntityBase
{
    // IGroupingPrimitive<T> GroupBy<TKey>(DvlSqlMemberExpression<TKey> member);

    IGroupingPrimitive<T> GroupBy(DvlSqlMemberExpression<Guid> member,
        out DvlSqlGroupByMemberExpressionGuid groupMemberExpression);
    
    IGroupingPrimitive<T> GroupBy(DvlSqlMemberExpression<int> member,
        out DvlSqlGroupByMemberExpressionInt groupMemberExpression);

    IGroupingPrimitive<T> GroupBy(DvlSqlMemberExpression<long> member,
        out DvlSqlGroupByMemberExpressionLong groupMemberExpression);

    IGroupingPrimitive<T> GroupBy(DvlSqlMemberExpression<string> member,
        out DvlSqlGroupByMemberExpressionString groupMemberExpression);

    IGroupingPrimitive<T> GroupBy(DvlSqlMemberExpression<double> member,
        out DvlSqlGroupByMemberExpressionDouble groupMemberExpression);

    IGroupingPrimitive<T> GroupBy(DvlSqlMemberExpression<bool> member,
        out DvlSqlGroupByMemberExpressionBool groupMemberExpression);

    IGroupingPrimitive<T> GroupBy(DvlSqlMemberExpression<byte> member,
        out DvlSqlGroupByMemberExpressionByte groupMemberExpression);

    IGroupingPrimitive<T> GroupBy(DvlSqlMemberExpression<DateTime> member,
        out DvlSqlGroupByMemberExpressionDateTime groupMemberExpression);

    IGroupingPrimitive<T> GroupBy(DvlSqlMemberExpression<Guid?> member,
        out DvlSqlGroupByMemberExpressionGuid groupMemberExpression);

    IGroupingPrimitive<T> GroupBy(DvlSqlMemberExpression<int?> member,
        out DvlSqlGroupByMemberExpressionInt groupMemberExpression);

    IGroupingPrimitive<T> GroupBy(DvlSqlMemberExpression<long?> member,
        out DvlSqlGroupByMemberExpressionLong groupMemberExpression);

    IGroupingPrimitive<T> GroupBy(DvlSqlMemberExpression<double?> member,
        out DvlSqlGroupByMemberExpressionDouble groupMemberExpression);

    IGroupingPrimitive<T> GroupBy(DvlSqlMemberExpression<bool?> member,
        out DvlSqlGroupByMemberExpressionBool groupMemberExpression);

    IGroupingPrimitive<T> GroupBy(DvlSqlMemberExpression<byte?> member,
        out DvlSqlGroupByMemberExpressionByte groupMemberExpression);

    IGroupingPrimitive<T> GroupBy(DvlSqlMemberExpression<DateTime?> member,
        out DvlSqlGroupByMemberExpressionDateTime groupMemberExpression);
}

public interface IGroupingPrimitive<T> : IGroupablePrimitive<T>, IGroupingFilterable<T>, IGroupingPrimitiveSelectable<T>
    where T : DvlSqlEntityBase
{
}

public interface IGroupingFilterable<T>
    where T : DvlSqlEntityBase
{
    IGroupingPrimitiveSelectable<T> Having(DvlSqlGroupByBinaryExpression binaryExpression);
}

public interface IGroupingPrimitiveSelectable<T>
    where T : DvlSqlEntityBase
{
    ISkipTakable<TResult> Select<TResult>(DvlSqlGroupBySelectableExpression<TResult> result);

    ISkipTakable<(TResult1, TResult2)> Select<TResult1, TResult2>(
        DvlSqlGroupBySelectableExpression<TResult1> result1,
        DvlSqlGroupBySelectableExpression<TResult2> result2);

    ISkipTakable<(TResult1, TResult2, TResult3)> Select<TResult1, TResult2, TResult3>(
        DvlSqlGroupBySelectableExpression<TResult1> result1,
        DvlSqlGroupBySelectableExpression<TResult2> result2,
        DvlSqlGroupBySelectableExpression<TResult3> result3);

    ISkipTakable<(TResult1, TResult2, TResult3, TResult4)> Select<TResult1, TResult2, TResult3, TResult4>(
        DvlSqlGroupBySelectableExpression<TResult1> result1,
        DvlSqlGroupBySelectableExpression<TResult2> result2,
        DvlSqlGroupBySelectableExpression<TResult3> result3,
        DvlSqlGroupBySelectableExpression<TResult4> result4);

    ISkipTakable<(TResult1, TResult2, TResult3, TResult4, TResult5)>
        Select<TResult1, TResult2, TResult3, TResult4, TResult5>(
            DvlSqlGroupBySelectableExpression<TResult1> result1,
            DvlSqlGroupBySelectableExpression<TResult2> result2,
            DvlSqlGroupBySelectableExpression<TResult3> result3,
            DvlSqlGroupBySelectableExpression<TResult4> result4,
            DvlSqlGroupBySelectableExpression<TResult5> result5);
}