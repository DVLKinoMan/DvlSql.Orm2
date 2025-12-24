using System.Text.Json.Serialization;

namespace DvlSql.Domain;

public abstract class DvlQueryDtoBase<T>
    where T : DvlSqlEntityBase
{
    [JsonIgnore]
    protected T Entity { get; set; }
}