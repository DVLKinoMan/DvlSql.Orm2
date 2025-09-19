using System.Linq.Expressions;

namespace DvlSql.Orm;

public interface IIncludeExecutable<T> : IAddRemoveExecutable
    where T : DvlSqlEntityBase
{
    IThenIncludeExecutable<T, TThen> Include<TThen>(
        Expression<Func<T, TThen>> propertyExpression)
        where TThen : DvlSqlEntityBase;

    IThenIncludeExecutable<T, TThen> Include<TThen>(
        Expression<Func<T, IEnumerable<TThen>>> propertyExpression)
        where TThen : DvlSqlEntityBase;
}

public interface IThenIncludeExecutable<T1, T2> : IIncludeExecutable<T1>
    where T1 : DvlSqlEntityBase
    where T2 : DvlSqlEntityBase
{
    IThenIncludeExecutable<T1, TThen> ThenInclude<TThen>(
        Expression<Func<T2, TThen>> propertyExpression)
        where TThen : DvlSqlEntityBase;

    IThenIncludeExecutable<T1, TThen> ThenInclude<TThen>(
        Expression<Func<T2, IEnumerable<TThen>>> propertyExpression)
        where TThen : DvlSqlEntityBase;
}