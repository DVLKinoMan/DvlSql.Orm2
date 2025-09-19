namespace DvlSql.Orm;

public interface ISkipTakable<T> : ITakeable<T>, IOrderable<T>
{
    ITakeable<T> Skip(int offsetRows, int? nextFetchRows = null);
}