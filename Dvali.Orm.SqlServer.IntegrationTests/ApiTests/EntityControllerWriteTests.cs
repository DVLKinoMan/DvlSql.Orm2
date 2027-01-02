using System.Net;
using System.Net.Http.Json;
using Dvali.Orm.SqlServer.Api;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace Dvali.Orm.SqlServer.IntegrationTests.ApiTests;

[ApiController]
[Route("person-details")]
public class PersonDetailsController(IDvlRepository<PersonDetail, Guid> repository)
    : DvlControllerBase<PersonDetail, Guid>(repository);

/// <summary>
/// Write endpoints of DvlControllerBase, called over HTTP
/// </summary>
[Collection("DbCollection"), Trait("Category", "Database")]
public class EntityControllerWriteTests(DbFixture dbFixture) : IAsyncLifetime
{
    private readonly string _name = Guid.NewGuid().ToString("N");
    private WebApplication _app = null!;
    private HttpClient _client = null!;

    public async Task InitializeAsync()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddDvlApiExtensions<DbContext>(
            new DvlSqlDbContextOptions(TestConfiguration.ConnectionString),
            typeof(PersonCommandDto).Assembly);
        builder.Services.AddControllers().AddApplicationPart(typeof(PersonDetailsController).Assembly);

        _app = builder.Build();
        // Return a 500 response for unhandled exceptions, as a real server does
        _app.UseExceptionHandler(error => error.Run(_ => Task.CompletedTask));
        _app.MapControllers();
        await _app.StartAsync();
        _client = _app.GetTestClient();
    }

    public async Task DisposeAsync()
    {
        var rows = await GetSavedAsync();
        if (rows.Count > 0)
            await dbFixture.GetRepositoryBase<PersonDetail, Guid>().RemoveRangeAsync(rows);
        await _app.DisposeAsync();
    }

    [Fact]
    public async Task Add_SavesOnce_AndReturnsOk()
    {
        var response = await _client.PostAsJsonAsync("/person-details/Add", new { entity = NewDetail(1) });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(1, Assert.Single(await GetSavedAsync()).Level);
    }

    [Fact]
    public async Task AddRange_SavesAll_AndReturnsOk()
    {
        var response = await _client.PostAsJsonAsync("/person-details/Add/Range",
            new { entities = new[] { NewDetail(1), NewDetail(2) } });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal([1, 2], (await GetSavedAsync()).Select(d => d.Level).Order());
    }

    [Fact]
    public async Task Update_Saves_AndReturnsOk()
    {
        var detail = (await SeedAsync(1)).Single();
        detail.Level = 10;

        var response = await _client.PutAsJsonAsync("/person-details/Update", new { entity = detail });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(10, Assert.Single(await GetSavedAsync()).Level);
    }

    [Fact]
    public async Task UpdateRange_SavesAll_AndReturnsOk()
    {
        var details = await SeedAsync(1, 2);
        details.ForEach(d => d.Level *= 10);

        var response = await _client.PutAsJsonAsync("/person-details/Update/Range", new { entities = details });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal([10, 20], (await GetSavedAsync()).Select(d => d.Level).Order());
    }

    [Fact]
    public async Task Remove_RemovesOnlyThatEntity_AndReturnsOk()
    {
        var details = await SeedAsync(1, 2);

        var response = await DeleteAsync("/person-details/Remove", new { entity = details.Single(d => d.Level == 1) });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, Assert.Single(await GetSavedAsync()).Level);
    }

    [Fact]
    public async Task RemoveRange_RemovesOnlyThoseEntities_AndReturnsOk()
    {
        var details = await SeedAsync(1, 2, 3);

        var response = await DeleteAsync("/person-details/Remove/Range",
            new { entities = details.Where(d => d.Level != 3) });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(3, Assert.Single(await GetSavedAsync()).Level);
    }

    [Fact]
    public async Task Add_WithIncludes_Fails_AndSavesNothing()
    {
        var response = await _client.PostAsJsonAsync("/person-details/Add",
            new { entity = NewDetail(1), includes = new[] { "Anything" } });

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Empty(await GetSavedAsync());
    }

    private PersonDetail NewDetail(int level) => new() { MiddleName = _name, Level = level, Biography = "test" };

    private async Task<List<PersonDetail>> SeedAsync(params int[] levels)
    {
        await dbFixture.GetRepositoryBase<PersonDetail, Guid>().AddRangeAsync(levels.Select(NewDetail).ToList());
        return await GetSavedAsync();
    }

    private async Task<List<PersonDetail>> GetSavedAsync()
        => (await dbFixture.CreateContext().PersonDetails.As(out var d)
            .Where(d.MemberExp(x => x.MiddleName) == _name)
            .ToListAsync())!;

    private Task<HttpResponseMessage> DeleteAsync(string url, object body)
        => _client.SendAsync(new HttpRequestMessage(HttpMethod.Delete, url) { Content = JsonContent.Create(body) });
}
