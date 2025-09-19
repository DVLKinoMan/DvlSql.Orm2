using System.Linq.Expressions;

namespace DvlSql.Orm;

public interface IUpdateSettable<T> : IAddRemoveExecutable
{
    IUpdateSettable<T> Set<TVal>(Expression<Func<T, TVal>> selector, TVal value);
}