namespace DvlSql.Domain;

public class DvlExactMatchFilter<T, TValue> : DvlFilter
    where T : class
{
    public TValue? Exact { get; set; }

    public override DvlFilterType FilterType => DvlFilterType.ExactValue;

    public override bool IsValid => Exact != null;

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