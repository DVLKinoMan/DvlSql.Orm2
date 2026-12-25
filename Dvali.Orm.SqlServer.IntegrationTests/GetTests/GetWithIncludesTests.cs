namespace Dvali.Orm.SqlServer.IntegrationTests.GetTests;

[Collection("DbCollection")]
public class GetWithIncludesTests(DbFixture dbFixture)
{
    private readonly DbFixture _dbFixture = dbFixture;
    private readonly Fixture _fixture = new CustomAutoFixture();

    [Fact]
    public async Task GetWithIncludesAndAlias()
    {
        // Arrange
        var context = _dbFixture.CreateContext();
        var person = GetPerson();
        await context.Persons.Add(person)
            .Include(p => p.Country).ThenInclude(p => p.Address)
            .Include(p => p.PhoneNumbers).ThenInclude(p => p.Address)
            .Include(p => p.PersonDetail)
            .ExecuteAsync();

        // Action
        var savedPerson = await context.Persons.As(out var p)
            .Include(p => p.PhoneNumbers).ThenInclude(p => p.Address)
            .Include(p => p.Country).ThenInclude(p => p.Address)
            .Include(p => p.PersonDetail)
            .Where(p.MemberExp(k => k.Id) == person.Id)
            .FirstOrDefaultAsync();

        // Assert
        Assert.True(person.Id > 0);
        Assert.NotNull(savedPerson);
        Assert.Equal(savedPerson.Id, person.Id);
        Assert.Equal(savedPerson.CountryId, person.CountryId);
        Assert.Equal(savedPerson.Country.AddressId, person.Country.AddressId);
        Assert.Equal(savedPerson.PersonDetailId, person.PersonDetail.Id);
    }

    [Fact]
    public async Task GetCollectionIncludeReturnsEmptyCollectionWhenNoRowsExist()
    {
        // Arrange
        var context = _dbFixture.CreateContext();
        var person = GetPerson();
        person.PhoneNumbers = [];
        await context.Persons.Add(person)
            .Include(p => p.PhoneNumbers)
            .ExecuteAsync();

        // Action
        var savedPerson = await context.Persons.As(out var p)
            .Include(p => p.PhoneNumbers)
            .Where(p.MemberExp(k => k.Id) == person.Id)
            .FirstOrDefaultAsync();

        // Assert
        Assert.NotNull(savedPerson);
        Assert.NotNull(savedPerson.PhoneNumbers);
        Assert.Empty(savedPerson.PhoneNumbers);
    }

    [Fact]
    public async Task GetWithIncludesAndWrapper()
    {
        // Arrange
        var context = _dbFixture.CreateContext();
        var person = GetPerson();
        await context.Persons.Add(person)
            .Include(p => p.Country).ThenInclude(p => p.Address)
            .Include(p => p.PhoneNumbers).ThenInclude(p => p.Address)
            .Include(p => p.PersonDetail)
            .ExecuteAsync();

        // Action
        var savedPerson = await context.Persons.As(out var p)
            .Include(p => p.PhoneNumbers).ThenInclude(p => p.Address, out var address1)
            .Include(p => p.Country, out var c).ThenInclude(p => p.Address, out var address2)
            .Include(p => p.Country, out var c2).ThenInclude(p => p.Cities)
            .Include(p => p.Country, out var c3).ThenInclude(p => p.Address, out var address3)
            .Include(p => p.PersonDetail)
            .Where(c.MemberExp(c => c.Id) == person.CountryId &
                   address2.MemberExp(a => a.Id) == person.Country.AddressId)
            .FirstOrDefaultAsync();

        // Assert
        Assert.True(person.Id > 0);
        Assert.NotNull(savedPerson);
        Assert.Equal(savedPerson.Id, person.Id);
        Assert.Equal(savedPerson.CountryId, person.CountryId);
        Assert.Equal(savedPerson.Country.AddressId, person.Country.AddressId);
        Assert.Equal(savedPerson.PersonDetailId, person.PersonDetail.Id);
        Assert.Null(address1);
        Assert.Null(c2);
        Assert.Null(c3);
        Assert.Null(address3);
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

        var personDetails = _fixture.Build<PersonDetail>()
            .Without(p => p.Id)
            .Create();

        var person = _fixture.Build<Person>()
            .With(p => p.PhoneNumbers, phoneNumbers)
            .With(p => p.Country, country)
            .With(p => p.PersonDetail, personDetails)
            .Without(p => p.Id)
            .Without(p => p.PersonDetailId)
            .Without(p => p.CountryId)
            .Without(p => p.AddressId)
            .Create();

        return person;
    }
}