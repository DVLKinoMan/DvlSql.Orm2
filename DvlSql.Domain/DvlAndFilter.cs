using System.Text.Json;
using DvlSql.Expressions;

namespace DvlSql.Domain;

public class DvlAndFilter : IDvlFilter
{
    public bool Not { get; set; }
    public List<IDvlFilter> InnerFilters { get; set; } = [];
    public DvlFilterType FilterType { get; set; } = DvlFilterType.And;

    public DvlAndFilter()
    {
    }

    public DvlAndFilter(List<IDvlFilter> filters)
    {
        InnerFilters = filters;
    }

    public DvlSqlBinaryExpression Accept(IOrmFilterVisitor visitor) => visitor.Visit(this);

    public void Reset()
    {
        InnerFilters.Clear();
    }

    public string ToCustomString() =>
        $"( {string.Join(" And ", InnerFilters.Select(f => f.ToCustomString()))} )";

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

    public static DvlAndFilter ReadJson(
        JsonElement json,
        JsonSerializerOptions options)
    {
        return new DvlAndFilter
        {
            Not = json.GetProperty(options.PropertyNamingPolicy?.ConvertName(nameof(Not)) ?? nameof(Not)).GetBoolean(),
            InnerFilters = json
                .GetProperty(options.PropertyNamingPolicy?.ConvertName(nameof(InnerFilters)) ?? nameof(InnerFilters))
                .Deserialize<List<IDvlFilter>>(options)!
        };
    }
}