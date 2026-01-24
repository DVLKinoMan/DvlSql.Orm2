using System.Text.Json;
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

    public void WriteJson(Utf8JsonWriter writer, JsonSerializerOptions options)
    {
        string notName = options.PropertyNamingPolicy?.ConvertName(nameof(Not)) ?? nameof(Not);
        writer.WriteBoolean(notName, Not);
        string innerFiltersName =
            options.PropertyNamingPolicy?.ConvertName(nameof(InnerFilters)) ?? nameof(InnerFilters);
        writer.WritePropertyName(innerFiltersName);
        JsonSerializer.Serialize(writer, InnerFilters, options);
    }

    public static DvlOrFilter ReadJson(
        JsonElement json,
        JsonSerializerOptions options)
    {
        return new DvlOrFilter
        {
            Not = json.GetProperty(options.PropertyNamingPolicy?.ConvertName(nameof(Not)) ?? nameof(Not)).GetBoolean(),
            InnerFilters = json
                .GetProperty(options.PropertyNamingPolicy?.ConvertName(nameof(InnerFilters)) ?? nameof(InnerFilters))
                .Deserialize<List<IDvlFilter>>(options)!
        };
    }
}