using DvlSql.Expressions;

namespace DvlSql.Domain;

public class DvlPatternStringFilter : DvlExactMatchFilter<string>
{
    public override DvlFilterType FilterType { get; set; } = DvlFilterType.PatternString;
    public string? Pattern { get; set; }

    public DvlPatternStringFilter()
    {
    }

    public DvlPatternStringFilter(string? exact, string? pattern,
        string propPath, string? displayName = null)
        : base(propPath, displayName)
    {
        Exact = exact;
        Pattern = pattern;
    }

    public override DvlSqlBinaryExpression Accept(IOrmFilterVisitor visitor) => visitor.Visit(this);

    public override void Reset()
    {
        base.Reset();
        Pattern = null;
    }

    public override string ToCustomString() =>
        base.IsValid()
            ? base.ToCustomString()
            : $"{BaseToString()}{DisplayName} Like {Pattern}";

    public override bool IsValid() => base.IsValid() || Pattern != null;
}