# Dvali.Orm.SqlServer

SQL Server provider for [Dvali.Orm](../Dvali.Orm/README.md), a lightweight async ORM for .NET 8 with a typed, SQL-like query API.

This page covers installation and setup. For the full query, write, DTO and repository guide, see the [Dvali.Orm README](../Dvali.Orm/README.md).

## Installation

```shell
dotnet add package Dvali.Orm.SqlServer
```

This also installs `Dvali.Orm` and `DvlSql.Domain`.

> [!NOTE]
> The package is not on nuget.org yet. Until it is, build it from source and add it as a local package source:

```shell
git clone https://github.com/DVLKinoMan/DvlSql.Orm2.git
cd DvlSql.Orm2
dotnet pack DvlSql.Domain -c Release -o packages
dotnet pack Dvali.Orm -c Release -o packages
dotnet pack Dvali.Orm.SqlServer -c Release -o packages
dotnet nuget add source "<full path to>/DvlSql.Orm2/packages" --name dvali-local
```

Then run the `dotnet add package` command above in your own project.

## Quick start

**1. Create the tables**

```sql
CREATE TABLE Countries (
    Id   INT IDENTITY PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL
);

CREATE TABLE Persons (
    Id        INT IDENTITY PRIMARY KEY,
    Name      NVARCHAR(100) NOT NULL,
    Age       INT NOT NULL,
    CountryId INT NULL REFERENCES Countries (Id)
);
```

**2. Define the entities and context**

```csharp
using Dvali.Orm;
using DvlSql;
using DvlSql.Domain;

namespace MyApp;

public class Country : DvlSqlEntityBase<int>
{
    public string Name { get; set; } = null!;
}

public class Person : DvlSqlEntityBase<int>
{
    public string Name { get; set; } = null!;
    public int Age { get; set; }

    [ForeignKey(typeof(Country))]
    public int? CountryId { get; set; }
    public Country? Country { get; set; }
}

public class AppDbContext(
    DvlSqlDbContextOptions options,
    IDvlSql dvlSql,
    IDvlSqlCache cache,
    INameProvider nameProvider,
    IDtoMapper dtoMapper)
    : DvlSqlDbContext(options, dvlSql, cache, nameProvider, dtoMapper)
{
    public DvlSqlDbSet<Person> Persons => Set<Person>();
    public DvlSqlDbSet<Country> Countries => Set<Country>();
}
```

**3. Register the context and use it**

```csharp
using Dvali.Orm;
using Dvali.Orm.SqlServer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MyApp;

var connectionString =
    "Server=localhost;Database=MyDb;Integrated Security=True;TrustServerCertificate=True;MultipleActiveResultSets=True";

using var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices(services =>
        services.AddDvlSqlMS<AppDbContext>(
            new DvlSqlDbContextOptions(connectionString),
            typeof(AppDbContext).Assembly)) // assemblies that contain your DTOs
    .Build();

await host.StartAsync(); // required: loads table and DTO metadata

using var scope = host.Services.CreateScope();
var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

await db.Persons
    .Add(new Person { Name = "Ann", Age = 30, Country = new Country { Name = "Georgia" } })
    .Include(x => x.Country!)
    .ExecuteAsync();

var adults = await db.Persons.As(out var p)
    .Include(x => x.Country!)
    .Where(p.MemberExp(x => x.Age) >= 18)
    .OrderBy(p.MemberExp(x => x.Name))
    .ToListAsync();

foreach (var person in adults)
    Console.WriteLine($"{person!.Name} ({person.Country?.Name})");
```

The context is scoped. Use a new scope for each read on the same entity set, because [query state is kept between reads](../Dvali.Orm/README.md#querying).

## ASP.NET Core

Add the options to `appsettings.json`:

```json
{
  "DvlContextOptions": {
    "ConnectionString": "Server=localhost;Database=MyDb;Integrated Security=True;TrustServerCertificate=True;MultipleActiveResultSets=True"
  }
}
```

Register the context in `Program.cs`. The host starts in `app.Run()`, so nothing else is needed.

```csharp
var options = builder.Configuration
    .GetSection(DvlSqlDbContextOptions.SectionName)
    .Get<DvlSqlDbContextOptions>()!;

builder.Services.AddDvlSqlMS<AppDbContext>(options, typeof(Program).Assembly);
```

You can then inject `AppDbContext`, or a repository such as `IDvlRepository<Person, int>`, into your controllers and services.

## Migrations and scaffolding

`Dvali.Orm.Tools.SqlServer` is a command-line tool, `dvali`, that creates migrations from your entities, or entities from an existing database.

```shell
# From the DvlSql.Orm2 folder, until the tool is on nuget.org
dotnet pack Dvali.Orm.Tools.SqlServer -c Release -o packages

dotnet tool install --global Dvali.Orm.Tools.SqlServer
```

Run these from your project folder:

| Command | Description |
|---|---|
| `dvali codefirst addmigration <name>` | Creates a migration in `Generated/` from the classes in `Entities/` |
| `dvali codefirst deletecolumnmigration --entityname <entity> --propertyname <property>` | Removes the property from the entity and creates a migration that drops its column |
| `dvali run migrations` | Applies pending migrations |
| `dvali dbfirst` | Generates entity classes in `Entities/` from the database |

Put each entity in its own file, named after the class. **Review each generated migration before you apply it**, in particular its table names, string lengths and identity columns.

`run migrations` and `dbfirst` read the connection string from `appsettings.json`, either `ConnectionStrings` or `DvlContextOptions:ConnectionString`. To override it, use `--connection "<connection string>"`, or `--connection-name <name>` to pick one of several. Run any command with `--help` for all options.

## SQL Server notes

- `SELECT` queries read the main table `WITH (NOLOCK)`, so they can return uncommitted data.
- The PostgreSQL tool uses the same `dvali` command name, so install only one of them globally.
