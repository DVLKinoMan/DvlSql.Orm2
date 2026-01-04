namespace DvlSql.Domain;

public abstract class DvlFilter(string propPath = "", string? displayName = null)
{
    public string PropertyPath { get; set; }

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
    public string DisplayName { get => _displayName ?? PropertyPath.Split('.')[^1]; private set => _displayName = value; }
    public abstract DvlFilterType FilterType { get; }

    public abstract void Accept(IOrmFilterVisitor visitor);
    // public int OrderIndex { get; } = orderIndex;
    public DvlFilterOperator FilterOperator { get; set; } = default;
    public abstract void Reset();
    public abstract string ToCustomString();
    protected string BaseToString() => string.Empty;

    public abstract bool IsValid { get; }
}