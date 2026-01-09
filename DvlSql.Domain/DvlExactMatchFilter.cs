using DvlSql.Expressions;

namespace DvlSql.Domain;

public class DvlExactMatchFilter<TValue> : DvlFilter
{
    public TValue? Exact { get; set; }

    public override DvlFilterType FilterType { get; set; } = DvlFilterType.ExactValue;
    public override DvlSqlBinaryExpression Accept(IOrmFilterVisitor visitor) => visitor.Visit(this);

    public override bool IsValid() => Exact != null;

    public override void Reset()
    {
        Exact = default;
    }

    public DvlExactMatchFilter(string propPath, string? displayName = null)
        : base(propPath, displayName)
    {
    }

    public DvlExactMatchFilter()
    {
    }

    public override string ToCustomString() => $"{BaseToString()}{DisplayName} == {Exact}";
}