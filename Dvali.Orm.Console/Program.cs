using System.Diagnostics;
using Dvali.Orm;
using Dvali.Orm.Console;
using Dvali.Orm.Console.Dtos;
using Dvali.Orm.Console.Entities;
using Dvali.Orm.Extensions;
using Dvali.Orm.Implementation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using static DvlSql.ExpressionHelpers;
using Dvali.Orm.SqlServer;
using Microsoft.Extensions.Logging;

// string connString =
//     "<connection string>";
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

// Build a generic host for DI + configuration
using IHost host = Host.CreateDefaultBuilder(args)
    // The connection string is kept out of source control: set it with user secrets or an environment variable
    .ConfigureAppConfiguration(config => config.AddUserSecrets<App>(optional: true).AddEnvironmentVariables())
    .ConfigureServices((context, services) =>
    {
        var key = $"{DvlSqlDbContextOptions.SectionName}:ConnectionString";
        var connString = context.Configuration[key]
                         ?? throw new InvalidOperationException(
                             $"Set '{key}' with 'dotnet user-secrets' or an environment variable.");

        // Add DbContext (scoped by default)
        services.AddLogging(builder =>
        {
            builder.AddConsole();
            builder.AddDebug();
            builder.SetMinimumLevel(LogLevel.Debug); // Set minimum level
        });
        services.AddDvlSqlMS<DbContext>(new DvlSqlDbContextOptions(connString), typeof(PersonCommandDto).Assembly);

        // Register app service
        services.AddScoped<App>();
    })
    .Build();

await host.StartAsync(); 

// Run the app
using var scope = host.Services.CreateScope();
var app = scope.ServiceProvider.GetRequiredService<App>();
await app.RunAsync();