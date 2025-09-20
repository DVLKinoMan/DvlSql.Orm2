using System.Diagnostics;
using DvlSql.Orm;
using DvlSql.Orm.Console;
using DvlSql.Orm.Console.Dtos;
using DvlSql.Orm.Console.Entities;
using DvlSql.Orm.Extensions;
using DvlSql.Orm.Implementation;
using static DvlSql.ExpressionHelpers;

// string connString =
//     "Server=xxxxxxxxxxxxxxxxxxxxxxxxxxxxxx;User ID=xxxxxxx;Password=xxxxxxxx;Database=xxxxxxxx;TrustServerCertificate=True;MultipleActiveResultSets=true";
// var sql = new DvlSql.SqlServer.DvlSqlMs(connString);
// var nameProvider = INameProvider.CreateDefault();
// var context = new DbContext(new DvlSqlDbContextOptions(connString)
// {
//     PrimaryKeyPattern = ""
// }, sql, nameProvider);
//
// bool? k = true;
// var result =
//     await
//         // context.Transfers.As(out var tr)
//         // .Join(mainPerson, context.Persons, (outer, inner) => outer.MemberExp(o => o.Id) == inner.MemberExp(o => o.Id),
//         //     out var person)
//         // .Join(mainPerson, context.Persons, outer => outer.MemberExp(o => o.Id), inner => inner.MemberExp(o => o.Id),
//         //     out var person)
//         // .Join(mainPerson, context.Persons, out var person)
//         // .ThenJoin(context.Persons.As(out var per))
//         // .ThenJoin(context.Users, out var us)
//         // .Include(t => t.User)
//         // .ThenInclude(us=>us.Transfers)
//         // .Where(tr.IsNotNullExp(u => u.Amount))
//         // .Select(tr.MemberExp(t => t.Amount), tr)
//         // .Include(p => p.MemberExp(p2 => p2.Country)  )
//         // .ThenInclude(c => c.MemberExp(c2 => c2.Name))
//         // .Include(c=>c.Name)
//         // .OrderBy(tr.MemberExp(t => t.TransferId))
//         // .ToString();
//         // .FirstOrDefaultAsync();
//         context.Users.As(out var us)
//             // .GroupBy(tr)
//             .Join(us, context.Transfers, out var tr)
//             // .Include(u => u.User)
//             .Where(tr.MemberExp(t => t.Amount) >= 15000 & tr.IsNotNullExp(t => t.UserId))
//             // .GroupBy(tr.MemberExp(t => t.UserId), out var grUser)
//             // .GroupBy(tr.MemberExp(t => t.Amount), out var grAmount)
//             .GroupBy(tr)
//             // .Include(u => u.Cards).ThenInclude(t => t.User)
//             // .Include(u => u.Transfers).ThenInclude(t => t.User)
//             // .CountAsync();
//             .Include(tr => tr.User).ThenInclude(us => us.Cards).ThenInclude(c => c.User)
//             .Include(tr => tr.User).ThenInclude(us => us.Transfers).ThenInclude(t => t.User).ThenInclude(u => u.Cards)
//             // .Include(tr => tr.User).ThenInclude(us => us.Transfers).ThenInclude(t => t.User)
//             // .ThenInclude(u => u.Transfers)
//             // .Where(tr.InExp(u => u.TransferId,
//             //     "0f7ccd8f-5417-4087-bbbf-32deaf1970b9",
//             //     "16a01666-7a5a-4d4c-9e86-e4910d1a4eb1",
//             //     "1b197d93-8df4-4e9a-a386-836c5bcee28f",
//             //     "2cd9b61a-5462-4f42-b45e-5222ee508909",
//             //     "5b2430fe-4371-4f77-a96d-b5114160e2de",
//             //     "6fa68f14-993a-4d7b-9eb0-3317f8dfac50"
//             // ))
//             // .Having(grAmount > 4 & tr.AverageExp(t => t.Amount) >= 1000 &
//             //         120000 >= tr.MaxExp(t => t.Amount))
//             // .Having(tr.AverageExp(t => t.Amount) >= 1000 & 120000 >= tr.MaxExp(t => t.Amount))
//             // .Select(tr, tr.MemberExp(t => t.TransferId), tr.MemberExp(t => t.UserId))
//             // .Select(grUser, grAmount, tr.AverageExp(t => t.Amount), tr.CountExp(t => t.UserId))
//             .SelectWithKey(tr.AverageExp(t => t.Amount))
//             .OrderBy(tr.AverageExp(t => t.Amount))
//             // .OrderByDescending(tr.CountExp(t => t.Amount))
//             // .Skip(11)
//             // .Take(2)
//             // .CountAsync();
// // .ToString();
//             .Take(^13090..^13070)
//             .ToListAsync();
//
// await context.Users.UpdateRange(new User[] { })
//     .Include(t => t.Transfers).ThenInclude(t => t.User)
//     .Include(us => us.Cards).ThenInclude(c => c.User).ThenInclude(c => c.Cards)
//     .ExecuteAsync();

