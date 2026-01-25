namespace DvlSql.Domain;

public class DvlCommandDto<TDto, TEntity>
    where TDto : DvlCommandDtoBase<TEntity>
    where TEntity : DvlSqlEntityBase
{
    public TDto Dto { get; set; } = null!;
    public bool WithIncludes { get; set; } = true;
}