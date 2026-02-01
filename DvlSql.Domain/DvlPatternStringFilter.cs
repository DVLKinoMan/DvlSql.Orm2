using System.Text.Json;
using DvlSql.Expressions;

namespace DvlSql.Domain;

public class DvlPatternStringFilter : DvlExactMatchFilter<string>
{
    public override DvlFilterType FilterType => DvlFilterType.PatternString;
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

    public override void WriteJson(Utf8JsonWriter writer, JsonSerializerOptions options)
    {
        string name = options.PropertyNamingPolicy?.ConvertName(nameof(Pattern)) ?? nameof(Pattern);
        writer.WritePropertyName(name);
        JsonSerializer.Serialize(writer, Pattern, options);

        base.WriteJson(writer, options);
    }
    
    public new static DvlPatternStringFilter ReadJson(
        JsonElement json,
        JsonSerializerOptions options)
    {
        return new DvlPatternStringFilter
        {
            Pattern = json.GetProperty(options.PropertyNamingPolicy?.ConvertName(nameof(Pattern)) ?? nameof(Pattern))
                .Deserialize<string?>(options),
            Exact = json.GetProperty(options.PropertyNamingPolicy?.ConvertName(nameof(Exact)) ?? nameof(Exact))
                .Deserialize<string?>(options),
            PropertyPath = json.GetProperty(options.PropertyNamingPolicy?.ConvertName(nameof(PropertyPath)) ??
                    nameof(PropertyPath))
                .Deserialize<string>(options)!,
        };
    }
}