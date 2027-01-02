using System.Text;
using System.Text.Json.Serialization;
using DvlSql.Domain;

namespace Dvali.Orm.Authorization;

public class DvlUser : DvlSqlEntityBase<int>
{
    public const int MaxUserNameLength = 100;
    public const int MaxEmailLength = 254;
    internal const int MaxPasswordHashLength = 500;
    internal const int MinPasswordLength = 8;

    // Keeps hashing of huge inputs from being used to overload the server
    internal const int MaxPasswordLength = 128;

    public string UserName { get; set; } = null!;

    /// <summary>
    /// The user name in the form that is compared, so that "Ann" and "ann" are the same user
    /// </summary>
    public string NormalizedUserName { get; set; } = null!;

    public string Email { get; set; } = null!;

    /// <summary>
    /// The email address in the form that is compared. No two users have the same one.
    /// </summary>
    public string NormalizedEmail { get; set; } = null!;

    [JsonIgnore]
    public string PasswordHash { get; set; } = null!;

    public DateTime CreatedAtUtc { get; set; }

    internal static string NormalizeUserName(string userName) =>
        userName.Normalize(NormalizationForm.FormKC).ToUpperInvariant();

    internal static string NormalizeEmail(string email) => email.ToUpperInvariant();
}

/// <summary>
/// A password reset link that was emailed and not used yet
/// </summary>
internal class DvlPasswordReset : DvlSqlEntityBase<int>
{
    public const int TokenHashLength = 64;

    [ForeignKey(typeof(DvlUser))]
    public int UserId { get; set; }

    /// <summary>
    /// Only the hash is stored, so that reading the database does not give working links
    /// </summary>
    public string TokenHash { get; set; } = null!;

    public DateTime CreatedAtUtc { get; set; }
}

public class DvlUserRole : DvlSqlEntityBase<int>
{
    /// <summary>
    /// Users with this role can manage the roles of all users
    /// </summary>
    public const string Admin = "Admin";

    public const int MaxRoleLength = 100;
    internal const string InvalidNameMessage =
        "A role name must have 1 to 100 characters, without commas or surrounding spaces.";

    [ForeignKey(typeof(DvlUser))]
    public int UserId { get; set; }

    public string Role { get; set; } = null!;

    // Endpoints list their roles separated by commas, so a name with a comma could never match
    internal static bool IsValidName(string? role) =>
        !string.IsNullOrWhiteSpace(role) && role.Length <= MaxRoleLength && role == role.Trim() && !role.Contains(',');
}
