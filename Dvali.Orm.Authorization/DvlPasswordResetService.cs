using System.Security.Cryptography;
using System.Text;
using DvlSql;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;

namespace Dvali.Orm.Authorization;

public interface IDvlPasswordResetService
{
    /// <summary>
    /// Whether <see cref="DvlAuthorizationOptions.ResetPasswordUrl"/> is set
    /// </summary>
    bool IsEnabled { get; }

    /// <summary>
    /// Emails a reset link in the background if a user has this address. Returns at once and does not tell
    /// whether the address is known.
    /// </summary>
    void RequestReset(string email);

    /// <summary>
    /// Sets a new password with the token from a link. Returns false when the token is unknown, used or expired.
    /// </summary>
    Task<bool> ResetPasswordAsync(string token, string newPassword, CancellationToken cancellationToken = default);
}

internal class DvlPasswordResetService(
    AuthorizationDbContextFactory contexts,
    IDvlSql dvlSql,
    IPasswordHasher<DvlUser> passwordHasher,
    PasswordResetQueue queue,
    IDvlPasswordResetEmailSender sender,
    IOptions<DvlAuthorizationOptions> options,
    TimeProvider timeProvider) : IDvlPasswordResetService
{
    // Keeps others from flooding a mailbox
    private static readonly TimeSpan MinTimeBetweenEmails = TimeSpan.FromMinutes(1);

    public bool IsEnabled => options.Value.ResetPasswordUrl is not null;

    public void RequestReset(string email)
    {
        if (!IsEnabled)
            throw new InvalidOperationException(
                $"Set {DvlAuthorizationOptions.SectionName}:{nameof(DvlAuthorizationOptions.ResetPasswordUrl)} to use password reset.");

        queue.Add(email);
    }

    /// <summary>
    /// Creates a token and emails its link, unless nobody has this address or an email was sent just before
    /// </summary>
    public async Task SendLinkAsync(string email, CancellationToken cancellationToken)
    {
        var (userId, userName, address) = await contexts.Create().Users.As(out var user)
            .Where(user.MemberExp(u => u.NormalizedEmail) == DvlUser.NormalizeEmail(email))
            .Select(user.MemberExp(u => u.Id), user.MemberExp(u => u.UserName), user.MemberExp(u => u.Email))
            .FirstOrDefaultAsync(token: cancellationToken);
        if (address is null)
            return;

        var now = Now();
        var existing = await contexts.Create().PasswordResets.As(out var reset)
            .Where(reset.MemberExp(r => r.UserId) == userId)
            .Select(reset.MemberExp(r => r.Id), reset.MemberExp(r => r.CreatedAtUtc))
            .ToListAsync(token: cancellationToken);
        if (existing.Any(row => now - row.Item2 < MinTimeBetweenEmails))
            return;

        foreach (var (id, createdAt) in existing)
            if (IsExpired(createdAt, now))
                await contexts.DeleteAsync<DvlPasswordReset>(nameof(DvlPasswordReset.Id), id, dvlSql, cancellationToken);

        var token = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
        var created = new DvlPasswordReset { UserId = userId, TokenHash = Hash(token), CreatedAtUtc = now };
        await contexts.InsertAsync(created, dvlSql, cancellationToken);

        try
        {
            var link = QueryHelpers.AddQueryString(options.Value.ResetPasswordUrl!, "token", token);
            await sender.SendAsync(
                new DvlPasswordResetEmail(address, userName, link, options.Value.ResetLinkLifetime), cancellationToken);
        }
        catch
        {
            // Let the user ask again at once
            if (await FindAsync(created.TokenHash, CancellationToken.None) is { } unsent)
                await contexts.DeleteAsync<DvlPasswordReset>(
                    nameof(DvlPasswordReset.Id), unsent.Id, dvlSql, CancellationToken.None);
            throw;
        }
    }

    public async Task<bool> ResetPasswordAsync(string token, string newPassword, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(token);
        ArgumentException.ThrowIfNullOrEmpty(newPassword);

        if (await FindAsync(Hash(token), cancellationToken) is not { } reset || IsExpired(reset.CreatedAtUtc, Now()))
            return false;

        var passwordHash = passwordHasher.HashPassword(new DvlUser(), newPassword);

        bool isUnused;
        var transaction = await dvlSql.BeginTransactionAsync(cancellationToken);
        try
        {
            // The update locks the user, so when a link is used twice at the same time, the second use waits here
            // and then finds no token to delete
            await contexts.UpdatePasswordAsync(reset.UserId, passwordHash, transaction, cancellationToken);
            isUnused = await contexts.DeleteAsync<DvlPasswordReset>(
                nameof(DvlPasswordReset.Id), reset.Id, transaction, cancellationToken) == 1;
            if (isUnused)
                // Older links must not change the new password
                await contexts.DeleteAsync<DvlPasswordReset>(
                    nameof(DvlPasswordReset.UserId), reset.UserId, transaction, cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }

        if (isUnused)
            await transaction.CommitAsync(cancellationToken);
        else
            await transaction.RollbackAsync(CancellationToken.None);
        return isUnused;
    }

    private async Task<DvlPasswordReset?> FindAsync(string tokenHash, CancellationToken cancellationToken)
    {
        var (id, userId, createdAt) = await contexts.Create().PasswordResets.As(out var reset)
            .Where(reset.MemberExp(r => r.TokenHash) == tokenHash)
            .Select(reset.MemberExp(r => r.Id), reset.MemberExp(r => r.UserId), reset.MemberExp(r => r.CreatedAtUtc))
            .FirstOrDefaultAsync(token: cancellationToken);

        // No row gives a tuple of default values
        return id == 0
            ? null
            : new DvlPasswordReset { Id = id, UserId = userId, TokenHash = tokenHash, CreatedAtUtc = createdAt };
    }

    private bool IsExpired(DateTime createdAt, DateTime now) => now - createdAt >= options.Value.ResetLinkLifetime;

    // PostgreSQL's timestamp type does not accept values marked as UTC
    private DateTime Now() => DateTime.SpecifyKind(timeProvider.GetUtcNow().UtcDateTime, DateTimeKind.Unspecified);

    // The tokens are random, so unlike passwords they need no slow hash
    private static string Hash(string token) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
