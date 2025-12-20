namespace DvlSql.Orm.SqlServer.IntegrationTests;

[Collection("DbCollection")]
public class AddTests(DbFixture dbFixture)
{
    private readonly DbFixture _dbFixture = dbFixture;
    private readonly Fixture _fixture = new CustomAutoFixture();

    [Fact]
    public async Task AddWithoutIncludes()
    {
        // Arrange
        var context = _dbFixture.CreateContext();

        var person = GetPerson();

        // Action
        await context.Persons.Add(person).ExecuteAsync();

        var savedPerson = await context.Persons.As(out var p)
            .Include(p => p.Country)
            .Include(p => p.Address)
            .Include(p => p.PhoneNumbers)
            .Where(p.MemberExp(p1 => p1.Id) == person.Id)
            .FirstOrDefaultAsync();

        // Assert
        Assert.True(person.Id > 0);
        Assert.NotNull(savedPerson);
        Assert.Equal(savedPerson.Id, person.Id);
        Assert.Equal(savedPerson.Name, person.Name);
        Assert.Equal(savedPerson.Age, person.Age);
        Assert.Null(savedPerson.CountryId);
        Assert.Null(savedPerson.AddressId);
        Assert.Null(savedPerson.Country);
        Assert.Null(savedPerson.Address);
        Assert.Null(savedPerson.IgnoredName);
        Assert.Null(savedPerson.PhoneNumbers);
    }

    [Fact]
    public async Task AddWithEntityInclude()
    {
        // Arrange
        var context = _dbFixture.CreateContext();

        var person = GetPerson();

        // Action
        await context.Persons.Add(person)
            .Include(p => p.Country)
            .ExecuteAsync();

        var savedPerson = await context.Persons.As(out var p)
            .Include(p => p.Country)
            .Include(p => p.Address)
            .Include(p => p.PhoneNumbers)
            .Where(p.MemberExp(p1 => p1.Id) == person.Id)
            .FirstOrDefaultAsync();

        // Assert
        Assert.True(person.Id > 0);
        Assert.NotNull(savedPerson);
        Assert.Equal(savedPerson.Id, person.Id);
        Assert.Equal(savedPerson.Name, person.Name);
        Assert.Equal(savedPerson.Age, person.Age);
        Assert.NotNull(savedPerson.CountryId);
        Assert.Null(savedPerson.AddressId);
        Assert.NotNull(savedPerson.Country);
        Assert.Null(savedPerson.Address);
        Assert.Null(savedPerson.IgnoredName);
        Assert.Null(savedPerson.PhoneNumbers);
    }

    [Fact]
    public async Task AddWithCollectionInclude()
    {
        // Arrange
        var context = _dbFixture.CreateContext();

        var person = GetPerson();

        // Action
        await context.Persons.Add(person)
            .Include(p => p.PhoneNumbers)
            .ExecuteAsync();

        var savedPerson = await context.Persons.As(out var p)
            .Include(p => p.Country)
            .Include(p => p.Address)
            .Include(p => p.PhoneNumbers)
            .Where(p.MemberExp(p1 => p1.Id) == person.Id)
            .FirstOrDefaultAsync();

        // Assert
        Assert.True(person.Id > 0);
        Assert.True(person.PhoneNumbers[0].Id > 0);
        Assert.NotNull(savedPerson);
        Assert.NotNull(savedPerson.PhoneNumbers);

        Assert.Equal(savedPerson.PhoneNumbers[0].Id, person.PhoneNumbers[0].Id);
        Assert.Equal(savedPerson.PhoneNumbers[0].PersonId, person.Id);
        Assert.Equal(savedPerson.PhoneNumbers[0].IsDefault, person.PhoneNumbers[0].IsDefault);
        Assert.Equal(savedPerson.PhoneNumbers[0].IsWorkPhone, person.PhoneNumbers[0].IsWorkPhone);
        Assert.Equal(savedPerson.PhoneNumbers[0].Value, person.PhoneNumbers[0].Value);
        Assert.Null(savedPerson.PhoneNumbers[0].Person);
        Assert.Null(savedPerson.PhoneNumbers[0].Address);
        Assert.Null(savedPerson.PhoneNumbers[0].AddressId);

        Assert.Equal(savedPerson.PhoneNumbers[1].Id, person.PhoneNumbers[1].Id);
        Assert.Equal(savedPerson.PhoneNumbers[1].PersonId, person.Id);
        Assert.Equal(savedPerson.PhoneNumbers[1].IsDefault, person.PhoneNumbers[1].IsDefault);
        Assert.Equal(savedPerson.PhoneNumbers[1].IsWorkPhone, person.PhoneNumbers[1].IsWorkPhone);
        Assert.Equal(savedPerson.PhoneNumbers[1].Value, person.PhoneNumbers[1].Value);
        Assert.Null(savedPerson.PhoneNumbers[1].Person);
        Assert.Null(savedPerson.PhoneNumbers[1].Address);
        Assert.Null(savedPerson.PhoneNumbers[1].AddressId);

        Assert.Equal(savedPerson.PhoneNumbers[2].Id, person.PhoneNumbers[2].Id);
        Assert.Equal(savedPerson.PhoneNumbers[2].PersonId, person.Id);
        Assert.Equal(savedPerson.PhoneNumbers[2].IsDefault, person.PhoneNumbers[2].IsDefault);
        Assert.Equal(savedPerson.PhoneNumbers[2].IsWorkPhone, person.PhoneNumbers[2].IsWorkPhone);
        Assert.Equal(savedPerson.PhoneNumbers[2].Value, person.PhoneNumbers[2].Value);
        Assert.Null(savedPerson.PhoneNumbers[2].Person);
        Assert.Null(savedPerson.PhoneNumbers[2].Address);
        Assert.Null(savedPerson.PhoneNumbers[2].AddressId);

        Assert.Equal(savedPerson.Id, person.Id);
        Assert.Equal(savedPerson.Name, person.Name);
        Assert.Equal(savedPerson.Age, person.Age);
        Assert.Null(savedPerson.CountryId);
        Assert.Null(savedPerson.AddressId);
        Assert.Null(savedPerson.Country);
        Assert.Null(savedPerson.Address);
        Assert.Null(savedPerson.IgnoredName);
    }

    private Person GetPerson()
    {
        List<PhoneNumber> phoneNumbers =
        [
            _fixture.Build<PhoneNumber>()
                .Without(p => p.Id)
                .Without(p => p.AddressId)
                .Create(),
            _fixture.Build<PhoneNumber>()
                .Without(p => p.Id)
                .Without(p => p.AddressId)
                .Create(),
            _fixture.Build<PhoneNumber>()
                .Without(p => p.Id)
                .Without(p => p.AddressId)
                .Create(),
        ];

        var country = _fixture.Build<Country>()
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