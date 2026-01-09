using DvlSql.Expressions;

namespace DvlSql.Domain;

public class DvlRangeFilter<TValue> : DvlFilter
    where TValue : struct
{
    public TValue? Exact { get; set; }
    public TValue? Start { get; set; }
    public TValue? End { get; set; }
    public bool IncludingEnds { get; set; }

    public override DvlFilterType FilterType { get; set; } = DvlFilterType.Range;
    public override DvlSqlBinaryExpression Accept(IOrmFilterVisitor visitor) => visitor.Visit(this);

    public override bool IsValid() => Exact != null || Start != null || End != null;

    public override void Reset()
    {
        Exact = null;
        Start = null;
        End = null;
    }

    public DvlRangeFilter(string propPath, string? displayName = null,
        TValue? exact = null, TValue? st = null,
        TValue? end = null, bool includingEnds = true)
        : base(propPath, displayName)
    {
        Exact = exact;
        Start = st;
        End = end;
        IncludingEnds = includingEnds;
    }

    public DvlRangeFilter()
    {
    }

    public override string ToCustomString() =>
        BaseToString() +
        (Exact != null
            ? $"{DisplayName} == {Exact}"
            : (Start == null
                ? IncludingEnds ? $"{DisplayName} <= {End}" : $"< {End}"
                : End == null
                    ? IncludingEnds ? $"{DisplayName} >= {Start}" : $"{DisplayName} > {Start}"
                    : IncludingEnds
                        ? $"{Start} <= {DisplayName} <= {End}"
                        : $"{Start} < {DisplayName} < {End}"
            )
        );
}