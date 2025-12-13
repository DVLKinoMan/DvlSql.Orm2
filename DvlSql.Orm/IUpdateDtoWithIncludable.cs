namespace DvlSql.Orm;

public interface IUpdateDtoWithIncludable<TDto, T>
    where TDto : DvlDtoBase<T>
    where T : DvlSqlEntityBase
{
    IAddRemoveExecutable UpdateRange(IEnumerable<TDto> newValues, IEnumerable<TDto> oldValues);
}