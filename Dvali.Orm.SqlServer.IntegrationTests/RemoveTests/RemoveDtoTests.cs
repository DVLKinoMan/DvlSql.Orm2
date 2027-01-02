namespace Dvali.Orm.SqlServer.IntegrationTests.RemoveTests;

[Collection("DbCollection"), Trait("Category", "Database")]
public class RemoveDtoTests(DbFixture dbFixture)
{
    private readonly DbFixture _dbFixture = dbFixture;
    private readonly Fixture _fixture = new CustomAutoFixture();
    
    [Fact]
    public async Task RemoveDtoWithoutIncludes()
    {
        // Arrange
        var context = _dbFixture.CreateContext();
        var person = GetDtoPerson();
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
            .Without(p  => p.PersonDetailId)
            .Without(p => p.CountryId)
            .Without(p => p.AddressId)
            .Create();

        return person;
    }
}