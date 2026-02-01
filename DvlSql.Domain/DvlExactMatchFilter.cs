using System.Text.Json;
using DvlSql.Expressions;

namespace DvlSql.Domain;

public class DvlExactMatchFilter<TValue> : DvlFilter
{
    public TValue? Exact { get; set; }

    public override DvlFilterType FilterType => DvlFilterType.ExactValue;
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

    public override void WriteJson(Utf8JsonWriter writer, JsonSerializerOptions options)
    {
        writer.WriteString(Constants.GenericFilterTypeName, typeof(TValue).Name);
        var name = options.PropertyNamingPolicy?.ConvertName(nameof(Exact)) ?? nameof(Exact);
        writer.WritePropertyName(name);
        JsonSerializer.Serialize(writer, Exact, options);
        
        string propertyPathName =
            options.PropertyNamingPolicy?.ConvertName(nameof(PropertyPath)) ?? nameof(PropertyPath);
        writer.WriteString(propertyPathName, PropertyPath);
    }

    public static DvlExactMatchFilter<TValue> ReadJson(
        JsonElement json,
        JsonSerializerOptions options)
    {
        return new DvlExactMatchFilter<TValue>
        {
            Exact = json.GetProperty(options.PropertyNamingPolicy?.ConvertName(nameof(Exact)) ?? nameof(Exact))
                .Deserialize<TValue>(options)!,
            PropertyPath = json.GetProperty(options.PropertyNamingPolicy?.ConvertName(nameof(PropertyPath)) ??
                                            nameof(PropertyPath))
                .Deserialize<string>(options)!
        };
    }
}