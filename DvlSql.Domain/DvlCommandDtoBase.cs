namespace DvlSql.Domain;

public abstract class DvlCommandDtoBase<T>
    : DvlQueryDtoBase<T>
    where T : DvlSqlEntityBase
{
}