bool useFirst = true;
string connString = useFirst
    ? "Server=localhost;User ID=sa;Password=xxxxxxxxxxx;Database=TestDatabase;TrustServerCertificate=True;MultipleActiveResultSets=true"
    : "Server=xxxxxxxxxxxxxxx\\LOCALHOST;Database=TestDatabase;TrustServerCertificate=True;MultipleActiveResultSets=true; Integrated Security=True;";

var options = new DvlSqlDbContextOptions(connString);
await AddWithDto();

// await Delete();
async Task Select()
{
    Stopwatch st = new Stopwatch();
    st.Start();
    var sql = new DvlSql.SqlServer.DvlSqlMs(connString);
    var nameProvider = INameProvider.CreateDefault(options);
    var dtoMapper = IDtoMapper.CreateDefault();
    var context = new DbContext(new DvlSqlDbContextOptions(connString)
    {
        PrimaryKeyPattern = ""
    }, sql, nameProvider, dtoMapper);

    var list = await context.Persons.As(out var k)
        .Include(p => p.Country)
        .Include(p => p.Address)
        // .Where(k.IsTrueExp(d => d.Age == 5))
        // .OrderBy(o => o.Age)
        .ToListAsync();

    Console.WriteLine("end time in milliseconds: " + st.Elapsed.Milliseconds);
    // await context.Countries.Add(new Country() { Name = "Nikaragua", Density = 500_000})
    //     .ExecuteAsync();
}

async Task Add()
{
    Stopwatch st = new Stopwatch();
    st.Start();
    var sql = new DvlSql.SqlServer.DvlSqlMs(connString);
    var nameProvider = INameProvider.CreateDefault(options);
    var dtoMapper = IDtoMapper.CreateDefault();
    var context = new DbContext(new DvlSqlDbContextOptions(connString)
    {
        PrimaryKeyPattern = ""
    }, sql, nameProvider, dtoMapper);

    await context.Persons.AddRange(
            //     Enumerable.Range(0, 10_000).Select(i => new Person()
            // {
            //     Name = Guid.NewGuid().ToString(), Age = i % 100,
            //     Country = new Country() { Name = "Country" + i, Density = i }
            // }))
            [
                new()
                {
                    Name = "David", Age = 22, Country = new Country() { Name = "Georgia", Density = 22_000_000 },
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
                    Name = "George", Age = 32, Country = new Country() { Name = "Germany", Density = 23_000_000 },
                    Address = new() { Street = "garku", City = "Berlin" }
                },
            ])
        .Include(p => p.Country)
        .Include(p => p.Address)
        .Include(p => p.PhoneNumbers)
        .ExecuteAsync();

    Console.WriteLine("end time in milliseconds: " + st.Elapsed.Milliseconds);
    // await context.Countries.Add(new Country() { Name = "Nikaragua", Density = 500_000})
    //     .ExecuteAsync();
}

async Task AddWithDto()
{
    Stopwatch st = new Stopwatch();
    st.Start();
    var sql = new DvlSql.SqlServer.DvlSqlMs(connString);
    var nameProvider = INameProvider.CreateDefault(options);
    var dtoMapper = IDtoMapper.CreateDefault();
    var context = new DbContext(new DvlSqlDbContextOptions(connString)
    {
        PrimaryKeyPattern = ""
    }, sql, nameProvider, dtoMapper);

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
                    Country = new() { Name = "somenewname", Density = 212323131 },
                    PhoneNumbers =
                    [
                        new PhoneNumberDto() { IsDefault = true, Value = "123123123", ForWork = false },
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
        .Include(p => p.Country)
        .Include(p => p.PhoneNumbers)
        // .Include(p => p.Address)
        // .Include(p => p.PhoneNumbers)
        .ExecuteAsync();

    Console.WriteLine("end time in milliseconds: " + st.Elapsed.Milliseconds);
    // await context.Countries.Add(new Country() { Name = "Nikaragua", Density = 500_000})
    //     .ExecuteAsync();
}

async Task Delete()
{
    var sql = new DvlSql.SqlServer.DvlSqlMs(connString);
    var nameProvider = INameProvider.CreateDefault(options);
    var dtoMapper = IDtoMapper.CreateDefault();
    var context = new DbContext(new DvlSqlDbContextOptions(connString)
    {
        PrimaryKeyPattern = ""
    }, sql, nameProvider, dtoMapper);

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
    var sql = new DvlSql.SqlServer.DvlSqlMs(connString);
    var nameProvider = INameProvider.CreateDefault(options);
    var dtoMapper = IDtoMapper.CreateDefault();
    var context = new DbContext(new DvlSqlDbContextOptions(connString)
    {
        PrimaryKeyPattern = ""
    }, sql, nameProvider, dtoMapper);

    await context.Persons.UpdateRange([
            new()
            {
                Id = 63, Name = "david3", Age = 22, CountryId = 125,
                Country = new Country() { Id = 125, Name = "NewGeorgia", Density = 22_000_000 },
                PhoneNumbers =
                    [new() { Id = 10, IsDefault = true, PersonId = 63, IsWorkPhone = false, Value = "123123123" }]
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