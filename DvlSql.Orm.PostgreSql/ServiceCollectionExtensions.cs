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
        services.AddScoped(typeof(IDvlRepository<>), typeof(DvlRepositoryBase<>));
        services.AddScoped(typeof(IDvlRepository<,>), typeof(DvlRepositoryBase<,>));
        services.AddScoped(typeof(IQueryDtoRepository<,>), typeof(QueryDtoRepositoryBase<,>));
        services.AddScoped(typeof(IQueryDtoRepository<,,>), typeof(QueryDtoRepositoryBase<,,>));
        services.AddScoped(typeof(ICommandDtoRepository<,>), typeof(CommandDtoRepositoryBase<,>));
        services.AddScoped(typeof(ICommandDtoRepository<,,>), typeof(CommandDtoRepositoryBase<,,>));
        services.AddTransient(typeof(IOrmFilterVisitor<>), typeof(OrmSelectBuilder<>));
        return services;
    }
}