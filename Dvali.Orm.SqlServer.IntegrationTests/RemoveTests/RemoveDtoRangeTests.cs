namespace Dvali.Orm.SqlServer.IntegrationTests.RemoveTests;

[Collection("DbCollection"), Trait("Category", "Database")]
public class RemoveDtoRangeTests(DbFixture dbFixture)
{
    private readonly DbFixture _dbFixture = dbFixture;
    private readonly Fixture _fixture = new CustomAutoFixture();

    [Fact]
    public async Task RemoveRangeDtoWithoutIncludes()
    {
        // Arrange
        var context = _dbFixture.CreateContext();
        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetDtoPerson())
            .ToList();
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
    public async Task RemoveRangeDtoWithWhereWithoutIncludes()
    {
        // Arrange
        var context = _dbFixture.CreateContext();
        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetDtoPerson())
            .ToList();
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

    private PersonCommandDto GetDtoPerson()
    {
        List<PhoneNumberHistoryCommandDto> phoneNumberHistories1 =
        [
            _fixture.Build<PhoneNumberHistoryCommandDto>()
                .Without(p => p.Id)
                .Without(p => p.PhoneNumberId)
                .Create(),
            _fixture.Build<PhoneNumberHistoryCommandDto>()
                .Without(p => p.Id)
                .Without(p => p.PhoneNumberId)
                .Create(),
        ];
        List<PhoneNumberHistoryCommandDto> phoneNumberHistories2 =
        [
            _fixture.Build<PhoneNumberHistoryCommandDto>()
                .Without(p => p.Id)
                .Without(p => p.PhoneNumberId)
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