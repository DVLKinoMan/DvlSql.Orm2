namespace Dvali.Orm.SqlServer.IntegrationTests.GetTests;

[Collection("DbCollection")]
public class GetWithIncludesTests(DbFixture dbFixture)
{
    private readonly DbFixture _dbFixture = dbFixture;
    private readonly Fixture _fixture = new CustomAutoFixture();

    [Fact]
    public async Task GetWithIncludesAndAlias()
    {
        // Arrange
        var context = _dbFixture.CreateContext();
        var person = GetPerson();
        await context.Persons.Add(person)
            .Include(p => p.Country).ThenInclude(p => p.Address)
            .Include(p => p.PhoneNumbers).ThenInclude(p => p.Address)
            .Include(p => p.PersonDetail)
            .ExecuteAsync();

        // Action
        var savedPerson = await context.Persons.As(out var p)
            .Include(p => p.PhoneNumbers).ThenInclude(p => p.Address)
            .Include(p => p.Country).ThenInclude(p => p.Address)
            .Include(p => p.PersonDetail)
            .Where(p.MemberExp(k => k.Id) == person.Id)
            .FirstOrDefaultAsync();

        // Assert
        Assert.True(person.Id > 0);
        Assert.NotNull(savedPerson);
        Assert.Equal(savedPerson.Id, person.Id);
        Assert.Equal(savedPerson.CountryId, person.CountryId);
        Assert.Equal(savedPerson.Country.AddressId, person.Country.AddressId);
        Assert.Equal(savedPerson.PersonDetailId, person.PersonDetail.Id);
    }

    [Fact]
    public async Task GetCollectionIncludeReturnsEmptyCollectionWhenNoRowsExist()
    {
        // Arrange
        var context = _dbFixture.CreateContext();
        var person = GetPerson();
        person.PhoneNumbers = [];
        await context.Persons.Add(person)
            .Include(p => p.PhoneNumbers)
            .ExecuteAsync();

        // Action
        var savedPerson = await context.Persons.As(out var p)
            .Include(p => p.PhoneNumbers)
            .Where(p.MemberExp(k => k.Id) == person.Id)
            .FirstOrDefaultAsync();

        // Assert
        Assert.NotNull(savedPerson);
        Assert.NotNull(savedPerson.PhoneNumbers);
        Assert.Empty(savedPerson.PhoneNumbers);
    }

    [Fact]
    public async Task GetWithIncludesAndWrapper()
    {
        // Arrange
        var context = _dbFixture.CreateContext();
        var person = GetPerson();
        await context.Persons.Add(person)
            .Include(p => p.Country).ThenInclude(p => p.Address)
            .Include(p => p.PhoneNumbers).ThenInclude(p => p.Address)
            .Include(p => p.PersonDetail)
            .ExecuteAsync();

        // Action
        var savedPerson = await context.Persons.As(out var p)
            .Include(p => p.PhoneNumbers).ThenInclude(p => p.Address, out var address1)
            .Include(p => p.Country, out var c).ThenInclude(p => p.Address, out var address2)
            .Include(p => p.Country, out var c2).ThenInclude(p => p.Cities)
            .Include(p => p.Country, out var c3).ThenInclude(p => p.Address, out var address3)
            .Include(p => p.PersonDetail)
            .Where(c.MemberExp(c => c.Id) == person.CountryId &
                   address2.MemberExp(a => a.Id) == person.Country.AddressId)
            .FirstOrDefaultAsync();

        // Assert
        Assert.True(person.Id > 0);
        Assert.NotNull(savedPerson);
        Assert.Equal(savedPerson.Id, person.Id);
        Assert.Equal(savedPerson.CountryId, person.CountryId);
        Assert.Equal(savedPerson.Country.AddressId, person.Country.AddressId);
        Assert.Equal(savedPerson.PersonDetailId, person.PersonDetail.Id);
        Assert.Null(address1);
        Assert.Null(c2);
        Assert.Null(c3);
        Assert.Null(address3);
    }

