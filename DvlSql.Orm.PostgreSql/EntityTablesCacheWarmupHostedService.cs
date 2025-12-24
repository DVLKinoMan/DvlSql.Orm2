using System.Reflection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DvlSql.Orm.PostgreSql;

internal sealed class EntityTablesCacheWarmupHostedService(
    IDvlSqlCache cache,
    IOptions<DvlSqlOrmOptions> dtoOptions,
    ILogger<EntityTablesCacheWarmupHostedService> logger)
    : IHostedService
{
    private readonly IDvlSqlCache _cache = cache;
    private readonly DvlSqlOrmOptions _options = dtoOptions.Value;
    private readonly ILogger<EntityTablesCacheWarmupHostedService> _logger = logger;

    public Task StartAsync(CancellationToken ct)
    {
        var assemblies = _options.AssembliesToScan.Distinct().ToArray();
        if (assemblies.Length == 0)
        {
            _logger.LogError("Entity tables cache warmup hosted service cannot be started.");
            throw new InvalidOperationException($"{nameof(DvlSqlOrmOptions.AssembliesToScan)}");
        }

        var added = 0;

        foreach (var asm in assemblies)
        {
            Type[] types;
            try
            {
                types = asm.GetTypes();
            }
            catch (ReflectionTypeLoadException ex)
            {
                types = ex.Types.Where(t => t != null).Cast<Type>().ToArray();
            }

            foreach (var t in types)
            {
                if (t is not { IsClass: true })
                    continue;
                if (!EntityTablesScan.InheritsFromDbContext(t))
                    continue;

                foreach (var prop in EntityTablesScan.GetDvlSqlDbSetProperties(t))
                {
                    _cache.AddTableName(prop);
                    added++;
                }
            }
        }

        _logger.LogInformation("Entity tables cache warmup finished. Added {Count} tables.", added);
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken ct) => Task.CompletedTask;
}