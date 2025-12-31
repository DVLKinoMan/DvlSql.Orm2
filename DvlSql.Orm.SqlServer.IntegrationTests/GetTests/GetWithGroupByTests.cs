namespace DvlSql.Orm.SqlServer.IntegrationTests.GetTests;

[Collection("DbCollection")]
public class GetWithGroupByTests(DbFixture dbFixture)
{
    private readonly DbFixture _dbFixture = dbFixture;
    private readonly Fixture _fixture = new CustomAutoFixture();

    [Fact]
    public async Task GetWithGroupByEntityWrapper()
    {
        // Arrange
        var context = _dbFixture.CreateContext();
        var persons = Enumerable.Range(0, 3).Select(p => GetPerson()).ToList();
        await context.Persons.AddRange(persons)
            .Include(p => p.Country).ThenInclude(p => p.Address)
            .Include(p => p.PhoneNumbers).ThenInclude(p => p.Address)
            .ExecuteAsync();

        // Action
        var savedPersons = await context.Persons.As(out var p)
            .Where(p.InExp(k => k.Id, persons.Select(p => p.Id).ToArray()))
            .GroupBy(p)
            .SelectKey()
            .ToListAsync();

        // Assert
        Assert.NotNull(savedPersons);
        Assert.True(savedPersons.Count == 3);
    }

    [Fact]
    public async Task GetWithGroupByEntityWrapperAndIncludes()
    {
        // Arrange
        var context = _dbFixture.CreateContext();
        var persons = Enumerable.Range(0, 3).Select(p => GetPerson()).ToList();
        await context.Persons.AddRange(persons)
            .Include(p => p.Country).ThenInclude(p => p.Address)
            .Include(p => p.PhoneNumbers).ThenInclude(p => p.Address)
            .ExecuteAsync();

        // Action
        var savedPersons = await context.Persons.As(out var p)
            .Where(p.InExp(k => k.Id, persons.Select(p => p.Id).ToArray()))
            .GroupBy(p)
            .Include(p => p.PhoneNumbers).ThenInclude(p => p.Address)
            // .Include(p => p.Country).ThenInclude(p => p.Address)
            .SelectKey()
            // .SelectWithKey(p.AverageExp(p=>p.Age))
            .ToListAsync();

        // Assert
        Assert.NotNull(savedPersons);
        Assert.True(savedPersons.Count == 3);
        Assert.NotNull(savedPersons[0].PhoneNumbers);
        Assert.Equal(savedPersons[0].PhoneNumbers[0].Id, persons[0].PhoneNumbers[0].Id);
        Assert.Equal(savedPersons[0].PhoneNumbers[0].PersonId, persons[0].Id);
        Assert.NotNull(savedPersons[0].PhoneNumbers[0].Address);
        Assert.Equal(persons[0].PhoneNumbers[0].AddressId, persons[0].PhoneNumbers[0].Address.Id);
        Assert.Equal(savedPersons[0].PhoneNumbers[0].Address.Id, persons[0].PhoneNumbers[0].AddressId);
        Assert.Equal(savedPersons[0].PhoneNumbers[0].AddressId, persons[0].PhoneNumbers[0].AddressId);
        // Assert.NotNull(savedPersons[0].Country);
        // Assert.Equal(savedPersons[0].Country.Id, persons[0].Country.Id);
        // Assert.Equal(savedPersons[0].CountryId, persons[0].CountryId);
        // Assert.Equal(persons[0].CountryId, persons[0].Country.Id);
        // Assert.NotNull(savedPersons[0].Country.Address);
        // Assert.Equal(savedPersons[0].Country.Address.Id, persons[0].Country.Address.Id);
        // Assert.Equal(savedPersons[0].Country.AddressId, persons[0].Country.AddressId);
        // Assert.Equal(persons[0].Country.AddressId, persons[0].Country.Address.Id);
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
            .Without(p => p.CountryId)
            .Without(p => p.AddressId)
            .Create();

        return person;
    }
}