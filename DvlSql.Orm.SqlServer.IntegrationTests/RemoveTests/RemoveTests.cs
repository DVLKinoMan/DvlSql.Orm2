using DvlSql.Orm.SqlServer.IntegrationTests.Models.Entities;
using System.Diagnostics.Metrics;

namespace DvlSql.Orm.SqlServer.IntegrationTests.RemoveTests;

[Collection("DbCollection")]
public class RemoveTests(DbFixture dbFixture)
{
    private readonly DbFixture _dbFixture = dbFixture;
    private readonly Fixture _fixture = new CustomAutoFixture();

    [Fact]
    public async Task RemoveWithoutIncludes()
    {
        // Arrange
        var context = _dbFixture.CreateContext();
        var person = GetPerson();
        await context.Persons.Add(person).ExecuteAsync();

        int addressId = person.AddressId!.Value;

        // Action
        await context.Persons.Remove(person).ExecuteAsync();

        var savedPerson = await context
            .Persons.As(out var p)
            .Where(p.MemberExp(p1 => p1.Id) == person.Id)
            .FirstOrDefaultAsync();
        var savedAddress = await context
            .Addresses.As(out var a)
            .Where(a.MemberExp(ad => ad.Id) == addressId)
            .FirstOrDefaultAsync();

        // Assert
        Assert.Null(savedPerson);
        Assert.NotNull(savedAddress);
    }

    [Fact]
    public async Task RemoveWihObjectIncludes()
    {
        // Arrange
        var context = _dbFixture.CreateContext();
        var person = GetPerson();
        await context.Persons.Add(person)
            .Include(p => p.Country).ThenInclude(p => p.Cities)
            .Include(p => p.Address)
            .ExecuteAsync();

        var countryId = person.CountryId;
        var addressId = person.AddressId;
        var cityIds = person.Country!.Cities.Select(c => c.Id).ToArray();

        // Action
        await context.Persons.Remove(person)
            .Include(p1 => p1.Country).ThenInclude(p1 => p1.Cities)
            .Include(p1 => p1.Address)
            .ExecuteAsync();

        var savedPerson = await context
            .Persons.As(out var p)
            .Where(p.MemberExp(p1 => p1.Id) == person.Id)
            .FirstOrDefaultAsync();
        var savedCountry = await context
            .Countries.As(out var country)
            .Where(country.MemberExp(c1 => c1.Id) == countryId!)
            .FirstOrDefaultAsync();
        var savedCities = await context
            .Cities.As(out var c)
            .Where(c.InExp(c1 => c1.Id, cityIds))
            .ToListAsync();
        var savedAddress = await context
            .Addresses.As(out var a)
            .Where(c.MemberExp(ad => ad.Id) == addressId!.Value)
            .FirstOrDefaultAsync();

        // Assert
        Assert.Null(savedPerson);
        Assert.Null(savedAddress);
        Assert.NotNull(savedCountry);
        Assert.True(savedCities.Count != 0);
    }

