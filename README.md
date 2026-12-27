# Dvali.Orm

A lightweight, async ORM for .NET 8 with a typed, SQL-like query API, for **SQL Server** and **PostgreSQL**. It is built on [DvlSql](https://www.nuget.org/packages/DvlSql).

- Typed filters, joins, grouping, sorting and paging
- Loading and saving related entities with `Include` and `ThenInclude`
- Reading and writing through DTOs
- Generic repositories, ready to inject
- Optional ASP.NET Core CRUD controllers with JSON filters

## Example

```csharp
var adults = await db.Persons.As(out var p)
    .Include(x => x.Country!)
    .Where(p.MemberExp(x => x.Age) >= 18 & p.IsNotNullExp(x => x.CountryId))
    .OrderBy(p.MemberExp(x => x.Name))
    .Take(10)
    .ToListAsync();

await db.Persons
    .Add(new Person { Name = "Ann", Age = 30, Country = new Country { Name = "Georgia" } })
    .Include(x => x.Country!)
    .ExecuteAsync();
```

## Getting started

Follow the quick start for your database. It covers installation, tables, entities and a complete program:

- [SQL Server quick start](Dvali.Orm.SqlServer/README.md#quick-start)
- [PostgreSQL quick start](Dvali.Orm.PostgreSql/README.md#quick-start)

Then see the [full guide](Dvali.Orm/README.md) for querying, writing, transactions, DTOs and repositories. Check its [known limitations](Dvali.Orm/README.md#known-limitations) before you use the library in production.

## Packages

| Package | Description | NuGet |
|---|---|---|
| [Dvali.Orm.SqlServer](Dvali.Orm.SqlServer/README.md) | SQL Server provider | [1.0.1](https://www.nuget.org/packages/Dvali.Orm.SqlServer) |
| [Dvali.Orm.PostgreSql](Dvali.Orm.PostgreSql/README.md) | PostgreSQL provider | [1.0.1](https://www.nuget.org/packages/Dvali.Orm.PostgreSql) |
| [Dvali.Orm.SqlServer.Api](Dvali.Orm.SqlServer.Api/README.md) | CRUD controllers for SQL Server | [1.0.1](https://www.nuget.org/packages/Dvali.Orm.SqlServer.Api) |
| [Dvali.Orm.PostgreSql.Api](Dvali.Orm.PostgreSql.Api/README.md) | CRUD controllers for PostgreSQL | [1.0.1](https://www.nuget.org/packages/Dvali.Orm.PostgreSql.Api) |
| [Dvali.Orm](Dvali.Orm/README.md) | Database-independent core. Installed with a provider | [1.0.0](https://www.nuget.org/packages/Dvali.Orm) |
| [DvlSql.Domain](DvlSql.Domain/README.md) | Entity and DTO base classes, attributes and filters. Installed with a provider | [1.0.0](https://www.nuget.org/packages/DvlSql.Domain) |

Most projects need only one package: a provider, or an API package, which includes its provider.

## Building and testing

You need the .NET 8 SDK or later.

```shell
git clone https://github.com/DVLKinoMan/DvlSql.Orm2.git
cd DvlSql.Orm2
dotnet build
```

The integration tests write to a SQL Server test database. Set its connection string before you run `dotnet test`; see [Running the integration tests](Dvali.Orm.SqlServer/README.md#running-the-integration-tests).

Never commit connection strings. Use user secrets or environment variables.

## Repository layout

| Folder | Contents |
|---|---|
| `Dvali.Orm.SqlServer.IntegrationTests` | Integration tests |
| `Dvali.Orm.SqlServer.Api.TestApi` | Sample API, with its entities and context in `Dvali.Orm.SqlServer.Api.TestApi.Persistence` |
| `Dvali.Orm.Console` | Console sample |
| `Dvali.Orm.Tools.Shared` | Migration helpers used by the tests |

The other project folders are the packages listed above.
