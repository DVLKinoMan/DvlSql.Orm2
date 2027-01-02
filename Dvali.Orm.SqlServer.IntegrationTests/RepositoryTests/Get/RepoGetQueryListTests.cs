namespace Dvali.Orm.SqlServer.IntegrationTests.RepositoryTests.Get;

[Collection("DbCollection"), Trait("Category", "Database")]
public class RepoGetQueryListTests(DbFixture dbFixture)
{
    private readonly Fixture _fixture = new CustomAutoFixture();

    [Fact]
    public async Task GetQueryListWithRangeFilterWithoutIncludingEnds()
    {
        // Arrange
        var repo = dbFixture.GetRepositoryBase<Person>();
        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetPerson())
            .ToList();
        await repo.AddRangeAsync(persons);

        int minAge = persons.Min(p => p.Age);
        int maxAge = persons.Max(p => p.Age);
        var query = new DvlQueryList()
        {
            Filter =
                new DvlRangeFilter<int>()
                {
                    Start = minAge,
                    End = maxAge,
                    IncludingEnds = false,
                    PropertyPath = "Age"
                }
        };

        // Action
        var dbPersons = await repo.GetByQueryListAsync(query);

        // Assert
        Assert.All(dbPersons, p => Assert.True(p.Age > minAge && p.Age < maxAge));
    }

    [Fact]
    public async Task GetQueryListWithRangeFilterAndIncludes()
    {
        // Arrange
        var repo = dbFixture.GetRepositoryBase<Person>();
        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetPerson())
            .ToList();
        await repo.AddRangeAsync(persons, p => p.Include(p => p.Country).ThenInclude(c => c.Cities));

        int minDensity = persons.Min(p => p.Country.Cities.Min(c => c.Density));
        int maxDensity = persons.Max(p => p.Country.Cities.Max(c => c.Density));
        var query = new DvlQueryList()
        {
            Filter =
                new DvlRangeFilter<int>()
                {
                    Start = minDensity,
                    End = maxDensity,
                    IncludingEnds = false,
                    PropertyPath = "Country/Cities/Density"
                },
            Includes = ["Country/Cities"]
        };

        // Action
        var dbPersons = await repo.GetByQueryListAsync(query);

        // Assert
        Assert.All(dbPersons,
            p => Assert.Contains(p.Country!.Cities, c => c.Density > minDensity && c.Density < maxDensity));
    }

    [Fact]
    public async Task GetQueryListWithAndFilterDontSelects()
    {
        // Arrange
        var repo = dbFixture.GetRepositoryBase<Person>();
        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetPerson())
            .ToList();
        await repo.AddRangeAsync(persons, p => p.Include(p => p.Country).ThenInclude(c => c.Cities));

        int minDensity = persons.Min(p => p.Country.Cities.Min(c => c.Density));
        int maxDensity = persons.Max(p => p.Country.Cities.Max(c => c.Density));
        var query = new DvlQueryList()
        {
            Filter =
                new DvlAndFilter([
                    new DvlRangeFilter<int>()
                    {
                        Start = minDensity,
                        End = maxDensity,
                        IncludingEnds = false,
                        PropertyPath = "Country/Cities/Density"
                    },
                    new DvlRangeFilter<int>()
                    {
                        Start = minDensity - 50,
                        End = minDensity,
                        IncludingEnds = false,
                        PropertyPath = "Country/Cities/Density"
                    }
                ]),
            Includes = ["Country/Cities"]
        };

        // Action
        var dbPersons = await repo.GetByQueryListAsync(query);

        // Assert
        Assert.True(dbPersons.Count == 0);
    }

    [Fact]
    public async Task GetQueryListWithAndFilterWithNotDoesSelect()
    {
        // Arrange
        var repo = dbFixture.GetRepositoryBase<Person>();
        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetPerson())
            .ToList();
        await repo.AddRangeAsync(persons, p => p.Include(p => p.Country).ThenInclude(c => c.Cities));

        int minDensity = persons.Min(p => p.Country.Cities.Min(c => c.Density));
        int maxDensity = persons.Max(p => p.Country.Cities.Max(c => c.Density));
        var query = new DvlQueryList()
        {
            Filter =
                new DvlAndFilter([
                    new DvlRangeFilter<int>()
                    {
                        Start = minDensity + 1,
                        End = maxDensity,
                        IncludingEnds = false,
                        PropertyPath = "Country/Cities/Density"
                    },
                    new DvlRangeFilter<int>()
                    {
                        Start = minDensity - 50,
                        End = minDensity,
                        IncludingEnds = false,
                        PropertyPath = "Country/Cities/Density"
                    }
                ])
                {
                    Not = true
                },
            Includes = ["Country/Cities"]
        };

        // Action
        var dbPersons = await repo.GetByQueryListAsync(query);

        // Assert
        Assert.True(dbPersons.Count != 0);
    }

    [Fact]
    public async Task GetQueryListWithAndFilterWithOperatorDontSelects()
    {
        // Arrange
        var repo = dbFixture.GetRepositoryBase<Person>();
        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetPerson())
            .ToList();
        await repo.AddRangeAsync(persons, p => p.Include(p => p.Country).ThenInclude(c => c.Cities));

        int minDensity = persons.Min(p => p.Country.Cities.Min(c => c.Density));
        int maxDensity = persons.Max(p => p.Country.Cities.Max(c => c.Density));
        var query = new DvlQueryList()
        {
            Filter =
                new DvlRangeFilter<int>()
                {
                    Start = minDensity,
                    End = maxDensity,
                    IncludingEnds = false,
                    PropertyPath = "Country/Cities/Density"
                } &
                new DvlRangeFilter<int>()
                {
                    Start = minDensity - 50,
                    End = minDensity,
                    IncludingEnds = false,
                    PropertyPath = "Country/Cities/Density"
                },
            Includes = ["Country/Cities"]
        };

        // Action
        var dbPersons = await repo.GetByQueryListAsync(query);

        // Assert
        Assert.True(dbPersons.Count == 0);
    }

    [Fact]
    public async Task GetQueryListWithAndFilterWithOperatorWithNotDoesSelect()
    {
        // Arrange
        var repo = dbFixture.GetRepositoryBase<Person>();
        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetPerson())
            .ToList();
        await repo.AddRangeAsync(persons, p => p.Include(p => p.Country).ThenInclude(c => c.Cities));

        int minDensity = persons.Min(p => p.Country.Cities.Min(c => c.Density));
        int maxDensity = persons.Max(p => p.Country.Cities.Max(c => c.Density));
        var query = new DvlQueryList()
        {
            Filter =
                !(new DvlRangeFilter<int>()
                  {
                      Start = minDensity,
                      End = maxDensity,
                      IncludingEnds = false,
                      PropertyPath = "Country/Cities/Density"
                  } &
                  new DvlRangeFilter<int>()
                  {
                      Start = minDensity - 50,
                      End = minDensity,
                      IncludingEnds = false,
                      PropertyPath = "Country/Cities/Density"
                  }),
            Includes = ["Country/Cities"]
        };

        // Action
        var dbPersons = await repo.GetByQueryListAsync(query);

        // Assert
        Assert.True(dbPersons.Count != 0);
    }

    [Fact]
    public async Task GetQueryListWithAndFilterWithOperatorWithIncludesSelect()
    {
        // Arrange
        var repo = dbFixture.GetRepositoryBase<Person>();
        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetPerson())
            .ToList();
        await repo.AddRangeAsync(persons, p => p.Include(p => p.Country).ThenInclude(c => c.Cities));

        int minDensity = persons.Min(p => p.Country.Cities.Min(c => c.Density));
        int maxDensity = persons.Max(p => p.Country.Cities.Max(c => c.Density));
        string namePattern = persons.Where(p => p.Country.Cities.Any(c => c.Name.Length > 4))
            .Select(p => p.Country.Cities.Where(c => c.Name.Length > 4).FirstOrDefault())
            .First()
            .Name.Substring(0, 3);
        var query = new DvlQueryList()
        {
            Filter =
                new DvlRangeFilter<int>()
                {
                    Start = minDensity,
                    End = maxDensity,
                    IncludingEnds = false,
                    PropertyPath = "Country/Cities/Density"
                } &
                new DvlPatternStringFilter()
                {
                    Pattern = namePattern,
                    PropertyPath = "Country/Cities/Name"
                },
            Includes = ["Country/Cities"]
        };

        // Action
        var dbPersons = await repo.GetByQueryListAsync(query);

        // Assert
        Assert.All(dbPersons,
            p => Assert.Contains(p.Country!.Cities,
                c => c.Density > minDensity && c.Density < maxDensity && c.Name.Contains(namePattern)));
    }

    [Fact]
    public async Task GetQueryListWithOrFilterSelects()
    {
        // Arrange
        var repo = dbFixture.GetRepositoryBase<Person>();
        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetPerson())
            .ToList();
        await repo.AddRangeAsync(persons, p => p.Include(p => p.Country).ThenInclude(c => c.Cities));

        int minDensity = persons.Min(p => p.Country.Cities.Min(c => c.Density));
        int maxDensity = persons.Max(p => p.Country.Cities.Max(c => c.Density));
        var query = new DvlQueryList()
        {
            Filter =
                new DvlOrFilter([
                    new DvlRangeFilter<int>()
                    {
                        Start = maxDensity,
                        End = minDensity,
                        IncludingEnds = false,
                        PropertyPath = "Country/Cities/Density"
                    },
                    new DvlRangeFilter<int>()
                    {
                        Start = minDensity,
                        End = maxDensity,
                        IncludingEnds = false,
                        PropertyPath = "Country/Cities/Density"
                    }
                ]),
            Includes = ["Country/Cities"]
        };

        // Action
        var dbPersons = await repo.GetByQueryListAsync(query);

        // Assert
        Assert.All(dbPersons,
            p => Assert.Contains(p.Country!.Cities, c => c.Density > minDensity && c.Density < maxDensity));
    }

    [Fact]
    public async Task GetQueryListWithOrFilterWithOperatorDontSelects()
    {
        // Arrange
        var repo = dbFixture.GetRepositoryBase<Person>();
        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetPerson())
            .ToList();
        await repo.AddRangeAsync(persons, p => p.Include(p => p.Country).ThenInclude(c => c.Cities));

        int minDensity = persons.Min(p => p.Country.Cities.Min(c => c.Density));
        int maxDensity = persons.Max(p => p.Country.Cities.Max(c => c.Density));
        var query = new DvlQueryList()
        {
            Filter =
                new DvlRangeFilter<int>()
                {
                    Start = maxDensity,
                    End = minDensity,
                    IncludingEnds = false,
                    PropertyPath = "Country/Cities/Density"
                } |
                new DvlRangeFilter<int>()
                {
                    Start = minDensity,
                    End = minDensity - 50,
                    IncludingEnds = false,
                    PropertyPath = "Country/Cities/Density"
                },
            Includes = ["Country/Cities"]
        };

        // Action
        var dbPersons = await repo.GetByQueryListAsync(query);

        // Assert
        Assert.True(dbPersons.Count == 0);
    }

    [Fact]
    public async Task GetQueryListWithOrFilterWithOperatorWithNotSelects()
    {
        // Arrange
        var repo = dbFixture.GetRepositoryBase<Person>();
        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetPerson())
            .ToList();
        await repo.AddRangeAsync(persons, p => p.Include(p => p.Country).ThenInclude(c => c.Cities));

        int minDensity = persons.Min(p => p.Country.Cities.Min(c => c.Density));
        int maxDensity = persons.Max(p => p.Country.Cities.Max(c => c.Density));
        var query = new DvlQueryList()
        {
            Filter =
                !(new DvlRangeFilter<int>()
                  {
                      Start = maxDensity,
                      End = minDensity,
                      IncludingEnds = false,
                      PropertyPath = "Country/Cities/Density"
                  } |
                  !new DvlExactMatchFilter<string>()
                  {
                      Exact = Guid.NewGuid().ToString(),
                      PropertyPath = "Country/Cities/Name"
                  }),
            Includes = ["Country/Cities"]
        };

        // Action
        var dbPersons = await repo.GetByQueryListAsync(query);

        // Assert
        Assert.True(dbPersons.Count == 0);
    }

    private Person GetPerson()
    {
        List<PhoneNumberHistory> phoneNumberHistories1 =
        [
            _fixture.Build<PhoneNumberHistory>()
                .Without(p => p.Id)
                .Without(p => p.PhoneNumberId)
                .Without(p => p.ChangedAt)
                .Create(),
            _fixture.Build<PhoneNumberHistory>()
                .Without(p => p.Id)
                .Without(p => p.PhoneNumberId)
                .Without(p => p.ChangedAt)
                .Create(),
        ];
        List<PhoneNumberHistory> phoneNumberHistories2 =
        [
            _fixture.Build<PhoneNumberHistory>()
                .Without(p => p.Id)
                .Without(p => p.PhoneNumberId)
                .Without(p => p.ChangedAt)
                .Create(),
        ];

        List<PhoneNumber> phoneNumbers =
        [
            _fixture.Build<PhoneNumber>()
                .Without(p => p.Id)
                .Without(p => p.AddressId)
                .Without(p => p.PhoneNumberHistories)
                .With(p => p.Address, _fixture.Build<Address>()
                    .Without(a => a.Id)
                    .Create())
                .Create(),
            _fixture.Build<PhoneNumber>()
                .Without(p => p.Id)
                .Without(p => p.AddressId)
                .With(p => p.PhoneNumberHistories, phoneNumberHistories1)
                .With(p => p.Address, _fixture.Build<Address>()
                    .Without(a => a.Id)
                    .Create())
                .Create(),
            _fixture.Build<PhoneNumber>()
                .Without(p => p.Id)
                .Without(p => p.AddressId)
                .With(p => p.PhoneNumberHistories, phoneNumberHistories2)
                .With(p => p.Address, _fixture.Build<Address>()
                    .Without(a => a.Id)
                    .Create())
                .Create(),
        ];

        List<City> cities =
        [
            _fixture.Build<City>()
                .Without(p => p.Id)
                .Without(p => p.CountryId)
                .With(p => p.Name, "cityName5")
                .Create(),
            _fixture.Build<City>()
                .Without(p => p.Id)
                .Without(p => p.CountryId)
                .Create(),
            _fixture.Build<City>()
                .Without(p => p.Id)
                .Without(p => p.CountryId)
                .Create(),
        ];

        var country = _fixture.Build<Country>()
            .With(c => c.Address, _fixture.Build<Address>()
                .Without(a => a.Id)
                .Create())
            .With(c => c.Cities, cities)
            .Without(c => c.Id)
            .Without(c => c.AddressId)
            .Create();

        var person = _fixture.Build<Person>()
            .With(p => p.PhoneNumbers, phoneNumbers)
            .With(p => p.Country, country)
            .Without(p => p.Id)
            .Without(p => p.PersonDetailId)
            .Without(p => p.CountryId)
            .Without(p => p.AddressId)
            .Create();

        return person;
    }
}