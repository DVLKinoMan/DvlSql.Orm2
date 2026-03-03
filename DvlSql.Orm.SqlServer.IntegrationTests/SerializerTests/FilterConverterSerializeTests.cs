using System.Text.Json;

namespace DvlSql.Orm.SqlServer.IntegrationTests.SerializerTests;

public class FilterConverterSerializeTests
{
    private readonly JsonSerializerOptions _options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new DvlFilterConverter() } // your converter
    };

    [Fact]
    public void Serialize_DvlRangeFilter_WritesCorrectJson()
    {
        // Arrange
        var filter = new DvlRangeFilter<int>
        {
            PropertyPath = "Country/Cities/Density",
            Start = 1,
            End = 500000000,
            IncludingEnds = false
        };

        // Act
        var json = JsonSerializer.Serialize<IDvlFilter>(filter, _options);
        var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        // Assert
        Assert.Equal("Int32", root.GetProperty("_type").GetString());
        Assert.Equal("Range", root.GetProperty("filterType").GetString());
        Assert.Null(root.GetProperty("exact").GetString());
        Assert.Equal("Country/Cities/Density", root.GetProperty("propertyPath").GetString());
        Assert.Equal(1, root.GetProperty("start").GetInt32());
        Assert.Equal(500000000, root.GetProperty("end").GetInt32());
        Assert.False(root.GetProperty("includingEnds").GetBoolean());
    }
    
    [Fact]
    public void Deserialize_RangeFilterJson_ReturnsDvlRangeFilter()
    {
        // Arrange
        var json = """
                   {
                       "filterType": "Range",
                       "_type": "Int32",
                       "propertyPath": "Country/Cities/Density",
                       "start": 1,
                       "end": 500000000,
                       "exact": null,
                       "includingEnds": false
                   }
                   """;

        // Act
        var filter = JsonSerializer.Deserialize<IDvlFilter>(json, _options);

        // Assert
        var rangeFilter = Assert.IsType<DvlRangeFilter<int>>(filter);
        Assert.Equal("Country/Cities/Density", rangeFilter.PropertyPath);
        Assert.Equal(1, rangeFilter.Start);
        Assert.Equal(500000000, rangeFilter.End);
        Assert.False(rangeFilter.IncludingEnds);
        Assert.Null(rangeFilter.Exact);
    }
}