using System.Text.Json.Serialization;

namespace DvlSql.Domain;

public abstract class DvlDtoBase<T>
    where T : DvlSqlEntityBase
{
    [JsonIgnore]
    protected T Entity { get; set; }
}