using DvlSql.Expressions;

namespace DvlSql.Domain;

public class DvlOrFilter : IDvlFilter
{
    public bool Not { get; set; }
    public List<IDvlFilter> InnerFilters { get; set; } = [];
    public DvlFilterType FilterType { get; set; } = DvlFilterType.Or;

    public DvlOrFilter()
    {
    }

    public DvlOrFilter(List<IDvlFilter> filters)
    {
        InnerFilters = filters;
    }

    public DvlSqlBinaryExpression Accept(IOrmFilterVisitor visitor) => visitor.Visit(this);

    public void Reset()
    {
        InnerFilters.Clear();
    }

    public string ToCustomString() =>
        $"( {string.Join(" Or ", InnerFilters.Select(f => f.ToCustomString()))} )";

    public bool IsValid() => InnerFilters.All(f => f.IsValid());
}