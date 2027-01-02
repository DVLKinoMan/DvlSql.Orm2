using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;

namespace Dvali.Orm.Authorization;

/// <param name="To">The address that the user registered with</param>
/// <param name="Link">Lets whoever opens it set a new password, so do not log it</param>
public record DvlPasswordResetEmail(string To, string UserName, string Link, TimeSpan LinkLifetime);

/// <summary>
/// Sends password reset links. Register your own implementation to change the text or the way emails are sent.
/// </summary>
public interface IDvlPasswordResetEmailSender
{
    Task SendAsync(DvlPasswordResetEmail email, CancellationToken cancellationToken = default);
}

internal class SmtpPasswordResetEmailSender(IOptions<DvlAuthorizationOptions> options) : IDvlPasswordResetEmailSender
{
    public async Task SendAsync(DvlPasswordResetEmail email, CancellationToken cancellationToken = default)
    {
        var smtp = options.Value.Smtp;
        using var message = new MailMessage(new MailAddress(smtp.From), new MailAddress(email.To))
        {
            Subject = "Reset your password",
            Body = $"""
                    Hello {email.UserName},

                    Open this link to set a new password:
                    {email.Link}

                    The link works once, within {(int)Math.Ceiling(email.LinkLifetime.TotalMinutes)} minutes. If you did not ask for it, ignore this email and your password stays the same.
                    """.ReplaceLineEndings("\r\n") // as email requires
        };

        using var client = new SmtpClient(smtp.Host, smtp.Port) { EnableSsl = smtp.EnableSsl };
        if (!string.IsNullOrEmpty(smtp.UserName))
            client.Credentials = new NetworkCredential(smtp.UserName, smtp.Password);

        await client.SendMailAsync(message, cancellationToken);
    }
}
