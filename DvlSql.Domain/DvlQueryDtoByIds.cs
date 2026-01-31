namespace DvlSql.Domain;

public class DvlQueryDtoByIds<TId>
{
    public List<TId> Ids { get; set; } = [];
}