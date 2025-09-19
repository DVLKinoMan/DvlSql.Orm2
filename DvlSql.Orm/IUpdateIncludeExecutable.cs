using System.Linq.Expressions;

namespace DvlSql.Orm;

public interface IUpdateIncludeExecutable<T> : IAddRemoveExecutable
    where T : DvlSqlEntityBase
{
    IUpdateThenIncludeExecutable<T, TThen> Include<TThen>(
        Expression<Func<T, TThen>> propertyExpression)
        where TThen : DvlSqlEntityBase;

    IUpdateThenIncludeExecutable<T, TThen> Include<TThen>(
        Expression<Func<T, TThen>> propertyExpression,
        params Expression<Func<TThen, DvlSqlEntityBase>>[] removeProperties)
        where TThen : DvlSqlEntityBase;

    IUpdateThenIncludeExecutable<T, TThen> Include<TThen>(
        Expression<Func<T, IEnumerable<TThen>>> propertyExpression)
        where TThen : DvlSqlEntityBase;

    IUpdateThenIncludeExecutable<T, TThen> Include<TThen>(
        Expression<Func<T, IEnumerable<TThen>>> propertyExpression,
        params Expression<Func<TThen, DvlSqlEntityBase>>[] removeProperties)
        where TThen : DvlSqlEntityBase;
}

public interface IUpdateThenIncludeExecutable<T1, T2> : IUpdateIncludeExecutable<T1>
    where T1 : DvlSqlEntityBase
    where T2 : DvlSqlEntityBase
{
    IUpdateThenIncludeExecutable<T1, TThen> ThenInclude<TThen>(
        Expression<Func<T2, TThen>> propertyExpression)
        where TThen : DvlSqlEntityBase;

    IUpdateThenIncludeExecutable<T1, TThen> ThenInclude<TThen>(
        Expression<Func<T2, TThen>> propertyExpression,
        params Expression<Func<TThen, DvlSqlEntityBase>>[] removeProperties)
        where TThen : DvlSqlEntityBase;

    IUpdateThenIncludeExecutable<T1, TThen> ThenInclude<TThen>(
        Expression<Func<T2, IEnumerable<TThen>>> propertyExpression)
        where TThen : DvlSqlEntityBase;

    IUpdateThenIncludeExecutable<T1, TThen> ThenInclude<TThen>(
        Expression<Func<T2, IEnumerable<TThen>>> propertyExpression,
        params Expression<Func<TThen, DvlSqlEntityBase>>[] removeProperties)
        where TThen : DvlSqlEntityBase;
}