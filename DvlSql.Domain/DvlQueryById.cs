namespace DvlSql.Domain;

public class DvlQueryById<TId>
{
    public TId Id { get; set; } = default!;
    public List<string> Includes { get; set; } = [];
}