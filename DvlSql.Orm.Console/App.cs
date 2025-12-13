using System.Diagnostics;
using DvlSql.Orm.Console.Dtos;
using DvlSql.Orm.Console.Entities;

namespace DvlSql.Orm.Console;

public class App
{
    private readonly DbContext context;

    public App(DbContext db) => context = db;

    public async Task RunAsync()
    {
        // await AddWithDto();

        // foreach (var p in persons)
        // {
        //     System.Console.WriteLine(p.Name);
        // }

        // await Delete();

        // var k = await Select();
        // System.Console.WriteLine(k);
        await UpdateWithDto();

        async Task<List<PersonDto?>> Select()
        {
            return await context.Persons
                .As(out var k)
                .Include(p => p.Country).ThenInclude(p => p.Address)
                .Include(p => p.Address)
                .Include(p => p.PhoneNumbers).ThenInclude(ph => ph.Person).ThenInclude(p => p.PhoneNumbers)
                .Where(k.MemberExp(d => d.Age) >= 1)
                .OrderBy(k.MemberExp(o => o.Age))
                .Take(3)
                .ToListAsync<PersonDto>();

            // Console.WriteLine("end time in milliseconds: " + st.Elapsed.Milliseconds);
            // await context.Countries.Add(new Country() { Name = "Nikaragua", Density = 500_000})
            //     .ExecuteAsync();
        }

        async Task Add()
        {
            Stopwatch st = new Stopwatch();

            await context.Persons.AddRange(
                    //     Enumerable.Range(0, 10_000).Select(i => new Person()
                    // {
                    //     Name = Guid.NewGuid().ToString(), Age = i % 100,
                    //     Country = new Country() { Name = "Country" + i, Density = i }
                    // }))
                    [
                        new()
                        {
                            Name = "David", Age = 22,
                            Country = new Country() { Name = "Georgia", Density = 22_000_000 },
                            Address = new() { Street = "varketili", City = "Tbilisi" },
                            PhoneNumbers =
                            [
                                new() { IsDefault = true, IsWorkPhone = false, Value = "123123123" },
                                new() { IsDefault = false, IsWorkPhone = true, Value = "3444444" },
                            ]
                        },
                        new()
                        {
                            Name = "Lasha", Age = 25, Country = new Country() { Name = "France", Density = 21_000_000 },
                            PhoneNumbers =
                            [
                                new() { IsDefault = true, IsWorkPhone = true, Value = "1111111" },
                            ]
                        },
                        new()
                        {
                            Name = "George", Age = 32,
                            Country = new Country() { Name = "Germany", Density = 23_000_000 },
                            Address = new() { Street = "garku", City = "Berlin" },
                            PhoneNumbers =
                            [
                                new()
                                {
                                    IsDefault = true, IsWorkPhone = true, Value = "123123123", Address = new()
                                    {
                                        Street = "Varektili for inner"
                                    }
                                },
                            ]
                        },
                    ])
                .Include(p => p.Country)
                .Include(p => p.Address)
                .Include(p => p.PhoneNumbers).ThenInclude(p => p.Address)
                .ExecuteAsync();

            // Console.WriteLine("end time in milliseconds: " + st.Elapsed.Milliseconds);
            // await context.Countries.Add(new Country() { Name = "Nikaragua", Density = 500_000})
            //     .ExecuteAsync();
        }

        async Task AddWithDto()
        {
            await context.Persons.AddRange(
                    //     Enumerable.Range(0, 10_000).Select(i => new Person()
                    // {
                    //     Name = Guid.NewGuid().ToString(), Age = i % 100,
                    //     Country = new Country() { Name = "Country" + i, Density = i }
                    // }))
                    [
                        new PersonDto()
                        {
                            Name = "David", Age = 22,
                            Address = new() { Street = "varketili", City = "Tbilisi" },
                            Country = new()
                            {
                                Name = "somenewname", Density = 212323131,
                                Address = new AddressDto() { City = "newCity", Street = "david Street" }
                            },
                            PhoneNumbers =
                            [
                                new PhoneNumberDto()
                                {
                                    IsDefault = true, Value = "123123123", ForWork = false,
                                    Address = new() { Street = "phonenumberstreet" }
                                },
                                new PhoneNumberDto() { IsDefault = true, Value = "444444", ForWork = false }
                            ]
                        },
                        new()
                        {
                            Name = "Lasha", Age = 25,
                        },
                        new()
                        {
                            Name = "George", Age = 32,
                            Address = new() { Street = "garku", City = "Berlin" }
                        },
                    ])
                .Include(p => p.Country).ThenInclude(c => c.Address)
                .Include(p => p.Address)
                .Include(p => p.PhoneNumbers).ThenInclude(c => c.Address)
                // .Include(p => p.Address)
                // .Include(p => p.PhoneNumbers)
                .ExecuteAsync();

            // Console.WriteLine("end time in milliseconds: " + st.Elapsed.Milliseconds);
            // await context.Countries.Add(new Country() { Name = "Nikaragua", Density = 500_000})
            //     .ExecuteAsync();
        }

        async Task Delete()
        {
            await context.Persons.RemoveRange([
                    new() { Id = 36 }
                ])
                .Include(p => p.Country)
                .Include(p => p.Address)
                .ExecuteAsync();

            // await context.Countries.Add(new Country() { Name = "Nikaragua", Density = 500_000})
            //     .ExecuteAsync();
        }

        async Task Update()
        {
            await context.Persons.UpdateRange([
                    new()
                    {
                        Id = 63, Name = "david3", Age = 22, CountryId = 125,
                        Country = new Country() { Id = 125, Name = "NewGeorgia", Density = 22_000_000 },
                        PhoneNumbers =
                        [
                            new() { Id = 10, IsDefault = true, PersonId = 63, IsWorkPhone = false, Value = "123123123" }
                        ]
                    },
                    new()
                    {
                        Id = 64, Name = "Lasha", Age = -3, CountryId = 123,
                        Country = new Country() { Id = 123, Name = "UpdatedFrance", Density = 21_000_000 }
                    },
                    new()
                    {
                        Id = 65, Name = "GeorgeWithRemovedCountry", Age = 32, AddressId = 40,
                        Address = new Address() { Id = 40, City = "Berlin", Street = "streetdavid", Zip = "suzana" },
                        PhoneNumbers =
                        [
                            new() { Id = 11, PersonId = 65, IsDefault = true, IsWorkPhone = true, Value = "123123123" },
                            new() { Id = 12, IsDefault = false, PersonId = 65, IsWorkPhone = false, Value = "222222" }
                        ]
                    },
                ])
                .Include(p => p.Country)
                .Include(p => p.Address)
                .Include(p => p.PhoneNumbers)
                .ExecuteAsync();

            // await context.Countries.Add(new Country() { Name = "Nikaragua", Density = 500_000})
            //     .ExecuteAsync();
        }
        
        async Task UpdateWithDto()
        {
            await context.Persons.UpdateRange([
                    new PersonDto()
                    {
                        Id = 117, Name = "David", Age = 32,
                        PhoneNumbers =
                        [
                            new() { IsDefault = true, PersonId = 117, ForWork = false, Value = "NewPhoneNumber" },
                            new() { Id = 34, IsDefault = true, PersonId = 117, ForWork = false, Value = "UpdatedPhoneNumber" }
                        ]
                    },
                    new()
                    {
                        Id = 118, Name = "Lasha", Age = -3
                    },
                    new()
                    {
                        Name = "AddedName", Age = 32,
                        PhoneNumbers =
                        [
                            new() { IsDefault = true, ForWork = true, Value = "123123123" },
                            new() { IsDefault = false, ForWork = false, Value = "222222" }
                        ]
                    },
                ])
                .Include(p => p.PhoneNumbers)
                .ExecuteAsync();

            // await context.Countries.Add(new Country() { Name = "Nikaragua", Density = 500_000})
            //     .ExecuteAsync();
        }
    }
}