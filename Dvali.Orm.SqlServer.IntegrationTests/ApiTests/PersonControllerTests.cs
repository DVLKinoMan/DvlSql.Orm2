using System.Net;
using System.Net.Http.Json;

namespace Dvali.Orm.SqlServer.IntegrationTests.ApiTests;

[Trait("Category", "Database")]
public class PersonControllerTests : IntegrationTestBase
{
    public PersonControllerTests(ApiFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task Add_ReturnsOk()
    {
        // Arrange
        var command = new DvlQueryById<int>
        {
            Id = 1
        };

        // Act
        var response = await Client.PostAsJsonAsync(
            "/Get/ById",
            command);

        // Assert
        response.EnsureSuccessStatusCode();
        var entity = await response.Content.ReadFromJsonAsync<Person>();
        Assert.NotNull(entity);
    }
}