    [Fact]
    public async Task ExecutionPredicatesFilterEntitiesAndPreserveExistingWhere()
    {
        var person = GetPerson();
        person.PhoneNumbers = [];
        await _dbFixture.CreateContext().Persons.Add(person).ExecuteAsync();

        var first = await _dbFixture.CreateContext().Persons.As(out var p1)
            .Include(p => p.PhoneNumbers)
            .FirstAsync(p1.MemberExp(p => p.Id) == person.Id);
        Assert.Equal(person.Id, first.Id);
        Assert.NotNull(first.PhoneNumbers);
        Assert.Empty(first.PhoneNumbers);

        var missing = await _dbFixture.CreateContext().Persons.As(out var p2)
            .FirstOrDefaultAsync(p2.MemberExp(p => p.Id) == -1);
        Assert.Null(missing);

        var conflicting = await _dbFixture.CreateContext().Persons.As(out var p3)
            .Where(p3.MemberExp(p => p.Id) != person.Id)
            .FirstOrDefaultAsync(p3.MemberExp(p => p.Id) == person.Id);
        Assert.Null(conflicting);

        var list = await _dbFixture.CreateContext().Persons.As(out var p4)
            .Where(p4.MemberExp(p => p.Id) == person.Id)
            .ToListAsync(p4.MemberExp(p => p.Id) == person.Id);
        Assert.Equal(person.Id, Assert.Single(list)!.Id);

        var empty = await _dbFixture.CreateContext().Persons.As(out var p5)
            .ToListAsync(p5.MemberExp(p => p.Id) == -1);
        Assert.Empty(empty);

        var noMatchQuery = _dbFixture.CreateContext().Persons.As(out var p6);
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => noMatchQuery.FirstAsync(p6.MemberExp(p => p.Id) == -1));

        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        var cancelledQuery = _dbFixture.CreateContext().Persons.As(out var p7);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => cancelledQuery.ToListAsync(p7.MemberExp(p => p.Id) == person.Id, token: cancellation.Token));
    }

    [Fact]
    public async Task ExecutionPredicatesFilterDtosAndProjections()
    {
        var person = GetPerson();
        await _dbFixture.CreateContext().Persons.Add(person).ExecuteAsync();

        var dto = await _dbFixture.CreateContext().Persons.As(out var p1)
            .FirstOrDefaultAsync<PersonCommandDto>(p1.MemberExp(p => p.Id) == person.Id);
        Assert.Equal(person.Id, Assert.IsType<PersonCommandDto>(dto).Id);

        var firstDto = await _dbFixture.CreateContext().Persons.As(out var p2)
            .FirstAsync<PersonCommandDto>(p2.MemberExp(p => p.Id) == person.Id);
        Assert.Equal(person.Id, firstDto.Id);

        var dtos = await _dbFixture.CreateContext().Persons.As(out var p3)
            .ToListAsync<PersonCommandDto>(p3.MemberExp(p => p.Id) == person.Id);
        Assert.Equal(person.Id, Assert.Single(dtos)!.Id);

        var id = await _dbFixture.CreateContext().Persons.As(out var p4)
            .Select(p4.MemberExp(p => p.Id))
            .FirstAsync(p4.MemberExp(p => p.Id) == person.Id);
        Assert.Equal(person.Id, id);

        var grouped = await _dbFixture.CreateContext().Persons.As(out var p5)
            .GroupBy(p5).SelectKey()
            .ToListAsync(p5.MemberExp(p => p.Id) == person.Id);
        Assert.Equal(person.Id, Assert.Single(grouped)!.Id);

        var projectedMissing = await _dbFixture.CreateContext().Persons.As(out var p6)
            .Select(p6.MemberExp(p => p.Name))
            .FirstOrDefaultAsync(p6.MemberExp(p => p.Id) == -1);
        Assert.Null(projectedMissing);

        var projectedList = await _dbFixture.CreateContext().Persons.As(out var p7)
            .Select(p7.MemberExp(p => p.Id))
            .ToListAsync(p7.MemberExp(p => p.Id) == person.Id);
        Assert.Equal(person.Id, Assert.Single(projectedList));

        var groupedFirst = await _dbFixture.CreateContext().Persons.As(out var p8)
            .GroupBy(p8).SelectKey()
            .FirstAsync(p8.MemberExp(p => p.Id) == person.Id);
        Assert.Equal(person.Id, groupedFirst.Id);

        var groupedMissing = await _dbFixture.CreateContext().Persons.As(out var p9)
            .GroupBy(p9).SelectKey()
            .FirstOrDefaultAsync(p9.MemberExp(p => p.Id) == -1);
        Assert.Null(groupedMissing);

        var groupedDto = await _dbFixture.CreateContext().Persons.As(out var p10)
            .GroupBy(p10).SelectKey()
            .FirstOrDefaultAsync<PersonCommandDto>(p10.MemberExp(p => p.Id) == person.Id);
        Assert.Equal(person.Id, Assert.IsType<PersonCommandDto>(groupedDto).Id);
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

        var personDetails = _fixture.Build<PersonDetail>()
            .Without(p => p.Id)
            .Create();

        var person = _fixture.Build<Person>()
            .With(p => p.PhoneNumbers, phoneNumbers)
            .With(p => p.Country, country)
            .With(p => p.PersonDetail, personDetails)
            .Without(p => p.Id)
            .Without(p => p.PersonDetailId)
            .Without(p => p.CountryId)
            .Without(p => p.AddressId)
            .Create();

        return person;
    }
}