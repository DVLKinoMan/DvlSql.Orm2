namespace DvlSql.Domain;

public class DvlQueryList
{
    public IDvlFilter Filter { get; set; } = null!;

    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 20;

    public string OrderBy { get; set; } = "Id";

    public List<string> Includes { get; set; } = [];
}