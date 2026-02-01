using System.Text.Json;
using DvlSql.Expressions;

namespace DvlSql.Domain;

public class DvlRangeFilter<TValue> : DvlFilter
    where TValue : struct
{
    public TValue? Exact { get; set; }
    public TValue? Start { get; set; }
    public TValue? End { get; set; }
    public bool IncludingEnds { get; set; }

    public override DvlFilterType FilterType => DvlFilterType.Range;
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

    public override void WriteJson(Utf8JsonWriter writer, JsonSerializerOptions options)
    {
        writer.WriteString(Constants.GenericFilterTypeName, typeof(TValue).Name);
        string exactName = options.PropertyNamingPolicy?.ConvertName(nameof(Exact)) ?? nameof(Exact);
        writer.WritePropertyName(exactName);
        JsonSerializer.Serialize(writer, Exact, options);

        string startName = options.PropertyNamingPolicy?.ConvertName(nameof(Start)) ?? nameof(Start);
        writer.WritePropertyName(startName);
        JsonSerializer.Serialize(writer, Start, options);

        string endName = options.PropertyNamingPolicy?.ConvertName(nameof(End)) ?? nameof(End);
        writer.WritePropertyName(endName);
        JsonSerializer.Serialize(writer, End, options);

        string includingEndsName =
            options.PropertyNamingPolicy?.ConvertName(nameof(IncludingEnds)) ?? nameof(IncludingEnds);
        writer.WriteBoolean(includingEndsName, IncludingEnds);

        string propertyPathName =
            options.PropertyNamingPolicy?.ConvertName(nameof(PropertyPath)) ?? nameof(PropertyPath);
        writer.WriteString(propertyPathName, PropertyPath);
    }

    public static DvlRangeFilter<TValue> ReadJson(
        JsonElement json,
        JsonSerializerOptions options)
    {
        return new DvlRangeFilter<TValue>
        {
            Exact = json.GetProperty(options.PropertyNamingPolicy?.ConvertName(nameof(Exact)) ?? nameof(Exact))
                .Deserialize<TValue?>(options),
            Start = json.GetProperty(options.PropertyNamingPolicy?.ConvertName(nameof(Start)) ?? nameof(Start))
                .Deserialize<TValue?>(options),
            End = json.GetProperty(options.PropertyNamingPolicy?.ConvertName(nameof(End)) ?? nameof(End))
                .Deserialize<TValue?>(options),
            IncludingEnds = json.GetProperty(options.PropertyNamingPolicy?.ConvertName(nameof(IncludingEnds)) ??
                                             nameof(IncludingEnds))
                .Deserialize<bool>(options),
            PropertyPath = json.GetProperty(options.PropertyNamingPolicy?.ConvertName(nameof(PropertyPath)) ??
                                            nameof(PropertyPath))
                .Deserialize<string>(options)!,
        };
    }
}