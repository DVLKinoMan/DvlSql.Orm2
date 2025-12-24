using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace DvlSql.Orm.PostgreSql;

internal sealed class DbContextWarmupHostedService<T>(
    IDvlSqlCache cache,
    ILogger<DbContextWarmupHostedService<T>> logger)
    : IHostedService
    where T : DvlSqlDbContext
{
    private readonly IDvlSqlCache _cache = cache;
    private readonly ILogger<DbContextWarmupHostedService<T>> _logger = logger;

    public Task StartAsync(CancellationToken ct)
    {
        var added = 0;

        foreach (var prop in EntityTablesScan.GetDvlSqlDbSetProperties<T>())
        {
            _cache.AddTableName(prop);
            added++;
        }

        _logger.LogInformation("Entity tables cache warmup finished. Added {Count} tables.", added);
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken ct) => Task.CompletedTask;
}