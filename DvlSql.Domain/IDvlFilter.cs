using DvlSql.Expressions;

namespace DvlSql.Domain;

public interface IDvlFilter
{
    bool Not { get; set; }
    DvlFilterType FilterType { get; set; }

    void NotOnThis()
    {
        Not = !Not;
    }

    DvlSqlBinaryExpression Accept(IOrmFilterVisitor visitor);
    void Reset();
    string ToCustomString();
    bool IsValid();
}
