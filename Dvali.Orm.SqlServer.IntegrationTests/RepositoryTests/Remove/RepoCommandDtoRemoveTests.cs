namespace Dvali.Orm.SqlServer.IntegrationTests.RepositoryTests.Remove;

[Collection("DbCollection"), Trait("Category", "Database")]
public class RepoCommandDtoRemoveTests(DbFixture dbFixture)
{
    private readonly DbFixture _dbFixture = dbFixture;
    private readonly Fixture _fixture = new CustomAutoFixture();
    
    [Fact]
    public async Task RemoveDtoWithoutIncludes()
    {
        // Arrange
        var repo = _dbFixture.GetCommandDtoRepositoryBase<PersonCommandDto, Person, int>();
        var person = GetDtoPerson();
        await repo.AddAsync(person);

        // Action
        await repo.RemoveAsync(person);

        var savedPerson = await repo.GetByIdOrDefaultAsync(person.Id);

        // Assert
        Assert.Null(savedPerson);
    }
    
    private async Task<PersonCommandDto> GetDbPersonWithIncludes(IQueryDtoRepository<PersonCommandDto, Person, int> repo, int id)
    {
        return await repo.GetByIdOrDefaultAsync(id, p => p
            .Include(p => p.Country).ThenInclude(c => c.Address)
            .Include(p => p.Country).ThenInclude(c => c.Cities)
            .Include(p => p.Address)
            .Include(p => p.PhoneNumbers).ThenInclude(p => p.Address)
            .Include(p => p.PhoneNumbers).ThenInclude(p => p.PhoneNumberHistories));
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