namespace DvlSql.Orm.SqlServer.IntegrationTests;

[Collection("DbCollection")]
public class RepositoryBaseAddTests(DbFixture dbFixture)
{
    private readonly DbFixture _dbFixture = dbFixture;
    private readonly Fixture _fixture = new CustomAutoFixture();
    
    [Fact]
    public async Task AddNotThrowsException()
    {
        // Arrange
        var repo = _dbFixture.GetRepositoryBase<Person>();
        var person = GetPerson();

        // Action
        await repo.Add(person);

        // Assert
        Assert.True(person.Id > 0);
    }
    
    [Fact]
    public async Task AddWithoutIncludes()
    {
        // Arrange
        var repo = _dbFixture.GetRepositoryBase<Person, int>();
        var person = GetPerson();

        // Action
        await repo.Add(person);

        var savedPerson = await repo.GetByIdAsync(person.Id);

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
    
    private Person GetPerson()
    {
        // List<PhoneNumberHistory> phoneNumberHistories1 =
        // [
        //     _fixture.Build<PhoneNumberHistory>()
        //         .Without(p => p.Id)
        //         .Without(p => p.PhoneNumberId)
        //         .Without(p => p.ChangedAt)
        //         .Create(),
        //     _fixture.Build<PhoneNumberHistory>()
        //         .Without(p => p.Id)
        //         .Without(p => p.PhoneNumberId)
        //         .Without(p => p.ChangedAt)
        //         .Create(),
        // ];
        // List<PhoneNumberHistory> phoneNumberHistories2 =
        // [
        //     _fixture.Build<PhoneNumberHistory>()
        //         .Without(p => p.Id)
        //         .Without(p => p.PhoneNumberId)
        //         .Without(p => p.ChangedAt)
        //         .Create(),
        // ];
        //
        // List<PhoneNumber> phoneNumbers =
        // [
        //     _fixture.Build<PhoneNumber>()
        //         .Without(p => p.Id)
        //         .Without(p => p.AddressId)
        //         .Without(p => p.PhoneNumberHistories)
        //         .With(p => p.Address, _fixture.Build<Address>()
        //             .Without(a => a.Id)
        //             .Create())
        //         .Create(),
        //     _fixture.Build<PhoneNumber>()
        //         .Without(p => p.Id)
        //         .Without(p => p.AddressId)
        //         .With(p => p.PhoneNumberHistories, phoneNumberHistories1)
        //         .With(p => p.Address, _fixture.Build<Address>()
        //             .Without(a => a.Id)
        //             .Create())
        //         .Create(),
        //     _fixture.Build<PhoneNumber>()
        //         .Without(p => p.Id)
        //         .Without(p => p.AddressId)
        //         .With(p => p.PhoneNumberHistories, phoneNumberHistories2)
        //         .With(p => p.Address, _fixture.Build<Address>()
        //             .Without(a => a.Id)
        //             .Create())
        //         .Create(),
        // ];
        //
        // List<City> cities =
        // [
        //     _fixture.Build<City>()
        //         .Without(p => p.Id)
        //         .Without(p => p.CountryId)
        //         .Create(),
        //     _fixture.Build<City>()
        //         .Without(p => p.Id)
        //         .Without(p => p.CountryId)
        //         .Create(),
        //     _fixture.Build<City>()
        //         .Without(p => p.Id)
        //         .Without(p => p.CountryId)
        //         .Create(),
        // ];
        //
        // var country = _fixture.Build<Country>()
        //     .With(c => c.Address, _fixture.Build<Address>()
        //         .Without(a => a.Id)
        //         .Create())
        //     .With(c => c.Cities, cities)
        //     .Without(c => c.Id)
        //     .Without(c => c.AddressId)
        //     .Create();

        var person = _fixture.Build<Person>()
            // .With(p => p.PhoneNumbers, phoneNumbers)
            // .With(p => p.Country, country)
            .Without(p => p.Id)
            .Without(p => p.CountryId)
            .Without(p => p.AddressId)
            .Create();

        return person;
    }
}