using System.ComponentModel.DataAnnotations;
using System.Net.Mail;
using System.Text;

namespace Dvali.Orm.Authorization;

public class DvlAuthorizationOptions : IValidatableObject
{
    /// <summary>
    /// Add to your configuration with this section name to read it
    /// </summary>
    public const string SectionName = "DvlAuthorization";

    /// <summary>
    /// Secret that signs the tokens, at least 32 bytes. Whoever knows it can sign in as anyone.
    /// </summary>
    public string Key { get; set; } = string.Empty;

    [Required]
    public string Issuer { get; set; } = "Dvali.Orm.Authorization";

    [Required]
    public string Audience { get; set; } = "Dvali.Orm.Authorization";

    /// <summary>
    /// How long a token is valid. Role changes take effect with the next token.
    /// </summary>
    public TimeSpan TokenLifetime { get; set; } = TimeSpan.FromHours(1);

    /// <summary>
    /// Database schema of the tables
    /// </summary>
    [Required, RegularExpression("^[A-Za-z_][A-Za-z0-9_]{0,62}$")]
    public string Schema { get; set; } = "auth";

    /// <summary>
    /// Whether to create the schema and tables at startup when they do not exist
    /// </summary>
    public bool CreateTables { get; set; } = true;

    /// <summary>
    /// Roles that every newly registered user gets
    /// </summary>
    public List<string> DefaultRoles { get; set; } = [];

    /// <summary>
    /// Only addresses of this domain can register, for example "@dvali.com". Leave empty to accept every address.
    /// Subdomains do not match.
    /// </summary>
    public string? OrganizationEmailDomain { get; set; }

    /// <summary>
    /// The page of your application where users choose a new password, for example
    /// "https://app.dvali.com/reset-password". Emailed links are this address with a token parameter.
    /// Leave empty to turn password reset off.
    /// </summary>
    public string? ResetPasswordUrl
    {
        get => _resetPasswordUrl;
        set => _resetPasswordUrl = string.IsNullOrWhiteSpace(value) ? null : value;
    }

    private string? _resetPasswordUrl;

    /// <summary>
    /// How long a password reset link works
    /// </summary>
    public TimeSpan ResetLinkLifetime { get; set; } = TimeSpan.FromHours(1);

    /// <summary>
    /// The mail server that sends password reset links
    /// </summary>
    public DvlSmtpOptions Smtp { get; set; } = new();

    /// <summary>
    /// The domain with one @ in front, or null when every address is accepted
    /// </summary>
    internal string? RequiredEmailEnding =>
        string.IsNullOrWhiteSpace(OrganizationEmailDomain) ? null
        : OrganizationEmailDomain.StartsWith('@') ? OrganizationEmailDomain
        : $"@{OrganizationEmailDomain}";

    // Valid addresses have one @, so this compares the whole domain
    internal bool AllowsEmail(string email) =>
        RequiredEmailEnding is not { } ending || email.EndsWith(ending, StringComparison.OrdinalIgnoreCase);

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Encoding.UTF8.GetByteCount(Key) < 32)
            yield return new ValidationResult(
                $"{SectionName}:{nameof(Key)} must be a secret of at least 32 bytes. Keep it out of source control, for example: " +
                $"dotnet user-secrets set \"{SectionName}:{nameof(Key)}\" \"<random value>\"", [nameof(Key)]);

        if (TokenLifetime <= TimeSpan.Zero)
            yield return new ValidationResult(
                $"{SectionName}:{nameof(TokenLifetime)} must be positive.", [nameof(TokenLifetime)]);

        if (RequiredEmailEnding is { } ending && !DvlEmailAttribute.IsValidAddress($"a{ending}"))
            yield return new ValidationResult(
                $"{SectionName}:{nameof(OrganizationEmailDomain)} must be a domain like @dvali.com.",
                [nameof(OrganizationEmailDomain)]);

        if (ResetPasswordUrl is not null
            && !(Uri.TryCreate(ResetPasswordUrl, UriKind.Absolute, out var url) && url.Scheme is "http" or "https"))
            yield return new ValidationResult(
                $"{SectionName}:{nameof(ResetPasswordUrl)} must be a full address like https://app.dvali.com/reset-password.",
                [nameof(ResetPasswordUrl)]);

        if (ResetLinkLifetime <= TimeSpan.Zero)
            yield return new ValidationResult(
                $"{SectionName}:{nameof(ResetLinkLifetime)} must be positive.", [nameof(ResetLinkLifetime)]);

        if (!string.IsNullOrWhiteSpace(Smtp.From) && !MailAddress.TryCreate(Smtp.From, out _))
            yield return new ValidationResult(
                $"{SectionName}:{nameof(Smtp)}:{nameof(Smtp.From)} is not a valid email address.", [nameof(Smtp)]);

        if (Smtp.Port is < 1 or > 65535)
            yield return new ValidationResult(
                $"{SectionName}:{nameof(Smtp)}:{nameof(Smtp.Port)} must be between 1 and 65535.", [nameof(Smtp)]);

        foreach (var role in DefaultRoles.Where(role => !DvlUserRole.IsValidName(role)))
            yield return new ValidationResult(
                $"{SectionName}:{nameof(DefaultRoles)} contains the invalid role name '{role}'.", [nameof(DefaultRoles)]);

        if (DefaultRoles.Contains(DvlUserRole.Admin, StringComparer.OrdinalIgnoreCase))
            yield return new ValidationResult(
                $"{SectionName}:{nameof(DefaultRoles)} must not contain '{DvlUserRole.Admin}', because then anyone " +
                "could register as an administrator.", [nameof(DefaultRoles)]);
    }
}

public class DvlSmtpOptions
{
    public string Host { get; set; } = string.Empty;

    public int Port { get; set; } = 587;

    /// <summary>
    /// Leave empty for a server without sign-in
    /// </summary>
    public string? UserName { get; set; }

    /// <summary>
    /// Keep it out of source control, like the key
    /// </summary>
    public string? Password { get; set; }

    /// <summary>
    /// Sender of the emails, for example "no-reply@dvali.com"
    /// </summary>
    public string From { get; set; } = string.Empty;

    /// <summary>
    /// Whether to encrypt the connection with STARTTLS
    /// </summary>
    public bool EnableSsl { get; set; } = true;
}
