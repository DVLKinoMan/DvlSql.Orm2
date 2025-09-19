namespace DvlSql.Orm;

public interface IUpdateWithIncludable<T>
    where T : DvlSqlEntityBase
{
    IAddRemoveExecutable UpdateRange(IEnumerable<T> newValues, IEnumerable<T> oldValues);
}