# Dvali.Orm.Authorization

Registration, login, password reset and role management endpoints for ASP.NET Core, with users and roles stored by [Dvali.Orm](https://github.com/DVLKinoMan/DvlSql.Orm2) in SQL Server or PostgreSQL. Login returns a JWT with the user's roles, which the [role-protected endpoints](https://github.com/DVLKinoMan/DvlSql.Orm2/blob/master/Dvali.Orm.SqlServer.Api/README.md#choosing-endpoints-and-roles) of `Dvali.Orm.SqlServer.Api` and `Dvali.Orm.PostgreSql.Api`, and any `[Authorize(Roles = "...")]`, accept.

## Quick start

**1. Install**

```shell
dotnet add package Dvali.Orm.Authorization
```

**2. Set the key that signs the tokens**

It must be a random secret of at least 32 bytes. Whoever knows it can sign in as anyone, so keep it out of source control. For local development:

```shell
dotnet user-secrets set "DvlAuthorization:Key" "<random value>"
```

In other environments, set the `DvlAuthorization__Key` environment variable. The application fails at startup without a key.

**3. Register it in `Program.cs`**

```csharp
using Dvali.Orm.Authorization;

builder.Services.AddDvlApiExtensions<AppDbContext>(builder.Configuration);
builder.Services.AddDvlAuthorization(builder.Configuration);

var app = builder.Build();
app.UseAuthentication(); // after UseCors, if you use it
app.UseAuthorization();
app.MapControllers();
app.Run();
```

It uses the database you registered with `AddDvlApiExtensions`, `AddDvlSqlMS` or `AddDvlSqlPostgreSql`.

**4. Call it**

```shell
curl -X POST http://localhost:5000/auth/register \
  -H "Content-Type: application/json" \
  -d '{ "userName": "ann", "email": "ann@dvali.com", "password": "correct horse" }'

curl -X POST http://localhost:5000/auth/login \
  -H "Content-Type: application/json" \
  -d '{ "userName": "ann", "password": "correct horse" }'
```

Login returns `{ "accessToken": "...", "expiresAtUtc": "...", "tokenType": "Bearer" }`. Send the token with other requests in the `Authorization: Bearer <token>` header.

## Endpoints

| Method and path | Success | Errors |
|---|---|---|
| `POST auth/register` with `userName`, `email` and `password` | `201` with `id`, `userName` and `email` | `400` invalid input or an address outside the organization, `409` user name or email taken |
| `POST auth/login` with `userName` and `password` | `200` with the token | `400` invalid input, `401` wrong user name or password |
| `POST auth/forgot-password` with `email` | `202`, whether or not someone has the address | `400` invalid address, `501` password reset is not set up |
| `POST auth/reset-password` with `token` and `newPassword` | `204` | `400` invalid password, or the link is invalid, used or expired |
| `POST auth/users/{userName}/roles` with `{ "role": "Editing" }` | `204` | `400` invalid role name, `401` not signed in, `403` not an administrator, `404` unknown user |
| `DELETE auth/users/{userName}/roles?role=Editing` | `204` | `400` no role given, otherwise as above |

User names have 3 to 100 letters, digits or the characters `. _ @ + -`, and ignore case. Passwords have 8 to 128 characters. Every email address can register once, also ignoring case.

## Email addresses of your organization

To accept only addresses like `davit@dvali.com`, set the domain:

```json
{
  "DvlAuthorization": {
    "OrganizationEmailDomain": "@dvali.com"
  }
}
```

The whole domain must match, so `davit@sub.dvali.com` and `davit@evil-dvali.com` are refused. Without this option, every address is accepted.

This checks only what the address looks like. Registration does not confirm that the address belongs to the person, so do not treat a registered user as a proven member of the organization.

## Password reset

Set the page of your application where users choose a new password, and the mail server that sends the link:

```json
{
  "DvlAuthorization": {
    "ResetPasswordUrl": "https://app.dvali.com/reset-password",
    "Smtp": {
      "Host": "smtp.dvali.com",
      "UserName": "no-reply@dvali.com",
      "From": "no-reply@dvali.com"
    }
  }
}
```

Keep the password of the mail server out of source control, like the key: `dotnet user-secrets set "DvlAuthorization:Smtp:Password" "<password>"`.

1. The user enters their email address, and your application sends it to `auth/forgot-password`.
2. The user gets an email with the link `https://app.dvali.com/reset-password?token=...`.
3. Your page asks for the new password and sends it with the token from the link to `auth/reset-password`.

A link works once, for one hour by default, and using it ends the user's other links. A user gets at most one email per minute. Tokens from earlier logins stay valid until they expire.

Emails are sent in the background after the response, so that neither the answer nor its timing tells who is registered. If sending fails, the error is in the log and the user can ask again.

To change the text, or to send with another library or service, register your own `IDvlPasswordResetEmailSender`. The `Smtp` options are then not needed:

```csharp
builder.Services.AddScoped<IDvlPasswordResetEmailSender, MyEmailSender>();
```

## Roles

Nobody can choose their own roles when registering. Every new user gets the roles in `DefaultRoles`, which is empty unless you set it. Users with the role `Admin` add and remove roles with the endpoints above.

The first administrator has to be named in code. Register the user, then run this once at startup:

```csharp
using (var scope = app.Services.CreateScope())
{
    var users = scope.ServiceProvider.GetRequiredService<IDvlUserService>();
    await users.AddRoleAsync("ann", "Admin"); // false when the user does not exist
}
```

The tables must exist, so start the application once before you add this. Only name a user you have registered yourself: anyone can register a free name.

Roles are stored in the token, so changes apply from the next login, and a token that was already issued keeps its roles until it expires. Only the role management endpoints also check the database, so a former administrator loses access to them at once. Administrators can remove their own `Admin` role; if nobody has it anymore, name one in code again.

Role names are case-sensitive in `[Authorize(Roles = "...")]`. A user has each name only once: adding `Editing` replaces `editing`.

## Options

They are read from the `DvlAuthorization` configuration section, and can be changed with `AddDvlAuthorization(configuration, options => ...)`.

| Option | Default | |
|---|---|---|
| `Key` | none, required | Secret that signs the tokens |
| `Issuer`, `Audience` | `Dvali.Orm.Authorization` | Written to the tokens and checked. Use different values for applications that share a key |
| `TokenLifetime` | `01:00:00` | How long a token is valid |
| `DefaultRoles` | empty | Roles of newly registered users, for example `[ "Viewing" ]`. Cannot contain `Admin` |
| `OrganizationEmailDomain` | none | Only addresses of this domain can register |
| `ResetPasswordUrl` | none | Page that reset links open. Password reset is off without it |
| `ResetLinkLifetime` | `01:00:00` | How long a reset link works |
| `Smtp` | port `587`, `EnableSsl` `true` | Mail server for reset links: `Host`, `Port`, `UserName`, `Password`, `From`, `EnableSsl`. Encrypts with STARTTLS; servers that only accept implicit TLS (port 465) need your own sender |
| `Schema` | `auth` | Database schema of the tables |
| `CreateTables` | `true` | Create the schema and tables at startup if they are missing |

## Database

The package has its own schema with three tables: `Users`, `UserRoles` and `PasswordResets`. With `CreateTables`, the database user needs permission to create them on the first start. They are separate from your context and migrations.

Passwords are stored only as salted hashes, created by ASP.NET Core's `PasswordHasher`, and reset links only as hashes.

On PostgreSQL with `BracketsForNames`, password reset needs `DvlSql.PostgreSql` 0.5.7 or later.

## Not included

- **Protection against password guessing.** Limit the requests to the `auth` endpoints before you deploy, with [ASP.NET Core rate limiting](https://learn.microsoft.com/aspnet/core/performance/rate-limit) or in your proxy.
- Email confirmation, refresh tokens and logout.
- Endpoints for listing or deleting users.

Use HTTPS, because passwords and tokens are sent in the requests.
