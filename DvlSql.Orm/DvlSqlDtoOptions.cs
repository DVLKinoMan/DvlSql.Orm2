using System.Reflection;

namespace DvlSql.Orm;

public class DvlSqlDtoOptions
{
    public List<Assembly> AssembliesToScan { get; } = [];
}