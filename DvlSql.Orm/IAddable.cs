namespace DvlSql.Orm;

public interface IAddable<T>
    where T : DvlSqlEntityBase
{
    IIncludeExecutable<T> Add(T value);
    IIncludeExecutable<T> AddRange(IEnumerable<T> values);
    IIncludeExecutable<T> Add<TDto>(TDto value) where TDto : DvlCommandDtoBase<T>;
    IIncludeExecutable<T> AddRange<TDto>(IEnumerable<TDto> values) where TDto : DvlCommandDtoBase<T>;
}