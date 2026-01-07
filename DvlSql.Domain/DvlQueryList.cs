namespace DvlSql.Domain;

public class DvlQueryList
{
    public List<DvlFilter> Filters { get; set; } = [];

    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 20;

    public string OrderBy { get; set; } = "Id";

    public List<string> Includes { get; set; } = [];
}