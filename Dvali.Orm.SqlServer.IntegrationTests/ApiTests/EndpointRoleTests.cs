using System.Net;
using System.Net.Http.Json;
using System.Reflection;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Dvali.Orm.SqlServer.Api;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Dvali.Orm.SqlServer.IntegrationTests.ApiTests;

/// <summary>
/// Endpoint interfaces of the base controllers, called over HTTP. The repositories are fake, so no database is needed.
/// </summary>
public class EndpointRoleTests
{
    private const string Ok = "ok";
    private const string Hidden = "hidden";

    private static readonly Dictionary<string, (HttpMethod Method, string Path)[]> Endpoints = new()
    {
        ["View"] = [(HttpMethod.Post, "Get/ById"), (HttpMethod.Post, "Get/ByIds"), (HttpMethod.Post, "Get/List")],
        ["Add"] = [(HttpMethod.Post, "Add"), (HttpMethod.Post, "Add/Range")],
        ["Edit"] = [(HttpMethod.Put, "Update"), (HttpMethod.Put, "Update/Range")],
        ["Delete"] = [(HttpMethod.Delete, "Remove"), (HttpMethod.Delete, "Remove/Range")]
    };

    // Controllers are internal, so that the applications of other tests do not discover them

    [ApiController, Route("test")]
    internal class AllController(IDvlRepository<PersonDetail, Guid> repository)
        : DvlControllerBase<PersonDetail, Guid>(repository);

    [ApiController, Route("test")]
    internal class NothingController(IDvlRepository<PersonDetail, Guid> repository)
        : DvlEndpointsControllerBase<PersonDetail, Guid>(repository);

    /// <summary>Viewing needs the default role, editing needs none, deleting needs custom roles, adding is off</summary>
    [ApiController, Route("test")]
    internal class MixedController(IDvlRepository<PersonDetail, Guid> repository)
        : DvlEndpointsControllerBase<PersonDetail, Guid>(repository),
            IDvlAuthorizedViewEndpoints, IDvlEditEndpoints, IDvlAuthorizedDeleteEndpoints
    {
        public static string DeleteRoles => "Admin, Manager";

        [HttpGet("custom")]
        public IActionResult Custom() => Ok();
    }

    [ApiController, Route("test")]
    internal class MixedDtoController(ICommandDtoRepository<CityCommandDto, City, int> repository)
        : DvlEndpointsControllerDtoBase<CityCommandDto, City, int>(repository),
            IDvlAuthorizedViewEndpoints, IDvlEditEndpoints, IDvlAuthorizedDeleteEndpoints
    {
        public static string DeleteRoles => "Admin, Manager";
    }

    [ApiController, Route("test")]
    internal class DefaultRolesController(IDvlRepository<PersonDetail, Guid> repository)
        : DvlEndpointsControllerBase<PersonDetail, Guid>(repository),
            IDvlAuthorizedViewEndpoints, IDvlAuthorizedAddEndpoints,
            IDvlAuthorizedEditEndpoints, IDvlAuthorizedDeleteEndpoints;

    /// <summary>An interface on the original base class must not be ignored</summary>
    [ApiController, Route("test")]
    internal class OriginalBaseController(IDvlRepository<PersonDetail, Guid> repository)
        : DvlControllerBase<PersonDetail, Guid>(repository), IDvlAuthorizedViewEndpoints;

    [Authorize, ApiController, Route("test")]
    internal class SignedInController(IDvlRepository<PersonDetail, Guid> repository)
        : DvlEndpointsControllerBase<PersonDetail, Guid>(repository), IDvlEditEndpoints;

    [ApiController, Route("test")]
    internal class EmptyRolesController(IDvlRepository<PersonDetail, Guid> repository)
        : DvlEndpointsControllerBase<PersonDetail, Guid>(repository), IDvlAuthorizedViewEndpoints
    {
        public static string ViewRoles => " , ";
    }

