namespace DvlSql.Domain;

/// <param name="ColumnName">Property path. Use / to reach a related entity, for example "Country/Name"</param>
/// <param name="Direction">Ascending by default</param>
public record DvlOrderBy(string ColumnName, DvlOrderDirection Direction = DvlOrderDirection.Asc);
