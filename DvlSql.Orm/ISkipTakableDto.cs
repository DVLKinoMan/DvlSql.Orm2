namespace DvlSql.Orm;

public interface ISkipTakableDto<T> : ITakeableDto<T>, IOrderableDto<T>
    where T : DvlSqlEntityBase
{
    ITakeableDto<T> Skip(int offsetRows, int? nextFetchRows = null);
}