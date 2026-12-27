using System.Reflection;
using System.Text.Json;
using DvlSql.Domain;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Dvali.Orm.PostgreSql.Api;

public static class ApiExtensions
{
    public static IMvcBuilder AddDvlJsonOptions(this IMvcBuilder builder)
    {
        return builder.AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.Converters.Add(
                new DvlFilterConverter());
            options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
            options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        });
    }

    public static IServiceCollection AddDvlApiExtensions<TContext>(
        this IServiceCollection services,
        IConfiguration configuration,
        params Assembly[] assembliesToScan)
        where TContext : DvlSqlDbContext
    {
        services.AddOptions<DvlSqlDbContextOptions>()
            .Bind(configuration.GetSection(DvlSqlDbContextOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        var options = GetAndValidateOptions(configuration);

        services.AddControllers().AddDvlJsonOptions();

        return services.AddDvlSqlPostgreSql<TContext>(options, assembliesToScan);
    }

    public static IServiceCollection AddDvlApiExtensions<TContext>(
        this IServiceCollection services,
        DvlSqlDbContextOptions options,
        params Assembly[] assembliesToScan)
        where TContext : DvlSqlDbContext
    {
        ValidateOptions(options);

        services.AddControllers().AddDvlJsonOptions();

        return services.AddDvlSqlPostgreSql<TContext>(options, assembliesToScan);
    }

    private static DvlSqlDbContextOptions GetAndValidateOptions(IConfiguration configuration)
    {
        var options = configuration.GetSection(DvlSqlDbContextOptions.SectionName)
            .Get<DvlSqlDbContextOptions>();

        ValidateOptions(options);

        return options!;
    }

    private static void ValidateOptions(DvlSqlDbContextOptions? options)
    {
        if (options == null)
            throw new InvalidOperationException(
                $"Configuration section '{DvlSqlDbContextOptions.SectionName}' is missing. " +
                $"Please add it to appsettings.json");

        if (string.IsNullOrWhiteSpace(options.ConnectionString))
            throw new InvalidOperationException(
                $"ConnectionString is required in '{DvlSqlDbContextOptions.SectionName}' configuration section");
    }
}