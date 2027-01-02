using System.Threading.Channels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Dvali.Orm.Authorization;

/// <summary>
/// Addresses that asked for a link. Handling them after the response keeps the response time from telling which
/// addresses are registered.
/// </summary>
internal class PasswordResetQueue(ILogger<PasswordResetQueue> logger)
{
    private readonly Channel<string> _emails = Channel.CreateBounded<string>(1000);

    public void Add(string email)
    {
        if (!_emails.Writer.TryWrite(email))
            logger.LogWarning("Too many password reset requests are waiting. One was dropped.");
    }

    public IAsyncEnumerable<string> ReadAllAsync(CancellationToken token) => _emails.Reader.ReadAllAsync(token);
}

internal class PasswordResetBackgroundService(
    PasswordResetQueue queue,
    IServiceScopeFactory scopeFactory,
    IOptions<DvlAuthorizationOptions> options,
    ILogger<PasswordResetBackgroundService> logger) : BackgroundService
{
    // SmtpClient.Timeout does not apply to asynchronous calls
    private static readonly TimeSpan SendTimeout = TimeSpan.FromSeconds(30);

    public override Task StartAsync(CancellationToken cancellationToken)
    {
        if (options.Value.ResetPasswordUrl is null)
            return Task.CompletedTask;

        using (var scope = scopeFactory.CreateScope())
        {
            var smtp = options.Value.Smtp;
            if (scope.ServiceProvider.GetRequiredService<IDvlPasswordResetEmailSender>() is SmtpPasswordResetEmailSender
                && (string.IsNullOrWhiteSpace(smtp.Host) || string.IsNullOrWhiteSpace(smtp.From)))
                throw new OptionsValidationException(Options.DefaultName, typeof(DvlAuthorizationOptions),
                [
                    $"{DvlAuthorizationOptions.SectionName}:{nameof(DvlAuthorizationOptions.ResetPasswordUrl)} needs " +
                    $"{nameof(DvlAuthorizationOptions.Smtp)}:{nameof(smtp.Host)} and " +
                    $"{nameof(DvlAuthorizationOptions.Smtp)}:{nameof(smtp.From)}, or your own " +
                    $"{nameof(IDvlPasswordResetEmailSender)}."
                ]);
        }

        return base.StartAsync(cancellationToken);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var email in queue.ReadAllAsync(stoppingToken))
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken);
            timeout.CancelAfter(SendTimeout);
            try
            {
                using var scope = scopeFactory.CreateScope();
                await scope.ServiceProvider.GetRequiredService<DvlPasswordResetService>().SendLinkAsync(email, timeout.Token);
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogError(exception, "Sending a password reset link failed.");
            }
        }
    }
}
