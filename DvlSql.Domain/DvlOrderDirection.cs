using System.Text.Json.Serialization;

namespace DvlSql.Domain;

[JsonConverter(typeof(JsonStringEnumConverter<DvlOrderDirection>))]
public enum DvlOrderDirection
{
    Asc,
    Desc
}
