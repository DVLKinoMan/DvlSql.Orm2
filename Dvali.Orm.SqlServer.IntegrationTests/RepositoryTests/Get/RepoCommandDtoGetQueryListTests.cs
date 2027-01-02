namespace Dvali.Orm.SqlServer.IntegrationTests.RepositoryTests.Get;

[Collection("DbCollection"), Trait("Category", "Database")]
public class RepoCommandDtoGetQueryListTests(DbFixture dbFixture)
{
    private readonly Fixture _fixture = new CustomAutoFixture();

    [Fact]
    public async Task GetQueryListWithRangeFilterAndIncludes()
    {
        // Arrange
        var repo = dbFixture.GetCommandDtoRepositoryBase<PersonCommandDto, Person>();
        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetDtoPerson())
            .ToList();
        await repo.AddRangeAsync(persons, s => s.Include(p => p.Country).ThenInclude(c => c.Cities));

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
    public async Task GetQueryListWithRangeFilterAndWithoutIncludes()
    {
        // Arrange
        var repo = dbFixture.GetCommandDtoRepositoryBase<PersonCommandDtoWithCountriesAndCities, Person>();
        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetDtoPerson<PersonCommandDtoWithCountriesAndCities>())
            .ToList();
        await repo.AddRangeWithIncludesAsync(persons);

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
                }
        };

        // Action
        var dbPersons = await repo.GetByQueryListAsync(query);

        // Assert
        Assert.All(dbPersons,
            p => Assert.Contains(p.Country!.Cities, c => c.Density > minDensity && c.Density < maxDensity));
    }

    private PersonCommandDto GetDtoPerson()
    {
        List<PhoneNumberHistoryCommandDto> phoneNumberHistories1 =
        [
            _fixture.Build<PhoneNumberHistoryCommandDto>()
                .Without(p => p.Id)
                .Without(p => p.PhoneNumberId)
                // .Without(p => p.ChangedAt)
                .Create(),
            _fixture.Build<PhoneNumberHistoryCommandDto>()
                .Without(p => p.Id)
                .Without(p => p.PhoneNumberId)
                // .Without(p => p.ChangedAt)
                .Create(),
        ];
        List<PhoneNumberHistoryCommandDto> phoneNumberHistories2 =
        [
            _fixture.Build<PhoneNumberHistoryCommandDto>()
                .Without(p => p.Id)
                .Without(p => p.PhoneNumberId)
                // .Without(p => p.ChangedAt)
                .Create(),
        ];

        List<PhoneNumberCommandDto> phoneNumbers =
        [
            _fixture.Build<PhoneNumberCommandDto>()
                .Without(p => p.Id)
                .Without(p => p.AddressId)
                .Without(p => p.PhoneNumberHistories)
                .With(p => p.Address, _fixture.Build<AddressCommandDto>()
                    .Without(a => a.Id)
                    .Create())
                .Create(),
            _fixture.Build<PhoneNumberCommandDto>()
                .Without(p => p.Id)
                .Without(p => p.AddressId)
                .With(p => p.PhoneNumberHistories, phoneNumberHistories1)
                .With(p => p.Address, _fixture.Build<AddressCommandDto>()
                    .Without(a => a.Id)
                    .Create())
                .Create(),
            _fixture.Build<PhoneNumberCommandDto>()
                .Without(p => p.Id)
                .Without(p => p.AddressId)
                .With(p => p.PhoneNumberHistories, phoneNumberHistories2)
                .With(p => p.Address, _fixture.Build<AddressCommandDto>()
                    .Without(a => a.Id)
                    .Create())
                .Create(),
        ];

        List<CityCommandDto> cities =
        [
            _fixture.Build<CityCommandDto>()
                .Without(p => p.Id)
                .Without(p => p.CountryId)
                .Create(),
            _fixture.Build<CityCommandDto>()
                .Without(p => p.Id)
                .Without(p => p.CountryId)
                .Create(),
            _fixture.Build<CityCommandDto>()
                .Without(p => p.Id)
                .Without(p => p.CountryId)
                .Create(),
        ];

        var country = _fixture.Build<CountryCommandDto>()
            .With(c => c.Address, _fixture.Build<AddressCommandDto>()
                .Without(a => a.Id)
                .Create())
            .With(c => c.Cities, cities)
            .Without(c => c.Id)
            .Without(c => c.AddressId)
            .Create();

        var person = _fixture.Build<PersonCommandDto>()
            .With(p => p.PhoneNumbers, phoneNumbers)
            .With(p => p.Country, country)
            .Without(p => p.Id)
            .Without(p => p.PersonDetailId)
            .Without(p => p.CountryId)
            .Without(p => p.AddressId)
            .Create();

        return person;
    }

    private TDto GetDtoPerson<TDto>()
        where TDto : PersonCommandDtoIncludable
    {
        List<PhoneNumberHistoryCommandDto> phoneNumberHistories1 =
        [
            _fixture.Build<PhoneNumberHistoryCommandDto>()
                .Without(p => p.Id)
                .Without(p => p.PhoneNumberId)
                // .Without(p => p.ChangedAt)
                .Create(),
            _fixture.Build<PhoneNumberHistoryCommandDto>()
                .Without(p => p.Id)
                .Without(p => p.PhoneNumberId)
                // .Without(p => p.ChangedAt)
                .Create(),
        ];
        List<PhoneNumberHistoryCommandDto> phoneNumberHistories2 =
        [
            _fixture.Build<PhoneNumberHistoryCommandDto>()
                .Without(p => p.Id)
                .Without(p => p.PhoneNumberId)
                // .Without(p => p.ChangedAt)
                .Create(),
        ];

        List<PhoneNumberCommandDto> phoneNumbers =
        [
            _fixture.Build<PhoneNumberCommandDto>()
                .Without(p => p.Id)
                .Without(p => p.AddressId)
                .Without(p => p.PhoneNumberHistories)
                .With(p => p.Address, _fixture.Build<AddressCommandDto>()
                    .Without(a => a.Id)
                    .Create())
                .Create(),
            _fixture.Build<PhoneNumberCommandDto>()
                .Without(p => p.Id)
                .Without(p => p.AddressId)
                .With(p => p.PhoneNumberHistories, phoneNumberHistories1)
                .With(p => p.Address, _fixture.Build<AddressCommandDto>()
                    .Without(a => a.Id)
                    .Create())
                .Create(),
            _fixture.Build<PhoneNumberCommandDto>()
                .Without(p => p.Id)
                .Without(p => p.AddressId)
                .With(p => p.PhoneNumberHistories, phoneNumberHistories2)
                .With(p => p.Address, _fixture.Build<AddressCommandDto>()
                    .Without(a => a.Id)
                    .Create())
                .Create(),
        ];

        List<CityCommandDto> cities =
        [
            _fixture.Build<CityCommandDto>()
                .Without(p => p.Id)
                .Without(p => p.CountryId)
                .Create(),
            _fixture.Build<CityCommandDto>()
                .Without(p => p.Id)
                .Without(p => p.CountryId)
                .Create(),
            _fixture.Build<CityCommandDto>()
                .Without(p => p.Id)
                .Without(p => p.CountryId)
                .Create(),
        ];

        var country = _fixture.Build<CountryCommandDto>()
            .With(c => c.Address, _fixture.Build<AddressCommandDto>()
                .Without(a => a.Id)
                .Create())
            .With(c => c.Cities, cities)
            .Without(c => c.Id)
            .Without(c => c.AddressId)
            .Create();

        var person = _fixture.Build<TDto>()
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