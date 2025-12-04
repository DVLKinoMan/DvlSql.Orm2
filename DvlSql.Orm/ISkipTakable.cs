namespace DvlSql.Orm;

public interface ISkipTakable<T> : ITakeable<T>, IOrderable<T>
{
    ITakeable<T> Skip(int offsetRows, int? nextFetchRows = null);
}

public interface IEntitySkipTakable<T> : IEntityTakeable<T>, IEntityOrderable<T>
    where T : DvlSqlEntityBase
{
    IEntityTakeable<T> Skip(int offsetRows, int? nextFetchRows = null);
}