    [Fact]
    public async Task RemoveWihCollectionIncludes()
    {
        // Arrange
        var context = _dbFixture.CreateContext();
        var persons = new[] { GetPerson(), GetPerson() };

        await context.Persons.Add(persons[0])
            .Include(p => p.Country).ThenInclude(p => p.Cities)
            .Include(p => p.Address)
            .ExecuteAsync();

        persons[1].Address = persons[0].Address;
        persons[1].AddressId = persons[0].AddressId;

        await context.Persons.Add(persons[1])
            .Include(p => p.Country).ThenInclude(p => p.Cities)
            .Include(p => p.Address)
            .ExecuteAsync();

        persons[0].Address!.Persons = persons.ToList();

        var personsIds = persons.Select(p => p.Id).ToArray();
        var countryIds = persons.Select(p => p.CountryId!.Value).ToArray();
        var addressIds = persons.Select(p => p.AddressId!.Value).ToArray();
        var cityIds = persons.SelectMany(p => p.Country!.Cities.Select(c => c.Id)).ToArray();

        // Action
        await context.Addresses.Remove(persons[0].Address!)
            .Include(a => a.Persons).ThenInclude(p1 => p1.Country!).ThenInclude(c1 => c1.Cities)
            .ExecuteAsync();

        var savedPersons = await context
            .Persons.As(out var p)
            .Where(p.InExp(p1 => p1.Id, personsIds))
            .ToListAsync();
        var savedCountries = await context
            .Countries.As(out var country)
            .Where(country.InExp(c1 => c1.Id, countryIds))
            .ToListAsync();
        var savedCities = await context
            .Cities.As(out var c)
            .Where(c.InExp(c1 => c1.Id, cityIds))
            .ToListAsync();
        var savedAddresses = await context
            .Cities.As(out var a)
            .Where(c.InExp(ad => ad.Id, addressIds))
            .ToListAsync();

        // Assert
        Assert.True(savedPersons.Count == 0);
        Assert.True(savedAddresses.Count == 0);
        Assert.True(savedCountries.Count != 0);
        Assert.True(savedCities.Count != 0);
    }

    [Fact]
    public async Task RemoveWihCollectionThenObjectIncludes()
    {
        // Arrange
        var context = _dbFixture.CreateContext();
        var person = GetPerson();
        await context.Persons.Add(person)
            .Include(p => p.PhoneNumbers).ThenInclude(p => p.Address)
            .Include(p => p.Country).ThenInclude(p => p.Cities)
            .Include(p => p.Address)
            .ExecuteAsync();

        var countryId = person.CountryId;
        var addressId = person.AddressId;
        var cityIds = person.Country!.Cities.Select(c => c.Id).ToArray();
        var phoneNumberIds = person.PhoneNumbers.Select(c => c.Id).ToArray();
        var phoneNumberAddressIds = person.PhoneNumbers.Select(c => c.AddressId!.Value).ToArray();

        // Action
        await context.Persons.Remove(person)
            .Include(p => p.PhoneNumbers).ThenInclude(p => p.Address)
            .Include(p1 => p1.Country).ThenInclude(p1 => p1.Cities)
            .ExecuteAsync();

        var savedPerson = await context
            .Persons.As(out var p)
            .Where(p.MemberExp(p1 => p1.Id) == person.Id)
            .FirstOrDefaultAsync();
        var savedCountry = await context
            .Countries.As(out var country)
            .Where(country.MemberExp(c1 => c1.Id) == countryId!)
            .FirstOrDefaultAsync();
        var savedCities = await context
            .Cities.As(out var c)
            .Where(c.InExp(c1 => c1.Id, cityIds))
            .ToListAsync();
        var savedAddress = await context
            .Addresses.As(out var a)
            .Where(a.MemberExp(ad => ad.Id) == addressId!)
            .FirstOrDefaultAsync();
        var savedPhoneNumbers = await context
            .PhoneNumbers.As(out var ph)
            .Where(ph.InExp(c1 => c1.Id, phoneNumberIds))
            .ToListAsync();
        var savedPhoneNumberAddressIds = await context
            .Addresses.As(out var pAd)
            .Where(pAd.InExp(c1 => c1.Id, phoneNumberAddressIds))
            .ToListAsync();

        // Assert
        Assert.Null(savedPerson);
        Assert.NotNull(savedAddress);
        Assert.NotNull(savedCountry);
        Assert.True(savedCities.Count != 0);
        Assert.True(savedPhoneNumbers.Count == 0);
        Assert.True(savedPhoneNumberAddressIds.Count == 0);
    }

