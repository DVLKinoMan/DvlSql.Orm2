namespace Dvali.Orm.SqlServer.IntegrationTests.RepositoryTests.Add;

[Collection("DbCollection"), Trait("Category", "Database")]
public class RepoCommandDtoIncludeAddRangeTests(DbFixture dbFixture)
{
    private readonly DbFixture _dbFixture = dbFixture;
    private readonly Fixture _fixture = new CustomAutoFixture();

    #region AddDtoRangeWithIncludesFunc

    [Fact]
    public async Task AddDtoRangeNotThrowsException()
    {
        // Arrange
        var repo = dbFixture.GetCommandDtoRepositoryBase<PersonCommandDtoWithPhoneNumbersAndHistories, Person>();

        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetDtoPerson<PersonCommandDtoWithPhoneNumbersAndHistories>())
            .ToList();

        // Action
        await repo.AddRangeAsync(persons);

        // Assert
        Assert.All(persons, p => Assert.True(p.Id > 0));
    }

    [Fact]
    public async Task AddDtoRangeWithoutIncludes()
    {
        // Arrange
        var repo = dbFixture
            .GetCommandDtoRepositoryBase<PersonCommandDtoWithPhoneNumbersAndHistories, Person, int>();

        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetDtoPerson<PersonCommandDtoWithPhoneNumbersAndHistories>())
            .ToList();

        // Action
        await repo.AddRangeAsync(persons);

        var savedPersons = await repo.GetByIdsAsync(persons.Select(p => p.Id));

        // Assert
        Assert.Equal(persons.Count, savedPersons.Count);

        Assert.All(persons.Zip(savedPersons), pair =>
        {
            var (person, savedPerson) = pair;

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
        });
    }

    [Fact]
    public async Task AddDtoRangeWithEntityInclude()
    {
        // Arrange
        var repo = _dbFixture.GetCommandDtoRepositoryBase<PersonCommandDtoWithPhoneNumbersAndHistories, Person, int>();
        
        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetDtoPerson<PersonCommandDtoWithPhoneNumbersAndHistories>())
            .ToList();

        // Action
        await repo.AddRangeAsync(persons, p => p.Include(x => x.Country));

        var savedPersons = await GetDbPersonsWithIncludes(repo, persons.Select(p => p.Id).ToArray());

        // Assert
        Assert.Equal(persons.Count, savedPersons.Count);

        Assert.All(persons.Zip(savedPersons), pair =>
        {
            var (person, savedPerson) = pair;

            Assert.True(person.Id > 0);
            Assert.NotNull(savedPerson);
            Assert.Equal(savedPerson.Id, person.Id);
            Assert.Equal(savedPerson.Name, person.Name);
            Assert.Equal(savedPerson.Age, person.Age);
            // Assert.NotNull(savedPerson.CountryId);
            // Assert.Null(savedPerson.AddressId);
            Assert.NotNull(savedPerson.Country);
            Assert.Equal(savedPerson.Country!.Name, person.Country!.Name);
            Assert.Equal(savedPerson.Country.Density, person.Country.Density);
            Assert.Null(savedPerson.Country.Address);
            Assert.Empty(savedPerson.Country.Cities);
            // Assert.Null(savedPerson.Country.AddressId);
            Assert.Null(savedPerson.Address);
            // Assert.Null(savedPerson.IgnoredName);
            Assert.True(savedPerson.PhoneNumbers.Count == 0);
        });
    }

    [Fact]
    public async Task AddDtoRangeWithEntityIncludeAndThenInclude()
    {
        // Arrange
        var repo = dbFixture
            .GetCommandDtoRepositoryBase<PersonCommandDtoWithPhoneNumbersAndHistories, Person, int>();

        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetDtoPerson<PersonCommandDtoWithPhoneNumbersAndHistories>())
            .ToList();

        // Action
        await repo.AddRangeAsync(
            persons,
            s => s.Include(p => p.Country).ThenInclude(c => c.Address));

        var savedPersons = await GetDbPersonsWithIncludes(repo, persons.Select(p => p.Id).ToArray());

        // Assert
        Assert.Equal(persons.Count, savedPersons.Count);

        Assert.All(persons.Zip(savedPersons), pair =>
        {
            var (person, savedPerson) = pair;

            Assert.True(person.Id > 0);
            Assert.NotNull(savedPerson);
            Assert.Equal(savedPerson.Id, person.Id);
            Assert.Equal(savedPerson.Name, person.Name);
            Assert.Equal(savedPerson.Age, person.Age);
            // Assert.NotNull(savedPerson.CountryId);
            // Assert.Null(savedPerson.AddressId);
            Assert.NotNull(savedPerson.Country);
            Assert.NotNull(savedPerson.Country!.Address);
            // Assert.NotNull(savedPerson.Country.AddressId);
            Assert.Equal(savedPerson.Country.Name, person.Country!.Name);
            Assert.Equal(savedPerson.Country.Density, person.Country.Density);
            Assert.Equal(savedPerson.Country.Address!.City, person.Country!.Address!.City);
            // Assert.Equal(savedPerson.Country.Address.State, person.Country!.Address.State);
            Assert.Equal(savedPerson.Country.Address.Street, person.Country.Address.Street);
            // Assert.Equal(savedPerson.Country.Address.Zip,   person.Country.Address.Zip);
            Assert.Empty(savedPerson.Country.Cities);
            Assert.Null(savedPerson.Address);
            // Assert.Null(savedPerson.IgnoredName);
            Assert.True(savedPerson.PhoneNumbers.Count == 0);
        });
    }

    [Fact]
    public async Task AddDtoRangeWithEntityIncludeAndThenCollectionInclude()
    {
        // Arrange
        var repo = dbFixture
            .GetCommandDtoRepositoryBase<PersonCommandDtoWithPhoneNumbersAndHistories, Person, int>();

        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetDtoPerson<PersonCommandDtoWithPhoneNumbersAndHistories>())
            .ToList();

        // Action
        await repo.AddRangeAsync(
            persons,
            s => s.Include(p => p.Country).ThenInclude(c => c.Cities));

        var savedPersons = await GetDbPersonsWithIncludes(repo, persons.Select(p => p.Id).ToArray());

        // Assert
        Assert.Equal(persons.Count, savedPersons.Count);

        Assert.All(persons.Zip(savedPersons), pair =>
        {
            var (person, savedPerson) = pair;

            Assert.True(person.Id > 0);
            Assert.NotNull(savedPerson);
            Assert.Equal(savedPerson.Id, person.Id);
            Assert.Equal(savedPerson.Name, person.Name);
            Assert.Equal(savedPerson.Age, person.Age);
            // Assert.NotNull(savedPerson.CountryId);
            // Assert.Null(savedPerson.AddressId);
            Assert.NotNull(savedPerson.Country);
            Assert.Null(savedPerson.Country!.Address);
            // Assert.Null(savedPerson.Country.AddressId);
            Assert.Equal(savedPerson.Country.Name, person.Country!.Name);
            Assert.Equal(savedPerson.Country.Density, person.Country.Density);

            Assert.NotNull(savedPerson.Country.Cities);
            Assert.Equal(savedPerson.Country.Cities![0].Id, person.Country.Cities![0].Id);
            Assert.Equal(savedPerson.Country.Cities[0].Name, person.Country.Cities[0].Name);
            // Assert.Equal(savedPerson.Country.Cities[0].Density, person.Country.Cities[0].Density);
            Assert.Null(savedPerson.Country.Cities[0].Country);
            // Assert.Equal(savedPerson.Country.Cities[0].CountryId, person.CountryId);

            Assert.Equal(savedPerson.Country.Cities[1].Id, person.Country.Cities[1].Id);
            Assert.Equal(savedPerson.Country.Cities[1].Name, person.Country.Cities[1].Name);
            // Assert.Equal(savedPerson.Country.Cities[1].Density, person.Country.Cities[1].Density);
            Assert.Null(savedPerson.Country.Cities[1].Country);
            // Assert.Equal(savedPerson.Country.Cities[1].CountryId, person.CountryId);

            Assert.Equal(savedPerson.Country.Cities[2].Id, person.Country.Cities[2].Id);
            Assert.Equal(savedPerson.Country.Cities[2].Name, person.Country.Cities[2].Name);
            // Assert.Equal(savedPerson.Country.Cities[2].Density, person.Country.Cities[2].Density);
            Assert.Null(savedPerson.Country.Cities[2].Country);
            // Assert.Equal(savedPerson.Country.Cities[2].CountryId, person.CountryId);

            Assert.Null(savedPerson.Address);
            // Assert.Null(savedPerson.IgnoredName);
            Assert.True(savedPerson.PhoneNumbers.Count == 0);
        });
    }

    [Fact]
    public async Task AddDtoRangeWithCollectionInclude()
    {
        // Arrange
        var repo = dbFixture
            .GetCommandDtoRepositoryBase<PersonCommandDtoWithPhoneNumbersAndHistories, Person, int>();

        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetDtoPerson<PersonCommandDtoWithPhoneNumbersAndHistories>())
            .ToList();

        // Action
        await repo.AddRangeAsync(
            persons,
            s => s.Include(p => p.PhoneNumbers));

        var savedPersons = await GetDbPersonsWithIncludes(repo, persons.Select(p => p.Id).ToArray());

        // Assert
        Assert.Equal(persons.Count, savedPersons.Count);

        Assert.All(persons.Zip(savedPersons), pair =>
        {
            var (person, savedPerson) = pair;

            Assert.True(person.Id > 0);
            Assert.True(person.PhoneNumbers[0].Id > 0);
            Assert.NotNull(savedPerson);
            Assert.NotNull(savedPerson.PhoneNumbers);
            Assert.Equal(3, savedPerson.PhoneNumbers!.Count);

            Assert.Equal(savedPerson.PhoneNumbers[0].Id, person.PhoneNumbers[0].Id);
            Assert.Equal(savedPerson.PhoneNumbers[0].PersonId, person.Id);
            Assert.Equal(savedPerson.PhoneNumbers[0].IsDefault, person.PhoneNumbers[0].IsDefault);
            // Assert.Equal(savedPerson.PhoneNumbers[0].IsWorkPhone, person.PhoneNumbers[0].IsWorkPhone);
            Assert.Equal(savedPerson.PhoneNumbers[0].Value, person.PhoneNumbers[0].Value);
            Assert.Null(savedPerson.PhoneNumbers[0].Person);
            Assert.Null(savedPerson.PhoneNumbers[0].Address);
            // Assert.Null(savedPerson.PhoneNumbers[0].AddressId);

            Assert.Equal(savedPerson.PhoneNumbers[1].Id, person.PhoneNumbers[1].Id);
            Assert.Equal(savedPerson.PhoneNumbers[1].PersonId, person.Id);
            Assert.Equal(savedPerson.PhoneNumbers[1].IsDefault, person.PhoneNumbers[1].IsDefault);
            // Assert.Equal(savedPerson.PhoneNumbers[1].IsWorkPhone, person.PhoneNumbers[1].IsWorkPhone);
            Assert.Equal(savedPerson.PhoneNumbers[1].Value, person.PhoneNumbers[1].Value);
            Assert.Null(savedPerson.PhoneNumbers[1].Person);
            Assert.Null(savedPerson.PhoneNumbers[1].Address);
            // Assert.Null(savedPerson.PhoneNumbers[1].AddressId);

            Assert.Equal(savedPerson.PhoneNumbers[2].Id, person.PhoneNumbers[2].Id);
            Assert.Equal(savedPerson.PhoneNumbers[2].PersonId, person.Id);
            Assert.Equal(savedPerson.PhoneNumbers[2].IsDefault, person.PhoneNumbers[2].IsDefault);
            // Assert.Equal(savedPerson.PhoneNumbers[2].IsWorkPhone, person.PhoneNumbers[2].IsWorkPhone);
            Assert.Equal(savedPerson.PhoneNumbers[2].Value, person.PhoneNumbers[2].Value);
            Assert.Null(savedPerson.PhoneNumbers[2].Person);
            Assert.Null(savedPerson.PhoneNumbers[2].Address);
            // Assert.Null(savedPerson.PhoneNumbers[2].AddressId);

            Assert.Equal(savedPerson.Id, person.Id);
            Assert.Equal(savedPerson.Name, person.Name);
            Assert.Equal(savedPerson.Age, person.Age);
            // Assert.Null(savedPerson.CountryId);
            // Assert.Null(savedPerson.AddressId);
            Assert.Null(savedPerson.Country);
            Assert.Null(savedPerson.Address);
            // Assert.Null(savedPerson.IgnoredName);
        });
    }

    [Fact]
    public async Task AddDtoRangeWithCollectionIncludeAndThenInclude()
    {
        // Arrange
        var repo = dbFixture
            .GetCommandDtoRepositoryBase<PersonCommandDtoWithPhoneNumbersAndHistories, Person, int>();

        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetDtoPerson<PersonCommandDtoWithPhoneNumbersAndHistories>())
            .ToList();

        // Action
        await repo.AddRangeAsync(
            persons,
            s => s.Include(p => p.PhoneNumbers).ThenInclude(p => p.Address));

        var savedPersons = await GetDbPersonsWithIncludes(repo, persons.Select(p => p.Id).ToArray());

        // Assert
        Assert.Equal(persons.Count, savedPersons.Count);

        Assert.All(persons.Zip(savedPersons), pair =>
        {
            var (person, savedPerson) = pair;

            Assert.True(person.Id > 0);
            Assert.True(person.PhoneNumbers[0].Id > 0);
            Assert.NotNull(savedPerson);
            Assert.NotNull(savedPerson.PhoneNumbers);
            Assert.Equal(3, savedPerson.PhoneNumbers!.Count);

            Assert.Equal(savedPerson.PhoneNumbers[0].Id, person.PhoneNumbers[0].Id);
            Assert.Equal(savedPerson.PhoneNumbers[0].PersonId, person.Id);
            Assert.Equal(savedPerson.PhoneNumbers[0].IsDefault, person.PhoneNumbers[0].IsDefault);
            // Assert.Equal(savedPerson.PhoneNumbers[0].IsWorkPhone, person.PhoneNumbers[0].IsWorkPhone);
            Assert.Equal(savedPerson.PhoneNumbers[0].Value, person.PhoneNumbers[0].Value);
            Assert.Null(savedPerson.PhoneNumbers[0].Person);
            Assert.NotNull(savedPerson.PhoneNumbers[0].Address);
            Assert.Equal(savedPerson.PhoneNumbers[0].Address!.City, person.PhoneNumbers[0].Address!.City);
            // Assert.Equal(savedPerson.PhoneNumbers[0].Address.State, person.PhoneNumbers[0].Address.State);
            Assert.Equal(savedPerson.PhoneNumbers[0].Address.Street, person.PhoneNumbers[0].Address.Street);
            // Assert.Equal(savedPerson.PhoneNumbers[0].Address.Zip,   person.PhoneNumbers[0].Address.Zip);
            // Assert.NotNull(savedPerson.PhoneNumbers[0].AddressId);

            Assert.Equal(savedPerson.PhoneNumbers[1].Id, person.PhoneNumbers[1].Id);
            Assert.Equal(savedPerson.PhoneNumbers[1].PersonId, person.Id);
            Assert.Equal(savedPerson.PhoneNumbers[1].IsDefault, person.PhoneNumbers[1].IsDefault);
            // Assert.Equal(savedPerson.PhoneNumbers[1].IsWorkPhone, person.PhoneNumbers[1].IsWorkPhone);
            Assert.Equal(savedPerson.PhoneNumbers[1].Value, person.PhoneNumbers[1].Value);
            Assert.Null(savedPerson.PhoneNumbers[1].Person);
            Assert.NotNull(savedPerson.PhoneNumbers[1].Address);
            Assert.Equal(savedPerson.PhoneNumbers[1].Address!.City, person.PhoneNumbers[1].Address!.City);
            // Assert.Equal(savedPerson.PhoneNumbers[1].Address.State, person.PhoneNumbers[1].Address.State);
            Assert.Equal(savedPerson.PhoneNumbers[1].Address.Street, person.PhoneNumbers[1].Address.Street);
            // Assert.Equal(savedPerson.PhoneNumbers[1].Address.Zip,   person.PhoneNumbers[1].Address.Zip);
            // Assert.NotNull(savedPerson.PhoneNumbers[1].AddressId);

            Assert.Equal(savedPerson.PhoneNumbers[2].Id, person.PhoneNumbers[2].Id);
            Assert.Equal(savedPerson.PhoneNumbers[2].PersonId, person.Id);
            Assert.Equal(savedPerson.PhoneNumbers[2].IsDefault, person.PhoneNumbers[2].IsDefault);
            // Assert.Equal(savedPerson.PhoneNumbers[2].IsWorkPhone, person.PhoneNumbers[2].IsWorkPhone);
            Assert.Equal(savedPerson.PhoneNumbers[2].Value, person.PhoneNumbers[2].Value);
            Assert.Null(savedPerson.PhoneNumbers[2].Person);
            Assert.NotNull(savedPerson.PhoneNumbers[2].Address);
            Assert.Equal(savedPerson.PhoneNumbers[2].Address!.City, person.PhoneNumbers[2].Address!.City);
            // Assert.Equal(savedPerson.PhoneNumbers[2].Address.State, person.PhoneNumbers[2].Address.State);
            Assert.Equal(savedPerson.PhoneNumbers[2].Address.Street, person.PhoneNumbers[2].Address.Street);
            // Assert.Equal(savedPerson.PhoneNumbers[2].Address.Zip,   person.PhoneNumbers[2].Address.Zip);
            // Assert.NotNull(savedPerson.PhoneNumbers[2].AddressId);

            Assert.Equal(savedPerson.Id, person.Id);
            Assert.Equal(savedPerson.Name, person.Name);
            Assert.Equal(savedPerson.Age, person.Age);
            // Assert.Null(savedPerson.CountryId);
            // Assert.Null(savedPerson.AddressId);
            Assert.Null(savedPerson.Country);
            Assert.Null(savedPerson.Address);
            // Assert.Null(savedPerson.IgnoredName);
        });
    }

    [Fact]
    public async Task AddDtoRangeWithCollectionIncludeAndThenCollectionInclude()
    {
        // Arrange
        var repo = dbFixture
            .GetCommandDtoRepositoryBase<PersonCommandDtoWithPhoneNumbersAndHistories, Person, int>();

        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetDtoPerson<PersonCommandDtoWithPhoneNumbersAndHistories>())
            .ToList();

        // Action
        await repo.AddRangeAsync(
            persons,
            s => s.Include(p => p.PhoneNumbers).ThenInclude(p => p.PhoneNumberHistories));

        var savedPersons = await GetDbPersonsWithIncludes(repo, persons.Select(p => p.Id).ToArray());

        // Assert
        Assert.Equal(persons.Count, savedPersons.Count);

        Assert.All(persons.Zip(savedPersons), pair =>
        {
            var (person, savedPerson) = pair;

            Assert.True(person.Id > 0);
            Assert.True(person.PhoneNumbers[0].Id > 0);
            Assert.NotNull(savedPerson);
            Assert.NotNull(savedPerson.PhoneNumbers);

            Assert.Equal(savedPerson.PhoneNumbers[0].Id, person.PhoneNumbers[0].Id);
            Assert.Equal(savedPerson.PhoneNumbers[0].PersonId, person.Id);
            Assert.Equal(savedPerson.PhoneNumbers[0].IsDefault, person.PhoneNumbers[0].IsDefault);
            // Assert.Equal(savedPerson.PhoneNumbers[0].IsWorkPhone, person.PhoneNumbers[0].IsWorkPhone);
            Assert.Equal(savedPerson.PhoneNumbers[0].Value, person.PhoneNumbers[0].Value);
            Assert.Null(savedPerson.PhoneNumbers[0].Person);
            Assert.Null(savedPerson.PhoneNumbers[0].Address);
            Assert.Empty(savedPerson.PhoneNumbers[0].PhoneNumberHistories);
            Assert.Null(savedPerson.PhoneNumbers[0].AddressId);

            Assert.Equal(savedPerson.PhoneNumbers[1].Id, person.PhoneNumbers[1].Id);
            Assert.Equal(savedPerson.PhoneNumbers[1].PersonId, person.Id);
            Assert.Equal(savedPerson.PhoneNumbers[1].IsDefault, person.PhoneNumbers[1].IsDefault);
            // Assert.Equal(savedPerson.PhoneNumbers[1].IsWorkPhone, person.PhoneNumbers[1].IsWorkPhone);
            Assert.Equal(savedPerson.PhoneNumbers[1].Value, person.PhoneNumbers[1].Value);
            Assert.Null(savedPerson.PhoneNumbers[1].Person);
            Assert.Null(savedPerson.PhoneNumbers[1].Address);
            Assert.Null(savedPerson.PhoneNumbers[1].AddressId);

            Assert.Equal(savedPerson.PhoneNumbers[1].PhoneNumberHistories!.Count, 2);
            Assert.NotNull(savedPerson.PhoneNumbers[1].PhoneNumberHistories[0]);
            // Assert.Equal(savedPerson.PhoneNumbers[1].PhoneNumberHistories[0].ChangedBy, person.PhoneNumbers[1].PhoneNumberHistories[0].ChangedBy);
            Assert.Equal(savedPerson.PhoneNumbers[1].PhoneNumberHistories[0].Value,
                person.PhoneNumbers[1].PhoneNumberHistories[0].Value);
            Assert.Equal(savedPerson.PhoneNumbers[1].PhoneNumberHistories[0].Reason,
                person.PhoneNumbers[1].PhoneNumberHistories[0].Reason);
            // Assert.Equal(savedPerson.PhoneNumbers[1].PhoneNumberHistories[0].PhoneNumberId, person.PhoneNumbers[1].Id);
            Assert.True(savedPerson.PhoneNumbers[1].PhoneNumberHistories[0].Id > 0);
            Assert.NotNull(savedPerson.PhoneNumbers[1].PhoneNumberHistories[1]);
            // Assert.Equal(savedPerson.PhoneNumbers[1].PhoneNumberHistories[1].ChangedBy, person.PhoneNumbers[1].PhoneNumberHistories[1].ChangedBy);
            Assert.Equal(savedPerson.PhoneNumbers[1].PhoneNumberHistories[1].Value,
                person.PhoneNumbers[1].PhoneNumberHistories[1].Value);
            Assert.Equal(savedPerson.PhoneNumbers[1].PhoneNumberHistories[1].Reason,
                person.PhoneNumbers[1].PhoneNumberHistories[1].Reason);
            // Assert.Equal(savedPerson.PhoneNumbers[1].PhoneNumberHistories[1].PhoneNumberId, person.PhoneNumbers[1].Id);
            Assert.True(savedPerson.PhoneNumbers[1].PhoneNumberHistories[1].Id > 0);

            Assert.Equal(savedPerson.PhoneNumbers[2].Id, person.PhoneNumbers[2].Id);
            Assert.Equal(savedPerson.PhoneNumbers[2].PersonId, person.Id);
            Assert.Equal(savedPerson.PhoneNumbers[2].IsDefault, person.PhoneNumbers[2].IsDefault);
            // Assert.Equal(savedPerson.PhoneNumbers[2].IsWorkPhone, person.PhoneNumbers[2].IsWorkPhone);
            Assert.Equal(savedPerson.PhoneNumbers[2].Value, person.PhoneNumbers[2].Value);
            Assert.Null(savedPerson.PhoneNumbers[2].Person);
            Assert.Null(savedPerson.PhoneNumbers[2].Address);
            // Assert.Null(savedPerson.PhoneNumbers[2].AddressId);
            Assert.NotNull(savedPerson.PhoneNumbers[2].PhoneNumberHistories);
            Assert.Equal(savedPerson.PhoneNumbers[2].PhoneNumberHistories!.Count, 1);
            Assert.NotNull(savedPerson.PhoneNumbers[2].PhoneNumberHistories[0]);
            // Assert.Equal(savedPerson.PhoneNumbers[2].PhoneNumberHistories[0].ChangedBy, person.PhoneNumbers[2].PhoneNumberHistories[0].ChangedBy);
            Assert.Equal(savedPerson.PhoneNumbers[2].PhoneNumberHistories[0].Value,
                person.PhoneNumbers[2].PhoneNumberHistories[0].Value);
            Assert.Equal(savedPerson.PhoneNumbers[2].PhoneNumberHistories[0].Reason,
                person.PhoneNumbers[2].PhoneNumberHistories[0].Reason);
            // Assert.Equal(savedPerson.PhoneNumbers[2].PhoneNumberHistories[0].PhoneNumberId, person.PhoneNumbers[2].Id);
            Assert.True(savedPerson.PhoneNumbers[2].PhoneNumberHistories[0].Id > 0);

            Assert.Equal(savedPerson.Id, person.Id);
            Assert.Equal(savedPerson.Name, person.Name);
            Assert.Equal(savedPerson.Age, person.Age);
            // Assert.Null(savedPerson.CountryId);
            // Assert.Null(savedPerson.AddressId);
            Assert.Null(savedPerson.Country);
            Assert.Null(savedPerson.Address);
            // Assert.Null(savedPerson.IgnoredName);
        });
    }

    #endregion
    
    #region AddDtoRangeWithIncludes

    [Fact]
    public async Task AddDtoRangeWithIncludesEntityInclude()
    {
        // Arrange
        var repo = _dbFixture
            .GetCommandDtoRepositoryBase<PersonCommandDtoWithCountry, Person, int>();

        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetDtoPerson<PersonCommandDtoWithCountry>())
            .ToList();

        // Action
        await repo.AddRangeWithIncludesAsync(persons);

        var savedPersons = await GetDbPersonsWithIncludes(repo, persons.Select(p=>p.Id).ToArray());

        // Assert
        Assert.Equal(persons.Count, savedPersons.Count);

        Assert.All(persons.Zip(savedPersons), pair =>
        {
            var (person, savedPerson) = pair;

            Assert.True(person.Id > 0);
            Assert.NotNull(savedPerson);
            Assert.Equal(savedPerson.Id, person.Id);
            Assert.Equal(savedPerson.Name, person.Name);
            Assert.Equal(savedPerson.Age, person.Age);
            // Assert.NotNull(savedPerson.CountryId);
            // Assert.Null(savedPerson.AddressId);
            Assert.NotNull(savedPerson.Country);
            Assert.Equal(savedPerson.Country!.Name, person.Country!.Name);
            Assert.Equal(savedPerson.Country.Density, person.Country.Density);
            Assert.Null(savedPerson.Country.Address);
            Assert.Empty(savedPerson.Country.Cities);
            // Assert.Null(savedPerson.Country.AddressId);
            Assert.Null(savedPerson.Address);
            // Assert.Null(savedPerson.IgnoredName);
            Assert.True(savedPerson.PhoneNumbers.Count == 0);
        });
    }

    [Fact]
    public async Task AddDtoRangeWithIncludesEntityIncludeAndThenInclude()
    {
        // Arrange
        var repo = _dbFixture
            .GetCommandDtoRepositoryBase<PersonCommandDtoWithCountryAndAddress, Person, int>();

        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetDtoPerson<PersonCommandDtoWithCountryAndAddress>())
            .ToList();

        // Action
        await repo.AddRangeWithIncludesAsync(persons);

        var savedPersons = await GetDbPersonsWithIncludes(repo, persons.Select(p=>p.Id).ToArray());

        // Assert
        Assert.Equal(persons.Count, savedPersons.Count);

        Assert.All(persons.Zip(savedPersons), pair =>
        {
            var (person, savedPerson) = pair;

            Assert.True(person.Id > 0);
            Assert.NotNull(savedPerson);
            Assert.Equal(savedPerson.Id, person.Id);
            Assert.Equal(savedPerson.Name, person.Name);
            Assert.Equal(savedPerson.Age, person.Age);
            // Assert.NotNull(savedPerson.CountryId);
            // Assert.Null(savedPerson.AddressId);
            Assert.NotNull(savedPerson.Country);
            Assert.NotNull(savedPerson.Country!.Address);
            // Assert.NotNull(savedPerson.Country.AddressId);
            Assert.Equal(savedPerson.Country.Name, person.Country!.Name);
            Assert.Equal(savedPerson.Country.Density, person.Country.Density);
            Assert.Equal(savedPerson.Country.Address!.City, person.Country!.Address!.City);
            // Assert.Equal(savedPerson.Country.Address.State, person.Country!.Address.State);
            Assert.Equal(savedPerson.Country.Address.Street, person.Country.Address.Street);
            // Assert.Equal(savedPerson.Country.Address.Zip, person.Country.Address.Zip);
            Assert.Empty(savedPerson.Country.Cities);
            Assert.Null(savedPerson.Address);
            // Assert.Null(savedPerson.IgnoredName);
            Assert.True(savedPerson.PhoneNumbers.Count == 0);
        });
    }

    [Fact]
    public async Task AddDtoRangeWithIncludesEntityIncludeAndThenCollectionInclude()
    {
        // Arrange
        var repo = _dbFixture
            .GetCommandDtoRepositoryBase<PersonCommandDtoWithCountriesAndCities, Person, int>();

        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetDtoPerson<PersonCommandDtoWithCountriesAndCities>())
            .ToList();

        // Action
        await repo.AddRangeWithIncludesAsync(persons);
        
        var savedPersons = await GetDbPersonsWithIncludes(repo, persons.Select(p=>p.Id).ToArray());

        // Assert
        Assert.Equal(persons.Count, savedPersons.Count);

        Assert.All(persons.Zip(savedPersons), pair =>
        {
            var (person, savedPerson) = pair;

            Assert.True(person.Id > 0);
            Assert.NotNull(savedPerson);
            Assert.Equal(savedPerson.Id, person.Id);
            Assert.Equal(savedPerson.Name, person.Name);
            Assert.Equal(savedPerson.Age, person.Age);
            // Assert.NotNull(savedPerson.CountryId);
            // Assert.Null(savedPerson.AddressId);
            Assert.NotNull(savedPerson.Country);
            Assert.Null(savedPerson.Country!.Address);
            // Assert.Null(savedPerson.Country.AddressId);
            Assert.Equal(savedPerson.Country.Name, person.Country!.Name);
            Assert.Equal(savedPerson.Country.Density, person.Country.Density);

            Assert.NotNull(savedPerson.Country.Cities);
            Assert.Equal(savedPerson.Country.Cities![0].Id,   person.Country.Cities![0].Id);
            Assert.Equal(savedPerson.Country.Cities[0].Name,  person.Country.Cities[0].Name);
            // Assert.Equal(savedPerson.Country.Cities[0].Density, person.Country.Cities[0].Density);
            Assert.Null(savedPerson.Country.Cities[0].Country);
            // Assert.Equal(savedPerson.Country.Cities[0].CountryId, person.CountryId);

            Assert.Equal(savedPerson.Country.Cities[1].Id,   person.Country.Cities[1].Id);
            Assert.Equal(savedPerson.Country.Cities[1].Name, person.Country.Cities[1].Name);
            // Assert.Equal(savedPerson.Country.Cities[1].Density, person.Country.Cities[1].Density);
            Assert.Null(savedPerson.Country.Cities[1].Country);
            // Assert.Equal(savedPerson.Country.Cities[1].CountryId, person.CountryId);

            Assert.Equal(savedPerson.Country.Cities[2].Id,   person.Country.Cities[2].Id);
            Assert.Equal(savedPerson.Country.Cities[2].Name, person.Country.Cities[2].Name);
            // Assert.Equal(savedPerson.Country.Cities[2].Density, person.Country.Cities[2].Density);
            Assert.Null(savedPerson.Country.Cities[2].Country);
            // Assert.Equal(savedPerson.Country.Cities[2].CountryId, person.CountryId);

            Assert.Null(savedPerson.Address);
            // Assert.Null(savedPerson.IgnoredName);
            Assert.True(savedPerson.PhoneNumbers.Count == 0);
        });
    }

    [Fact]
    public async Task AddDtoRangeWithIncludesCollectionInclude()
    {
        // Arrange
        var repo = _dbFixture
            .GetCommandDtoRepositoryBase<PersonCommandDtoWithPhoneNumbers, Person, int>();

        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetDtoPerson<PersonCommandDtoWithPhoneNumbers>())
            .ToList();

        // Action
        await repo.AddRangeWithIncludesAsync(persons);

        var savedPersons = await GetDbPersonsWithIncludes(repo, persons.Select(p=>p.Id).ToArray());

        // Assert
        Assert.Equal(persons.Count, savedPersons.Count);

        Assert.All(persons.Zip(savedPersons), pair =>
        {
            var (person, savedPerson) = pair;

            Assert.True(person.Id > 0);
            Assert.True(person.PhoneNumbers[0].Id > 0);
            Assert.NotNull(savedPerson);
            Assert.NotNull(savedPerson.PhoneNumbers);
            Assert.Equal(3, savedPerson.PhoneNumbers!.Count);

            Assert.Equal(savedPerson.PhoneNumbers[0].Id,        person.PhoneNumbers[0].Id);
            Assert.Equal(savedPerson.PhoneNumbers[0].PersonId,  person.Id);
            Assert.Equal(savedPerson.PhoneNumbers[0].IsDefault, person.PhoneNumbers[0].IsDefault);
            // Assert.Equal(savedPerson.PhoneNumbers[0].IsWorkPhone, person.PhoneNumbers[0].IsWorkPhone);
            Assert.Equal(savedPerson.PhoneNumbers[0].Value,     person.PhoneNumbers[0].Value);
            Assert.Null(savedPerson.PhoneNumbers[0].Person);
            Assert.Null(savedPerson.PhoneNumbers[0].Address);
            // Assert.Null(savedPerson.PhoneNumbers[0].AddressId);

            Assert.Equal(savedPerson.PhoneNumbers[1].Id,        person.PhoneNumbers[1].Id);
            Assert.Equal(savedPerson.PhoneNumbers[1].PersonId,  person.Id);
            Assert.Equal(savedPerson.PhoneNumbers[1].IsDefault, person.PhoneNumbers[1].IsDefault);
            // Assert.Equal(savedPerson.PhoneNumbers[1].IsWorkPhone, person.PhoneNumbers[1].IsWorkPhone);
            Assert.Equal(savedPerson.PhoneNumbers[1].Value,     person.PhoneNumbers[1].Value);
            Assert.Null(savedPerson.PhoneNumbers[1].Person);
            Assert.Null(savedPerson.PhoneNumbers[1].Address);
            // Assert.Null(savedPerson.PhoneNumbers[1].AddressId);

            Assert.Equal(savedPerson.PhoneNumbers[2].Id,        person.PhoneNumbers[2].Id);
            Assert.Equal(savedPerson.PhoneNumbers[2].PersonId,  person.Id);
            Assert.Equal(savedPerson.PhoneNumbers[2].IsDefault, person.PhoneNumbers[2].IsDefault);
            // Assert.Equal(savedPerson.PhoneNumbers[2].IsWorkPhone, person.PhoneNumbers[2].IsWorkPhone);
            Assert.Equal(savedPerson.PhoneNumbers[2].Value,     person.PhoneNumbers[2].Value);
            Assert.Null(savedPerson.PhoneNumbers[2].Person);
            Assert.Null(savedPerson.PhoneNumbers[2].Address);
            // Assert.Null(savedPerson.PhoneNumbers[2].AddressId);

            Assert.Equal(savedPerson.Id,   person.Id);
            Assert.Equal(savedPerson.Name, person.Name);
            Assert.Equal(savedPerson.Age,  person.Age);
            // Assert.Null(savedPerson.CountryId);
            // Assert.Null(savedPerson.AddressId);
            Assert.Null(savedPerson.Country);
            Assert.Null(savedPerson.Address);
            // Assert.Null(savedPerson.IgnoredName);
        });
    }

    [Fact]
    public async Task AddDtoRangeWithIncludesCollectionIncludeAndThenInclude()
    {
        // Arrange
        var repo = _dbFixture
            .GetCommandDtoRepositoryBase<PersonCommandDtoWithPhoneNumbersAndAddress, Person, int>();

        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetDtoPerson<PersonCommandDtoWithPhoneNumbersAndAddress>())
            .ToList();

        // Action
        await repo.AddRangeWithIncludesAsync(persons);
        
        var savedPersons = await GetDbPersonsWithIncludes(repo, persons.Select(p=>p.Id).ToArray());

        // Assert
        Assert.Equal(persons.Count, savedPersons.Count);

        Assert.All(persons.Zip(savedPersons), pair =>
        {
            var (person, savedPerson) = pair;

            Assert.True(person.Id > 0);
            Assert.True(person.PhoneNumbers[0].Id > 0);
            Assert.NotNull(savedPerson);
            Assert.NotNull(savedPerson.PhoneNumbers);
            Assert.Equal(3, savedPerson.PhoneNumbers!.Count);

            Assert.Equal(savedPerson.PhoneNumbers[0].Id,        person.PhoneNumbers[0].Id);
            Assert.Equal(savedPerson.PhoneNumbers[0].PersonId,  person.Id);
            Assert.Equal(savedPerson.PhoneNumbers[0].IsDefault, person.PhoneNumbers[0].IsDefault);
            // Assert.Equal(savedPerson.PhoneNumbers[0].IsWorkPhone, person.PhoneNumbers[0].IsWorkPhone);
            Assert.Equal(savedPerson.PhoneNumbers[0].Value,     person.PhoneNumbers[0].Value);
            Assert.Null(savedPerson.PhoneNumbers[0].Person);
            Assert.NotNull(savedPerson.PhoneNumbers[0].Address);
            Assert.Equal(savedPerson.PhoneNumbers[0].Address!.City,   person.PhoneNumbers[0].Address!.City);
            // Assert.Equal(savedPerson.PhoneNumbers[0].Address.State, person.PhoneNumbers[0].Address.State);
            Assert.Equal(savedPerson.PhoneNumbers[0].Address.Street,  person.PhoneNumbers[0].Address.Street);
            // Assert.Equal(savedPerson.PhoneNumbers[0].Address.Zip,   person.PhoneNumbers[0].Address.Zip);
            // Assert.NotNull(savedPerson.PhoneNumbers[0].AddressId);

            Assert.Equal(savedPerson.PhoneNumbers[1].Id,        person.PhoneNumbers[1].Id);
            Assert.Equal(savedPerson.PhoneNumbers[1].PersonId,  person.Id);
            Assert.Equal(savedPerson.PhoneNumbers[1].IsDefault, person.PhoneNumbers[1].IsDefault);
            // Assert.Equal(savedPerson.PhoneNumbers[1].IsWorkPhone, person.PhoneNumbers[1].IsWorkPhone);
            Assert.Equal(savedPerson.PhoneNumbers[1].Value,     person.PhoneNumbers[1].Value);
            Assert.Null(savedPerson.PhoneNumbers[1].Person);
            Assert.NotNull(savedPerson.PhoneNumbers[1].Address);
            Assert.Equal(savedPerson.PhoneNumbers[1].Address!.City,   person.PhoneNumbers[1].Address!.City);
            // Assert.Equal(savedPerson.PhoneNumbers[1].Address.State, person.PhoneNumbers[1].Address.State);
            Assert.Equal(savedPerson.PhoneNumbers[1].Address.Street,  person.PhoneNumbers[1].Address.Street);
            // Assert.Equal(savedPerson.PhoneNumbers[1].Address.Zip,   person.PhoneNumbers[1].Address.Zip);
            // Assert.NotNull(savedPerson.PhoneNumbers[1].AddressId);

            Assert.Equal(savedPerson.PhoneNumbers[2].Id,        person.PhoneNumbers[2].Id);
            Assert.Equal(savedPerson.PhoneNumbers[2].PersonId,  person.Id);
            Assert.Equal(savedPerson.PhoneNumbers[2].IsDefault, person.PhoneNumbers[2].IsDefault);
            // Assert.Equal(savedPerson.PhoneNumbers[2].IsWorkPhone, person.PhoneNumbers[2].IsWorkPhone);
            Assert.Equal(savedPerson.PhoneNumbers[2].Value,     person.PhoneNumbers[2].Value);
            Assert.Null(savedPerson.PhoneNumbers[2].Person);
            Assert.NotNull(savedPerson.PhoneNumbers[2].Address);
            Assert.Equal(savedPerson.PhoneNumbers[2].Address!.City,   person.PhoneNumbers[2].Address!.City);
            // Assert.Equal(savedPerson.PhoneNumbers[2].Address.State, person.PhoneNumbers[2].Address.State);
            Assert.Equal(savedPerson.PhoneNumbers[2].Address.Street,  person.PhoneNumbers[2].Address.Street);
            // Assert.Equal(savedPerson.PhoneNumbers[2].Address.Zip,   person.PhoneNumbers[2].Address.Zip);
            // Assert.NotNull(savedPerson.PhoneNumbers[2].AddressId);

            Assert.Equal(savedPerson.Id,   person.Id);
            Assert.Equal(savedPerson.Name, person.Name);
            Assert.Equal(savedPerson.Age,  person.Age);
            // Assert.Null(savedPerson.CountryId);
            // Assert.Null(savedPerson.AddressId);
            Assert.Null(savedPerson.Country);
            Assert.Null(savedPerson.Address);
            // Assert.Null(savedPerson.IgnoredName);
        });
    }

    [Fact]
    public async Task AddDtoRangeWithIncludesCollectionIncludeAndThenCollectionInclude()
    {
        // Arrange
        var repo = _dbFixture
            .GetCommandDtoRepositoryBase<PersonCommandDtoWithPhoneNumbersAndHistories, Person, int>();

        var persons = Enumerable.Range(0, 3)
            .Select(_ => GetDtoPerson<PersonCommandDtoWithPhoneNumbersAndHistories>())
            .ToList();

        // Action
        await repo.AddRangeWithIncludesAsync(persons);
       
        var savedPersons = await GetDbPersonsWithIncludes(repo, persons.Select(p=>p.Id).ToArray());

        // Assert
        Assert.Equal(persons.Count, savedPersons.Count);

        Assert.All(persons.Zip(savedPersons), pair =>
        {
            var (person, savedPerson) = pair;

            Assert.True(person.Id > 0);
            Assert.True(person.PhoneNumbers[0].Id > 0);
            Assert.NotNull(savedPerson);
            Assert.NotNull(savedPerson.PhoneNumbers);

            Assert.Equal(savedPerson.PhoneNumbers[0].Id,        person.PhoneNumbers[0].Id);
            Assert.Equal(savedPerson.PhoneNumbers[0].PersonId,  person.Id);
            Assert.Equal(savedPerson.PhoneNumbers[0].IsDefault, person.PhoneNumbers[0].IsDefault);
            // Assert.Equal(savedPerson.PhoneNumbers[0].IsWorkPhone, person.PhoneNumbers[0].IsWorkPhone);
            Assert.Equal(savedPerson.PhoneNumbers[0].Value,     person.PhoneNumbers[0].Value);
            Assert.Null(savedPerson.PhoneNumbers[0].Person);
            Assert.Null(savedPerson.PhoneNumbers[0].Address);
            Assert.Empty(savedPerson.PhoneNumbers[0].PhoneNumberHistories);
            Assert.Null(savedPerson.PhoneNumbers[0].AddressId);

            Assert.Equal(savedPerson.PhoneNumbers[1].Id,        person.PhoneNumbers[1].Id);
            Assert.Equal(savedPerson.PhoneNumbers[1].PersonId,  person.Id);
            Assert.Equal(savedPerson.PhoneNumbers[1].IsDefault, person.PhoneNumbers[1].IsDefault);
            // Assert.Equal(savedPerson.PhoneNumbers[1].IsWorkPhone, person.PhoneNumbers[1].IsWorkPhone);
            Assert.Equal(savedPerson.PhoneNumbers[1].Value,     person.PhoneNumbers[1].Value);
            Assert.Null(savedPerson.PhoneNumbers[1].Person);
            Assert.Null(savedPerson.PhoneNumbers[1].Address);
            Assert.Null(savedPerson.PhoneNumbers[1].AddressId);

            Assert.Equal(savedPerson.PhoneNumbers[1].PhoneNumberHistories!.Count, 2);
            Assert.NotNull(savedPerson.PhoneNumbers[1].PhoneNumberHistories[0]);
            // Assert.Equal(savedPerson.PhoneNumbers[1].PhoneNumberHistories[0].ChangedBy, person.PhoneNumbers[1].PhoneNumberHistories[0].ChangedBy);
            Assert.Equal(savedPerson.PhoneNumbers[1].PhoneNumberHistories[0].Value,
                person.PhoneNumbers[1].PhoneNumberHistories[0].Value);
            Assert.Equal(savedPerson.PhoneNumbers[1].PhoneNumberHistories[0].Reason,
                person.PhoneNumbers[1].PhoneNumberHistories[0].Reason);
            // Assert.Equal(savedPerson.PhoneNumbers[1].PhoneNumberHistories[0].PhoneNumberId, person.PhoneNumbers[1].Id);
            Assert.True(savedPerson.PhoneNumbers[1].PhoneNumberHistories[0].Id > 0);
            Assert.NotNull(savedPerson.PhoneNumbers[1].PhoneNumberHistories[1]);
            // Assert.Equal(savedPerson.PhoneNumbers[1].PhoneNumberHistories[1].ChangedBy, person.PhoneNumbers[1].PhoneNumberHistories[1].ChangedBy);
            Assert.Equal(savedPerson.PhoneNumbers[1].PhoneNumberHistories[1].Value,
                person.PhoneNumbers[1].PhoneNumberHistories[1].Value);
            Assert.Equal(savedPerson.PhoneNumbers[1].PhoneNumberHistories[1].Reason,
                person.PhoneNumbers[1].PhoneNumberHistories[1].Reason);
            // Assert.Equal(savedPerson.PhoneNumbers[1].PhoneNumberHistories[1].PhoneNumberId, person.PhoneNumbers[1].Id);
            Assert.True(savedPerson.PhoneNumbers[1].PhoneNumberHistories[1].Id > 0);

            Assert.Equal(savedPerson.PhoneNumbers[2].Id,        person.PhoneNumbers[2].Id);
            Assert.Equal(savedPerson.PhoneNumbers[2].PersonId,  person.Id);
            Assert.Equal(savedPerson.PhoneNumbers[2].IsDefault, person.PhoneNumbers[2].IsDefault);
            // Assert.Equal(savedPerson.PhoneNumbers[2].IsWorkPhone, person.PhoneNumbers[2].IsWorkPhone);
            Assert.Equal(savedPerson.PhoneNumbers[2].Value,     person.PhoneNumbers[2].Value);
            Assert.Null(savedPerson.PhoneNumbers[2].Person);
            Assert.Null(savedPerson.PhoneNumbers[2].Address);
            // Assert.Null(savedPerson.PhoneNumbers[2].AddressId);
            Assert.NotNull(savedPerson.PhoneNumbers[2].PhoneNumberHistories);
            Assert.Equal(savedPerson.PhoneNumbers[2].PhoneNumberHistories!.Count, 1);
            Assert.NotNull(savedPerson.PhoneNumbers[2].PhoneNumberHistories[0]);
            // Assert.Equal(savedPerson.PhoneNumbers[2].PhoneNumberHistories[0].ChangedBy, person.PhoneNumbers[2].PhoneNumberHistories[0].ChangedBy);
            Assert.Equal(savedPerson.PhoneNumbers[2].PhoneNumberHistories[0].Value,
                person.PhoneNumbers[2].PhoneNumberHistories[0].Value);
            Assert.Equal(savedPerson.PhoneNumbers[2].PhoneNumberHistories[0].Reason,
                person.PhoneNumbers[2].PhoneNumberHistories[0].Reason);
            // Assert.Equal(savedPerson.PhoneNumbers[2].PhoneNumberHistories[0].PhoneNumberId, person.PhoneNumbers[2].Id);
            Assert.True(savedPerson.PhoneNumbers[2].PhoneNumberHistories[0].Id > 0);

            Assert.Equal(savedPerson.Id,   person.Id);
            Assert.Equal(savedPerson.Name, person.Name);
            Assert.Equal(savedPerson.Age,  person.Age);
            // Assert.Null(savedPerson.CountryId);
            // Assert.Null(savedPerson.AddressId);
            Assert.Null(savedPerson.Country);
            Assert.Null(savedPerson.Address);
            // Assert.Null(savedPerson.IgnoredName);
        });
    }

    #endregion
    
    #region Helpers

    private async Task<List<TDto?>> GetDbPersonsWithIncludes<TDto>(
        IQueryDtoRepository<TDto, Person, int> repo,
        int[] ids)
        where TDto : DvlCommandDtoBaseIncludable<Person>
    {
        return await repo.GetByIdsAsync(ids, true);
    }

   private TDto GetDtoPerson<TDto>()
        where TDto : PersonCommandDtoIncludable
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

        var person = _fixture.Build<TDto>()
            .With(p => p.PhoneNumbers, phoneNumbers)
            .With(p => p.Country, country)
            .Without(p => p.Id)
            .Without(p  => p.PersonDetailId)
            .Without(p => p.CountryId)
            .Without(p => p.AddressId)
            .Create();

        return person;
    }

    #endregion
}