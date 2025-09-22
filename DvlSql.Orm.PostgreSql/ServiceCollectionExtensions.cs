using Microsoft.Extensions.DependencyInjection;

namespace DvlSql.Orm.PostgreSql;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDvlSqlPostgreSql<T>(this IServiceCollection services,
        DvlSqlDbContextOptions options)
        where T : DvlSqlDbContext
    {
        services.AddSingleton(options);
        services.AddSingleton<IDvlSqlCache, InternalCache>();
        services.AddScoped<INameProvider, NameProvider>();
        services.AddSingleton(IDtoMapper.CreateDefault());
        services.AddDvlPostgreSql(new DvlSqlOptions { ConnectionString = options.ConnectionString });
        services.AddScoped<T>();
        return services;
    }
}