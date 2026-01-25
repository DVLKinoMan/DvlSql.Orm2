namespace DvlSql.Domain;

public class DvlRangeCommandDto<TDto, TEntity>
    where TDto : DvlCommandDtoBase<TEntity>
    where TEntity : DvlSqlEntityBase
{
    public List<TDto> Dtos { get; set; } = [];
}