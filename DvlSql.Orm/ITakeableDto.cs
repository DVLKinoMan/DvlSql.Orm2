namespace DvlSql.Orm;

public interface ITakeableDto<T> : IExecutableDto<T> where T : DvlSqlEntityBase
{
    IExecutableDto<T> Take<TDto>(int count);
    
    IExecutableDto<T> Take<TDto>(Range range);
}