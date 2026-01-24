using System.Text.Json;

namespace DvlSql.Domain;

public interface IDvlJsonWritable
{
    void WriteJson(Utf8JsonWriter writer, JsonSerializerOptions options);
}