using System.Data;
using System.Reflection;
using System.Runtime.CompilerServices;
using DvlSql;
using DvlSql.Domain;
using DvlSql.Expressions;
using Microsoft.Extensions.Options;

namespace Dvali.Orm.Authorization;

internal class AuthorizationDbContext(
    DvlSqlDbContextOptions options,
    IDvlSql dvlSql,
    TableNames tables,
    INameProvider nameProvider,
    IDtoMapper dtoMapper)
    : DvlSqlDbContext(options, dvlSql, tables, nameProvider, dtoMapper)
{
    public DvlSqlDbSet<DvlUser> Users => Set<DvlUser>();

    public DvlSqlDbSet<DvlUserRole> UserRoles => Set<DvlUserRole>();

    public DvlSqlDbSet<DvlPasswordReset> PasswordResets => Set<DvlPasswordReset>();
}

/// <summary>
/// Creates contexts on the database that the application registered. A context keeps query state between reads,
/// so every query needs a new one. Inserts and deletes do not use DvlSqlDbSet.Add and Remove, because they fail on
/// PostgreSQL with DvlSql.PostgreSql 0.5.6, which writes RETURNING before SELECT, and DELETE alias FROM.
/// </summary>
internal class AuthorizationDbContextFactory(
    DvlSqlDbContextOptions options,
    IDvlSql dvlSql,
    TableNames tables,
    INameProvider nameProvider,
    IDtoMapper dtoMapper)
{
    /// <param name="transaction">Runs the query in this transaction</param>
    public AuthorizationDbContext Create(IDvlSql? transaction = null) =>
        new(options, transaction ?? dvlSql, tables, nameProvider.GetNew(), dtoMapper);

    public Task InsertAsync(DvlUser user, IDvlSql transaction, CancellationToken token) =>
        InsertAsync<DvlUser, (string, string, string, string, string, DateTime)>(tables.Users,
            (user.UserName, user.NormalizedUserName, user.Email, user.NormalizedEmail, user.PasswordHash, user.CreatedAtUtc),
            transaction, token,
            Column(nameof(DvlUser.UserName), SqlDbType.NVarChar, DvlUser.MaxUserNameLength),
            Column(nameof(DvlUser.NormalizedUserName), SqlDbType.NVarChar, DvlUser.MaxUserNameLength),
            Column(nameof(DvlUser.Email), SqlDbType.NVarChar, DvlUser.MaxEmailLength),
            Column(nameof(DvlUser.NormalizedEmail), SqlDbType.NVarChar, DvlUser.MaxEmailLength),
            Column(nameof(DvlUser.PasswordHash), SqlDbType.NVarChar, DvlUser.MaxPasswordHashLength),
            Column(nameof(DvlUser.CreatedAtUtc), SqlDbType.DateTime2));

    public Task InsertAsync(DvlUserRole role, IDvlSql transaction, CancellationToken token) =>
        InsertAsync<DvlUserRole, (int, string)>(tables.UserRoles, (role.UserId, role.Role), transaction, token,
            Column(nameof(DvlUserRole.UserId), SqlDbType.Int),
            Column(nameof(DvlUserRole.Role), SqlDbType.NVarChar, DvlUserRole.MaxRoleLength));

    public Task InsertAsync(DvlPasswordReset reset, IDvlSql database, CancellationToken token) =>
        InsertAsync<DvlPasswordReset, (int, string, DateTime)>(tables.PasswordResets,
            (reset.UserId, reset.TokenHash, reset.CreatedAtUtc), database, token,
            Column(nameof(DvlPasswordReset.UserId), SqlDbType.Int),
            Column(nameof(DvlPasswordReset.TokenHash), SqlDbType.NVarChar, DvlPasswordReset.TokenHashLength),
            Column(nameof(DvlPasswordReset.CreatedAtUtc), SqlDbType.DateTime2));

    public Task UpdatePasswordAsync(int userId, string passwordHash, IDvlSql transaction, CancellationToken token)
    {
        var condition = ExpressionHelpers.ConstantExpCol(ColumnName<DvlUser>(nameof(DvlUser.Id))) == userId;
        return transaction.Update(tables.Users)
            .Set(new DvlSqlType<string>(ColumnName<DvlUser>(nameof(DvlUser.PasswordHash)), passwordHash,
                SqlDbType.NVarChar, DvlUser.MaxPasswordHashLength))
            .Where(condition, condition.Parameters.ToArray())
            .ExecuteAsync(cancellationToken: token);
    }

    public Task DeleteAsync(DvlUserRole role, IDvlSql database, CancellationToken token) =>
        DeleteAsync<DvlUserRole>(nameof(DvlUserRole.Id), role.Id, database, token);

    /// <summary>
    /// Deletes the rows where the property has this value, and returns their number
    /// </summary>
    /// <param name="database">The transaction to use, or the registered IDvlSql</param>
    public Task<int> DeleteAsync<TEntity>(string property, int value, IDvlSql database, CancellationToken token)
        where TEntity : DvlSqlEntityBase
    {
        var condition = ExpressionHelpers.ConstantExpCol(ColumnName<TEntity>(property)) == value;

        // Unlike reads, deletes do not take the parameters from the condition
        return database.DeleteFrom(tables.GetTableName<TEntity>())
            .Where(condition, condition.Parameters)
            .ExecuteAsync(cancellationToken: token);
    }

    private string ColumnName<TEntity>(string property) =>
        nameProvider.GetPrimitiveMemberName(typeof(TEntity).GetProperty(property)!);

    private Task InsertAsync<TEntity, TValues>(string table, TValues values, IDvlSql transaction,
        CancellationToken token, params DvlSqlType[] columns) where TValues : ITuple =>
        transaction.InsertInto(new DvlSqlInsertIntoExpression<TValues>(table, columns)
        {
            // DvlSql names the parameters after the types, so quotes may only be in the column list
            Columns = columns
                .Select(column => ColumnName<TEntity>(column.Name!))
                .ToArray(),
            ValuesExpression = new DvlSqlValuesExpression<TValues>([values])
        }).ExecuteAsync(cancellationToken: token);

    private static DvlSqlType Column(string property, SqlDbType type, int? size = null) =>
        new(property, type, size, isNotNull: true);
}

