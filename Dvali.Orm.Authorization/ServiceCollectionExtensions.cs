using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace Dvali.Orm.Authorization;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds the auth/register and auth/login endpoints, and accepts the tokens that auth/login returns.
    /// Adds auth/forgot-password and auth/reset-password, which need ResetPasswordUrl and a mail server.
    /// Also adds auth/users/{userName}/roles, where users with the Admin role manage the roles of all users.
    /// Uses the database registered with AddDvlApiExtensions, AddDvlSqlMS or AddDvlSqlPostgreSql.
    /// </summary>
    public static IServiceCollection AddDvlAuthorization(
        this IServiceCollection services,
        IConfiguration configuration,
        Action<DvlAuthorizationOptions>? configure = null)
    {
        var options = services.AddOptions<DvlAuthorizationOptions>()
            .Bind(configuration.GetSection(DvlAuthorizationOptions.SectionName));
        if (configure is not null)
            options.Configure(configure);
        options.ValidateDataAnnotations().ValidateOnStart();

        services.TryAddSingleton(TimeProvider.System);
        services.TryAddSingleton<IPasswordHasher<DvlUser>, PasswordHasher<DvlUser>>();
        services.AddScoped<TableNames>();
        services.AddScoped<AuthorizationDbContextFactory>();
        services.AddScoped<IDvlUserService, DvlUserService>();
        services.AddHostedService<TableCreationHostedService>();

        services.TryAddScoped<IDvlPasswordResetEmailSender, SmtpPasswordResetEmailSender>();
        services.AddScoped<DvlPasswordResetService>();
        services.AddScoped<IDvlPasswordResetService>(provider => provider.GetRequiredService<DvlPasswordResetService>());
        services.AddSingleton<PasswordResetQueue>();
        services.AddHostedService<PasswordResetBackgroundService>();

        services.AddControllers().AddApplicationPart(typeof(DvlAuthorizationController).Assembly);

        services.AddAuthorization();
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<DvlAuthorizationOptions>>((jwt, authorization) =>
            {
                jwt.TokenValidationParameters.ValidIssuer = authorization.Value.Issuer;
                jwt.TokenValidationParameters.ValidAudience = authorization.Value.Audience;
                jwt.TokenValidationParameters.IssuerSigningKey = DvlUserService.CreateKey(authorization.Value);
                jwt.TokenValidationParameters.ValidAlgorithms = ["HS256"];
            });

        return services;
    }
}
