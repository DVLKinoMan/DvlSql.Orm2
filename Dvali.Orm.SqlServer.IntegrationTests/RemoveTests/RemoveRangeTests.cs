namespace Dvali.Orm.SqlServer.IntegrationTests.RemoveTests;

[Collection("DbCollection"), Trait("Category", "Database")]
public class RemoveRangeTests(DbFixture dbFixture)
{
    private readonly DbFixture _dbFixture = dbFixture;
    private readonly Fixture _fixture = new CustomAutoFixture();

    [Fact]
    public async Task RemoveRangeWithoutIncludes()
    {
        // Arrange
        var context = _dbFixture.CreateContext();
        var persons = GetPersons();
        await context.Persons.AddRange(persons).ExecuteAsync();

        // Action
        await context.Persons.RemoveRange(persons).ExecuteAsync();

        var savedPersons = await context
            .Persons.As(out var p)
            .Where(p.InExp(p1 => p1.Id, persons.Select(p => p.Id).ToArray()))
            .ToListAsync();

        // Assert
        Assert.True(savedPersons.Count == 0);
    }

    [Fact]
    public async Task RemoveRangeWithWhereWithoutIncludes()
    {
        // Arrange
        var context = _dbFixture.CreateContext();
        var persons = GetPersons();
        await context.Persons.AddRange(persons).ExecuteAsync();

        // Action
        await context.Persons.As(out var per)
            .Remove(per.InExp(p1 => p1.Name, persons.Select(p => p.Name).ToArray()))
            .ExecuteAsync();

        var savedPerson = await context
            .Persons.As(out var p)
            .Where(p.InExp(p1 => p1.Name, persons.Select(p => p.Name).ToArray()))
            .FirstOrDefaultAsync();

        // Assert
        Assert.Null(savedPerson);
    }

    private List<Person> GetPersons()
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
        List<PhoneNumberHistory> phoneNumberHistories3 =
        [
            _fixture.Build<PhoneNumberHistory>()
                .Without(p => p.Id)
                .Without(p => p.PhoneNumberId)
                .Without(p => p.ChangedAt)
                .Create(),
        ];
        List<PhoneNumberHistory> phoneNumberHistories4 =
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
                .Create()
        ];

        List<PhoneNumber> phoneNumbers2 =
        [
            _fixture.Build<PhoneNumber>()
                .Without(p => p.Id)
                .Without(p => p.AddressId)
                .With(p => p.PhoneNumberHistories, phoneNumberHistories3)
                .With(p => p.Address, _fixture.Build<Address>()
                    .Without(a => a.Id)
                    .Create())
                .Create(),
        ];

        List<PhoneNumber> phoneNumbers3 =
        [
            _fixture.Build<PhoneNumber>()
                .Without(p => p.Id)
                .Without(p => p.AddressId)
                .With(p => p.PhoneNumberHistories, phoneNumberHistories4)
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
        List<City> cities2 =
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
        List<City> cities3 =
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
        var country2 = _fixture.Build<Country>()
            .With(c => c.Address, _fixture.Build<Address>()
                .Without(a => a.Id)
                .Create())
            .With(c => c.Cities, cities2)
            .Without(c => c.Id)
            .Without(c => c.AddressId)
            .Create();
        var country3 = _fixture.Build<Country>()
            .With(c => c.Address, _fixture.Build<Address>()
                .Without(a => a.Id)
                .Create())
            .With(c => c.Cities, cities3)
            .Without(c => c.Id)
            .Without(c => c.AddressId)
            .Create();

        List<Person> persons =
        [
            _fixture.Build<Person>()
                .With(p => p.PhoneNumbers, phoneNumbers)
                .With(p => p.Country, country)
                .Without(p => p.Id)
                .Without(p => p.PersonDetailId)
                .Without(p => p.CountryId)
                .Without(p => p.AddressId)
                .Create(),
            _fixture.Build<Person>()
                .With(p => p.PhoneNumbers, phoneNumbers2)
                .With(p => p.Country, country2)
                .Without(p => p.Id)
                .Without(p => p.PersonDetailId)
                .Without(p => p.CountryId)
                .Without(p => p.AddressId)
                .Create(),
            _fixture.Build<Person>()
                .With(p => p.PhoneNumbers, phoneNumbers3)
                .With(p => p.Country, country3)
                .Without(p => p.Id)
                .Without(p => p.PersonDetailId)
                .Without(p => p.CountryId)
                .Without(p => p.AddressId)
                .Create(),
        ];

        return persons;
    }
}