namespace DvlSql.Orm.SqlServer.IntegrationTests.RemoveTests;

[Collection("DbCollection")]
public class RemoveTests(DbFixture dbFixture)
{
    private readonly DbFixture _dbFixture = dbFixture;
    private readonly Fixture _fixture = new CustomAutoFixture();

    [Fact]
    public async Task RemoveWithoutIncludes()
    {
        // Arrange
        var context = _dbFixture.CreateContext();
        var person = GetPerson();
        await context.Persons.Add(person).ExecuteAsync();

        // Action
        await context.Persons.Remove(person).ExecuteAsync();

        var savedPerson = await context
            .Persons.As(out var p)
            .Where(p.MemberExp(p1 => p1.Id) == person.Id)
            .FirstOrDefaultAsync();

        // Assert
        Assert.Null(savedPerson);
    }

    [Fact]
    public async Task RemoveWihIncludes()
    {
        // Arrange
        var context = _dbFixture.CreateContext();
        var person = GetPerson();
        await context.Persons.Add(person)
            .Include(p => p.Country).ThenInclude(p => p.Cities)
            .Include(p => p.PhoneNumbers).ThenInclude(p => p.Address)
            .ExecuteAsync();

        var countryId = person.CountryId;
        var cityIds = person.Country!.Cities.Select(c => c.Id).ToArray();
        var phoneNumberIds = person.PhoneNumbers.Select(p => p.Id).ToArray();
        var phoneNumberAddressIds = person.PhoneNumbers.Select(p => p.AddressId).ToArray();

        // Action
        await context.Persons.Remove(person)
            .Include(p1 => p1.Country).ThenInclude(p1 => p1.Cities)
            .ExecuteAsync();

        var savedPerson = await context
            .Persons.As(out var p)
            .Where(p.MemberExp(p1 => p1.Id) == person.Id)
            .FirstOrDefaultAsync();
        var savedCountry = await context
            .Countries.As(out var country)
            .Where(country.MemberExp(c1 => c1.Id) == countryId!)
            .FirstOrDefaultAsync();
        var savedCities = await context
            .Cities.As(out var c)
            .Where(c.InExp(c1 => c1.Id, cityIds))
            .ToListAsync();
        var savedPhonenumbers = await context
            .PhoneNumbers.As(out var phone)
            .Where(phone.InExp(c1 => c1.Id, phoneNumberIds))
            .ToListAsync();
        var savedPhonenumberAddresses = await context
            .Addresses.As(out var address)
            .Where(address.InExp(c1 => c1.Id, phoneNumberAddressIds))
            .ToListAsync();

        // Assert
        Assert.Null(savedPerson);
        Assert.Null(savedCountry);
        Assert.True(savedCities.Count == 0);
        Assert.True(savedPhonenumbers.Count != 0);
        Assert.True(savedPhonenumberAddresses.Count != 0);
    }

    [Fact]
    public async Task RemoveWithWhereWithoutIncludes()
    {
        // Arrange
        var context = _dbFixture.CreateContext();
        var person = GetPerson();
        await context.Persons.Add(person).ExecuteAsync();

        // Action
        await context.Persons.As(out var per)
            .Remove(per.MemberExp(p1 => p1.Name) == person.Name)
            .ExecuteAsync();

        var savedPerson = await context
            .Persons.As(out var p)
            .Where(p.MemberExp(p1 => p1.Name) == person.Name)
            .FirstOrDefaultAsync();

        // Assert
        Assert.Null(savedPerson);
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