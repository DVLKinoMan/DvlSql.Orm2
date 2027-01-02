# Dvali.Orm.PostgreSql.Api

Ready-made ASP.NET Core CRUD controllers for [Dvali.Orm.PostgreSql](https://github.com/DVLKinoMan/DvlSql.Orm2/blob/master/Dvali.Orm.PostgreSql/README.md). Derive a controller from a base class and you get endpoints for reading, filtering, adding, updating and removing.

Using SQL Server? See [Dvali.Orm.SqlServer.Api](https://github.com/DVLKinoMan/DvlSql.Orm2/blob/master/Dvali.Orm.SqlServer.Api/README.md).

**Contents:** [Installation](#installation) · [Quick start](#quick-start) · [Endpoints](#endpoints) · [Filters](#filters) · [Ordering](#ordering) · [Entity controllers](#entity-controllers) · [Choosing endpoints and roles](#choosing-endpoints-and-roles) · [Security](#security) · [Limitations](#known-limitations)

## Installation

```shell
dotnet add package Dvali.Orm.PostgreSql.Api
```

This also installs `Dvali.Orm.PostgreSql`, `Dvali.Orm` and `DvlSql.Domain`.

## Quick start

You need entities and a context first. See the [Dvali.Orm.PostgreSql quick start](https://github.com/DVLKinoMan/DvlSql.Orm2/blob/master/Dvali.Orm.PostgreSql/README.md#quick-start) for the `Person` entity and `AppDbContext` used here.

**1. Set the connection string**

The package reads it from the `DvlContextOptions` configuration section. Keep it out of source control. For local development, use user secrets:

```shell
dotnet user-secrets init
dotnet user-secrets set "DvlContextOptions:ConnectionString" "Host=localhost;Port=5432;Database=mydb;Username=postgres;Password=<password>"
```

In other environments, set the `DvlContextOptions__ConnectionString` environment variable. The application fails at startup if the connection string is missing.

If your tables were created with quoted, mixed-case names such as `"Persons"`, also set `DvlContextOptions:BracketsForNames` to `true`. See [name casing](https://github.com/DVLKinoMan/DvlSql.Orm2/blob/master/Dvali.Orm.PostgreSql/README.md#table-and-column-name-casing).

**2. Register the services in `Program.cs`**

```csharp
using Dvali.Orm.PostgreSql.Api;
using MyApp;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDvlApiExtensions<AppDbContext>(
    builder.Configuration,
    typeof(AppDbContext).Assembly); // assemblies that contain your DTOs

var app = builder.Build();
app.MapControllers();
app.Run();
```

`AddDvlApiExtensions` registers the context and repositories, calls `AddControllers()`, and sets up camelCase JSON and filter conversion. You don't need to call `AddDvlSqlPostgreSql` as well. Another overload takes a `DvlSqlDbContextOptions` instead of the configuration.

**3. Add a DTO and a controller**

```csharp
using Dvali.Orm;
using Dvali.Orm.PostgreSql.Api;
using DvlSql.Domain;
using Microsoft.AspNetCore.Mvc;

namespace MyApp;

public class PersonDto : DvlCommandDtoBase<Person>, IQueryIncludable<Person>
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int Age { get; set; }

    // Related entities to load in Get/ById and Get/ByIds, for example q => q.Include(p => p.Country!)
    public static Func<IIncludable<Person>, IIncludable<Person>>? QueryIncludesFunc { get; } = q => q;

    // Related entities to load in Get/List
    public static Func<IIncludeGrouping<Person>, IIncludeGrouping<Person>>? QueryGroupedIncludesFunc { get; } = q => q;
}

[ApiController]
[Route("persons")]
public class PersonsController(ICommandDtoRepository<PersonDto, Person, int> repository)
    : DvlControllerDtoBase<PersonDto, Person, int>(repository);
```

`IQueryIncludable<TEntity>` is required: `Get/ById` and `Get/ByIds` fail for a DTO that doesn't implement it.

**4. Call it**

```shell
curl -X POST http://localhost:5000/persons/Add \
  -H "Content-Type: application/json" \
  -d '{ "dto": { "name": "Ann", "age": 30 } }'

curl -X POST http://localhost:5000/persons/Get/ById \
  -H "Content-Type: application/json" \
  -d '{ "id": 1 }'
```

## Endpoints

Paths are relative to the controller's route. All requests have a JSON body, including the `Get` and `Remove` ones.

| Method and path | Body for `DvlControllerDtoBase` |
|---|---|
| `POST Get/ById` | `{ "id": 1 }` |
| `POST Get/ByIds` | `{ "ids": [1, 2] }` |
| `POST Get/List` | `{ "filter": { ... }, "orderBy": [ ... ], "pageIndex": 0, "pageSize": 20 }` |
| `POST Add` | `{ "dto": { ... } }` |
| `POST Add/Range` | `{ "dtos": [ { ... } ] }` |
| `PUT Update` | `{ "dto": { "id": 1, ... } }` |
| `PUT Update/Range` | `{ "dtos": [ { "id": 1, ... } ] }` |
| `DELETE Remove` | `{ "dto": { "id": 1, ... } }` |
| `DELETE Remove/Range` | `{ "dtos": [ { "id": 1, ... } ] }` |

- The `Get` endpoints return the data. The others return `200 OK` with no body, so `Add` does not return the new ID.
- `pageIndex` starts at 0. `pageSize` defaults to 20.
- `Get/ById` returns an error, not `404`, when the row does not exist.

## Filters

`Get/List` requires a `filter`. Its `filterType` selects the kind of filter, and `propertyPath` names an entity property. Use `/` to reach a related entity, as in `"Country/Name"`. Include every property shown, using `null` for values you don't need.

**Range.** Set `exact`, or `start`, `end` or both:

```json
{
  "filterType": "Range",
  "_type": "Int32",
  "propertyPath": "Age",
  "exact": null,
  "start": 18,
  "end": null,
  "includingEnds": true
}
```

`_type` is the .NET type of the property: `Int32`, `Int64`, `Double`, `Decimal`, `DateTime` or `Byte`.

**Exact value.** `_type` can also be `String`, `Guid` or `Boolean`:

```json
{ "filterType": "ExactValue", "_type": "String", "propertyPath": "Name", "exact": "Ann" }
```

**Text pattern**, using SQL `LIKE` syntax:

```json
{ "filterType": "PatternString", "propertyPath": "Name", "exact": null, "pattern": "%nn%" }
```

**Combining filters** with `And` or `Or`, which can be nested. Set `not` to `true` to negate the group. Single filters also accept `not`, which is optional there:

```json
{
  "filter": {
    "filterType": "And",
    "not": false,
    "innerFilters": [
      { "filterType": "PatternString", "propertyPath": "Country/Name", "exact": null, "pattern": "Geo%" },
      { "filterType": "ExactValue", "_type": "String", "propertyPath": "Name", "exact": "Ann" }
    ]
  },
  "pageIndex": 0,
  "pageSize": 20
}
```

A .NET client can build filters with the `DvlSql.Domain` classes and serialize them with `DvlFilterConverter`.

## Ordering

`orderBy` of `Get/List` is an optional list of columns. `columnName` is a property path like in filters, and `direction` is `Asc` (default) or `Desc`:

```json
"orderBy": [
  { "columnName": "Country/Name", "direction": "Desc" },
  { "columnName": "Age" }
]
```

The primary key is always added last, so paging is stable and a request without `orderBy` is ordered by the primary key. When a path goes through a collection, the smallest related value is used for ascending order and the largest for descending. An unknown property returns an error.

Before version 1.2.0 `orderBy` was a string and was not applied.

## Entity controllers

`DvlControllerBase<TEntity, TId>` exposes entities directly, without a DTO:

```csharp
[ApiController]
[Route("person-entities")]
public class PersonEntitiesController(IDvlRepository<Person, int> repository)
    : DvlControllerBase<Person, int>(repository);
```

It has the same paths. The `Get` endpoints also accept `"includes": ["Country"]` to load related entities. Write requests use `entity` or `entities` instead of `dto` or `dtos`.

Leave `includes` out of write requests: writes save only the entity itself, not its related entities.

## Choosing endpoints and roles

`DvlControllerBase` and `DvlControllerDtoBase` expose every endpoint to everyone. To choose the endpoints, and who can call them, derive from `DvlEndpointsControllerBase` or `DvlEndpointsControllerDtoBase` instead and list the interfaces you want. Endpoints without an interface don't exist: they return `404` or `405`.

| Endpoints | No role needed | Role needed | Default role | Property to change the roles |
|---|---|---|---|---|
| `Get/ById`, `Get/ByIds`, `Get/List` | `IDvlViewEndpoints` | `IDvlAuthorizedViewEndpoints` | `Viewing` | `ViewRoles` |
| `Add`, `Add/Range` | `IDvlAddEndpoints` | `IDvlAuthorizedAddEndpoints` | `Adding` | `AddRoles` |
| `Update`, `Update/Range` | `IDvlEditEndpoints` | `IDvlAuthorizedEditEndpoints` | `Editing` | `EditRoles` |
| `Remove`, `Remove/Range` | `IDvlDeleteEndpoints` | `IDvlAuthorizedDeleteEndpoints` | `Deleting` | `DeleteRoles` |

In this controller, viewing needs the `Viewing` role, editing needs no role, deleting needs `Admin` or `Manager`, and adding is not available:

```csharp
[ApiController]
[Route("persons")]
public class PersonsController(ICommandDtoRepository<PersonDto, Person, int> repository)
    : DvlEndpointsControllerDtoBase<PersonDto, Person, int>(repository),
        IDvlAuthorizedViewEndpoints, IDvlEditEndpoints, IDvlAuthorizedDeleteEndpoints
{
    public static string DeleteRoles => "Admin,Manager";
}
```

The role property must be `public static string`, in the same class that lists the interface. Otherwise the default role applies.

Your application decides who the user is and which roles they have, so set up authentication in `Program.cs`, for example with JWT bearer tokens:

```csharp
builder.Services.AddAuthentication().AddJwtBearer(); // package Microsoft.AspNetCore.Authentication.JwtBearer

var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
```

- Requests without a signed-in user get `401`. Users without the role get `403`.
- "No role needed" means anyone can call the endpoint. To require a signed-in user without a specific role, also put `[Authorize]` on the controller.
- `[AllowAnonymous]` on the controller turns the role checks off.
- Actions you write yourself are not affected. Protect them with `[Authorize]`.
- The interfaces also work on `DvlControllerBase` and `DvlControllerDtoBase`. Once you list one, only the listed endpoints are exposed.

## Security

`DvlControllerBase` and `DvlControllerDtoBase` have no authentication or authorization, and they expose every read and write operation. Before you deploy, [choose endpoints and roles](#choosing-endpoints-and-roles) or put `[Authorize]` on your controller. Filters and ordering can reach any property of the entity and its related entities, including ones your DTO leaves out.

## Known limitations

- `DvlControllerBase` write endpoints return an error, and save nothing, when `includes` is set.
- With `DvlControllerDtoBase`, `Add`, `Update` and `Remove` fail for DTOs derived from `DvlCommandDtoBaseIncludable`. Implement `IQueryIncludable` as in the quick start.
- Writes also fail for DTOs that have navigation properties, such as `Country`. Use a DTO with only column properties for writing.
