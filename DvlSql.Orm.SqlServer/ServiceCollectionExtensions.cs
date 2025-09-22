using Microsoft.Extensions.DependencyInjection;

namespace DvlSql.Orm.SqlServer;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDvlSqlMS<T>(this IServiceCollection services,
        DvlSqlDbContextOptions options)
        where T : DvlSqlDbContext
    {
        services.AddSingleton(options);
        services.AddSingleton<IDvlSqlCache, InternalCache>();
        services.AddScoped<INameProvider, NameProvider>();
        services.AddSingleton(IDtoMapper.CreateDefault());
        services.AddDvlSqlMS(new DvlSqlOptions { ConnectionString = options.ConnectionString });
        services.AddScoped<T>();
        return services;
    }
}