using System.ComponentModel.DataAnnotations;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace Dvali.Orm.Authorization;

/// <summary>
/// Accepts a plain address like ann@dvali.com, without a display name
/// </summary>
internal sealed partial class DvlEmailAttribute() : ValidationAttribute("The email address is not valid.")
{
    public override bool IsValid(object? value) => value is null || value is string email && IsValidAddress(email);

    public static bool IsValidAddress(string? email) =>
        email is { Length: <= DvlUser.MaxEmailLength } && Format().IsMatch(email) && MailAddress.TryCreate(email, out _);

    // The format of HTML email inputs, with at least one dot in the domain. Allows only ASCII, so that addresses
    // that look the same are the same.
    [GeneratedRegex(@"\A[A-Za-z0-9.!#$%&'*+/=?^_`{|}~-]+@[A-Za-z0-9](?:[A-Za-z0-9-]{0,61}[A-Za-z0-9])?" +
                    @"(?:\.[A-Za-z0-9](?:[A-Za-z0-9-]{0,61}[A-Za-z0-9])?)+\z", RegexOptions.CultureInvariant)]
    private static partial Regex Format();
}