    [Fact]
    public async Task RemoveWihObjectThenCollectionIncludes()
    {
        // Arrange
        var context = _dbFixture.CreateContext();
        var phoneNumber = GetPhoneNumber();

        await context.PhoneNumbers.Add(phoneNumber)
            .Include(p => p.Address).ThenInclude(p => p.Persons).ThenInclude(p => p.Country).ThenInclude(p => p.Cities)
            .ExecuteAsync();

        var person = phoneNumber.Address!.Persons[0];
        var countryId = person.CountryId;
        var addressId = person.AddressId;
        var cityIds = person.Country!.Cities.Select(c => c.Id).ToArray();
        var phoneNumberAddressIds = person.PhoneNumbers.Select(c => c.AddressId!.Value).ToArray();

        // Action
        await context.PhoneNumbers.Remove(phoneNumber)
            .Include(p => p.Address).ThenInclude(p => p.Persons).ThenInclude(p1 => p1.Country).ThenInclude(p1 => p1.Cities)
            .ExecuteAsync();

        var savedPerson = await context
            .Persons.As(out var p)
            .Where(p.MemberExp(p1 => p1.Id) == person.Id)
            .FirstOrDefaultAsync();
        var savedCountry = await context
            .Countries.As(out var country)
            .Where(country.MemberExp(c1 => c1.Id) == countryId!)
            .FirstOrDefaultAsync();
        var savedCities = await context
            .Cities.As(out var c)
            .Where(c.InExp(c1 => c1.Id, cityIds))
            .ToListAsync();
        var savedAddress = await context
            .Addresses.As(out var a)
            .Where(a.MemberExp(ad => ad.Id) == addressId!)
            .FirstOrDefaultAsync();
        var savedPhoneNumber = await context
            .PhoneNumbers.As(out var ph)
            .Where(ph.MemberExp(c1 => c1.Id) == phoneNumber.Id)
            .ToListAsync();
        var savedPhoneNumberAddressIds = await context
            .Addresses.As(out var pAd)
            .Where(pAd.InExp(c1 => c1.Id, phoneNumberAddressIds))
            .ToListAsync();

        // Assert
        Assert.Null(savedPerson);
        Assert.Null(savedPhoneNumber);
        Assert.NotNull(savedAddress);
        Assert.NotNull(savedCountry);
        Assert.True(savedCities.Count != 0);
        Assert.True(savedPhoneNumberAddressIds.Count == 0);
    }

    [Fact]
    public async Task RemoveWithWhereWithoutIncludes()
    {
        // Arrange
        var context = _dbFixture.CreateContext();
        var person = GetPerson();
        await context.Persons.Add(person).ExecuteAsync();

        // Action
        await context.Persons.As(out var per)
            .Remove(per.MemberExp(p1 => p1.Name) == person.Name)
            .ExecuteAsync();

        var savedPerson = await context
            .Persons.As(out var p)
            .Where(p.MemberExp(p1 => p1.Name) == person.Name)
            .FirstOrDefaultAsync();

        // Assert
        Assert.Null(savedPerson);
    }

    private PhoneNumber GetPhoneNumber()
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

        var person = _fixture.Build<Person>()
           .With(p => p.Address, _fixture.Build<Address>()
               .Without(a => a.Id)
               .Without(a => a.Persons)
               .Create())
           .Without(p => p.Id)
           .Without(p => p.CountryId)
           .Create();

        var addressPerson = GetPerson();

        var phoneNumber = _fixture.Build<PhoneNumber>()
                .Without(p => p.Id)
                .Without(p => p.AddressId)
                .Without(p => p.PersonId)
                .With(p => p.Person, person)
                .With(p => p.PhoneNumberHistories, phoneNumberHistories1)
                .With(p => p.Address, _fixture.Build<Address>()
                    .Without(a => a.Id)
                    .With(a => a.Persons, [addressPerson])
                    .Create())
                .Create();

        return phoneNumber;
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
            .With(p => p.Address, _fixture.Build<Address>()
                .Without(a => a.Id)
                .Without(a => a.Persons)
                .Create())
            .Without(p => p.Id)
            .Without(p => p.CountryId)
            .Create();

        return person;
    }
}