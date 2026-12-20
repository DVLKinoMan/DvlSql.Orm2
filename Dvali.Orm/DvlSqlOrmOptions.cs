using System.Reflection;

namespace Dvali.Orm;

public class DvlSqlOrmOptions
{
    public List<Assembly> AssembliesToScan { get; } = [];
}