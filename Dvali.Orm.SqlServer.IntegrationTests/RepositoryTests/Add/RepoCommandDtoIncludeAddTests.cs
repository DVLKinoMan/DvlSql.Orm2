namespace Dvali.Orm.SqlServer.IntegrationTests.RepositoryTests.Add;

[Collection("DbCollection"), Trait("Category", "Database")]
public class RepoCommandDtoIncludeAddTests(DbFixture dbFixture)
{
    private readonly DbFixture _dbFixture = dbFixture;
    private readonly Fixture _fixture = new CustomAutoFixture();

    #region AddDtoWithIncludesFunc

    [Fact]
    public async Task AddDtoNotThrowsException()
    {
        // Arrange
        var repo = _dbFixture.GetCommandDtoRepositoryBase<PersonCommandDtoWithPhoneNumbersAndHistories, Person>();

        var person = GetDtoPerson<PersonCommandDtoWithPhoneNumbersAndHistories>();

        // Action
        await repo.AddAsync(person);

        // Assert
        Assert.True(person.Id > 0);
    }

    [Fact]
    public async Task AddDtoWithoutIncludes()
    {
        // Arrange
        var repo = _dbFixture
            .GetCommandDtoRepositoryBase<PersonCommandDtoWithPhoneNumbersAndHistories, Person, int>();

        var person = GetDtoPerson<PersonCommandDtoWithPhoneNumbersAndHistories>();

        // Action
        await repo.AddAsync(person);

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

    [Fact]
    public async Task AddDtoWithEntityInclude()
    {
        // Arrange
        var repo = _dbFixture
            .GetCommandDtoRepositoryBase<PersonCommandDtoWithPhoneNumbersAndHistories, Person, int>();

        var person = GetDtoPerson<PersonCommandDtoWithPhoneNumbersAndHistories>();

        // Action
        await repo.AddAsync(person, p => p.Include(p => p.Country));

        var savedPerson = await GetDbPersonWithIncludes(repo, person.Id);

        // Assert
        Assert.True(person.Id > 0);
        Assert.NotNull(savedPerson);
        Assert.Equal(savedPerson.Id, person.Id);
        Assert.Equal(savedPerson.Name, person.Name);
        Assert.Equal(savedPerson.Age, person.Age);
        // Assert.NotNull(savedPerson.CountryId);
        // Assert.Null(savedPerson.AddressId);
        Assert.NotNull(savedPerson.Country);
        Assert.Equal(savedPerson.Country.Name, person.Country!.Name);
        Assert.Equal(savedPerson.Country.Density, person.Country.Density);
        Assert.Null(savedPerson.Country.Address);
        Assert.Empty(savedPerson.Country.Cities);
        // Assert.Null(savedPerson.Country.AddressId);
        Assert.Null(savedPerson.Address);
        // Assert.Null(savedPerson.IgnoredName);
        Assert.True(savedPerson.PhoneNumbers.Count == 0);
    }

    [Fact]
    public async Task AddDtoWithEntityIncludeAndThenInclude()
    {
        // Arrange
        var repo = _dbFixture
            .GetCommandDtoRepositoryBase<PersonCommandDtoWithPhoneNumbersAndHistories, Person, int>();

        var person = GetDtoPerson<PersonCommandDtoWithPhoneNumbersAndHistories>();

        // Action
        await repo.AddAsync(person, s => s.Include(p => p.Country).ThenInclude(c => c.Address));

        var savedPerson = await GetDbPersonWithIncludes(repo, person.Id);

        // Assert
        Assert.True(person.Id > 0);
        Assert.NotNull(savedPerson);
        Assert.Equal(savedPerson.Id, person.Id);
        Assert.Equal(savedPerson.Name, person.Name);
        Assert.Equal(savedPerson.Age, person.Age);
        // Assert.NotNull(savedPerson.CountryId);
        // Assert.Null(savedPerson.AddressId);
        Assert.NotNull(savedPerson.Country);
        Assert.NotNull(savedPerson.Country.Address);
        // Assert.NotNull(savedPerson.Country.AddressId);
        Assert.Equal(savedPerson.Country.Name, person.Country!.Name);
        Assert.Equal(savedPerson.Country.Density, person.Country.Density);
        Assert.Equal(savedPerson.Country.Address.City, person.Country!.Address.City);
        // Assert.Equal(savedPerson.Country.Address.State, person.Country!.Address.State);
        Assert.Equal(savedPerson.Country.Address.Street, person.Country!.Address.Street);
        // Assert.Equal(savedPerson.Country.Address.Zip, person.Country!.Address.Zip);
        Assert.Empty(savedPerson.Country.Cities);
        Assert.Null(savedPerson.Address);
        // Assert.Null(savedPerson.IgnoredName);
        Assert.True(savedPerson.PhoneNumbers.Count == 0);
    }

    [Fact]
    public async Task AddDtoWithEntityIncludeAndThenCollectionInclude()
    {
        // Arrange
        var repo = _dbFixture
            .GetCommandDtoRepositoryBase<PersonCommandDtoWithPhoneNumbersAndHistories, Person, int>();

        var person = GetDtoPerson<PersonCommandDtoWithPhoneNumbersAndHistories>();

        // Action
        await repo.AddAsync(person, s => s.Include(p => p.Country).ThenInclude(c => c.Cities));

        var savedPerson = await GetDbPersonWithIncludes(repo, person.Id);

        // Assert
        Assert.True(person.Id > 0);
        Assert.NotNull(savedPerson);
        Assert.Equal(savedPerson.Id, person.Id);
        Assert.Equal(savedPerson.Name, person.Name);
        Assert.Equal(savedPerson.Age, person.Age);
        // Assert.NotNull(savedPerson.CountryId);
        // Assert.Null(savedPerson.AddressId);
        Assert.NotNull(savedPerson.Country);
        Assert.Null(savedPerson.Country.Address);
        // Assert.Null(savedPerson.Country.AddressId);
        Assert.Equal(savedPerson.Country.Name, person.Country!.Name);
        Assert.Equal(savedPerson.Country.Density, person.Country.Density);

        Assert.NotNull(savedPerson.Country.Cities);
        Assert.Equal(savedPerson.Country.Cities[0].Id, person.Country.Cities[0].Id);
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
    }

    [Fact]
    public async Task AddDtoWithCollectionInclude()
    {
        // Arrange
        var repo = _dbFixture
            .GetCommandDtoRepositoryBase<PersonCommandDtoWithPhoneNumbersAndHistories, Person, int>();

        var person = GetDtoPerson<PersonCommandDtoWithPhoneNumbersAndHistories>();

        // Action
        await repo.AddAsync(person, s => s.Include(p => p.PhoneNumbers));

        var savedPerson = await GetDbPersonWithIncludes(repo, person.Id);

        // Assert
        Assert.True(person.Id > 0);
        Assert.True(person.PhoneNumbers[0].Id > 0);
        Assert.NotNull(savedPerson);
        Assert.NotNull(savedPerson.PhoneNumbers);
        Assert.Equal(3, savedPerson.PhoneNumbers.Count);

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
    }

    [Fact]
    public async Task AddDtoWithCollectionIncludeAndThenInclude()
    {
        // Arrange
        var repo = _dbFixture
            .GetCommandDtoRepositoryBase<PersonCommandDtoWithPhoneNumbersAndHistories, Person, int>();

        var person = GetDtoPerson<PersonCommandDtoWithPhoneNumbersAndHistories>();

        // Action
        await repo.AddAsync(person, s => s.Include(p => p.PhoneNumbers).ThenInclude(p => p.Address));

        var savedPerson = await GetDbPersonWithIncludes(repo, person.Id);

        // Assert
        Assert.True(person.Id > 0);
        Assert.True(person.PhoneNumbers[0].Id > 0);
        Assert.NotNull(savedPerson);
        Assert.NotNull(savedPerson.PhoneNumbers);
        Assert.Equal(3, savedPerson.PhoneNumbers.Count);

        Assert.Equal(savedPerson.PhoneNumbers[0].Id, person.PhoneNumbers[0].Id);
        Assert.Equal(savedPerson.PhoneNumbers[0].PersonId, person.Id);
        Assert.Equal(savedPerson.PhoneNumbers[0].IsDefault, person.PhoneNumbers[0].IsDefault);
        // Assert.Equal(savedPerson.PhoneNumbers[0].IsWorkPhone, person.PhoneNumbers[0].IsWorkPhone);
        Assert.Equal(savedPerson.PhoneNumbers[0].Value, person.PhoneNumbers[0].Value);
        Assert.Null(savedPerson.PhoneNumbers[0].Person);
        Assert.NotNull(savedPerson.PhoneNumbers[0].Address);
        Assert.Equal(savedPerson.PhoneNumbers[0].Address.City, person.PhoneNumbers[0].Address.City);
        // Assert.Equal(savedPerson.PhoneNumbers[0].Address.State, person.PhoneNumbers[0].Address.State);
        Assert.Equal(savedPerson.PhoneNumbers[0].Address.Street, person.PhoneNumbers[0].Address.Street);
        // Assert.Equal(savedPerson.PhoneNumbers[0].Address.Zip, person.PhoneNumbers[0].Address.Zip);
        // Assert.NotNull(savedPerson.PhoneNumbers[0].AddressId);

        Assert.Equal(savedPerson.PhoneNumbers[1].Id, person.PhoneNumbers[1].Id);
        Assert.Equal(savedPerson.PhoneNumbers[1].PersonId, person.Id);
        Assert.Equal(savedPerson.PhoneNumbers[1].IsDefault, person.PhoneNumbers[1].IsDefault);
        // Assert.Equal(savedPerson.PhoneNumbers[1].IsWorkPhone, person.PhoneNumbers[1].IsWorkPhone);
        Assert.Equal(savedPerson.PhoneNumbers[1].Value, person.PhoneNumbers[1].Value);
        Assert.Null(savedPerson.PhoneNumbers[1].Person);
        Assert.NotNull(savedPerson.PhoneNumbers[1].Address);
        Assert.Equal(savedPerson.PhoneNumbers[1].Address.City, person.PhoneNumbers[1].Address.City);
        // Assert.Equal(savedPerson.PhoneNumbers[1].Address.State, person.PhoneNumbers[1].Address.State);
        Assert.Equal(savedPerson.PhoneNumbers[1].Address.Street, person.PhoneNumbers[1].Address.Street);
        // Assert.Equal(savedPerson.PhoneNumbers[1].Address.Zip, person.PhoneNumbers[1].Address.Zip);
        // Assert.NotNull(savedPerson.PhoneNumbers[1].AddressId);

        Assert.Equal(savedPerson.PhoneNumbers[2].Id, person.PhoneNumbers[2].Id);
        Assert.Equal(savedPerson.PhoneNumbers[2].PersonId, person.Id);
        Assert.Equal(savedPerson.PhoneNumbers[2].IsDefault, person.PhoneNumbers[2].IsDefault);
        // Assert.Equal(savedPerson.PhoneNumbers[2].IsWorkPhone, person.PhoneNumbers[2].IsWorkPhone);
        Assert.Equal(savedPerson.PhoneNumbers[2].Value, person.PhoneNumbers[2].Value);
        Assert.Null(savedPerson.PhoneNumbers[2].Person);
        Assert.NotNull(savedPerson.PhoneNumbers[2].Address);
        Assert.Equal(savedPerson.PhoneNumbers[2].Address.City, person.PhoneNumbers[2].Address.City);
        // Assert.Equal(savedPerson.PhoneNumbers[2].Address.State, person.PhoneNumbers[2].Address.State);
        Assert.Equal(savedPerson.PhoneNumbers[2].Address.Street, person.PhoneNumbers[2].Address.Street);
        // Assert.Equal(savedPerson.PhoneNumbers[2].Address.Zip, person.PhoneNumbers[2].Address.Zip);
        // Assert.NotNull(savedPerson.PhoneNumbers[2].AddressId);

        Assert.Equal(savedPerson.Id, person.Id);
        Assert.Equal(savedPerson.Name, person.Name);
        Assert.Equal(savedPerson.Age, person.Age);
        // Assert.Null(savedPerson.CountryId);
        // Assert.Null(savedPerson.AddressId);
        Assert.Null(savedPerson.Country);
        Assert.Null(savedPerson.Address);
        // Assert.Null(savedPerson.IgnoredName);
    }

    [Fact]
    public async Task AddDtoWithCollectionIncludeAndThenCollectionInclude()
    {
        // Arrange
        var repo = _dbFixture
            .GetCommandDtoRepositoryBase<PersonCommandDtoWithPhoneNumbersAndHistories, Person, int>();

        var person = GetDtoPerson<PersonCommandDtoWithPhoneNumbersAndHistories>();

        // Action
        await repo.AddAsync(person, s => s.Include(p => p.PhoneNumbers).ThenInclude(p => p.PhoneNumberHistories));

        var savedPerson = await GetDbPersonWithIncludes(repo, person.Id);

        // Assert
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

        Assert.Equal(savedPerson.PhoneNumbers[1].PhoneNumberHistories.Count, 2);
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
        Assert.Equal(savedPerson.PhoneNumbers[2].PhoneNumberHistories.Count, 1);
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
    }

    private async Task<PersonCommandDtoWithPhoneNumbersAndHistories> GetDbPersonWithIncludes(
        IQueryDtoRepository<PersonCommandDtoWithPhoneNumbersAndHistories, Person, int> repo, int id)
    {
        return await repo.GetByIdAsync(id, p => p
            .Include(p => p.Country).ThenInclude(c => c.Address)
            .Include(p => p.Country).ThenInclude(c => c.Cities)
            .Include(p => p.Address)
            .Include(p => p.PhoneNumbers).ThenInclude(p => p.Address)
            .Include(p => p.PhoneNumbers).ThenInclude(p => p.PhoneNumberHistories));
    }

    #endregion

    #region AddDtoWithIncludes

    [Fact]
    public async Task AddDtoWithIncludesEntityInclude()
    {
        // Arrange
        var repo = _dbFixture
            .GetCommandDtoRepositoryBase<PersonCommandDtoWithCountry, Person, int>();

        var person = GetDtoPerson<PersonCommandDtoWithCountry>();

        // Action
        await repo.AddWithIncludesAsync(person);

        var savedPerson = await GetDbPersonWithIncludes(repo, person.Id);

        // Assert
        Assert.True(person.Id > 0);
        Assert.NotNull(savedPerson);
        Assert.Equal(savedPerson.Id, person.Id);
        Assert.Equal(savedPerson.Name, person.Name);
        Assert.Equal(savedPerson.Age, person.Age);
        // Assert.NotNull(savedPerson.CountryId);
        // Assert.Null(savedPerson.AddressId);
        Assert.NotNull(savedPerson.Country);
        Assert.Equal(savedPerson.Country.Name, person.Country!.Name);
        Assert.Equal(savedPerson.Country.Density, person.Country.Density);
        Assert.Null(savedPerson.Country.Address);
        Assert.Empty(savedPerson.Country.Cities);
        // Assert.Null(savedPerson.Country.AddressId);
        Assert.Null(savedPerson.Address);
        // Assert.Null(savedPerson.IgnoredName);
        Assert.True(savedPerson.PhoneNumbers.Count == 0);
    }

    [Fact]
    public async Task AddDtoWithIncludesEntityIncludeAndThenInclude()
    {
        // Arrange
        var repo = _dbFixture
            .GetCommandDtoRepositoryBase<PersonCommandDtoWithCountryAndAddress, Person, int>();

        var person = GetDtoPerson<PersonCommandDtoWithCountryAndAddress>();

        // Action
        await repo.AddWithIncludesAsync(person);

        var savedPerson = await GetDbPersonWithIncludes(repo, person.Id);

        // Assert
        Assert.True(person.Id > 0);
        Assert.NotNull(savedPerson);
        Assert.Equal(savedPerson.Id, person.Id);
        Assert.Equal(savedPerson.Name, person.Name);
        Assert.Equal(savedPerson.Age, person.Age);
        // Assert.NotNull(savedPerson.CountryId);
        // Assert.Null(savedPerson.AddressId);
        Assert.NotNull(savedPerson.Country);
        Assert.NotNull(savedPerson.Country.Address);
        // Assert.NotNull(savedPerson.Country.AddressId);
        Assert.Equal(savedPerson.Country.Name, person.Country!.Name);
        Assert.Equal(savedPerson.Country.Density, person.Country.Density);
        Assert.Equal(savedPerson.Country.Address.City, person.Country!.Address.City);
        // Assert.Equal(savedPerson.Country.Address.State, person.Country!.Address.State);
        Assert.Equal(savedPerson.Country.Address.Street, person.Country!.Address.Street);
        // Assert.Equal(savedPerson.Country.Address.Zip, person.Country!.Address.Zip);
        Assert.Empty(savedPerson.Country.Cities);
        Assert.Null(savedPerson.Address);
        // Assert.Null(savedPerson.IgnoredName);
        Assert.True(savedPerson.PhoneNumbers.Count == 0);
    }

    [Fact]
    public async Task AddDtoWithIncludesEntityIncludeAndThenCollectionInclude()
    {
        // Arrange
        var repo = _dbFixture
            .GetCommandDtoRepositoryBase<PersonCommandDtoWithCountriesAndCities, Person, int>();

        var person = GetDtoPerson<PersonCommandDtoWithCountriesAndCities>();

        // Action
        await repo.AddWithIncludesAsync(person);

        var savedPerson = await GetDbPersonWithIncludes(repo, person.Id);

        // Assert
        Assert.True(person.Id > 0);
        Assert.NotNull(savedPerson);
        Assert.Equal(savedPerson.Id, person.Id);
        Assert.Equal(savedPerson.Name, person.Name);
        Assert.Equal(savedPerson.Age, person.Age);
        // Assert.NotNull(savedPerson.CountryId);
        // Assert.Null(savedPerson.AddressId);
        Assert.NotNull(savedPerson.Country);
        Assert.Null(savedPerson.Country.Address);
        // Assert.Null(savedPerson.Country.AddressId);
        Assert.Equal(savedPerson.Country.Name, person.Country!.Name);
        Assert.Equal(savedPerson.Country.Density, person.Country.Density);

        Assert.NotNull(savedPerson.Country.Cities);
        Assert.Equal(savedPerson.Country.Cities[0].Id, person.Country.Cities[0].Id);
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
    }

    [Fact]
    public async Task AddDtoWithIncludesCollectionInclude()
    {
        // Arrange
        var repo = _dbFixture
            .GetCommandDtoRepositoryBase<PersonCommandDtoWithPhoneNumbers, Person, int>();

        var person = GetDtoPerson<PersonCommandDtoWithPhoneNumbers>();

        // Action
        await repo.AddWithIncludesAsync(person);

        var savedPerson = await GetDbPersonWithIncludes(repo, person.Id);

        // Assert
        Assert.True(person.Id > 0);
        Assert.True(person.PhoneNumbers[0].Id > 0);
        Assert.NotNull(savedPerson);
        Assert.NotNull(savedPerson.PhoneNumbers);
        Assert.Equal(3, savedPerson.PhoneNumbers.Count);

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
    }

    [Fact]
    public async Task AddDtoWithIncludesCollectionIncludeAndThenInclude()
    {
        // Arrange
        var repo = _dbFixture
            .GetCommandDtoRepositoryBase<PersonCommandDtoWithPhoneNumbersAndAddress, Person, int>();

        var person = GetDtoPerson<PersonCommandDtoWithPhoneNumbersAndAddress>();

        // Action
        await repo.AddWithIncludesAsync(person);

        var savedPerson = await GetDbPersonWithIncludes(repo, person.Id);

        // Assert
        Assert.True(person.Id > 0);
        Assert.True(person.PhoneNumbers[0].Id > 0);
        Assert.NotNull(savedPerson);
        Assert.NotNull(savedPerson.PhoneNumbers);
        Assert.Equal(3, savedPerson.PhoneNumbers.Count);

        Assert.Equal(savedPerson.PhoneNumbers[0].Id, person.PhoneNumbers[0].Id);
        Assert.Equal(savedPerson.PhoneNumbers[0].PersonId, person.Id);
        Assert.Equal(savedPerson.PhoneNumbers[0].IsDefault, person.PhoneNumbers[0].IsDefault);
        // Assert.Equal(savedPerson.PhoneNumbers[0].IsWorkPhone, person.PhoneNumbers[0].IsWorkPhone);
        Assert.Equal(savedPerson.PhoneNumbers[0].Value, person.PhoneNumbers[0].Value);
        Assert.Null(savedPerson.PhoneNumbers[0].Person);
        Assert.NotNull(savedPerson.PhoneNumbers[0].Address);
        Assert.Equal(savedPerson.PhoneNumbers[0].Address.City, person.PhoneNumbers[0].Address.City);
        // Assert.Equal(savedPerson.PhoneNumbers[0].Address.State, person.PhoneNumbers[0].Address.State);
        Assert.Equal(savedPerson.PhoneNumbers[0].Address.Street, person.PhoneNumbers[0].Address.Street);
        // Assert.Equal(savedPerson.PhoneNumbers[0].Address.Zip, person.PhoneNumbers[0].Address.Zip);
        // Assert.NotNull(savedPerson.PhoneNumbers[0].AddressId);

        Assert.Equal(savedPerson.PhoneNumbers[1].Id, person.PhoneNumbers[1].Id);
        Assert.Equal(savedPerson.PhoneNumbers[1].PersonId, person.Id);
        Assert.Equal(savedPerson.PhoneNumbers[1].IsDefault, person.PhoneNumbers[1].IsDefault);
        // Assert.Equal(savedPerson.PhoneNumbers[1].IsWorkPhone, person.PhoneNumbers[1].IsWorkPhone);
        Assert.Equal(savedPerson.PhoneNumbers[1].Value, person.PhoneNumbers[1].Value);
        Assert.Null(savedPerson.PhoneNumbers[1].Person);
        Assert.NotNull(savedPerson.PhoneNumbers[1].Address);
        Assert.Equal(savedPerson.PhoneNumbers[1].Address.City, person.PhoneNumbers[1].Address.City);
        // Assert.Equal(savedPerson.PhoneNumbers[1].Address.State, person.PhoneNumbers[1].Address.State);
        Assert.Equal(savedPerson.PhoneNumbers[1].Address.Street, person.PhoneNumbers[1].Address.Street);
        // Assert.Equal(savedPerson.PhoneNumbers[1].Address.Zip, person.PhoneNumbers[1].Address.Zip);
        // Assert.NotNull(savedPerson.PhoneNumbers[1].AddressId);

        Assert.Equal(savedPerson.PhoneNumbers[2].Id, person.PhoneNumbers[2].Id);
        Assert.Equal(savedPerson.PhoneNumbers[2].PersonId, person.Id);
        Assert.Equal(savedPerson.PhoneNumbers[2].IsDefault, person.PhoneNumbers[2].IsDefault);
        // Assert.Equal(savedPerson.PhoneNumbers[2].IsWorkPhone, person.PhoneNumbers[2].IsWorkPhone);
        Assert.Equal(savedPerson.PhoneNumbers[2].Value, person.PhoneNumbers[2].Value);
        Assert.Null(savedPerson.PhoneNumbers[2].Person);
        Assert.NotNull(savedPerson.PhoneNumbers[2].Address);
        Assert.Equal(savedPerson.PhoneNumbers[2].Address.City, person.PhoneNumbers[2].Address.City);
        // Assert.Equal(savedPerson.PhoneNumbers[2].Address.State, person.PhoneNumbers[2].Address.State);
        Assert.Equal(savedPerson.PhoneNumbers[2].Address.Street, person.PhoneNumbers[2].Address.Street);
        // Assert.Equal(savedPerson.PhoneNumbers[2].Address.Zip, person.PhoneNumbers[2].Address.Zip);
        // Assert.NotNull(savedPerson.PhoneNumbers[2].AddressId);

        Assert.Equal(savedPerson.Id, person.Id);
        Assert.Equal(savedPerson.Name, person.Name);
        Assert.Equal(savedPerson.Age, person.Age);
        // Assert.Null(savedPerson.CountryId);
        // Assert.Null(savedPerson.AddressId);
        Assert.Null(savedPerson.Country);
        Assert.Null(savedPerson.Address);
        // Assert.Null(savedPerson.IgnoredName);
    }

    [Fact]
    public async Task AddDtoWithIncludesCollectionIncludeAndThenCollectionInclude()
    {
        // Arrange
        var repo = _dbFixture
            .GetCommandDtoRepositoryBase<PersonCommandDtoWithPhoneNumbersAndHistories, Person, int>();

        var person = GetDtoPerson<PersonCommandDtoWithPhoneNumbersAndHistories>();

        // Action
        await repo.AddWithIncludesAsync(person);

        var savedPerson = await GetDbPersonWithIncludes(repo, person.Id);

        // Assert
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

        Assert.Equal(savedPerson.PhoneNumbers[1].PhoneNumberHistories.Count, 2);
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
        Assert.Equal(savedPerson.PhoneNumbers[2].PhoneNumberHistories.Count, 1);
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
    }

    private async Task<TDto> GetDbPersonWithIncludes<TDto>(
        IQueryDtoRepository<TDto, Person, int> repo, int id)
        where TDto : DvlCommandDtoBaseIncludable<Person>
    {
        return await repo.GetByIdAsync(id, true);
    }

    #endregion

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
}