    [Theory]
    // Roles: null is an anonymous user, "Other" is a role that no controller uses
    [InlineData(typeof(AllController), null, Ok, Ok, Ok, Ok)]
    [InlineData(typeof(NothingController), "Viewing,Adding,Editing,Deleting", Hidden, Hidden, Hidden, Hidden)]
    [InlineData(typeof(MixedController), null, "401", Hidden, Ok, "401")]
    [InlineData(typeof(MixedController), "Other", "403", Hidden, Ok, "403")]
    [InlineData(typeof(MixedController), "Viewing", Ok, Hidden, Ok, "403")]
    [InlineData(typeof(MixedController), "Deleting", "403", Hidden, Ok, "403")]
    [InlineData(typeof(MixedController), "Admin", "403", Hidden, Ok, Ok)]
    [InlineData(typeof(MixedController), "Manager", "403", Hidden, Ok, Ok)]
    [InlineData(typeof(MixedDtoController), null, "401", Hidden, Ok, "401")]
    [InlineData(typeof(MixedDtoController), "Viewing", Ok, Hidden, Ok, "403")]
    [InlineData(typeof(MixedDtoController), "Manager", "403", Hidden, Ok, Ok)]
    [InlineData(typeof(DefaultRolesController), "Viewing", Ok, "403", "403", "403")]
    [InlineData(typeof(DefaultRolesController), "Adding", "403", Ok, "403", "403")]
    [InlineData(typeof(DefaultRolesController), "Editing", "403", "403", Ok, "403")]
    [InlineData(typeof(DefaultRolesController), "Deleting", "403", "403", "403", Ok)]
    [InlineData(typeof(OriginalBaseController), null, "401", Hidden, Hidden, Hidden)]
    [InlineData(typeof(SignedInController), null, Hidden, Hidden, "401", Hidden)]
    [InlineData(typeof(SignedInController), "Other", Hidden, Hidden, Ok, Hidden)]
    public async Task Endpoints_FollowInterfaces(
        Type controller, string? roles, string view, string add, string edit, string delete)
    {
        await using var app = await StartAsync(controller);
        using var client = app.GetTestClient();
        var expected = new Dictionary<string, string>
            { ["View"] = view, ["Add"] = add, ["Edit"] = edit, ["Delete"] = delete };

        foreach (var (kind, endpoints) in Endpoints)
        foreach (var (method, path) in endpoints)
        {
            using var request = new HttpRequestMessage(method, $"/test/{path}") { Content = JsonContent.Create(Body) };
            if (roles is not null)
                request.Headers.Add(HeaderAuthentication.Header, roles);
            using var response = await client.SendAsync(request);

            var actual = response.IsSuccessStatusCode ? Ok
                : response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.MethodNotAllowed ? Hidden
                : response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden ? ((int)response.StatusCode).ToString()
                : await response.Content.ReadAsStringAsync();
            Assert.Equal($"{path}: {expected[kind]}", $"{path}: {actual}");
        }
    }

    [Fact]
    public async Task OwnActions_StayExposed()
    {
        await using var app = await StartAsync(typeof(MixedController));
        using var response = await app.GetTestClient().GetAsync("/test/custom");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task EmptyRoles_FailAtStartup()
    {
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => StartAsync(typeof(EmptyRolesController)));

        Assert.Contains("ViewRoles is empty", exception.Message);
    }

    /// <summary>Contains the properties of every request type; each endpoint ignores the ones it does not know</summary>
    private static readonly object Body = new
    {
        ids = Array.Empty<int>(),
        filter = new { filterType = "PatternString", propertyPath = "Name", exact = (string?)null, pattern = "%" },
        pageIndex = 0,
        pageSize = 20,
        entity = new { middleName = "a", level = 1, biography = "b" },
        entities = Array.Empty<object>(),
        dto = new { name = "a" },
        dtos = Array.Empty<object>()
    };

    private static async Task<WebApplication> StartAsync(Type controller)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddAuthentication("Header")
            .AddScheme<AuthenticationSchemeOptions, HeaderAuthentication>("Header", null);
        builder.Services.AddControllers().AddDvlJsonOptions()
            .AddApplicationPart(controller.Assembly)
            .ConfigureApplicationPartManager(manager =>
            {
                manager.FeatureProviders.Clear();
                manager.FeatureProviders.Add(new SingleController(controller));
            });
        // These tests are about access, not about valid request bodies
        builder.Services.Configure<ApiBehaviorOptions>(options => options.SuppressModelStateInvalidFilter = true);
        builder.Services.AddSingleton(FakeRepository.Create<IDvlRepository<PersonDetail, Guid>>());
        builder.Services.AddSingleton(FakeRepository.Create<ICommandDtoRepository<CityCommandDto, City, int>>());

        var app = builder.Build();
        app.MapControllers();
        await app.StartAsync();
        return app;
    }

    private sealed class SingleController(Type type) : ControllerFeatureProvider
    {
        protected override bool IsController(TypeInfo typeInfo) => typeInfo == type.GetTypeInfo();
    }

    /// <summary>Signs the user in with the roles of a request header</summary>
    private sealed class HeaderAuthentication(
        IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
        : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        public const string Header = "X-Roles";

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.TryGetValue(Header, out var roles))
                return Task.FromResult(AuthenticateResult.NoResult());

            var claims = roles.ToString().Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(role => new Claim(ClaimTypes.Role, role));
            var user = new ClaimsPrincipal(new ClaimsIdentity(claims, Scheme.Name));
            return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(user, Scheme.Name)));
        }
    }

    /// <summary>Returns a completed task with a default result from every method</summary>
    public class FakeRepository : DispatchProxy
    {
        public static T Create<T>() where T : class => Create<T, FakeRepository>();

        protected override object? Invoke(MethodInfo? method, object?[]? args) =>
            typeof(FakeRepository).GetMethod(nameof(Completed), BindingFlags.NonPublic | BindingFlags.Static)!
                .MakeGenericMethod(method!.ReturnType.GetGenericArguments()[0])
                .Invoke(null, null);

        private static Task<T?> Completed<T>() => Task.FromResult<T?>(default);
    }
}
