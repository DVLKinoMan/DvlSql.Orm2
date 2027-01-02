using System.Data.Common;
using System.Security.Claims;
using System.Text;
using DvlSql;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Dvali.Orm.Authorization;

public record DvlAccessToken(string AccessToken, DateTime ExpiresAtUtc)
{
    public string TokenType => "Bearer";
}

public enum DvlRegistrationStatus
{
    Registered,
    UserNameTaken,
    EmailTaken,

    /// <summary>
    /// The address does not belong to <see cref="DvlAuthorizationOptions.OrganizationEmailDomain"/>
    /// </summary>
    EmailNotAllowed
}

/// <param name="User">The new user, or null when nobody was registered</param>
public record DvlRegistrationResult(DvlRegistrationStatus Status, DvlUser? User = null);

public interface IDvlUserService
{
    /// <summary>
    /// Creates a user with the default roles, if the user name and email address are free and the address is allowed
    /// </summary>
    Task<DvlRegistrationResult> RegisterAsync(
        string userName, string email, string password, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns null when the user does not exist or the password is wrong
    /// </summary>
    Task<DvlAccessToken?> LoginAsync(string userName, string password, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the current roles, or null when the user does not exist
    /// </summary>
    Task<IReadOnlyList<string>?> GetRolesAsync(string userName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gives the user a role, starting with the next login. Replaces a role that differs only in case.
    /// Returns false when the user does not exist.
    /// </summary>
    Task<bool> AddRoleAsync(string userName, string role, CancellationToken cancellationToken = default);

    /// <summary>
    /// Takes a role away, starting with the next login. Ignores case. Returns false when the user does not exist.
    /// </summary>
    Task<bool> RemoveRoleAsync(string userName, string role, CancellationToken cancellationToken = default);
}

internal class DvlUserService(
    AuthorizationDbContextFactory contexts,
    IDvlSql dvlSql,
    IPasswordHasher<DvlUser> passwordHasher,
    IOptions<DvlAuthorizationOptions> options,
    TimeProvider timeProvider) : IDvlUserService
{
    private static string? _unknownUserHash;

    public async Task<DvlRegistrationResult> RegisterAsync(
        string userName, string email, string password, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userName);
        ArgumentException.ThrowIfNullOrEmpty(password);

        if (!DvlEmailAttribute.IsValidAddress(email))
            throw new ArgumentException("The email address is not valid.", nameof(email));

        if (!options.Value.AllowsEmail(email))
            return new DvlRegistrationResult(DvlRegistrationStatus.EmailNotAllowed);

        if (await FindTakenAsync(userName, email, cancellationToken) is { } taken)
            return taken;

        var user = new DvlUser
        {
            UserName = userName,
            NormalizedUserName = DvlUser.NormalizeUserName(userName),
            Email = email,
            NormalizedEmail = DvlUser.NormalizeEmail(email),
            // PostgreSQL's timestamp type does not accept values marked as UTC
            CreatedAtUtc = DateTime.SpecifyKind(timeProvider.GetUtcNow().UtcDateTime, DateTimeKind.Unspecified)
        };
        user.PasswordHash = passwordHasher.HashPassword(user, password);

        var transaction = await dvlSql.BeginTransactionAsync(cancellationToken);
        try
        {
            await contexts.InsertAsync(user, transaction, cancellationToken);
            // Read the generated ID
            user = await FindAsync(userName, cancellationToken, transaction)
                   ?? throw new InvalidOperationException("The registered user was not found.");

            foreach (var role in options.Value.DefaultRoles.Distinct())
                await contexts.InsertAsync(new DvlUserRole { UserId = user.Id, Role = role }, transaction, cancellationToken);
        }
        catch (Exception exception)
        {
            await transaction.RollbackAsync(CancellationToken.None);

            // A simultaneous registration may have taken the name or address after the check above
            if (exception is DbException && await FindTakenAsync(userName, email, cancellationToken) is { } takenMeanwhile)
                return takenMeanwhile;
            throw;
        }

        await transaction.CommitAsync(cancellationToken);
        return new DvlRegistrationResult(DvlRegistrationStatus.Registered, user);
    }

    private async Task<DvlRegistrationResult?> FindTakenAsync(string userName, string email, CancellationToken cancellationToken)
    {
        if (await FindAsync(userName, cancellationToken) is not null)
            return new DvlRegistrationResult(DvlRegistrationStatus.UserNameTaken);

        var (_, takenEmail) = await contexts.Create().Users.As(out var user)
            .Where(user.MemberExp(u => u.NormalizedEmail) == DvlUser.NormalizeEmail(email))
            .Select(user.MemberExp(u => u.Id), user.MemberExp(u => u.Email))
            .FirstOrDefaultAsync(token: cancellationToken);
        return takenEmail is null ? null : new DvlRegistrationResult(DvlRegistrationStatus.EmailTaken);
    }

    public async Task<DvlAccessToken?> LoginAsync(string userName, string password, CancellationToken cancellationToken = default)
    {
        var user = await FindAsync(userName, cancellationToken);

        // Also check a hash for unknown users, so that the response time does not reveal which names exist
        var hash = user?.PasswordHash
                   ?? (_unknownUserHash ??= passwordHasher.HashPassword(new DvlUser(), Guid.NewGuid().ToString()));
        var result = passwordHasher.VerifyHashedPassword(user ?? new DvlUser(), hash, password);
        if (user is null || result == PasswordVerificationResult.Failed)
            return null;

        var roles = await GetRolesAsync(user.Id, cancellationToken);
        return CreateToken(user, roles.Select(role => role.Role));
    }

    public async Task<IReadOnlyList<string>?> GetRolesAsync(string userName, CancellationToken cancellationToken = default) =>
        await FindAsync(userName, cancellationToken) is { } user
            ? (await GetRolesAsync(user.Id, cancellationToken)).Select(role => role.Role).ToList()
            : null;

    public async Task<bool> AddRoleAsync(string userName, string role, CancellationToken cancellationToken = default)
    {
        if (!DvlUserRole.IsValidName(role))
            throw new ArgumentException(DvlUserRole.InvalidNameMessage, nameof(role));

        if (await FindAsync(userName, cancellationToken) is not { } user)
            return false;

        var roles = await GetRolesAsync(user.Id, cancellationToken);
        if (roles.Any(existing => existing.Role == role))
            return true;

        var transaction = await dvlSql.BeginTransactionAsync(cancellationToken);
        try
        {
            // Databases that ignore case, like SQL Server by default, cannot store both
            foreach (var replaced in roles.Where(existing => IsSameRole(existing.Role, role)))
                await contexts.DeleteAsync(replaced, transaction, cancellationToken);

            await contexts.InsertAsync(new DvlUserRole { UserId = user.Id, Role = role }, transaction, cancellationToken);
        }
        catch (Exception exception)
        {
            await transaction.RollbackAsync(CancellationToken.None);

            // A simultaneous call may have added the role after the check above
            if (exception is DbException
                && (await GetRolesAsync(user.Id, cancellationToken)).Any(existing => existing.Role == role))
                return true;
            throw;
        }

        await transaction.CommitAsync(cancellationToken);
        return true;
    }

    public async Task<bool> RemoveRoleAsync(string userName, string role, CancellationToken cancellationToken = default)
    {
        if (await FindAsync(userName, cancellationToken) is not { } user)
            return false;

        var roles = await GetRolesAsync(user.Id, cancellationToken);
        foreach (var removed in roles.Where(existing => IsSameRole(existing.Role, role)))
            await contexts.DeleteAsync(removed, dvlSql, cancellationToken);
        return true;
    }

    private static bool IsSameRole(string left, string right) => string.Equals(left, right, StringComparison.OrdinalIgnoreCase);

    // The queries select columns, because reading whole entities compares column names case-sensitively in
    // Dvali.Orm 1.2.0 and finds nothing when PostgreSQL returns unquoted names in lowercase

    private async Task<DvlUser?> FindAsync(string userName, CancellationToken cancellationToken, IDvlSql? transaction = null)
    {
        var (id, name, email, passwordHash, createdAt) = await contexts.Create(transaction).Users.As(out var user)
            .Where(user.MemberExp(u => u.NormalizedUserName) == DvlUser.NormalizeUserName(userName))
            .Select(user.MemberExp(u => u.Id), user.MemberExp(u => u.UserName),
                user.MemberExp(u => u.Email), user.MemberExp(u => u.PasswordHash),
                user.MemberExp(u => u.CreatedAtUtc))
            .FirstOrDefaultAsync(token: cancellationToken);

        // No row gives a tuple of default values
        return passwordHash is null
            ? null
            : new DvlUser
            {
                Id = id,
                UserName = name,
                NormalizedUserName = DvlUser.NormalizeUserName(name),
                Email = email,
                NormalizedEmail = DvlUser.NormalizeEmail(email),
                PasswordHash = passwordHash,
                CreatedAtUtc = createdAt
            };
    }

    private async Task<List<DvlUserRole>> GetRolesAsync(int userId, CancellationToken cancellationToken) =>
        (await contexts.Create().UserRoles.As(out var role)
            .Where(role.MemberExp(r => r.UserId) == userId)
            .Select(role.MemberExp(r => r.Id), role.MemberExp(r => r.Role))
            .ToListAsync(token: cancellationToken))
        .Select(row => new DvlUserRole { Id = row.Item1, UserId = userId, Role = row.Item2 }).ToList();

    private DvlAccessToken CreateToken(DvlUser user, IEnumerable<string> roles)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var expires = now + options.Value.TokenLifetime;

        // ASP.NET Core maps these to ClaimTypes.NameIdentifier, ClaimTypes.Name and ClaimTypes.Role
        var identity = new ClaimsIdentity([
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, user.UserName),
            ..roles.Select(role => new Claim("role", role))
        ]);

        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Subject = identity,
            Issuer = options.Value.Issuer,
            Audience = options.Value.Audience,
            IssuedAt = now,
            NotBefore = now,
            Expires = expires,
            SigningCredentials = new SigningCredentials(CreateKey(options.Value), SecurityAlgorithms.HmacSha256)
        });

        return new DvlAccessToken(token, expires);
    }

    public static SymmetricSecurityKey CreateKey(DvlAuthorizationOptions options) =>
        new(Encoding.UTF8.GetBytes(options.Key));
}
