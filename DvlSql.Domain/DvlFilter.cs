using System.Text.Json;
using DvlSql.Expressions;

namespace DvlSql.Domain;

public abstract class DvlFilter(string propPath = "", string? displayName = null) : IDvlFilter
{
    public string PropertyPath { get; set; } = propPath;

    private string[]? _propertyNames;

    public string[] PropertyNames
    {
        get
        {
            if (_propertyNames != null)
                return _propertyNames;

            _propertyNames = PropertyPath.Split('/');
            return _propertyNames;
        }
    }

    private string? _displayName = displayName;

    public string DisplayName
    {
        get => _displayName ?? PropertyNames[^1];
        private set => _displayName = value;
    }

    public abstract DvlFilterType FilterType { get; }

    public abstract DvlSqlBinaryExpression Accept(IOrmFilterVisitor visitor);

    // public int OrderIndex { get; } = orderIndex;
    public bool Not { get; set; }

    public abstract void Reset();
    public abstract string ToCustomString();
    protected string BaseToString() => string.Empty;
    public abstract bool IsValid();

    public static IDvlFilter operator &(
        DvlFilter filter1,
        DvlFilter filter2)
    {
        return new DvlAndFilter([
            filter1,
            filter2
        ]);
    }

    public static IDvlFilter operator |(
        DvlFilter filter1,
        DvlFilter filter2)
    {
        return new DvlOrFilter([
            filter1,
            filter2
        ]);
    }

    public static IDvlFilter operator !(DvlFilter filter)
    {
        filter.Not = !filter.Not;
        return filter;
    }

    public abstract void WriteJson(Utf8JsonWriter writer, JsonSerializerOptions options);
}