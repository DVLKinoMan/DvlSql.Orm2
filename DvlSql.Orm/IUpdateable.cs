using DvlSql.Expressions;

namespace DvlSql.Orm;

public interface IUpdateable<T>
    where T : DvlSqlEntityBase
{
    IUpdateIncludeExecutable<T> Update(T value);
    IUpdateIncludeExecutable<T> UpdateRange(IEnumerable<T> values);
    IUpdateSettable<T> Update(DvlSqlBinaryExpression binaryExpression);
    IUpdateIncludeExecutable<T> Update<TDto>(TDto value) where TDto : DvlCommandDtoBase<T>;
    IUpdateIncludeExecutable<T> UpdateRange<TDto>(IEnumerable<TDto> values) where TDto : DvlCommandDtoBase<T>;
    IAddRemoveExecutable UpdateWithIncludes<TDto>(TDto value) where TDto : DvlCommandDtoBaseIncludable<T>;
    IAddRemoveExecutable UpdateRangeWithIncludes<TDto>(IEnumerable<TDto> value) where TDto : DvlCommandDtoBaseIncludable<T>;
}