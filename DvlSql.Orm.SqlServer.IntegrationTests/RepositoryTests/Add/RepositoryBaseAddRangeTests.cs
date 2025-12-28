namespace DvlSql.Orm.SqlServer.IntegrationTests.RepositoryTests.Add;

[Collection("DbCollection")]
public class RepositoryBaseAddRangeTests
{
    private readonly DbFixture _dbFixture;
    private readonly Fixture _fixture = new CustomAutoFixture();

    public RepositoryBaseAddRangeTests(DbFixture dbFixture)
    {
        _dbFixture = dbFixture;
    }

    [Fact]
    public async Task AddRangeNotThrowsException()
    {
        // Arrange
        var repo = _dbFixture.GetRepositoryBase<Person>();
        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetPerson())
            .ToList();

        // Action
        await repo.AddRangeAsync(persons);

        // Assert
        Assert.All(persons, p => Assert.True(p.Id > 0));
    }

    [Fact]
    public async Task AddRangeWithoutIncludes()
    {
        // Arrange
        var repo = _dbFixture.GetRepositoryBase<Person, int>();
        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetPerson())
            .ToList();

        // Action
        await repo.AddRangeAsync(persons);

        var savedPersons = await GetDbPersonsWithIncludes(repo, persons.Select(p => p.Id).ToArray());
        Assert.Equal(persons.Count, savedPersons.Count);

        var savedById = savedPersons.ToDictionary(p => p.Id);

        Assert.All(persons, person =>
        {
            Assert.True(person.Id > 0);
            Assert.True(savedById.TryGetValue(person.Id, out var savedPerson));
            Assert.NotNull(savedPerson);

            Assert.Equal(savedPerson!.Id, person.Id);
            Assert.Equal(savedPerson.Name, person.Name);
            Assert.Equal(savedPerson.Age, person.Age);
            Assert.Null(savedPerson.CountryId);
            Assert.Null(savedPerson.AddressId);
            Assert.Null(savedPerson.Country);
            Assert.Null(savedPerson.Address);
            Assert.Null(savedPerson.IgnoredName);
            Assert.Null(savedPerson.PhoneNumbers);
        });
    }

    [Fact]
    public async Task AddRangeWithEntityInclude()
    {
        // Arrange
        var repo = _dbFixture.GetRepositoryBase<Person, int>();
        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetPerson())
            .ToList();

        // Action
        await repo.AddRangeAsync(persons, s => s.Include(p => p.Country));

        var savedPersons = await GetDbPersonsWithIncludes(repo, persons.Select(p => p.Id).ToArray());
        Assert.Equal(persons.Count, savedPersons.Count);

        var savedById = savedPersons.ToDictionary(p => p.Id);

        Assert.All(persons, person =>
        {
            Assert.True(person.Id > 0);
            Assert.True(savedById.TryGetValue(person.Id, out var savedPerson));
            Assert.NotNull(savedPerson);

            Assert.Equal(savedPerson!.Id, person.Id);
            Assert.Equal(savedPerson.Name, person.Name);
            Assert.Equal(savedPerson.Age, person.Age);
            Assert.NotNull(savedPerson.CountryId);
            Assert.Null(savedPerson.AddressId);
            Assert.NotNull(savedPerson.Country);
            Assert.Equal(savedPerson.Country!.Name, person.Country!.Name);
            Assert.Equal(savedPerson.Country.Density, person.Country.Density);
            Assert.Null(savedPerson.Country.Address);
            Assert.Null(savedPerson.Country.Cities);
            Assert.Null(savedPerson.Country.AddressId);
            Assert.Null(savedPerson.Address);
            Assert.Null(savedPerson.IgnoredName);
            Assert.Null(savedPerson.PhoneNumbers);
        });
    }

    [Fact]
    public async Task AddRangeWithEntityIncludeAndThenInclude()
    {
        // Arrange
        var repo = _dbFixture.GetRepositoryBase<Person, int>();
        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetPerson())
            .ToList();

        // Action
        await repo.AddRangeAsync(
            persons,
            s => s.Include(p => p.Country).ThenInclude(c => c.Address));

        var savedPersons = await GetDbPersonsWithIncludes(repo, persons.Select(p => p.Id).ToArray());
        Assert.Equal(persons.Count, savedPersons.Count);

        var savedById = savedPersons.ToDictionary(p => p.Id);

        Assert.All(persons, person =>
        {
            Assert.True(person.Id > 0);
            Assert.True(savedById.TryGetValue(person.Id, out var savedPerson));
            Assert.NotNull(savedPerson);

            Assert.Equal(savedPerson!.Id, person.Id);
            Assert.Equal(savedPerson.Name, person.Name);
            Assert.Equal(savedPerson.Age, person.Age);
            Assert.NotNull(savedPerson.CountryId);
            Assert.Null(savedPerson.AddressId);
            Assert.NotNull(savedPerson.Country);
            Assert.NotNull(savedPerson.Country!.Address);
            Assert.NotNull(savedPerson.Country.AddressId);
            Assert.Equal(savedPerson.Country.Name, person.Country!.Name);
            Assert.Equal(savedPerson.Country.Density, person.Country.Density);
            Assert.Equal(savedPerson.Country.Address!.City,   person.Country!.Address!.City);
            Assert.Equal(savedPerson.Country.Address.State,   person.Country.Address.State);
            Assert.Equal(savedPerson.Country.Address.Street,  person.Country.Address.Street);
            Assert.Equal(savedPerson.Country.Address.Zip,     person.Country.Address.Zip);
            Assert.Null(savedPerson.Country.Cities);
            Assert.Null(savedPerson.Address);
            Assert.Null(savedPerson.IgnoredName);
            Assert.Null(savedPerson.PhoneNumbers);
        });
    }

    [Fact]
    public async Task AddRangeWithEntityIncludeAndThenCollectionInclude()
    {
        // Arrange
        var repo = _dbFixture.GetRepositoryBase<Person, int>();
        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetPerson())
            .ToList();

        // Action
        await repo.AddRangeAsync(
            persons,
            s => s.Include(p => p.Country).ThenInclude(c => c.Cities));

        var savedPersons = await GetDbPersonsWithIncludes(repo, persons.Select(p => p.Id).ToArray());
        Assert.Equal(persons.Count, savedPersons.Count);

        var savedById = savedPersons.ToDictionary(p => p.Id);

        Assert.All(persons, person =>
        {
            Assert.True(person.Id > 0);
            Assert.True(savedById.TryGetValue(person.Id, out var savedPerson));
            Assert.NotNull(savedPerson);

            savedPerson = savedPerson!;

            Assert.Equal(savedPerson.Id, person.Id);
            Assert.Equal(savedPerson.Name, person.Name);
            Assert.Equal(savedPerson.Age, person.Age);
            Assert.NotNull(savedPerson.CountryId);
            Assert.Null(savedPerson.AddressId);
            Assert.NotNull(savedPerson.Country);
            Assert.Null(savedPerson.Country!.Address);
            Assert.Null(savedPerson.Country.AddressId);
            Assert.Equal(savedPerson.Country.Name, person.Country!.Name);
            Assert.Equal(savedPerson.Country.Density, person.Country.Density);

            Assert.NotNull(savedPerson.Country.Cities);
            Assert.Equal(savedPerson.Country.Cities![0].Id,      person.Country.Cities![0].Id);
            Assert.Equal(savedPerson.Country.Cities[0].Name,     person.Country.Cities[0].Name);
            Assert.Equal(savedPerson.Country.Cities[0].Density,  person.Country.Cities[0].Density);
            Assert.Null(savedPerson.Country.Cities[0].Country);
            Assert.Equal(savedPerson.Country.Cities[0].CountryId, person.CountryId);

            Assert.Equal(savedPerson.Country.Cities[1].Id,      person.Country.Cities[1].Id);
            Assert.Equal(savedPerson.Country.Cities[1].Name,    person.Country.Cities[1].Name);
            Assert.Equal(savedPerson.Country.Cities[1].Density, person.Country.Cities[1].Density);
            Assert.Null(savedPerson.Country.Cities[1].Country);
            Assert.Equal(savedPerson.Country.Cities[1].CountryId, person.CountryId);

            Assert.Equal(savedPerson.Country.Cities[2].Id,      person.Country.Cities[2].Id);
            Assert.Equal(savedPerson.Country.Cities[2].Name,    person.Country.Cities[2].Name);
            Assert.Equal(savedPerson.Country.Cities[2].Density, person.Country.Cities[2].Density);
            Assert.Null(savedPerson.Country.Cities[2].Country);
            Assert.Equal(savedPerson.Country.Cities[2].CountryId, person.CountryId);

            Assert.Null(savedPerson.Address);
            Assert.Null(savedPerson.IgnoredName);
            Assert.Null(savedPerson.PhoneNumbers);
        });
    }

    [Fact]
    public async Task AddRangeWithCollectionInclude()
    {
        // Arrange
        var repo = _dbFixture.GetRepositoryBase<Person, int>();
        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetPerson())
            .ToList();

        // Action
        await repo.AddRangeAsync(persons, s => s.Include(p => p.PhoneNumbers));

        var savedPersons = await GetDbPersonsWithIncludes(repo, persons.Select(p => p.Id).ToArray());
        Assert.Equal(persons.Count, savedPersons.Count);

        var savedById = savedPersons.ToDictionary(p => p.Id);

        Assert.All(persons, person =>
        {
            Assert.True(person.Id > 0);
            Assert.True(person.PhoneNumbers[0].Id > 0);
            Assert.True(savedById.TryGetValue(person.Id, out var savedPerson));
            Assert.NotNull(savedPerson);

            savedPerson = savedPerson!;
            Assert.NotNull(savedPerson.PhoneNumbers);
            Assert.Equal(3, savedPerson.PhoneNumbers!.Count);

            Assert.Equal(savedPerson.PhoneNumbers[0].Id,         person.PhoneNumbers[0].Id);
            Assert.Equal(savedPerson.PhoneNumbers[0].PersonId,   person.Id);
            Assert.Equal(savedPerson.PhoneNumbers[0].IsDefault,  person.PhoneNumbers[0].IsDefault);
            Assert.Equal(savedPerson.PhoneNumbers[0].IsWorkPhone,person.PhoneNumbers[0].IsWorkPhone);
            Assert.Equal(savedPerson.PhoneNumbers[0].Value,      person.PhoneNumbers[0].Value);
            Assert.Null(savedPerson.PhoneNumbers[0].Person);
            Assert.Null(savedPerson.PhoneNumbers[0].Address);
            Assert.Null(savedPerson.PhoneNumbers[0].AddressId);

            Assert.Equal(savedPerson.PhoneNumbers[1].Id,         person.PhoneNumbers[1].Id);
            Assert.Equal(savedPerson.PhoneNumbers[1].PersonId,   person.Id);
            Assert.Equal(savedPerson.PhoneNumbers[1].IsDefault,  person.PhoneNumbers[1].IsDefault);
            Assert.Equal(savedPerson.PhoneNumbers[1].IsWorkPhone,person.PhoneNumbers[1].IsWorkPhone);
            Assert.Equal(savedPerson.PhoneNumbers[1].Value,      person.PhoneNumbers[1].Value);
            Assert.Null(savedPerson.PhoneNumbers[1].Person);
            Assert.Null(savedPerson.PhoneNumbers[1].Address);
            Assert.Null(savedPerson.PhoneNumbers[1].AddressId);

            Assert.Equal(savedPerson.PhoneNumbers[2].Id,         person.PhoneNumbers[2].Id);
            Assert.Equal(savedPerson.PhoneNumbers[2].PersonId,   person.Id);
            Assert.Equal(savedPerson.PhoneNumbers[2].IsDefault,  person.PhoneNumbers[2].IsDefault);
            Assert.Equal(savedPerson.PhoneNumbers[2].IsWorkPhone,person.PhoneNumbers[2].IsWorkPhone);
            Assert.Equal(savedPerson.PhoneNumbers[2].Value,      person.PhoneNumbers[2].Value);
            Assert.Null(savedPerson.PhoneNumbers[2].Person);
            Assert.Null(savedPerson.PhoneNumbers[2].Address);
            Assert.Null(savedPerson.PhoneNumbers[2].AddressId);

            Assert.Equal(savedPerson.Id,   person.Id);
            Assert.Equal(savedPerson.Name, person.Name);
            Assert.Equal(savedPerson.Age,  person.Age);
            Assert.Null(savedPerson.CountryId);
            Assert.Null(savedPerson.AddressId);
            Assert.Null(savedPerson.Country);
            Assert.Null(savedPerson.Address);
            Assert.Null(savedPerson.IgnoredName);
        });
    }

    [Fact]
    public async Task AddRangeWithCollectionIncludeAndThenInclude()
    {
        // Arrange
        var repo = _dbFixture.GetRepositoryBase<Person, int>();
        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetPerson())
            .ToList();

        // Action
        await repo.AddRangeAsync(
            persons,
            s => s.Include(p => p.PhoneNumbers).ThenInclude(p => p.Address));

        var savedPersons = await GetDbPersonsWithIncludes(repo, persons.Select(p => p.Id).ToArray());
        Assert.Equal(persons.Count, savedPersons.Count);

        var savedById = savedPersons.ToDictionary(p => p.Id);

        Assert.All(persons, person =>
        {
            Assert.True(person.Id > 0);
            Assert.True(person.PhoneNumbers[0].Id > 0);
            Assert.True(savedById.TryGetValue(person.Id, out var savedPerson));
            Assert.NotNull(savedPerson);

            savedPerson = savedPerson!;
            Assert.NotNull(savedPerson.PhoneNumbers);
            Assert.Equal(3, savedPerson.PhoneNumbers!.Count);

            // Phone 0
            Assert.Equal(savedPerson.PhoneNumbers[0].Id, person.PhoneNumbers[0].Id);
            Assert.Equal(savedPerson.PhoneNumbers[0].PersonId, person.Id);
            Assert.Equal(savedPerson.PhoneNumbers[0].IsDefault, person.PhoneNumbers[0].IsDefault);
            Assert.Equal(savedPerson.PhoneNumbers[0].IsWorkPhone, person.PhoneNumbers[0].IsWorkPhone);
            Assert.Equal(savedPerson.PhoneNumbers[0].Value, person.PhoneNumbers[0].Value);
            Assert.Null(savedPerson.PhoneNumbers[0].Person);
            Assert.NotNull(savedPerson.PhoneNumbers[0].Address);
            Assert.Equal(savedPerson.PhoneNumbers[0].Address!.City,   person.PhoneNumbers[0].Address!.City);
            Assert.Equal(savedPerson.PhoneNumbers[0].Address.State,   person.PhoneNumbers[0].Address.State);
            Assert.Equal(savedPerson.PhoneNumbers[0].Address.Street,  person.PhoneNumbers[0].Address.Street);
            Assert.Equal(savedPerson.PhoneNumbers[0].Address.Zip,     person.PhoneNumbers[0].Address.Zip);
            Assert.NotNull(savedPerson.PhoneNumbers[0].AddressId);

            // Phone 1
            Assert.Equal(savedPerson.PhoneNumbers[1].Id, person.PhoneNumbers[1].Id);
            Assert.Equal(savedPerson.PhoneNumbers[1].PersonId, person.Id);
            Assert.Equal(savedPerson.PhoneNumbers[1].IsDefault, person.PhoneNumbers[1].IsDefault);
            Assert.Equal(savedPerson.PhoneNumbers[1].IsWorkPhone, person.PhoneNumbers[1].IsWorkPhone);
            Assert.Equal(savedPerson.PhoneNumbers[1].Value, person.PhoneNumbers[1].Value);
            Assert.Null(savedPerson.PhoneNumbers[1].Person);
            Assert.NotNull(savedPerson.PhoneNumbers[1].Address);
            Assert.Equal(savedPerson.PhoneNumbers[1].Address!.City,   person.PhoneNumbers[1].Address!.City);
            Assert.Equal(savedPerson.PhoneNumbers[1].Address.State,   person.PhoneNumbers[1].Address.State);
            Assert.Equal(savedPerson.PhoneNumbers[1].Address.Street,  person.PhoneNumbers[1].Address.Street);
            Assert.Equal(savedPerson.PhoneNumbers[1].Address.Zip,     person.PhoneNumbers[1].Address.Zip);
            Assert.NotNull(savedPerson.PhoneNumbers[1].AddressId);

            // Phone 2
            Assert.Equal(savedPerson.PhoneNumbers[2].Id, person.PhoneNumbers[2].Id);
            Assert.Equal(savedPerson.PhoneNumbers[2].PersonId, person.Id);
            Assert.Equal(savedPerson.PhoneNumbers[2].IsDefault, person.PhoneNumbers[2].IsDefault);
            Assert.Equal(savedPerson.PhoneNumbers[2].IsWorkPhone, person.PhoneNumbers[2].IsWorkPhone);
            Assert.Equal(savedPerson.PhoneNumbers[2].Value, person.PhoneNumbers[2].Value);
            Assert.Null(savedPerson.PhoneNumbers[2].Person);
            Assert.NotNull(savedPerson.PhoneNumbers[2].Address);
            Assert.Equal(savedPerson.PhoneNumbers[2].Address!.City,   person.PhoneNumbers[2].Address!.City);
            Assert.Equal(savedPerson.PhoneNumbers[2].Address.State,   person.PhoneNumbers[2].Address.State);
            Assert.Equal(savedPerson.PhoneNumbers[2].Address.Street,  person.PhoneNumbers[2].Address.Street);
            Assert.Equal(savedPerson.PhoneNumbers[2].Address.Zip,     person.PhoneNumbers[2].Address.Zip);
            Assert.NotNull(savedPerson.PhoneNumbers[2].AddressId);

            Assert.Equal(savedPerson.Id,   person.Id);
            Assert.Equal(savedPerson.Name, person.Name);
            Assert.Equal(savedPerson.Age,  person.Age);
            Assert.Null(savedPerson.CountryId);
            Assert.Null(savedPerson.AddressId);
            Assert.Null(savedPerson.Country);
            Assert.Null(savedPerson.Address);
            Assert.Null(savedPerson.IgnoredName);
        });
    }

    [Fact]
    public async Task AddRangeWithCollectionIncludeAndThenCollectionInclude()
    {
        // Arrange
        var repo = _dbFixture.GetRepositoryBase<Person, int>();
        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetPerson())
            .ToList();

        // Action
        await repo.AddRangeAsync(
            persons,
            s => s.Include(p => p.PhoneNumbers).ThenInclude(p => p.PhoneNumberHistories));

        var savedPersons = await GetDbPersonsWithIncludes(repo, persons.Select(p => p.Id).ToArray());
        Assert.Equal(persons.Count, savedPersons.Count);

        var savedById = savedPersons.ToDictionary(p => p.Id);

        Assert.All(persons, person =>
        {
            Assert.True(person.Id > 0);
            Assert.True(person.PhoneNumbers[0].Id > 0);
            Assert.True(savedById.TryGetValue(person.Id, out var savedPerson));
            Assert.NotNull(savedPerson);

            savedPerson = savedPerson!;
            Assert.NotNull(savedPerson.PhoneNumbers);

            // Phone 0 (no histories originally)
            Assert.Equal(savedPerson.PhoneNumbers[0].Id, person.PhoneNumbers[0].Id);
            Assert.Equal(savedPerson.PhoneNumbers[0].PersonId, person.Id);
            Assert.Equal(savedPerson.PhoneNumbers[0].IsDefault, person.PhoneNumbers[0].IsDefault);
            Assert.Equal(savedPerson.PhoneNumbers[0].IsWorkPhone, person.PhoneNumbers[0].IsWorkPhone);
            Assert.Equal(savedPerson.PhoneNumbers[0].Value, person.PhoneNumbers[0].Value);
            Assert.Null(savedPerson.PhoneNumbers[0].Person);
            Assert.Null(savedPerson.PhoneNumbers[0].Address);
            Assert.Null(savedPerson.PhoneNumbers[0].AddressId);
            Assert.Null(savedPerson.PhoneNumbers[0].PhoneNumberHistories);

            // Phone 1 (2 histories)
            Assert.Equal(savedPerson.PhoneNumbers[1].Id, person.PhoneNumbers[1].Id);
            Assert.Equal(savedPerson.PhoneNumbers[1].PersonId, person.Id);
            Assert.Equal(savedPerson.PhoneNumbers[1].IsDefault, person.PhoneNumbers[1].IsDefault);
            Assert.Equal(savedPerson.PhoneNumbers[1].IsWorkPhone, person.PhoneNumbers[1].IsWorkPhone);
            Assert.Equal(savedPerson.PhoneNumbers[1].Value, person.PhoneNumbers[1].Value);
            Assert.Null(savedPerson.PhoneNumbers[1].Person);
            Assert.Null(savedPerson.PhoneNumbers[1].Address);
            Assert.Null(savedPerson.PhoneNumbers[1].AddressId);

            Assert.NotNull(savedPerson.PhoneNumbers[1].PhoneNumberHistories);
            Assert.Equal(2, savedPerson.PhoneNumbers[1].PhoneNumberHistories!.Count);

            Assert.NotNull(savedPerson.PhoneNumbers[1].PhoneNumberHistories[0]);
            Assert.Equal(savedPerson.PhoneNumbers[1].PhoneNumberHistories[0].ChangedBy, person.PhoneNumbers[1].PhoneNumberHistories![0].ChangedBy);
            Assert.Equal(savedPerson.PhoneNumbers[1].PhoneNumberHistories[0].Value, person.PhoneNumbers[1].PhoneNumberHistories[0].Value);
            Assert.Equal(savedPerson.PhoneNumbers[1].PhoneNumberHistories[0].Reason, person.PhoneNumbers[1].PhoneNumberHistories[0].Reason);
            Assert.Equal(savedPerson.PhoneNumbers[1].PhoneNumberHistories[0].PhoneNumberId, person.PhoneNumbers[1].Id);
            Assert.True(savedPerson.PhoneNumbers[1].PhoneNumberHistories[0].Id > 0);

            Assert.NotNull(savedPerson.PhoneNumbers[1].PhoneNumberHistories[1]);
            Assert.Equal(savedPerson.PhoneNumbers[1].PhoneNumberHistories[1].ChangedBy, person.PhoneNumbers[1].PhoneNumberHistories[1].ChangedBy);
            Assert.Equal(savedPerson.PhoneNumbers[1].PhoneNumberHistories[1].Value, person.PhoneNumbers[1].PhoneNumberHistories[1].Value);
            Assert.Equal(savedPerson.PhoneNumbers[1].PhoneNumberHistories[1].Reason, person.PhoneNumbers[1].PhoneNumberHistories[1].Reason);
            Assert.Equal(savedPerson.PhoneNumbers[1].PhoneNumberHistories[1].PhoneNumberId, person.PhoneNumbers[1].Id);
            Assert.True(savedPerson.PhoneNumbers[1].PhoneNumberHistories[1].Id > 0);

            // Phone 2 (1 history)
            Assert.Equal(savedPerson.PhoneNumbers[2].Id, person.PhoneNumbers[2].Id);
            Assert.Equal(savedPerson.PhoneNumbers[2].PersonId, person.Id);
            Assert.Equal(savedPerson.PhoneNumbers[2].IsDefault, person.PhoneNumbers[2].IsDefault);
            Assert.Equal(savedPerson.PhoneNumbers[2].IsWorkPhone, person.PhoneNumbers[2].IsWorkPhone);
            Assert.Equal(savedPerson.PhoneNumbers[2].Value, person.PhoneNumbers[2].Value);
            Assert.Null(savedPerson.PhoneNumbers[2].Person);
            Assert.Null(savedPerson.PhoneNumbers[2].Address);
            Assert.Null(savedPerson.PhoneNumbers[2].AddressId);

            Assert.NotNull(savedPerson.PhoneNumbers[2].PhoneNumberHistories);
            Assert.Equal(1, savedPerson.PhoneNumbers[2].PhoneNumberHistories!.Count);

            Assert.NotNull(savedPerson.PhoneNumbers[2].PhoneNumberHistories[0]);
            Assert.Equal(savedPerson.PhoneNumbers[2].PhoneNumberHistories[0].ChangedBy, person.PhoneNumbers[2].PhoneNumberHistories![0].ChangedBy);
            Assert.Equal(savedPerson.PhoneNumbers[2].PhoneNumberHistories[0].Value, person.PhoneNumbers[2].PhoneNumberHistories[0].Value);
            Assert.Equal(savedPerson.PhoneNumbers[2].PhoneNumberHistories[0].Reason, person.PhoneNumbers[2].PhoneNumberHistories[0].Reason);
            Assert.Equal(savedPerson.PhoneNumbers[2].PhoneNumberHistories[0].PhoneNumberId, person.PhoneNumbers[2].Id);
            Assert.True(savedPerson.PhoneNumbers[2].PhoneNumberHistories[0].Id > 0);

            Assert.Equal(savedPerson.Id,   person.Id);
            Assert.Equal(savedPerson.Name, person.Name);
            Assert.Equal(savedPerson.Age,  person.Age);
            Assert.Null(savedPerson.CountryId);
            Assert.Null(savedPerson.AddressId);
            Assert.Null(savedPerson.Country);
            Assert.Null(savedPerson.Address);
            Assert.Null(savedPerson.IgnoredName);
        });
    }

    private async Task<List<Person>> GetDbPersonsWithIncludes(
        IDvlRepository<Person, int> repo,
        int[] ids)
    {
        return await repo.GetByIdsAsync(ids, p => p
            .Include(p => p.Country).ThenInclude(c => c.Address)
            .Include(p => p.Country).ThenInclude(c => c.Cities)
            .Include(p => p.Address)
            .Include(p => p.PhoneNumbers).ThenInclude(p => p.Address)
            .Include(p => p.PhoneNumbers).ThenInclude(p => p.PhoneNumberHistories));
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
