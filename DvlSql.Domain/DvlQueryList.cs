namespace DvlSql.Domain;

public class DvlQueryList
{
    public IDvlFilter Filter { get; set; } = null!;

    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 20;

    /// <summary>
    /// Ordering of the result. The primary key is always added last, so an empty list orders by the primary key.
    /// </summary>
    public List<DvlOrderBy> OrderBy { get; set; } = [];

    public List<string> Includes { get; set; } = [];
}