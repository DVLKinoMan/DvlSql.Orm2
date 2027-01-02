using System.Text.Json;

namespace Dvali.Orm.SqlServer.IntegrationTests.RepositoryTests.Get;

[Collection("DbCollection"), Trait("Category", "Database")]
public class RepoGetQueryListOrderByTests(DbFixture dbFixture)
{
    // Rows of one test are found by this prefix, because the database is shared
    private readonly string _prefix = Guid.NewGuid().ToString("N");

    [Theory]
    [InlineData("Age", new[] { "c", "a", "d", "b" })]
    [InlineData("Age asc", new[] { "c", "a", "d", "b" })]
    [InlineData("Age DESC", new[] { "b", "a", "d", "c" })]
    [InlineData("Age, Name desc", new[] { "c", "d", "a", "b" })]
    [InlineData("Name desc", new[] { "d", "c", "b", "a" })]
    [InlineData("Id desc", new[] { "d", "c", "b", "a" })]
    [InlineData("Id, Id desc", new[] { "a", "b", "c", "d" })]
    [InlineData("", new[] { "a", "b", "c", "d" })]
    [InlineData("Country/Density", new[] { "b", "d", "a", "c" })]
    [InlineData("Country/Density desc", new[] { "c", "a", "d", "b" })]
    [InlineData("Country/Cities/Density", new[] { "d", "c", "b", "a" })]
    [InlineData("Country/Cities/Density desc", new[] { "c", "d", "b", "a" })]
    public async Task OrdersEntities(string orderBy, string[] expected)
    {
        await AddPersons();

        var persons = await dbFixture.GetRepositoryBase<Person>().GetByQueryListAsync(GetQuery(orderBy));

        Assert.Equal(expected, GetNames(persons.Select(p => p.Name)));
    }

    [Fact]
    public async Task OrdersByIdByDefault()
    {
        await AddPersons();
        var query = new DvlQueryList { Filter = GetQuery("").Filter };

        var persons = await dbFixture.GetRepositoryBase<Person>().GetByQueryListAsync(query);

        Assert.Equal(["a", "b", "c", "d"], GetNames(persons.Select(p => p.Name)));
    }

    [Fact]
    public async Task OrdersEntitiesWithIncludes()
    {
        await AddPersons();
        var query = GetQuery("Country/Density desc");
        query.Includes = ["Country/Cities"];

        var persons = await dbFixture.GetRepositoryBase<Person>().GetByQueryListAsync(query);

        Assert.Equal(["c", "a", "d", "b"], GetNames(persons.Select(p => p.Name)));
        Assert.All(persons, p => Assert.Equal(2, p.Country!.Cities.Count));
    }

    [Fact]
    public async Task OrdersDtosWithAndWithoutIncludes()
    {
        await AddPersons();

        // Includes from the query
        var query = GetQuery("Country/Density desc");
        query.Includes = ["Country/Cities"];
        var dtos = await dbFixture.GetCommandDtoRepositoryBase<PersonCommandDto, Person>().GetByQueryListAsync(query);
        Assert.Equal(["c", "a", "d", "b"], GetNames(dtos.Select(p => p.Name)));

        // No includes
        dtos = await dbFixture.GetCommandDtoRepositoryBase<PersonCommandDto, Person>()
            .GetByQueryListAsync(GetQuery("Age desc"));
        Assert.Equal(["b", "a", "d", "c"], GetNames(dtos.Select(p => p.Name)));

        // Includes defined by the dto
        var includableDtos = await dbFixture
            .GetCommandDtoRepositoryBase<PersonCommandDtoWithCountriesAndCities, Person>()
            .GetByQueryListAsync(GetQuery("Age desc"));
        Assert.Equal(["b", "a", "d", "c"], GetNames(includableDtos.Select(p => p.Name)));
    }

    [Fact]
    public async Task OrdersBeforePaging()
    {
        await AddPersons();
        List<string> names = [];

        for (int i = 0; i < 4; i++)
        {
            var query = GetQuery("Age");
            query.PageSize = 1;
            query.PageIndex = i;
            var page = await dbFixture.GetRepositoryBase<Person>().GetByQueryListAsync(query);
            names.AddRange(GetNames(page.Select(p => p.Name)));
        }

        Assert.Equal(["c", "a", "d", "b"], names);
    }

