namespace Dvali.Orm.SqlServer.IntegrationTests.AddTests;

[Collection("DbCollection"), Trait("Category", "Database")]
public class AddRangeTests(DbFixture dbFixture)
{
    private readonly DbFixture _dbFixture = dbFixture;
    private readonly Fixture _fixture = new CustomAutoFixture();

    [Fact]
    public async Task AddRangeWithoutIncludes()
    {
        // Arrange
        var context = _dbFixture.CreateContext();

        var persons = GetPersons();

        // Action
        await context.Persons.AddRange(persons).ExecuteAsync();

        var savedPersons = await GetDbPersonsWithIncludes(context, persons.Select(p => p.Id).ToArray());

        // Assert
        Assert.All(persons.Zip(savedPersons), pair =>
        {
            var (person, savedPerson) = pair;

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
            Assert.Empty(savedPerson.PhoneNumbers);
        });
    }

    [Fact]
    public async Task AddRangeWithEntityInclude()
    {
        // Arrange
        var context = _dbFixture.CreateContext();

        var persons = GetPersons();

        // Action
        await context.Persons.AddRange(persons)
            .Include(p => p.Country)
            .ExecuteAsync();

        var savedPersons = await GetDbPersonsWithIncludes(context, persons.Select(p => p.Id).ToArray());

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

            Assert.NotNull(savedPerson.CountryId);
            Assert.Null(savedPerson.AddressId);

            Assert.NotNull(savedPerson.Country);
            Assert.Equal(savedPerson.Country!.Name, person.Country!.Name);
            Assert.Equal(savedPerson.Country.Density, person.Country.Density);

            Assert.Null(savedPerson.Country.Address);
            Assert.Empty(savedPerson.Country.Cities);
            Assert.Null(savedPerson.Country.AddressId);

            Assert.Null(savedPerson.Address);
            Assert.Null(savedPerson.IgnoredName);
            Assert.Empty(savedPerson.PhoneNumbers);
        });
    }

    [Fact]
    public async Task AddRangeWithEntityIncludeAndThenInclude()
    {
        // Arrange
        var context = _dbFixture.CreateContext();

        var persons = GetPersons();

        // Action
        await context.Persons.AddRange(persons)
            .Include(p => p.Country).ThenInclude(c => c.Address)
            .ExecuteAsync();

        var savedPersons = await GetDbPersonsWithIncludes(context, persons.Select(p => p.Id).ToArray());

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

            Assert.NotNull(savedPerson.CountryId);
            Assert.Null(savedPerson.AddressId);

            Assert.NotNull(savedPerson.Country);
            Assert.NotNull(savedPerson.Country!.Address);
            Assert.NotNull(savedPerson.Country.AddressId);

            Assert.Equal(savedPerson.Country.Name, person.Country!.Name);
            Assert.Equal(savedPerson.Country.Density, person.Country.Density);

            Assert.Equal(savedPerson.Country.Address!.City, person.Country.Address!.City);
            Assert.Equal(savedPerson.Country.Address.State, person.Country.Address.State);
            Assert.Equal(savedPerson.Country.Address.Street, person.Country.Address.Street);
            Assert.Equal(savedPerson.Country.Address.Zip, person.Country.Address.Zip);

            Assert.Empty(savedPerson.Country.Cities);
            Assert.Null(savedPerson.Address);
            Assert.Null(savedPerson.IgnoredName);
            Assert.Empty(savedPerson.PhoneNumbers);
        });
    }

    [Fact]
    public async Task AddRangeWithEntityIncludeAndThenCollectionInclude()
    {
        // Arrange
        var context = _dbFixture.CreateContext();

        var persons = GetPersons();

        // Action
        await context.Persons.AddRange(persons)
            .Include(p => p.Country).ThenInclude(c => c.Cities)
            .ExecuteAsync();

        var savedPersons = await GetDbPersonsWithIncludes(context, persons.Select(p => p.Id).ToArray());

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

            Assert.NotNull(savedPerson.CountryId);
            Assert.Null(savedPerson.AddressId);

            Assert.NotNull(savedPerson.Country);
            Assert.Equal(savedPerson.Country!.Name, person.Country!.Name);
            Assert.Equal(savedPerson.Country.Density, person.Country.Density);

            Assert.Null(savedPerson.Country.Address);
            Assert.Null(savedPerson.Country.AddressId);

            Assert.NotNull(savedPerson.Country.Cities);
            Assert.Equal(3, savedPerson.Country.Cities!.Count);

            // city[0]
            Assert.Equal(savedPerson.Country.Cities[0].Id, person.Country.Cities![0].Id);
            Assert.Equal(savedPerson.Country.Cities[0].Name, person.Country.Cities[0].Name);
            Assert.Equal(savedPerson.Country.Cities[0].Density, person.Country.Cities[0].Density);
            Assert.Null(savedPerson.Country.Cities[0].Country);
            Assert.Equal(savedPerson.Country.Cities[0].CountryId, person.CountryId);

            // city[1]
            Assert.Equal(savedPerson.Country.Cities[1].Id, person.Country.Cities[1].Id);
            Assert.Equal(savedPerson.Country.Cities[1].Name, person.Country.Cities[1].Name);
            Assert.Equal(savedPerson.Country.Cities[1].Density, person.Country.Cities[1].Density);
            Assert.Null(savedPerson.Country.Cities[1].Country);
            Assert.Equal(savedPerson.Country.Cities[1].CountryId, person.CountryId);

            // city[2]
            Assert.Equal(savedPerson.Country.Cities[2].Id, person.Country.Cities[2].Id);
            Assert.Equal(savedPerson.Country.Cities[2].Name, person.Country.Cities[2].Name);
            Assert.Equal(savedPerson.Country.Cities[2].Density, person.Country.Cities[2].Density);
            Assert.Null(savedPerson.Country.Cities[2].Country);
            Assert.Equal(savedPerson.Country.Cities[2].CountryId, person.CountryId);

            Assert.Null(savedPerson.Address);
            Assert.Null(savedPerson.IgnoredName);
            Assert.Empty(savedPerson.PhoneNumbers);
        });
    }

    [Fact]
    public async Task AddRangeWithCollectionInclude()
    {
        // Arrange
        var context = _dbFixture.CreateContext();

        var persons = GetPersons();

        // Action
        await context.Persons.AddRange(persons)
            .Include(p => p.PhoneNumbers)
            .ExecuteAsync();

        var savedPersons = await GetDbPersonsWithIncludes(context, persons.Select(p => p.Id).ToArray());

        // Assert
        Assert.Equal(persons.Count, savedPersons.Count);

        Assert.All(persons.Zip(savedPersons), pair =>
        {
            var (person, savedPerson) = pair;

            Assert.True(person.Id > 0);
            Assert.NotNull(person.PhoneNumbers);
            Assert.NotEmpty(person.PhoneNumbers!);

            Assert.NotNull(savedPerson);
            Assert.NotNull(savedPerson.PhoneNumbers);

            var personPhones = person.PhoneNumbers!;
            var savedPhones = savedPerson.PhoneNumbers!;

            // same number of phones
            Assert.Equal(personPhones.Count, savedPhones.Count);

            // Check each phone
            for (var i = 0; i < personPhones.Count; i++)
            {
                var personPhone = personPhones[i];
                var savedPhone = savedPhones[i];

                Assert.True(personPhone.Id > 0);

                Assert.Equal(personPhone.Id, savedPhone.Id);
                Assert.Equal(person.Id, savedPhone.PersonId);
                Assert.Equal(personPhone.IsDefault, savedPhone.IsDefault);
                Assert.Equal(personPhone.IsWorkPhone, savedPhone.IsWorkPhone);
                Assert.Equal(personPhone.Value, savedPhone.Value);

                Assert.Null(savedPhone.Person);
                Assert.Null(savedPhone.Address);
                Assert.Null(savedPhone.AddressId);
            }

            // Person-level props
            Assert.Equal(person.Id, savedPerson.Id);
            Assert.Equal(person.Name, savedPerson.Name);
            Assert.Equal(person.Age, savedPerson.Age);

            // This test only included PhoneNumbers, so Country/Address should NOT be persisted
            Assert.Null(savedPerson.CountryId);
            Assert.Null(savedPerson.AddressId);
            Assert.Null(savedPerson.Country);
            Assert.Null(savedPerson.Address);
            Assert.Null(savedPerson.IgnoredName);

            // extra sanity check on first phone
            Assert.Null(savedPerson.PhoneNumbers[0].Person);
        });
    }

    [Fact]
    public async Task AddRangeWithCollectionIncludeAndThenInclude()
    {
        // Arrange
        var context = _dbFixture.CreateContext();

        var persons = GetPersons();

        // Action
        await context.Persons.AddRange(persons)
            .Include(p => p.PhoneNumbers).ThenInclude(p => p.Address)
            .ExecuteAsync();

        var savedPersons = await GetDbPersonsWithIncludes(context, persons.Select(p => p.Id).ToArray());

        // Assert
        Assert.Equal(persons.Count, savedPersons.Count);

        Assert.All(persons.Zip(savedPersons), pair =>
        {
            var (person, savedPerson) = pair;

            Assert.True(person.Id > 0);
            Assert.NotNull(person.PhoneNumbers);
            Assert.NotEmpty(person.PhoneNumbers!);

            Assert.NotNull(savedPerson);
            Assert.NotNull(savedPerson.PhoneNumbers);

            var personPhones = person.PhoneNumbers!;
            var savedPhones = savedPerson.PhoneNumbers!;

            // same number of phones
            Assert.Equal(personPhones.Count, savedPhones.Count);

            for (var i = 0; i < personPhones.Count; i++)
            {
                var personPhone = personPhones[i];
                var savedPhone = savedPhones[i];

                Assert.True(personPhone.Id > 0);

                Assert.Equal(personPhone.Id, savedPhone.Id);
                Assert.Equal(person.Id, savedPhone.PersonId);
                Assert.Equal(personPhone.IsDefault, savedPhone.IsDefault);
                Assert.Equal(personPhone.IsWorkPhone, savedPhone.IsWorkPhone);
                Assert.Equal(personPhone.Value, savedPhone.Value);

                Assert.Null(savedPhone.Person);

                // Address should be included
                Assert.NotNull(savedPhone.Address);
                Assert.NotNull(personPhone.Address);

                Assert.Equal(personPhone.Address!.City, savedPhone.Address!.City);
                Assert.Equal(personPhone.Address.State, savedPhone.Address.State);
                Assert.Equal(personPhone.Address.Street, savedPhone.Address.Street);
                Assert.Equal(personPhone.Address.Zip, savedPhone.Address.Zip);

                // FK should be set after save
                Assert.NotNull(savedPhone.AddressId);
            }

            Assert.Equal(person.Id, savedPerson.Id);
            Assert.Equal(person.Name, savedPerson.Name);
            Assert.Equal(person.Age, savedPerson.Age);

            // This test only includes PhoneNumbers -> Address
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
        var context = _dbFixture.CreateContext();
        var persons = GetPersons();

        // Act
        await context.Persons.AddRange(persons)
            .Include(p => p.PhoneNumbers)
            .ThenInclude(p => p.PhoneNumberHistories)
            .ExecuteAsync();

        var savedPersons = await GetDbPersonsWithIncludes(
            context,
            persons.Select(p => p.Id).ToArray()
        );

        // Assert
        Assert.Equal(persons.Count, savedPersons.Count);

        Assert.All(persons.Zip(savedPersons), pair =>
        {
            var (person, savedPerson) = pair;

            Assert.True(person.Id > 0);
            Assert.NotNull(person.PhoneNumbers);
            Assert.NotEmpty(person.PhoneNumbers);

            Assert.NotNull(savedPerson);
            Assert.NotNull(savedPerson.PhoneNumbers);

            var personPhones = person.PhoneNumbers!;
            var savedPhones = savedPerson.PhoneNumbers!;

            Assert.Equal(personPhones.Count, savedPhones.Count);

            for (var i = 0; i < personPhones.Count; i++)
            {
                var p = personPhones[i];
                var s = savedPhones[i];

                // Basic phone props
                Assert.True(p.Id > 0);
                Assert.Equal(p.Id, s.Id);
                Assert.Equal(person.Id, s.PersonId);
                Assert.Equal(p.IsDefault, s.IsDefault);
                Assert.Equal(p.IsWorkPhone, s.IsWorkPhone);
                Assert.Equal(p.Value, s.Value);

                Assert.Null(s.Person);
                Assert.Null(s.Address);
                Assert.Null(s.AddressId);

                // Histories (this is what ThenInclude should persist)
                Assert.NotNull(p.PhoneNumberHistories);
                var expectedHistoryCount = p.PhoneNumberHistories!.Count;

                if (expectedHistoryCount == 0)
                {
                    Assert.Empty(s.PhoneNumberHistories);
                }
                else
                {
                    Assert.NotNull(s.PhoneNumberHistories);
                    Assert.Equal(expectedHistoryCount, s.PhoneNumberHistories!.Count);

                    for (var h = 0; h < expectedHistoryCount; h++)
                    {
                        var ph = p.PhoneNumberHistories[h];
                        var sh = s.PhoneNumberHistories[h];

                        Assert.NotNull(sh);
                        Assert.Equal(ph.ChangedBy, sh.ChangedBy);
                        Assert.Equal(ph.Value, sh.Value);
                        Assert.Equal(ph.Reason, sh.Reason);
                        Assert.Equal(p.Id, sh.PhoneNumberId);
                        Assert.True(sh.Id > 0);
                    }
                }
            }

            // Person-level props
            Assert.Equal(person.Id, savedPerson.Id);
            Assert.Equal(person.Name, savedPerson.Name);
            Assert.Equal(person.Age, savedPerson.Age);

            Assert.Null(savedPerson.CountryId);
            Assert.Null(savedPerson.AddressId);
            Assert.Null(savedPerson.Country);
            Assert.Null(savedPerson.Address);
            Assert.Null(savedPerson.IgnoredName);
        });
    }

    private async Task<List<Person>> GetDbPersonsWithIncludes(DbContext context, int[] ids)
    {
        return await context.Persons.As(out var p)
            .Include(p => p.Country).ThenInclude(c => c.Address)
            .Include(p => p.Country).ThenInclude(c => c.Cities)
            .Include(p => p.Address)
            .Include(p => p.PhoneNumbers).ThenInclude(p => p.Address)
            .Include(p => p.PhoneNumbers).ThenInclude(p => p.PhoneNumberHistories)
            .Where(p.InExp(p1 => p1.Id, ids))
            .ToListAsync();
    }

    private List<Person> GetPersons()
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
        List<PhoneNumberHistory> phoneNumberHistories3 =
        [
            _fixture.Build<PhoneNumberHistory>()
                .Without(p => p.Id)
                .Without(p => p.PhoneNumberId)
                .Without(p => p.ChangedAt)
                .Create(),
        ];
        List<PhoneNumberHistory> phoneNumberHistories4 =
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
                .Create()
        ];

        List<PhoneNumber> phoneNumbers2 =
        [
            _fixture.Build<PhoneNumber>()
                .Without(p => p.Id)
                .Without(p => p.AddressId)
                .With(p => p.PhoneNumberHistories, phoneNumberHistories3)
                .With(p => p.Address, _fixture.Build<Address>()
                    .Without(a => a.Id)
                    .Create())
                .Create(),
        ];

        List<PhoneNumber> phoneNumbers3 =
        [
            _fixture.Build<PhoneNumber>()
                .Without(p => p.Id)
                .Without(p => p.AddressId)
                .With(p => p.PhoneNumberHistories, phoneNumberHistories4)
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
        List<City> cities2 =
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
        List<City> cities3 =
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
        var country2 = _fixture.Build<Country>()
            .With(c => c.Address, _fixture.Build<Address>()
                .Without(a => a.Id)
                .Create())
            .With(c => c.Cities, cities2)
            .Without(c => c.Id)
            .Without(c => c.AddressId)
            .Create();
        var country3 = _fixture.Build<Country>()
            .With(c => c.Address, _fixture.Build<Address>()
                .Without(a => a.Id)
                .Create())
            .With(c => c.Cities, cities3)
            .Without(c => c.Id)
            .Without(c => c.AddressId)
            .Create();

        List<Person> persons =
        [
            _fixture.Build<Person>()
                .With(p => p.PhoneNumbers, phoneNumbers)
                .With(p => p.Country, country)
                .Without(p => p.Id)
                .Without(p => p.CountryId)
                .Without(p => p.AddressId)
                .Without(p => p.PersonDetailId)
                .Create(),
            _fixture.Build<Person>()
                .With(p => p.PhoneNumbers, phoneNumbers2)
                .With(p => p.Country, country2)
                .Without(p => p.Id)
                .Without(p => p.CountryId)
                .Without(p => p.AddressId)
                .Without(p => p.PersonDetailId)
                .Create(),
            _fixture.Build<Person>()
                .With(p => p.PhoneNumbers, phoneNumbers3)
                .With(p => p.Country, country3)
                .Without(p => p.Id)
                .Without(p => p.CountryId)
                .Without(p => p.AddressId)
                .Without(p => p.PersonDetailId)
                .Create(),
        ];

        return persons;
    }
}