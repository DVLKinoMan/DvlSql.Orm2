namespace Dvali.Orm.SqlServer.IntegrationTests.UpdateTests;

[Collection("DbCollection"), Trait("Category", "Database")]
public class UpdateTests(DbFixture dbFixture)
{
    private readonly DbFixture _dbFixture = dbFixture;
    private readonly Fixture _fixture = new CustomAutoFixture();

    [Theory]
    [InlineData("Name1", 12)]
    [InlineData("Name2", 45)]
    public async Task UpdateWithoutIncludes(string name, int age)
    {
        // Arrange
        var context = _dbFixture.CreateContext();
        var person = GetPerson();
        await context.Persons.Add(person).ExecuteAsync();

        person.Name = name;
        person.Age = age;
        
        // Action
        await context.Persons.Update(person).ExecuteAsync();

        var savedPerson = await context
            .Persons.As(out var p)
            .Where(p.MemberExp(p1 => p1.Id) == person.Id)
            .FirstOrDefaultAsync();

        // Assert
        Assert.NotNull(savedPerson);
        Assert.Equal(name, savedPerson.Name);
        Assert.Equal(age, savedPerson.Age);
    }
    
    [Theory]
    [InlineData("Name1", 12)]
    [InlineData("Name2", 45)]
    public async Task UpdateSet(string name, int age)
    {
        // Arrange
        var context = _dbFixture.CreateContext();
        var person = GetPerson();
        await context.Persons.Add(person).ExecuteAsync();

        // Action
        await context.Persons.As(out var per)
            .Update(per.MemberExp(p1 => p1.Id) == person.Id)
            .Set(p => p.Name, name)
            .Set(p => p.Age, age)
            .ExecuteAsync();

        var savedPerson = await context
            .Persons.As(out var p)
            .Where(p.MemberExp(p1 => p1.Id) == person.Id)
            .FirstOrDefaultAsync();

        // Assert
        Assert.NotNull(savedPerson);
        Assert.Equal(name, savedPerson.Name);
        Assert.Equal(age, savedPerson.Age);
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
            .Without(p => p.PersonDetailId)
            .Without(p => p.CountryId)
            .Without(p => p.AddressId)
            .Create();

        return person;
    }
}