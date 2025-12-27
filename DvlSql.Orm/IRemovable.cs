using DvlSql.Expressions;

namespace DvlSql.Orm;

public interface IRemovable<T>
    where T : DvlSqlEntityBase
{
    IIncludeExecutable<T> Remove(T value);
    IIncludeExecutable<T> RemoveRange(IEnumerable<T> values);
    IIncludeExecutable<T> Remove(DvlSqlBinaryExpression binaryExpression);
    IIncludeExecutable<T> Remove<TDto>(TDto value) where TDto : DvlCommandDtoBase<T>;
    IIncludeExecutable<T> RemoveRange<TDto>(IEnumerable<TDto> values) where TDto : DvlCommandDtoBase<T>;
    IAddRemoveExecutable RemoveWithIncludes<TDto>(TDto value) where TDto : DvlCommandDtoBaseIncludable<T>;
    IAddRemoveExecutable RemoveRangeWithIncludes<TDto>(IEnumerable<TDto> value) where TDto : DvlCommandDtoBaseIncludable<T>;
}