namespace DvlSql.Domain;

public class DvlAndFilter : DvlFilter
{
    public override DvlFilterType FilterType => DvlFilterType.And;

    public DvlAndFilter()
    {
    }

    public DvlAndFilter(List<DvlFilter> filters)
    {
        InnerFilters = filters;
    }

    public override void Accept(IOrmFilterVisitor visitor) => visitor.Visit(this);

    public override void Reset()
    {
        InnerFilters.Clear();
    }

    public override string ToCustomString() =>
        $"( {string.Join(" And ", InnerFilters.Select(f => f.ToCustomString()))} )";

    public override bool IsValid => InnerFilters.All(f => f.IsValid);

    public List<DvlFilter> InnerFilters { get; set; } = [];
}