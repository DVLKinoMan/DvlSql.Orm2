using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace DvlSql.Orm.PostgreSql;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDvlSqlPostgreSql<T>(this IServiceCollection services,
        DvlSqlDbContextOptions options,
        params Assembly[] assembliesToScan)
        where T : DvlSqlDbContext
    {
        services.AddSingleton(options);
        services.AddSingleton<IDvlSqlCache, InternalCache>();
        services.AddScoped<INameProvider, NameProvider>();
        services.AddSingleton<IDtoMapper, InternalDtoMapper>();
        services.AddDvlPostgreSql(new DvlSqlOptions { ConnectionString = options.ConnectionString });
        services.Configure<DvlSqlOrmOptions>(o =>
        {
            foreach (var a in assembliesToScan)
                o.AssembliesToScan.Add(a);
        });

        services.AddHostedService<DtoCacheWarmupHostedService>();
        services.AddHostedService<EntityTablesCacheWarmupHostedService>();
        services.AddScoped<T>();
        return services;
    }
}