namespace DvlSql.Domain;

public abstract class DvlFilter(string propPath = "", string? displayName = null)
{
    public string? PropertyPath { get; set; }

    private string[]? _propertyNames;
    
    public bool Not { get; set; }

    public string[] PropertyNames
    {
        get
        {
            if (_propertyNames != null)
                return _propertyNames;

            _propertyNames = PropertyPath?.Split('/');
            return _propertyNames ?? [];
        }
    }

    private string? _displayName = displayName;

    public string? DisplayName
    {
        get => _displayName ??
               (PropertyNames.Length != 0
                   ? PropertyNames[^1]
                   : null);
        private set => _displayName = value;
    }

    public abstract DvlFilterType FilterType { get; }

    public abstract void Accept(IOrmFilterVisitor visitor);

    // public int OrderIndex { get; } = orderIndex;
    public DvlFilterOperator FilterOperator { get; set; } = DvlFilterOperator.None;
    public abstract void Reset();
    public abstract string ToCustomString();
    protected string BaseToString() => string.Empty;

    public abstract bool IsValid { get; }
    
    public void NotOnThis()
    {
        Not = !Not;
    }

    public static DvlFilter operator &(
        DvlFilter filter1,
        DvlFilter filter2)
    {
        return new DvlAndFilter([
            filter1,
            filter2
        ]);
    }

    public static DvlFilter operator |(
        DvlFilter filter1,
        DvlFilter filter2)
    {
        return new DvlOrFilter([
            filter1,
            filter2
        ]);
    }
    
    
    public static DvlFilter operator !(DvlFilter filter)
    {
        filter.NotOnThis();
        return filter;
    }
}