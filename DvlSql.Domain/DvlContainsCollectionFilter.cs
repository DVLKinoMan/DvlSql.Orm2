using System.Text.Json;
using DvlSql.Expressions;

namespace DvlSql.Domain;

public class DvlContainsCollectionFilter<TValue> : DvlFilter
{
    public IEnumerable<TValue> ChooseFrom { get; set; }
    public List<TValue> Values { get; set; }
    public bool ContainsAll { get; set; } = false;

    public override DvlFilterType FilterType => DvlFilterType.ContainsCollection;
    public override DvlSqlBinaryExpression Accept(IOrmFilterVisitor visitor) => visitor.Visit(this);

    public override bool IsValid() => Values.Any();

    public DvlContainsCollectionFilter()
    {
    }

    public DvlContainsCollectionFilter(IEnumerable<TValue> chooseFrom, IEnumerable<TValue> values, string propPath,
        string? displayName = null, bool containsAll = false)
        : base(propPath, displayName)
    {
        ChooseFrom = chooseFrom;
        Values = values == null ? [] : values.ToList();
        ContainsAll = containsAll;
    }

    public override void Reset()
    {
        Values = [];
    }

    public override string ToCustomString() =>
        BaseToString() +
        (ContainsAll
            ? $"{DisplayName} Contains All ( {string.Join(", ", Values)} )"
            : $"{DisplayName} In ( {string.Join(", ", Values)} )"
        );
    
    public override void WriteJson(Utf8JsonWriter writer, JsonSerializerOptions options)
    {
        throw new NotImplementedException();
    }
}