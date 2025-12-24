using System.Reflection;

namespace DvlSql.Orm;

public class DvlSqlOrmOptions
{
    public List<Assembly> AssembliesToScan { get; } = [];
}