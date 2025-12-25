namespace DvlSql.Orm.SqlServer.IntegrationTests;

[Collection("DbCollection")]
public class CommandDtoRepositoryBaseAddTests(DbFixture dbFixture)
{
    private readonly DbFixture _dbFixture = dbFixture;
    private readonly Fixture _fixture = new CustomAutoFixture();
    
    [Fact]
    public async Task AddDtoNotThrowsException()
    {
        // Arrange
        var repo = _dbFixture.GetCommandDtoRepositoryBase<PersonCommandDto, Person>();

        var person = GetDtoPerson();

        // Action
        await repo.Add(person);

        // Assert
        Assert.True(person.Id > 0);
    }
    
    [Fact]
    public async Task AddDtoWithoutIncludes()
    {
        // Arrange
        var repo = _dbFixture.GetCommandDtoRepositoryBase<PersonCommandDto, Person, int>();

        var person = GetDtoPerson();

        // Action
        await repo.Add(person);

        var savedPerson = await repo.GetByIdAsync(person.Id);

        // Assert
        Assert.True(person.Id > 0);
        Assert.NotNull(savedPerson);
        Assert.Equal(savedPerson.Id, person.Id);
        Assert.Equal(savedPerson.Name, person.Name);
        Assert.Equal(savedPerson.Age, person.Age);
        // Assert.Null(savedPerson.CountryId);
        // Assert.Null(savedPerson.AddressId);
        Assert.Null(savedPerson.Country);
        Assert.Null(savedPerson.Address);
        // Assert.Null(savedPerson.IgnoredName);
        Assert.Empty(savedPerson.PhoneNumbers);
    }

    private PersonCommandDto GetDtoPerson()
    {
        // List<PhoneNumberHistoryCommandDto> phoneNumberHistories1 =
        // [
        //     _fixture.Build<PhoneNumberHistoryCommandDto>()
        //         .Without(p => p.Id)
        //         .Without(p => p.PhoneNumberId)
        //         // .Without(p => p.ChangedAt)
        //         .Create(),
        //     _fixture.Build<PhoneNumberHistoryCommandDto>()
        //         .Without(p => p.Id)
        //         .Without(p => p.PhoneNumberId)
        //         // .Without(p => p.ChangedAt)
        //         .Create(),
        // ];
        // List<PhoneNumberHistoryCommandDto> phoneNumberHistories2 =
        // [
        //     _fixture.Build<PhoneNumberHistoryCommandDto>()
        //         .Without(p => p.Id)
        //         .Without(p => p.PhoneNumberId)
        //         // .Without(p => p.ChangedAt)
        //         .Create(),
        // ];
        //
        // List<PhoneNumberCommandDto> phoneNumbers =
        // [
        //     _fixture.Build<PhoneNumberCommandDto>()
        //         .Without(p => p.Id)
        //         .Without(p => p.AddressId)
        //         .Without(p => p.PhoneNumberHistories)
        //         .With(p => p.Address, _fixture.Build<AddressCommandDto>()
        //             .Without(a => a.Id)
        //             .Create())
        //         .Create(),
        //     _fixture.Build<PhoneNumberCommandDto>()
        //         .Without(p => p.Id)
        //         .Without(p => p.AddressId)
        //         .With(p => p.PhoneNumberHistories, phoneNumberHistories1)
        //         .With(p => p.Address, _fixture.Build<AddressCommandDto>()
        //             .Without(a => a.Id)
        //             .Create())
        //         .Create(),
        //     _fixture.Build<PhoneNumberCommandDto>()
        //         .Without(p => p.Id)
        //         .Without(p => p.AddressId)
        //         .With(p => p.PhoneNumberHistories, phoneNumberHistories2)
        //         .With(p => p.Address, _fixture.Build<AddressCommandDto>()
        //             .Without(a => a.Id)
        //             .Create())
        //         .Create(),
        // ];
        //
        // List<CityCommandDto> cities =
        // [
        //     _fixture.Build<CityCommandDto>()
        //         .Without(p => p.Id)
        //         .Without(p => p.CountryId)
        //         .Create(),
        //     _fixture.Build<CityCommandDto>()
        //         .Without(p => p.Id)
        //         .Without(p => p.CountryId)
        //         .Create(),
        //     _fixture.Build<CityCommandDto>()
        //         .Without(p => p.Id)
        //         .Without(p => p.CountryId)
        //         .Create(),
        // ];
        //
        // var country = _fixture.Build<CountryCommandDto>()
        //     .With(c => c.Address, _fixture.Build<AddressCommandDto>()
        //         .Without(a => a.Id)
        //         .Create())
        //     .With(c => c.Cities, cities)
        //     .Without(c => c.Id)
        //     .Without(c => c.AddressId)
        //     .Create();

        var person = _fixture.Build<PersonCommandDto>()
            // .With(p => p.PhoneNumbers, phoneNumbers)
            // .With(p => p.Country, country)
            .Without(p => p.Id)
            .Without(p => p.CountryId)
            .Without(p => p.AddressId)
            .Create();

        return person;
    }
}