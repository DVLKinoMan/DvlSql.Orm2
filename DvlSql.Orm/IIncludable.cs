using System.Linq.Expressions;
using DvlSql.Orm.Implementation;

namespace DvlSql.Orm;

public interface IIncludable<T> : IFilterable<T>, IEntitySkipTakable<T>
    where T : DvlSqlEntityBase
{
    IThenIncludable<T, TThen> Include<TThen>(
        Expression<Func<T, TThen?>> propertyExpression)
        where TThen : DvlSqlEntityBase;

    IThenIncludable<T, TThen> Include<TThen>(
        Expression<Func<T, TThen?>> propertyExpression,
        out DvlEntityWrapper<TThen>? entityWrapper)
        where TThen : DvlSqlEntityBase;

    IThenIncludable<T, TThen> Include<TThen>(
        Expression<Func<T, IEnumerable<TThen?>>> propertyExpression)
        where TThen : DvlSqlEntityBase;

    internal List<Include> GetRootIncludes();
}

public interface IThenIncludable<T1, T2> : IIncludable<T1>
    where T1 : DvlSqlEntityBase
    where T2 : DvlSqlEntityBase
{
    IThenIncludable<T1, TThen> ThenInclude<TThen>(
        Expression<Func<T2, TThen?>> propertyExpression)
        where TThen : DvlSqlEntityBase;

    IThenIncludable<T1, TThen> ThenInclude<TThen>(
        Expression<Func<T2, TThen?>> propertyExpression,
        out DvlEntityWrapper<TThen>? entityWrapper)
        where TThen : DvlSqlEntityBase;

    IThenIncludable<T1, TThen> ThenInclude<TThen>(
        Expression<Func<T2, IEnumerable<TThen?>>> propertyExpression)
        where TThen : DvlSqlEntityBase;
}