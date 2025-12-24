using System.Reflection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DvlSql.Orm.SqlServer;

internal sealed class DtoCacheWarmupHostedService(
    IDvlSqlCache cache, 
    IOptions<DvlSqlOrmOptions> dtoOptions,
    ILogger<DtoCacheWarmupHostedService> logger)
    : IHostedService
{
    private readonly IDvlSqlCache _cache = cache;
    private readonly DvlSqlOrmOptions _options = dtoOptions.Value;
    private readonly ILogger<DtoCacheWarmupHostedService> _logger = logger;

    public Task StartAsync(CancellationToken ct)
    {
        var assemblies = _options.AssembliesToScan.Distinct().ToArray();
        if (assemblies.Length == 0)
        {
            _logger.LogWarning("DTO warmup skipped: no assemblies configured to scan.");
            return Task.CompletedTask;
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
                if (t is not { IsClass: true, IsAbstract: false }) 
                    continue;
                if (!DtoScan.InheritsFromDtoBase(t))
                    continue;

                var entityType = DtoScan.GetEntityType(t);
                _cache.AddDto(t, entityType);
                added++;
            }
        }
        
        _logger.LogInformation("DTO cache warmup finished. Added {Count} DTO types.", added);
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken ct) => Task.CompletedTask;
}