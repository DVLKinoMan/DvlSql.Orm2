namespace DvlSql.Domain;

public class DvlQueryByIds<TId>
{
    public List<TId> Ids { get; set; } = [];
    public List<string> Includes { get; set; } = [];
}