namespace Dvali.Orm.SqlServer.IntegrationTests.RepositoryTests.Get;

[Collection("DbCollection"), Trait("Category", "Database")]
public class RepoGetByQueryIdsTests(DbFixture dbFixture)
{
    [Fact]
    public async Task ReturnsAllEntitiesWithIncludes()
    {
        // More than the default page size
        var ids = await AddPersons(25);

        var persons = await dbFixture.GetRepositoryBase<Person, int>().GetByQueryIdsAsync(
            new DvlQueryByIds<int> { Ids = ids, Includes = ["Country/Cities"] });

        Assert.Equal(ids, persons.Select(p => p!.Id));
        Assert.All(persons, p => Assert.Equal(2, p!.Country!.Cities.Count));
    }

    [Fact]
    public async Task ReturnsAllEntitiesWithoutIncludes()
    {
        var ids = await AddPersons(3);

        var persons = await dbFixture.GetRepositoryBase<Person, int>().GetByQueryIdsAsync(
            new DvlQueryByIds<int> { Ids = ids });

        Assert.Equal(ids, persons.Select(p => p!.Id).Order());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ReturnsEmptyListWhenThereAreNoIds(bool withIncludes)
    {
        var persons = await dbFixture.GetRepositoryBase<Person, int>().GetByQueryIdsAsync(
            new DvlQueryByIds<int> { Includes = withIncludes ? ["Country"] : [] });

        Assert.Empty(persons);
    }

    private async Task<List<int>> AddPersons(int count)
    {
        var prefix = Guid.NewGuid().ToString("N");
        var persons = Enumerable.Range(0, count).Select(i => new Person
        {
            Name = prefix + i,
            Country = new Country { Name = prefix, Cities = [new City { Name = "a" }, new City { Name = "b" }] }
        }).ToList();
        await dbFixture.GetRepositoryBase<Person>()
            .AddRangeAsync(persons, p => p.Include(x => x.Country!).ThenInclude(c => c.Cities));

        var added = await dbFixture.GetRepositoryBase<Person>().GetByQueryListAsync(new DvlQueryList
        {
            Filter = new DvlPatternStringFilter { Pattern = $"{prefix}%", PropertyPath = "Name" },
            PageSize = count
        });
        Assert.Equal(count, added.Count);

        return added.Select(p => p.Id).ToList();
    }
}
