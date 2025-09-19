using DvlSql.Expressions;

namespace DvlSql.Orm;

public interface ISelectable<T> : IGroupable<T>, ISkipTakable<T>//, ISkipTakableDto<T>
    where T : DvlSqlEntityBase
{
    ISkipTakable<TResult> Select<TResult>(DvlSqlMemberExpression<TResult> result);

    ISkipTakable<(TResult1, TResult2)> Select<TResult1, TResult2>(DvlSqlMemberExpression<TResult1> result1,
        DvlSqlMemberExpression<TResult2> result2);

    ISkipTakable<(TResult1, TResult2, TResult3)> Select<TResult1, TResult2, TResult3>(
        DvlSqlMemberExpression<TResult1> result1, DvlSqlMemberExpression<TResult2> result2,
        DvlSqlMemberExpression<TResult3> result3);

    ISkipTakable<(TResult1, TResult2, TResult3, TResult4)> Select<TResult1, TResult2, TResult3, TResult4>(
        DvlSqlMemberExpression<TResult1> result1, DvlSqlMemberExpression<TResult2> result2,
        DvlSqlMemberExpression<TResult3> result3, DvlSqlMemberExpression<TResult4> result4);

    ISkipTakable<(TResult1, TResult2, TResult3, TResult4, TResult5)>
        Select<TResult1, TResult2, TResult3, TResult4, TResult5>(DvlSqlMemberExpression<TResult1> result1,
            DvlSqlMemberExpression<TResult2> result2, DvlSqlMemberExpression<TResult3> result3,
            DvlSqlMemberExpression<TResult4> result4, DvlSqlMemberExpression<TResult5> result5);

    //IExecutable<TResult> Select<TResult>(Expression<Func<T, TResult>> selector, int top);

    //int Count();
}