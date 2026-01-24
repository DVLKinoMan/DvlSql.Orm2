using System.Text.Json;

namespace DvlSql.Domain;

public interface IDvlJsonSerializer
{
    void WriteJson(Utf8JsonWriter writer, JsonSerializerOptions options);
}