/// <summary>
/// Adds the schema-qualified tables of this package to the names that the application's cache knows
/// </summary>
internal class TableNames(
    IDvlSqlCache inner,
    DvlSqlDbContextOptions dbOptions,
    IOptions<DvlAuthorizationOptions> options) : IDvlSqlCache
{
    public const string UsersTable = "Users";
    public const string UserRolesTable = "UserRoles";
    public const string PasswordResetsTable = "PasswordResets";

    public string Schema => Quote(options.Value.Schema);
    public string Users => $"{Schema}.{Quote(UsersTable)}";
    public string UserRoles => $"{Schema}.{Quote(UserRolesTable)}";
    public string PasswordResets => $"{Schema}.{Quote(PasswordResetsTable)}";

    public string GetTableName<T>() where T : DvlSqlEntityBase => GetTableName(typeof(T));

    public string GetTableName(Type type) =>
        type == typeof(DvlUser) ? Users
        : type == typeof(DvlUserRole) ? UserRoles
        : type == typeof(DvlPasswordReset) ? PasswordResets
        : inner.GetTableName(type);

    private string Quote(string name) => dbOptions.BracketsForNames ? $"\"{name}\"" : name;

    public void AddTableName(PropertyInfo property) => inner.AddTableName(property);
    public void AddDto(Type dtoType, Type entityType) => inner.AddDto(dtoType, entityType);
    public bool TryGetEntity(Type dtoType, out Type entityType) => inner.TryGetEntity(dtoType, out entityType);

    public bool TryGetDtoEntityPrimitiveProperties(Type dtoType, out List<PropertyInfo> primitiveProperties) =>
        inner.TryGetDtoEntityPrimitiveProperties(dtoType, out primitiveProperties);

    public bool TryGetEntityProperty(Type dtoType, PropertyInfo dtoProperty, out PropertyInfo entityProperty) =>
        inner.TryGetEntityProperty(dtoType, dtoProperty, out entityProperty);

    public bool TryGetDtoProperty(Type dtoType, PropertyInfo entityProperty, out PropertyInfo dtoProperty) =>
        inner.TryGetDtoProperty(dtoType, entityProperty, out dtoProperty);

    public List<PropertyInfo> GetDtoEntityPrimitiveProperties<TDto>() => inner.GetDtoEntityPrimitiveProperties<TDto>();
    public PropertyInfo GetEntityProperty<TDto>(PropertyInfo dtoProperty) => inner.GetEntityProperty<TDto>(dtoProperty);
    public PropertyInfo GetDtoProperty<TDto>(PropertyInfo entityProperty) => inner.GetDtoProperty<TDto>(entityProperty);

    public List<PropertyInfo> GetDtoEntityPrimitiveProperties(Type dtoType) =>
        inner.GetDtoEntityPrimitiveProperties(dtoType);

    public PropertyInfo GetEntityProperty(Type dtoType, PropertyInfo dtoProperty) =>
        inner.GetEntityProperty(dtoType, dtoProperty);

    public PropertyInfo GetDtoProperty(Type dtoType, PropertyInfo entityProperty) =>
        inner.GetDtoProperty(dtoType, entityProperty);
}
