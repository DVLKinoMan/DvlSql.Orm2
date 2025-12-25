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
        services.AddHostedService<DbContextWarmupHostedService<T>>();
        services.AddScoped<T>();
        services.AddScoped(typeof(DvlSqlDbContext), typeof(T));
        services.AddScoped(typeof(IRepositoryBase<>), typeof(RepositoryBase<>));
        services.AddScoped(typeof(IRepositoryBase<,>), typeof(RepositoryBase<,>));
        services.AddScoped(typeof(IQueryDtoRepositoryBase<,>), typeof(QueryDtoRepositoryBase<,>));
        services.AddScoped(typeof(IQueryDtoRepositoryBase<,,>), typeof(QueryDtoRepositoryBase<,,>));
        services.AddScoped(typeof(ICommandDtoRepositoryBase<,>), typeof(CommandDtoRepositoryBase<,>));
        services.AddScoped(typeof(ICommandDtoRepositoryBase<,,>), typeof(CommandDtoRepositoryBase<,,>));
        return services;
    }
}