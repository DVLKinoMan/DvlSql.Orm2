using System.Net;
using System.Net.Http.Json;
using System.Text;
using Dvali.Orm.SqlServer.Api;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace Dvali.Orm.SqlServer.IntegrationTests.ApiTests;

[ApiController]
[Route("person-entities")]
public class PersonEntitiesController(IDvlRepository<Person, int> repository)
    : DvlControllerBase<Person, int>(repository);

public class PersonReadDto : DvlCommandDtoBase<Person>
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int Age { get; set; }
}

[ApiController]
[Route("person-dtos")]
public class PersonDtosController(ICommandDtoRepository<PersonReadDto, Person, int> repository)
    : DvlControllerDtoBase<PersonReadDto, Person, int>(repository);

/// <summary>
/// Read endpoints of the base controllers, called over HTTP
/// </summary>
[Collection("DbCollection"), Trait("Category", "Database")]
public class ControllerReadTests(DbFixture dbFixture) : IAsyncLifetime
{
    private readonly string _prefix = Guid.NewGuid().ToString("N");
    private WebApplication _app = null!;
    private HttpClient _client = null!;

    public async Task InitializeAsync()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddDvlApiExtensions<DbContext>(
            new DvlSqlDbContextOptions(TestConfiguration.ConnectionString),
            typeof(PersonCommandDto).Assembly);
        builder.Services.AddControllers().AddApplicationPart(typeof(PersonEntitiesController).Assembly);

        _app = builder.Build();
        // Return a 500 response with the exception, so that failed tests show the reason
        _app.UseExceptionHandler(error => error.Run(context =>
            context.Response.WriteAsync(context.Features.Get<IExceptionHandlerFeature>()!.Error.ToString())));
        _app.MapControllers();
        await _app.StartAsync();
        _client = _app.GetTestClient();

        foreach (var (name, age, density) in new[] { ("a", 20, 3), ("b", 30, 1), ("c", 10, 2) })
            await dbFixture.GetRepositoryBase<Person>().AddAsync(
                new Person
                {
                    Name = _prefix + name,
                    Age = age,
                    Country = new Country { Name = name, Density = density }
                },
                p => p.Include(x => x.Country!));
    }

    public async Task DisposeAsync() => await _app.DisposeAsync();

    [Theory]
    [InlineData("person-entities")]
    [InlineData("person-dtos")]
    public async Task GetList_AppliesOrderBy(string route)
    {
        Assert.Equal("bac", await GetNamesAsync(route, """[{ "columnName": "Age", "direction": "Desc" }]"""));
        Assert.Equal("cab", await GetNamesAsync(route, """[{ "columnName": "Age" }]"""));
        Assert.Equal("bca", await GetNamesAsync(route, """[{ "columnName": "Country/Density", "direction": "Asc" }]"""));
        Assert.Equal("abc", await GetNamesAsync(route, "[]"));
    }

    [Fact]
    public async Task GetList_Fails_WhenOrderByIsNotValid()
    {
        var response = await GetListAsync("person-entities", """[{ "columnName": "Missing" }]""");

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
    }

    [Fact]
    public async Task GetByIds_WithIncludes_ReturnsAll()
    {
        var list = await GetListAsync("person-entities", "[]");
        var ids = (await list.Content.ReadFromJsonAsync<List<Person>>())!.Select(p => p.Id).ToList();

        var response = await _client.PostAsJsonAsync("/person-entities/Get/ByIds",
            new { ids, includes = new[] { "Country" } });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = (await response.Content.ReadFromJsonAsync<List<Person>>())!;
        Assert.Equal(ids, result.Select(p => p.Id));
        Assert.Equal(["a", "b", "c"], result.Select(p => p.Country!.Name));
    }

    private async Task<string> GetNamesAsync(string route, string orderBy)
    {
        var response = await GetListAsync(route, orderBy);
        Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        var persons = (await response.Content.ReadFromJsonAsync<List<NameOnly>>())!;

        return string.Concat(persons.Select(p => p.Name[_prefix.Length..]));
    }

    private Task<HttpResponseMessage> GetListAsync(string route, string orderBy) =>
        _client.PostAsync($"/{route}/Get/List", new StringContent(
            $$"""
              {
                "filter": { "filterType": "PatternString", "propertyPath": "Name", "exact": null, "pattern": "{{_prefix}}%" },
                "orderBy": {{orderBy}}
              }
              """, Encoding.UTF8, "application/json"));

    private record NameOnly(string Name);
}
