namespace DvlSql.Orm;

public interface IUpdateDtoWithIncludable<TDto, T>
    where TDto : DvlCommandDtoBase<T>
    where T : DvlSqlEntityBase
{
    IAddRemoveExecutable UpdateRange(IEnumerable<TDto> newValues, IEnumerable<TDto> oldValues);
}