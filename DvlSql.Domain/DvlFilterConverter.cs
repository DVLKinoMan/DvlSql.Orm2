using System.Text.Json;
using System.Text.Json.Serialization;

namespace DvlSql.Domain;

public class DvlFilterConverter : JsonConverter<IDvlFilter>
{
    public override IDvlFilter Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;

        var filterType = Enum.Parse<DvlFilterType>(
            root.GetProperty(options.PropertyNamingPolicy?.ConvertName(nameof(IDvlFilter.FilterType)) ?? nameof(IDvlFilter.FilterType)).GetString()!);

        IDvlFilter filter = filterType switch
        {
            DvlFilterType.And => DvlAndFilter.ReadJson(root, options),
            DvlFilterType.Or => DvlOrFilter.ReadJson(root, options),
            DvlFilterType.PatternString => DvlPatternStringFilter.ReadJson(root, options),
            DvlFilterType.ExactValue => ReadExact(root, options),
            DvlFilterType.Range => ReadRange(root, options),
            _ => throw new JsonException("Unknown filter type")
        };

        // And/Or filters read "Not" themselves. It is optional here, so JSON without it is still accepted
        if (filter is DvlFilter && root.TryGetProperty(GetNotName(options), out var not))
            filter.Not = not.GetBoolean();

        return filter;
    }

    private static string GetNotName(JsonSerializerOptions options) =>
        options.PropertyNamingPolicy?.ConvertName(nameof(IDvlFilter.Not)) ?? nameof(IDvlFilter.Not);

    private IDvlFilter ReadExact(JsonElement root, JsonSerializerOptions options)
    {
        string typeName = root.GetProperty("_type").GetString()!;
        return typeName switch
        {
            nameof(String) => DvlExactMatchFilter<string>.ReadJson(root, options),
            nameof(Guid) => DvlExactMatchFilter<Guid>.ReadJson(root, options),
            nameof(Int32) => DvlExactMatchFilter<int>.ReadJson(root, options),
            nameof(Int64) => DvlExactMatchFilter<long>.ReadJson(root, options),
            nameof(Double) => DvlExactMatchFilter<double>.ReadJson(root, options),
            nameof(Decimal) => DvlExactMatchFilter<decimal>.ReadJson(root, options),
            nameof(DateTime) => DvlExactMatchFilter<DateTime>.ReadJson(root, options),
            nameof(Boolean) => DvlExactMatchFilter<bool>.ReadJson(root, options),
            nameof(Byte) => DvlExactMatchFilter<byte>.ReadJson(root, options),
            _ => throw new NotImplementedException($"Unknown filter type: {typeName}")
        };
    }
    
    private IDvlFilter ReadRange(JsonElement root, JsonSerializerOptions options)
    {
        string typeName = root.GetProperty(Constants.GenericFilterTypeName).GetString()!;
        return typeName switch
        {
            nameof(Int32) => DvlRangeFilter<int>.ReadJson(root, options),
            nameof(Int64) => DvlRangeFilter<long>.ReadJson(root, options),
            nameof(Double) => DvlRangeFilter<double>.ReadJson(root, options),
            nameof(Decimal) => DvlRangeFilter<decimal>.ReadJson(root, options),
            nameof(DateTime) => DvlRangeFilter<DateTime>.ReadJson(root, options),
            nameof(Boolean) => DvlRangeFilter<bool>.ReadJson(root, options),
            nameof(Byte) => DvlRangeFilter<byte>.ReadJson(root, options),
            _ => throw new NotImplementedException($"Unknown filter type: {typeName}")
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        IDvlFilter value,
        JsonSerializerOptions options)
    {
        writer.WriteStartObject();

        string filterTypeName =
            options.PropertyNamingPolicy?.ConvertName(nameof(IDvlFilter.FilterType)) ?? nameof(IDvlFilter.FilterType);
        writer.WriteString(filterTypeName, value.FilterType.ToString());
        if (value is DvlFilter)
            writer.WriteBoolean(GetNotName(options), value.Not);
        value.WriteJson(writer, options);

        writer.WriteEndObject();
    }
}