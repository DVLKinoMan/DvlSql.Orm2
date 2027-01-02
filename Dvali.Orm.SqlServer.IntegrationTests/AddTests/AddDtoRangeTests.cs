namespace Dvali.Orm.SqlServer.IntegrationTests.AddTests;

[Collection("DbCollection"), Trait("Category", "Database")]
public class AddDtoRangeTests(DbFixture dbFixture)
{
    private readonly Fixture _fixture = new CustomAutoFixture();

    [Fact]
    public async Task AddRangeDtoWithoutIncludes()
    {
        // Arrange
        var context = dbFixture.CreateContext();

        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetDtoPerson())
            .ToList();

        // Action
        await context.Persons.AddRange(persons).ExecuteAsync();

        var savedPersons = await GetDbDtoPersonsWithIncludes(context, persons.Select(p => p.Id).ToArray());

        // Assert
        Assert.Equal(persons.Count, savedPersons.Count);

        Assert.All(persons.Zip(savedPersons), pair =>
        {
            var (person, savedPerson) = pair;

            Assert.True(person.Id > 0);
            Assert.NotNull(savedPerson);

            Assert.Equal(person.Id, savedPerson.Id);
            Assert.Equal(person.Name, savedPerson.Name);
            Assert.Equal(person.Age, savedPerson.Age);

            // No includes requested
            Assert.Null(savedPerson.Country);
            Assert.Null(savedPerson.Address);
            Assert.NotNull(savedPerson.PhoneNumbers);
            Assert.Empty(savedPerson.PhoneNumbers);
        });
    }

    [Fact]
    public async Task AddRangeDtoWithEntityInclude()
    {
        // Arrange
        var context = dbFixture.CreateContext();

        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetDtoPerson())
            .ToList();

        // Action
        await context.Persons.AddRange(persons)
            .Include(p => p.Country)
            .ExecuteAsync();

        var savedPersons = await GetDbDtoPersonsWithIncludes(context, persons.Select(p => p.Id).ToArray());

        // Assert
        Assert.Equal(persons.Count, savedPersons.Count);

        Assert.All(persons.Zip(savedPersons), pair =>
        {
            var (person, savedPerson) = pair;

            Assert.True(person.Id > 0);
            Assert.NotNull(savedPerson);

            Assert.Equal(person.Id, savedPerson.Id);
            Assert.Equal(person.Name, savedPerson.Name);
            Assert.Equal(person.Age, savedPerson.Age);

            Assert.NotNull(savedPerson.Country);
            Assert.Equal(savedPerson.Country!.Name, person.Country!.Name);
            Assert.Equal(savedPerson.Country.Density, person.Country.Density);

            Assert.Null(savedPerson.Country.Address);
            Assert.Empty(savedPerson.Country.Cities);

            Assert.Null(savedPerson.Address);
            Assert.NotNull(savedPerson.PhoneNumbers);
            Assert.True(savedPerson.PhoneNumbers!.Count == 0);
        });
    }

    [Fact]
    public async Task AddRangeDtoWithEntityIncludeAndThenInclude()
    {
        // Arrange
        var context = dbFixture.CreateContext();

        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetDtoPerson())
            .ToList();

        // Action
        await context.Persons.AddRange(persons)
            .Include(p => p.Country).ThenInclude(c => c.Address)
            .ExecuteAsync();

        var savedPersons = await GetDbDtoPersonsWithIncludes(context, persons.Select(p => p.Id).ToArray());

        // Assert
        Assert.Equal(persons.Count, savedPersons.Count);

        Assert.All(persons.Zip(savedPersons), pair =>
        {
            var (person, savedPerson) = pair;

            Assert.True(person.Id > 0);
            Assert.NotNull(savedPerson);

            Assert.Equal(person.Id, savedPerson.Id);
            Assert.Equal(person.Name, savedPerson.Name);
            Assert.Equal(person.Age, savedPerson.Age);

            Assert.NotNull(savedPerson.Country);
            Assert.NotNull(savedPerson.Country!.Address);

            Assert.Equal(savedPerson.Country.Name, person.Country!.Name);
            Assert.Equal(savedPerson.Country.Density, person.Country.Density);

            Assert.Equal(savedPerson.Country.Address!.City, person.Country!.Address!.City);
            Assert.Equal(savedPerson.Country.Address.Street, person.Country!.Address.Street);

            Assert.Empty(savedPerson.Country.Cities);
            Assert.Null(savedPerson.Address);
            Assert.NotNull(savedPerson.PhoneNumbers);
            Assert.True(savedPerson.PhoneNumbers!.Count == 0);
        });
    }

    [Fact]
    public async Task AddRangeDtoWithEntityIncludeAndThenCollectionInclude()
    {
        // Arrange
        var context = dbFixture.CreateContext();

        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetDtoPerson())
            .ToList();

        // Action
        await context.Persons.AddRange(persons)
            .Include(p => p.Country).ThenInclude(c => c.Cities)
            .ExecuteAsync();

        var savedPersons = await GetDbDtoPersonsWithIncludes(context, persons.Select(p => p.Id).ToArray());

        // Assert
        Assert.Equal(persons.Count, savedPersons.Count);

        Assert.All(persons.Zip(savedPersons), pair =>
        {
            var (person, savedPerson) = pair;

            Assert.True(person.Id > 0);
            Assert.NotNull(savedPerson);

            Assert.Equal(person.Id, savedPerson.Id);
            Assert.Equal(person.Name, savedPerson.Name);
            Assert.Equal(person.Age, savedPerson.Age);

            Assert.NotNull(savedPerson.Country);
            Assert.Null(savedPerson.Country!.Address);

            Assert.Equal(savedPerson.Country.Name, person.Country!.Name);
            Assert.Equal(savedPerson.Country.Density, person.Country.Density);

            Assert.NotNull(savedPerson.Country.Cities);
            Assert.Equal(3, savedPerson.Country.Cities!.Count);

            Assert.Equal(savedPerson.Country.Cities[0].Id, person.Country!.Cities![0].Id);
            Assert.Equal(savedPerson.Country.Cities[0].Name, person.Country!.Cities[0].Name);
            Assert.Null(savedPerson.Country.Cities[0].Country);

            Assert.Equal(savedPerson.Country.Cities[1].Id, person.Country.Cities[1].Id);
            Assert.Equal(savedPerson.Country.Cities[1].Name, person.Country.Cities[1].Name);
            Assert.Null(savedPerson.Country.Cities[1].Country);

            Assert.Equal(savedPerson.Country.Cities[2].Id, person.Country.Cities[2].Id);
            Assert.Equal(savedPerson.Country.Cities[2].Name, person.Country.Cities[2].Name);
            Assert.Null(savedPerson.Country.Cities[2].Country);

            Assert.Null(savedPerson.Address);
            Assert.NotNull(savedPerson.PhoneNumbers);
            Assert.True(savedPerson.PhoneNumbers!.Count == 0);
        });
    }

    [Fact]
    public async Task AddRangeDtoWithCollectionInclude()
    {
        // Arrange
        var context = dbFixture.CreateContext();

        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetDtoPerson())
            .ToList();

        // Action
        await context.Persons.AddRange(persons)
            .Include(p => p.PhoneNumbers)
            .ExecuteAsync();

        var savedPersons = await GetDbDtoPersonsWithIncludes(context, persons.Select(p => p.Id).ToArray());

        // Assert
        Assert.Equal(persons.Count, savedPersons.Count);

        Assert.All(persons.Zip(savedPersons), pair =>
        {
            var (person, savedPerson) = pair;

            Assert.True(person.Id > 0);
            Assert.True(person.PhoneNumbers![0].Id > 0);
            Assert.NotNull(savedPerson);
            Assert.NotNull(savedPerson.PhoneNumbers);

            Assert.Equal(3, savedPerson.PhoneNumbers!.Count);

            Assert.Equal(savedPerson.PhoneNumbers[0].Id, person.PhoneNumbers[0].Id);
            Assert.Equal(savedPerson.PhoneNumbers[0].PersonId, person.Id);
            Assert.Equal(savedPerson.PhoneNumbers[0].IsDefault, person.PhoneNumbers[0].IsDefault);
            Assert.Equal(savedPerson.PhoneNumbers[0].Value, person.PhoneNumbers[0].Value);
            Assert.Null(savedPerson.PhoneNumbers[0].Person);
            Assert.Null(savedPerson.PhoneNumbers[0].Address);

            Assert.Equal(savedPerson.PhoneNumbers[1].Id, person.PhoneNumbers[1].Id);
            Assert.Equal(savedPerson.PhoneNumbers[1].PersonId, person.Id);
            Assert.Equal(savedPerson.PhoneNumbers[1].IsDefault, person.PhoneNumbers[1].IsDefault);
            Assert.Equal(savedPerson.PhoneNumbers[1].Value, person.PhoneNumbers[1].Value);
            Assert.Null(savedPerson.PhoneNumbers[1].Person);
            Assert.Null(savedPerson.PhoneNumbers[1].Address);

            Assert.Equal(savedPerson.PhoneNumbers[2].Id, person.PhoneNumbers[2].Id);
            Assert.Equal(savedPerson.PhoneNumbers[2].PersonId, person.Id);
            Assert.Equal(savedPerson.PhoneNumbers[2].IsDefault, person.PhoneNumbers[2].IsDefault);
            Assert.Equal(savedPerson.PhoneNumbers[2].Value, person.PhoneNumbers[2].Value);
            Assert.Null(savedPerson.PhoneNumbers[2].Person);
            Assert.Null(savedPerson.PhoneNumbers[2].Address);

            Assert.Equal(savedPerson.Id, person.Id);
            Assert.Equal(savedPerson.Name, person.Name);
            Assert.Equal(savedPerson.Age, person.Age);
            Assert.Null(savedPerson.Country);
            Assert.Null(savedPerson.Address);
        });
    }

    [Fact]
    public async Task AddRangeDtoWithCollectionIncludeAndThenInclude()
    {
        // Arrange
        var context = dbFixture.CreateContext();

        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetDtoPerson())
            .ToList();

        // Action
        await context.Persons.AddRange(persons)
            .Include(p => p.PhoneNumbers).ThenInclude(p => p.Address)
            .ExecuteAsync();

        var savedPersons = await GetDbDtoPersonsWithIncludes(context, persons.Select(p => p.Id).ToArray());

        // Assert
        Assert.Equal(persons.Count, savedPersons.Count);

        Assert.All(persons.Zip(savedPersons), pair =>
        {
            var (person, savedPerson) = pair;

            Assert.True(person.Id > 0);
            Assert.True(person.PhoneNumbers![0].Id > 0);
            Assert.NotNull(savedPerson);
            Assert.NotNull(savedPerson.PhoneNumbers);

            Assert.Equal(3, savedPerson.PhoneNumbers!.Count);

            // Phone 0
            Assert.Equal(savedPerson.PhoneNumbers[0].Id, person.PhoneNumbers[0].Id);
            Assert.Equal(savedPerson.PhoneNumbers[0].PersonId, person.Id);
            Assert.Equal(savedPerson.PhoneNumbers[0].IsDefault, person.PhoneNumbers[0].IsDefault);
            Assert.Equal(savedPerson.PhoneNumbers[0].Value, person.PhoneNumbers[0].Value);
            Assert.Null(savedPerson.PhoneNumbers[0].Person);
            Assert.NotNull(savedPerson.PhoneNumbers[0].Address);
            Assert.Equal(savedPerson.PhoneNumbers[0].Address!.City, person.PhoneNumbers[0].Address!.City);
            Assert.Equal(savedPerson.PhoneNumbers[0].Address.Street, person.PhoneNumbers[0].Address.Street);

            // Phone 1
            Assert.Equal(savedPerson.PhoneNumbers[1].Id, person.PhoneNumbers[1].Id);
            Assert.Equal(savedPerson.PhoneNumbers[1].PersonId, person.Id);
            Assert.Equal(savedPerson.PhoneNumbers[1].IsDefault, person.PhoneNumbers[1].IsDefault);
            Assert.Equal(savedPerson.PhoneNumbers[1].Value, person.PhoneNumbers[1].Value);
            Assert.Null(savedPerson.PhoneNumbers[1].Person);
            Assert.NotNull(savedPerson.PhoneNumbers[1].Address);
            Assert.Equal(savedPerson.PhoneNumbers[1].Address!.City, person.PhoneNumbers[1].Address!.City);
            Assert.Equal(savedPerson.PhoneNumbers[1].Address.Street, person.PhoneNumbers[1].Address.Street);

            // Phone 2
            Assert.Equal(savedPerson.PhoneNumbers[2].Id, person.PhoneNumbers[2].Id);
            Assert.Equal(savedPerson.PhoneNumbers[2].PersonId, person.Id);
            Assert.Equal(savedPerson.PhoneNumbers[2].IsDefault, person.PhoneNumbers[2].IsDefault);
            Assert.Equal(savedPerson.PhoneNumbers[2].Value, person.PhoneNumbers[2].Value);
            Assert.Null(savedPerson.PhoneNumbers[2].Person);
            Assert.NotNull(savedPerson.PhoneNumbers[2].Address);
            Assert.Equal(savedPerson.PhoneNumbers[2].Address!.City, person.PhoneNumbers[2].Address!.City);
            Assert.Equal(savedPerson.PhoneNumbers[2].Address.Street, person.PhoneNumbers[2].Address.Street);

            Assert.Equal(savedPerson.Id, person.Id);
            Assert.Equal(savedPerson.Name, person.Name);
            Assert.Equal(savedPerson.Age, person.Age);
            Assert.Null(savedPerson.Country);
            Assert.Null(savedPerson.Address);
        });
    }

    [Fact]
    public async Task AddRangeDtoWithCollectionIncludeAndThenCollectionInclude()
    {
        // Arrange
        var context = dbFixture.CreateContext();

        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetDtoPerson())
            .ToList();

        // Action
        await context.Persons.AddRange(persons)
            .Include(p => p.PhoneNumbers).ThenInclude(p => p.PhoneNumberHistories)
            .ExecuteAsync();

        var savedPersons = await GetDbDtoPersonsWithIncludes(context, persons.Select(p => p.Id).ToArray());

        // Assert
        Assert.Equal(persons.Count, savedPersons.Count);

        Assert.All(persons.Zip(savedPersons), pair =>
        {
            var (person, savedPerson) = pair;

            Assert.True(person.Id > 0);
            Assert.True(person.PhoneNumbers![0].Id > 0);
            Assert.NotNull(savedPerson);
            Assert.NotNull(savedPerson.PhoneNumbers);

            var savedPhones = savedPerson.PhoneNumbers!;
            var personPhones = person.PhoneNumbers!;

            Assert.Equal(3, savedPhones.Count);

            // Phone 0
            {
                var s = savedPhones[0];
                var p0 = personPhones[0];

                Assert.Equal(s.Id, p0.Id);
                Assert.Equal(s.PersonId, person.Id);
                Assert.Equal(s.IsDefault, p0.IsDefault);
                Assert.Equal(s.Value, p0.Value);
                Assert.Null(s.Person);
                Assert.Null(s.Address);
                Assert.Null(s.AddressId);
                Assert.Empty(s.PhoneNumberHistories); // DTO was created without histories
            }

            // Phone 1
            {
                var s = savedPhones[1];
                var p1 = personPhones[1];

                Assert.Equal(s.Id, p1.Id);
                Assert.Equal(s.PersonId, person.Id);
                Assert.Equal(s.IsDefault, p1.IsDefault);
                Assert.Equal(s.Value, p1.Value);
                Assert.Null(s.Person);
                Assert.Null(s.Address);
                Assert.Null(s.AddressId);

                Assert.NotNull(s.PhoneNumberHistories);
                Assert.Equal(2, s.PhoneNumberHistories!.Count);

                Assert.Equal(s.PhoneNumberHistories[0].Value, p1.PhoneNumberHistories![0].Value);
                Assert.Equal(s.PhoneNumberHistories[0].Reason, p1.PhoneNumberHistories[0].Reason);
                Assert.True(s.PhoneNumberHistories[0].Id > 0);

                Assert.Equal(s.PhoneNumberHistories[1].Value, p1.PhoneNumberHistories[1].Value);
                Assert.Equal(s.PhoneNumberHistories[1].Reason, p1.PhoneNumberHistories[1].Reason);
                Assert.True(s.PhoneNumberHistories[1].Id > 0);
            }

            // Phone 2
            {
                var s = savedPhones[2];
                var p2 = personPhones[2];

                Assert.Equal(s.Id, p2.Id);
                Assert.Equal(s.PersonId, person.Id);
                Assert.Equal(s.IsDefault, p2.IsDefault);
                Assert.Equal(s.Value, p2.Value);
                Assert.Null(s.Person);
                Assert.Null(s.Address);
                Assert.Null(s.AddressId);

                Assert.NotNull(s.PhoneNumberHistories);
                Assert.Equal(1, s.PhoneNumberHistories!.Count);

                Assert.Equal(s.PhoneNumberHistories[0].Value, p2.PhoneNumberHistories![0].Value);
                Assert.Equal(s.PhoneNumberHistories[0].Reason, p2.PhoneNumberHistories[0].Reason);
                Assert.True(s.PhoneNumberHistories[0].Id > 0);
            }

            Assert.Equal(savedPerson.Id, person.Id);
            Assert.Equal(savedPerson.Name, person.Name);
            Assert.Equal(savedPerson.Age, person.Age);
            Assert.Null(savedPerson.Country);
            Assert.Null(savedPerson.Address);
        });
    }

    private async Task<List<PersonCommandDto>> GetDbDtoPersonsWithIncludes(DbContext context, int[] ids)
    {
        return await context.Persons.As(out var p)
            .Include(p => p.Country).ThenInclude(c => c.Address)
            .Include(p => p.Country).ThenInclude(c => c.Cities)
            .Include(p => p.Address)
            .Include(p => p.PhoneNumbers).ThenInclude(pn => pn.Address)
            .Include(p => p.PhoneNumbers).ThenInclude(pn => pn.PhoneNumberHistories)
            .Where(p.InExp(p1 => p1.Id, ids))
            .ToListAsync<PersonCommandDto>();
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