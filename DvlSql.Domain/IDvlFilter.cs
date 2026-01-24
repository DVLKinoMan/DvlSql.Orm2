using DvlSql.Expressions;

namespace DvlSql.Domain;

public interface IDvlFilter : IDvlJsonSerializer
{
    bool Not { get; set; }
    DvlFilterType FilterType { get; }

    void NotOnThis()
    {
        Not = !Not;
    }

    DvlSqlBinaryExpression Accept(IOrmFilterVisitor visitor);
    void Reset();
    string ToCustomString();
    bool IsValid();

    public static IDvlFilter operator &(
        IDvlFilter filter1,
        IDvlFilter filter2)
    {
        return new DvlAndFilter([
            filter1,
            filter2
        ]);
    }

    public static IDvlFilter operator |(
        IDvlFilter filter1,
        IDvlFilter filter2)
    {
        return new DvlOrFilter([
            filter1,
            filter2
        ]);
    }

    public static IDvlFilter operator !(IDvlFilter filter)
    {
        filter.Not = !filter.Not;
        return filter;
    }
}