    [Fact]
    public async Task ReplacesOrderingWhenRepositoryIsReused()
    {
        await AddPersons();
        var repo = dbFixture.GetRepositoryBase<Person>();

        foreach (var (orderBy, expected) in new (string, string[])[]
                 {
                     ("Age", ["c", "a", "d", "b"]),
                     ("Age", ["c", "a", "d", "b"]),
                     ("Country/Density", ["b", "d", "a", "c"]),
                     ("Name desc", ["d", "c", "b", "a"])
                 })
        {
            var persons = await repo.GetByQueryListAsync(GetQuery(orderBy));
            Assert.Equal(expected, GetNames(persons.Select(p => p.Name)));
        }
    }

    [Theory]
    [InlineData("Missing")]
    [InlineData("Country/Missing")]
    [InlineData("IgnoredName")]
    [InlineData("Country")]
    [InlineData(" ")]
    [InlineData(null)]
    [InlineData("Age; DROP TABLE Persons")]
    public async Task ThrowsWhenColumnNameIsNotValid(string? columnName)
    {
        var query = GetQuery("");
        query.OrderBy = [new DvlOrderBy(columnName!)];

        var exception = await Record.ExceptionAsync(() =>
            dbFixture.GetRepositoryBase<Person>().GetByQueryListAsync(query));

        Assert.True(exception is ArgumentException or InvalidOperationException, exception?.ToString());
    }

    [Fact]
    public void ClearOrderingRemovesPreviousOrdering()
    {
        var sql = dbFixture.CreateContext().Persons.As(out var p)
            .Where(p.MemberExp(x => x.Age) > 1)
            .OrderBy(p.MemberExp(x => x.Age))
            .ClearOrdering()
            .OrderByDescending(p.MemberExp(x => x.Name))
            .ToString();

        Assert.EndsWith("ORDER BY p1.Name DESC", sql!.TrimEnd());
    }

    [Fact]
    public void OrderByIsSerializable()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        List<DvlOrderBy> orderBy = [new("Country/Name", DvlOrderDirection.Desc), new("Age")];

        var json = JsonSerializer.Serialize(orderBy, options);

        Assert.Equal(
            """[{"columnName":"Country/Name","direction":"Desc"},{"columnName":"Age","direction":"Asc"}]""", json);
        Assert.Equal(orderBy, JsonSerializer.Deserialize<List<DvlOrderBy>>(json, options));
        Assert.Equal([new DvlOrderBy("Age")],
            JsonSerializer.Deserialize<List<DvlOrderBy>>("""[{"columnName":"Age"}]""", options)!);
    }

    private DvlQueryList GetQuery(string orderBy) => new()
    {
        Filter = new DvlPatternStringFilter { Pattern = $"{_prefix}%", PropertyPath = "Name" },
        OrderBy = GetOrderBy(orderBy)
    };

    // Short form for test data: "Country/Name desc, Age"
    private static List<DvlOrderBy> GetOrderBy(string orderBy) =>
        orderBy.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(term => term.Split(' '))
            .Select(parts => new DvlOrderBy(parts[0],
                parts.Length > 1 ? Enum.Parse<DvlOrderDirection>(parts[1], true) : DvlOrderDirection.Asc))
            .ToList();

    private IEnumerable<string> GetNames(IEnumerable<string> names) => names.Select(n => n[_prefix.Length..]);

    private async Task AddPersons()
    {
        // Added one by one, so that the ids have the same order as the names
        foreach (var person in new[]
                 {
                     GetPerson("a", 20, 30, 40, 41),
                     GetPerson("b", 30, 10, 30, 42),
                     GetPerson("c", 10, 40, 20, 90),
                     GetPerson("d", 20, 20, 10, 80)
                 })
            await dbFixture.GetRepositoryBase<Person>()
                .AddAsync(person, p => p.Include(x => x.Country!).ThenInclude(c => c.Cities));
    }

    private Person GetPerson(string name, int age, int countryDensity, params int[] cityDensities) => new()
    {
        Name = _prefix + name,
        Age = age,
        Country = new Country
        {
            Name = name,
            Density = countryDensity,
            Cities = cityDensities.Select(d => new City { Name = name, Density = d }).ToList()
        }
    };
}
