using System.Data;
using System.Data.Common;
using System.Linq.Expressions;
using DvlSql;
using DvlSql.Domain;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace Dvali.Orm.Authorization;

/// <summary>
/// Creates the missing schema and tables before the application accepts requests
/// </summary>
internal class TableCreationHostedService(IServiceScopeFactory scopeFactory, IOptions<DvlAuthorizationOptions> options)
    : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        if (!options.Value.CreateTables)
            return;

        using var scope = scopeFactory.CreateScope();
        var dvlSql = scope.ServiceProvider.GetRequiredService<IDvlSql>();
        var tables = scope.ServiceProvider.GetRequiredService<TableNames>();
        var names = scope.ServiceProvider.GetRequiredService<INameProvider>();

        try
        {
            await CreateMissingAsync(dvlSql, tables, names, cancellationToken);
        }
        catch (DbException)
        {
            // Another instance that starts at the same time may have created them first
            if (!await ExistsAsync(dvlSql, TableNames.PasswordResetsTable, cancellationToken))
                throw;
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private async Task CreateMissingAsync(IDvlSql dvlSql, TableNames tables, INameProvider names, CancellationToken token)
    {
        var createSchema = !await SchemaExistsAsync(dvlSql, token);
        var createUsers = !await ExistsAsync(dvlSql, TableNames.UsersTable, token);
        var createUserRoles = !await ExistsAsync(dvlSql, TableNames.UserRolesTable, token);
        var createPasswordResets = !await ExistsAsync(dvlSql, TableNames.PasswordResetsTable, token);
        if (!createUsers && !createUserRoles && !createPasswordResets)
            return;

        var transaction = await dvlSql.BeginTransactionAsync(token);
        try
        {
            if (createSchema)
                await transaction.ExecuteSqlAsync($"CREATE SCHEMA {tables.Schema}", token: token);

            if (createUsers)
                await transaction.CreateTable(tables.Users)
                    .WithColumn(Column<DvlUser>(u => u.Id)).AsType(SqlDbType.Int).AsNotNull().AsIdentity()
                    .AsPrimaryKey("PK_Users")
                    .WithColumn(Column<DvlUser>(u => u.UserName)).AsType(SqlDbType.NVarChar, DvlUser.MaxUserNameLength)
                    .AsNotNull()
                    .WithColumn(Column<DvlUser>(u => u.NormalizedUserName))
                    .AsType(SqlDbType.NVarChar, DvlUser.MaxUserNameLength).AsNotNull()
                    .AsUnique("UQ_Users_NormalizedUserName")
                    .WithColumn(Column<DvlUser>(u => u.Email)).AsType(SqlDbType.NVarChar, DvlUser.MaxEmailLength)
                    .AsNotNull()
                    .WithColumn(Column<DvlUser>(u => u.NormalizedEmail))
                    .AsType(SqlDbType.NVarChar, DvlUser.MaxEmailLength).AsNotNull()
                    .AsUnique("UQ_Users_NormalizedEmail")
                    .WithColumn(Column<DvlUser>(u => u.PasswordHash)).AsType(SqlDbType.NVarChar, DvlUser.MaxPasswordHashLength).AsNotNull()
                    .WithColumn(Column<DvlUser>(u => u.CreatedAtUtc)).AsType(SqlDbType.DateTime2).AsNotNull()
                    .ExecuteAsync(cancellationToken: token);

            if (createUserRoles)
            {
                var userId = Column<DvlUserRole>(r => r.UserId);
                var role = Column<DvlUserRole>(r => r.Role);
                await transaction.CreateTable(tables.UserRoles)
                    .WithColumn(Column<DvlUserRole>(r => r.Id)).AsType(SqlDbType.Int).AsNotNull().AsIdentity()
                    .AsPrimaryKey("PK_UserRoles")
                    .WithColumn(userId).AsType(SqlDbType.Int).AsNotNull()
                    .AsForeignKey("FK_UserRoles_UserId_Users", tables.Users, Column<DvlUser>(u => u.Id))
                    .WithColumn(role).AsType(SqlDbType.NVarChar, DvlUserRole.MaxRoleLength).AsNotNull()
                    .ExecuteAsync(cancellationToken: token);
                await transaction.ExecuteSqlAsync(
                    $"CREATE UNIQUE INDEX UQ_UserRoles_UserId_Role ON {tables.UserRoles} ({userId}, {role})", token: token);
            }

            if (createPasswordResets)
                await transaction.CreateTable(tables.PasswordResets)
                    .WithColumn(Column<DvlPasswordReset>(r => r.Id)).AsType(SqlDbType.Int).AsNotNull().AsIdentity()
                    .AsPrimaryKey("PK_PasswordResets")
                    .WithColumn(Column<DvlPasswordReset>(r => r.UserId)).AsType(SqlDbType.Int).AsNotNull()
                    .AsForeignKey("FK_PasswordResets_UserId_Users", tables.Users, Column<DvlUser>(u => u.Id))
                    .WithColumn(Column<DvlPasswordReset>(r => r.TokenHash))
                    .AsType(SqlDbType.NVarChar, DvlPasswordReset.TokenHashLength).AsNotNull()
                    .AsUnique("UQ_PasswordResets_TokenHash")
                    .WithColumn(Column<DvlPasswordReset>(r => r.CreatedAtUtc)).AsType(SqlDbType.DateTime2).AsNotNull()
                    .ExecuteAsync(cancellationToken: token);
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }

        await transaction.CommitAsync(token);

        string Column<T>(Expression<Func<T, object>> selector) where T : DvlSqlEntityBase
        {
            // Value types are wrapped in a conversion to object
            var member = (MemberExpression)(selector.Body is UnaryExpression unary ? unary.Operand : selector.Body);
            return names.GetPrimitiveMemberName(typeof(T).GetProperty(member.Member.Name)!);
        }
    }

    // Names are compared here and not in SQL, because PostgreSQL stores unquoted names in lowercase

    private async Task<bool> SchemaExistsAsync(IDvlSql dvlSql, CancellationToken token) =>
        (await dvlSql.From("INFORMATION_SCHEMA.SCHEMATA").Select("SCHEMA_NAME")
            .ToListAsync(reader => reader.GetString(0), cancellationToken: token))
        .Any(schema => Same(schema, options.Value.Schema));

    private async Task<bool> ExistsAsync(IDvlSql dvlSql, string table, CancellationToken token) =>
        (await dvlSql.From("INFORMATION_SCHEMA.TABLES").Select("TABLE_SCHEMA", "TABLE_NAME")
            .ToListAsync(reader => (Schema: reader.GetString(0), Name: reader.GetString(1)), cancellationToken: token))
        .Any(found => Same(found.Schema, options.Value.Schema) && Same(found.Name, table));

    private static bool Same(string? left, string right) => string.Equals(left, right, StringComparison.OrdinalIgnoreCase);
}
