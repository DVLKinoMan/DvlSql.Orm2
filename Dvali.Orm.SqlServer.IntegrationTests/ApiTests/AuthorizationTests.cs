using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net.Sockets;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Dvali.Orm.Authorization;
using Dvali.Orm.SqlServer.Api;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.TestHost;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Dvali.Orm.SqlServer.IntegrationTests.ApiTests;

/// <summary>
/// Registration, login, password reset and roles, called over HTTP. Every test uses its own schema and drops it afterwards.
/// </summary>
[Trait("Category", "Database")]
public class AuthorizationTests : IAsyncLifetime
{
    private const string Key = "test-key-test-key-test-key-test-key";
    private const string Password = "correct horse";
    private const string NewPassword = "battery staple";
    private const string ResetUrl = "https://app.dvali.com/reset?lang=en";

    private readonly string _schema = $"auth_test_{Guid.NewGuid():N}";
    private WebApplication _app = null!;
    private HttpClient _client = null!;
    private readonly FakeEmailSender _emails = new();

    // Internal, so that the applications of other tests do not discover it
    [ApiController, Route("protected")]
    internal class ProtectedController(IDvlRepository<PersonDetail, Guid> repository)
        : DvlEndpointsControllerBase<PersonDetail, Guid>(repository), IDvlAuthorizedViewEndpoints, IDvlAuthorizedEditEndpoints
    {
        [HttpGet("me")]
        public IActionResult Me() => Ok(new
        {
            Id = User.FindFirstValue(ClaimTypes.NameIdentifier),
            User.Identity?.Name
        });
    }

    public async Task InitializeAsync()
    {
        _app = Build(_schema, sender: _emails, settings: ("ResetPasswordUrl", ResetUrl));
        await _app.StartAsync();
        _client = _app.GetTestClient();
    }

    public async Task DisposeAsync()
    {
        using (var scope = _app.Services.CreateScope())
        {
            var dvlSql = scope.ServiceProvider.GetRequiredService<IDvlSql>();
            await dvlSql.ExecuteSqlAsync($"DROP TABLE {Table("PasswordResets")}");
            await dvlSql.ExecuteSqlAsync($"DROP TABLE {Table("UserRoles")}");
            await dvlSql.ExecuteSqlAsync($"DROP TABLE {Table("Users")}");
            await dvlSql.ExecuteSqlAsync($"DROP SCHEMA {Quote(_schema)}");
        }

        await _app.DisposeAsync();
    }

    [Fact]
    public async Task Register_ThenLogin_ReturnsWorkingToken()
    {
        var registered = await PostAsync("register", "Ann", Password);
        Assert.Equal(HttpStatusCode.Created, registered.StatusCode);
        Assert.DoesNotContain("password", await registered.Content.ReadAsStringAsync(), StringComparison.OrdinalIgnoreCase);

        // User names ignore case
        await SignInAsync("ANN");
        var me = await _client.GetFromJsonAsync<JsonElement>("/protected/me");

        Assert.Equal("Ann", me.GetProperty("name").GetString());
        Assert.True(int.Parse(me.GetProperty("id").GetString()!) > 0);
    }

    [Theory]
    [InlineData("Ann", "wrong password")]
    [InlineData("Nobody", Password)]
    [InlineData("' OR '1'='1", Password)]
    [InlineData("Ann' --", Password)]
    public async Task Login_WithWrongCredentials_Returns401(string userName, string password)
    {
        await PostAsync("register", "Ann", Password);

        var response = await PostAsync("login", userName, password);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Contains("The user name or password is wrong.", await response.Content.ReadAsStringAsync());
    }

    [Theory]
    [InlineData("An", Password)]
    [InlineData("Ann Smith", Password)]
    [InlineData("'; DROP TABLE Users; --", Password)]
    [InlineData("Ann", "short")]
    [InlineData("Ann", null)]
    public async Task Register_WithInvalidInput_Returns400(string userName, string? password) =>
        Assert.Equal(HttpStatusCode.BadRequest, (await PostAsync("register", userName, password)).StatusCode);

    [Fact]
    public async Task Register_SameNameAtTheSameTime_CreatesOneUser()
    {
        var responses = await Task.WhenAll(Enumerable.Range(0, 20).Select(i =>
            PostAsync("register", i % 2 == 0 ? "ann" : "ANN", Password)));

        Assert.Single(responses, response => response.StatusCode == HttpStatusCode.Created);
        Assert.Equal(19, responses.Count(response => response.StatusCode == HttpStatusCode.Conflict));
    }

    [Fact]
    public async Task Register_CannotChooseRoles()
    {
        await _client.PostAsJsonAsync("/auth/register",
            new { userName = "Ann", email = "ann@dvali.com", password = Password, role = "Editing", roles = new[] { "Editing" } });
        await SignInAsync("Ann");

        Assert.Equal(HttpStatusCode.Forbidden, await EditAsync());
    }

    [Fact]
    public async Task Roles_ControlEndpoints()
    {
        Assert.Equal(HttpStatusCode.Unauthorized, await ViewAsync());

        // Viewing is the default role of this application
        await PostAsync("register", "Ann", Password);
        await SignInAsync("Ann");
        Assert.Equal(HttpStatusCode.OK, await ViewAsync());
        Assert.Equal(HttpStatusCode.Forbidden, await EditAsync());

        Assert.True(await UsersAsync(users => users.AddRoleAsync("ann", "Editing")));
        Assert.True(await UsersAsync(users => users.AddRoleAsync("ann", "Editing")));
        await SignInAsync("Ann");
        Assert.Equal(HttpStatusCode.OK, await EditAsync());
        Assert.Equal(HttpStatusCode.OK, await ViewAsync());

        Assert.True(await UsersAsync(users => users.RemoveRoleAsync("Ann", "Editing")));
        await SignInAsync("Ann");
        Assert.Equal(HttpStatusCode.Forbidden, await EditAsync());
        Assert.Equal(HttpStatusCode.OK, await ViewAsync());

        Assert.False(await UsersAsync(users => users.AddRoleAsync("Nobody", "Editing")));
        await Assert.ThrowsAsync<ArgumentException>(() => UsersAsync(users => users.AddRoleAsync("Ann", "A,B")));
    }

    [Fact]
    public async Task Admin_ManagesRolesOverHttp()
    {
        await RegisterAdminAsync();
        await PostAsync("register", "Ann", Password);

        await SignInAsync("Boss");
        Assert.Equal(HttpStatusCode.NoContent, await AddRoleAsync("ann", "Editing"));
        Assert.Equal(HttpStatusCode.NoContent, await AddRoleAsync("ann", "Editing"));
        await SignInAsync("Ann");
        Assert.Equal(HttpStatusCode.OK, await EditAsync());

        await SignInAsync("Boss");
        Assert.Equal(HttpStatusCode.NoContent, await RemoveRoleAsync("ann", "Editing"));
        Assert.Equal(HttpStatusCode.NoContent, await RemoveRoleAsync("ann", "Editing"));
        await SignInAsync("Ann");
        Assert.Equal(HttpStatusCode.Forbidden, await EditAsync());
        Assert.Equal(HttpStatusCode.OK, await ViewAsync());
    }

    [Fact]
    public async Task OnlyAdmin_ManagesRoles()
    {
        await RegisterAdminAsync();
        await PostAsync("register", "Ann", Password);

        Assert.Equal(HttpStatusCode.Unauthorized, await AddRoleAsync("Ann", "Admin"));
        Assert.Equal(HttpStatusCode.Unauthorized, await RemoveRoleAsync("Boss", "Admin"));

        await UsersAsync(users => users.AddRoleAsync("Ann", "admin"));
        await SignInAsync("Ann");
        Assert.Equal(HttpStatusCode.Forbidden, await AddRoleAsync("Ann", "Admin"));
        Assert.Equal(HttpStatusCode.Forbidden, await RemoveRoleAsync("Boss", "Admin"));
        Assert.Equal(["Admin", "Viewing"], await RolesAsync("Boss"));
        Assert.Equal(["Viewing", "admin"], await RolesAsync("Ann"));
    }

    [Fact]
    public async Task FormerAdmin_CannotUseOldToken()
    {
        await RegisterAdminAsync();
        await SignInAsync("Boss");
        Assert.Equal(HttpStatusCode.NoContent, await RemoveRoleAsync("Boss", "Admin"));

        Assert.Equal(HttpStatusCode.Forbidden, await AddRoleAsync("Boss", "Admin"));
        Assert.Equal(HttpStatusCode.Forbidden, await RemoveRoleAsync("Boss", "Viewing"));
        Assert.Equal(["Viewing"], await RolesAsync("Boss"));
    }

    [Fact]
    public async Task ManagingRoles_HandlesUnusualInput()
    {
        await RegisterAdminAsync();
        await PostAsync("register", "a.b+c@d", Password);
        await SignInAsync("Boss");

        Assert.Equal(HttpStatusCode.NotFound, await AddRoleAsync("Nobody", "Editing"));
        Assert.Equal(HttpStatusCode.NotFound, await RemoveRoleAsync("Nobody", "Editing"));
        foreach (var invalid in new[] { null, "", " ", "A,B", " A", new string('a', 101) })
            Assert.Equal(HttpStatusCode.BadRequest, await AddRoleAsync("Boss", invalid));
        Assert.Equal(HttpStatusCode.BadRequest, await RemoveRoleAsync("Boss", ""));

        const string odd = "A/b %2F & '; --";
        Assert.Equal(HttpStatusCode.NoContent, await AddRoleAsync("a.b+c@d", odd));
        Assert.Equal([odd, "Viewing"], await RolesAsync("a.b+c@d"));
        Assert.Equal(HttpStatusCode.NoContent, await RemoveRoleAsync("a.b+c@d", odd));

        // A role that differs only in case is replaced
        Assert.Equal(HttpStatusCode.NoContent, await AddRoleAsync("a.b+c@d", "viewing"));
        Assert.Equal(["viewing"], await RolesAsync("a.b+c@d"));
    }

    [Fact]
    public async Task AddRole_AtTheSameTime_AddsItOnce()
    {
        await RegisterAdminAsync();
        await SignInAsync("Boss");

        var statuses = await Task.WhenAll(Enumerable.Range(0, 20).Select(_ => AddRoleAsync("Boss", "Editing")));

        Assert.All(statuses, status => Assert.Equal(HttpStatusCode.NoContent, status));
        Assert.Equal(["Admin", "Editing", "Viewing"], await RolesAsync("Boss"));
    }

    [Theory]
    [InlineData("other-key-other-key-other-key-other", 1)]
    [InlineData(Key, -2)]
    public async Task ForgedOrExpiredTokens_AreRejected(string key, int hours)
    {
        await PostAsync("register", "Ann", Password);
        await using var other = Build(_schema, key, new FixedOffsetTime(TimeSpan.FromHours(hours - 1)));
        await other.StartAsync();
        var response = await other.GetTestClient().PostAsJsonAsync("/auth/login", new { userName = "Ann", password = Password });
        UseToken((await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("accessToken").GetString()!);

        Assert.Equal(HttpStatusCode.Unauthorized, await ViewAsync());
    }

    [Fact]
    public async Task Restart_KeepsUsers()
    {
        await PostAsync("register", "Ann", Password);
        await using var restarted = Build(_schema);
        await restarted.StartAsync();

        var response = await restarted.GetTestClient().PostAsJsonAsync("/auth/login", new { userName = "Ann", password = Password });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Theory]
    [InlineData("", "auth")]
    [InlineData("short", "auth")]
    [InlineData(Key, "auth; DROP TABLE x")]
    public async Task InvalidOptions_FailAtStartup(string key, string schema)
    {
        await using var app = Build(schema, key);

        await Assert.ThrowsAsync<OptionsValidationException>(() => app.StartAsync());
    }

    [Fact]
    public async Task AdminAsDefaultRole_FailsAtStartup()
    {
        await using var app = Build(_schema, defaultRole: "Admin");

        await Assert.ThrowsAsync<OptionsValidationException>(() => app.StartAsync());
    }

    [Fact]
    public async Task Register_WithTakenEmail_Returns409()
    {
        Assert.Equal(HttpStatusCode.Created, (await PostAsync("register", "Ann", Password, "ann@dvali.com")).StatusCode);

        var response = await PostAsync("register", "Other", Password, "ANN@Dvali.com");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Contains("The email address is taken.", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Register_SameEmailAtTheSameTime_CreatesOneUser()
    {
        var responses = await Task.WhenAll(Enumerable.Range(0, 20).Select(i =>
            PostAsync("register", $"user{i}", Password, i % 2 == 0 ? "ann@dvali.com" : "ANN@dvali.com")));

        Assert.Single(responses, response => response.StatusCode == HttpStatusCode.Created);
        Assert.Equal(19, responses.Count(response => response.StatusCode == HttpStatusCode.Conflict));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("ann")]
    [InlineData("ann@dvali")]
    [InlineData("ann @dvali.com")]
    [InlineData("a@b@dvali.com")]
    [InlineData("Ann <ann@dvali.com>")]
    [InlineData("ann@dvali.com\n")]
    [InlineData("ann@dvali.com,eve@evil.com")]
    public async Task Register_WithInvalidEmail_Returns400(string? email) =>
        Assert.Equal(HttpStatusCode.BadRequest,
            (await _client.PostAsJsonAsync("/auth/register", new { userName = "Ann", email, password = Password })).StatusCode);

    [Theory]
    [InlineData("@dvali.com")]
    [InlineData("dvali.com")]
    public async Task OrganizationEmailDomain_LimitsRegistration(string domain)
    {
        await using var app = Build(_schema, settings: ("OrganizationEmailDomain", domain));
        await app.StartAsync();
        _client = app.GetTestClient();

        Assert.Equal(HttpStatusCode.Created, (await PostAsync("register", "Davit", Password, "davit@dvali.com")).StatusCode);
        Assert.Equal(HttpStatusCode.Created, (await PostAsync("register", "Ann", Password, "ann@DVALI.com")).StatusCode);
        foreach (var email in new[]
                     { "eve@gmail.com", "eve@evil-dvali.com", "eve@sub.dvali.com", "eve@dvali.com.evil.com", "dvali.com@evil.com" })
        {
            var response = await PostAsync("register", "Eve", Password, email);
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.Contains("must end with @dvali.com", await response.Content.ReadAsStringAsync());
        }
    }

    [Fact]
    public async Task ForgottenPassword_IsResetWithEmailedLink()
    {
        await PostAsync("register", "Ann", Password, "Ann@dvali.com");
        await PostAsync("register", "Bob", Password, "bob@dvali.com");

        var token = await RequestTokenAsync("ANN@dvali.com");
        var email = Assert.Single(_emails.Sent);
        Assert.Equal(("Ann@dvali.com", "Ann"), (email.To, email.UserName));
        Assert.StartsWith(ResetUrl + "&token=", email.Link);

        // An invalid password does not use up the link
        Assert.Equal(HttpStatusCode.BadRequest, await ResetAsync(token, "short"));
        Assert.Equal(HttpStatusCode.BadRequest, await ResetAsync(token + "x"));
        Assert.Equal(HttpStatusCode.OK, (await PostAsync("login", "Ann", Password)).StatusCode);

        Assert.Equal(HttpStatusCode.NoContent, await ResetAsync(token));
        Assert.Equal(HttpStatusCode.Unauthorized, (await PostAsync("login", "Ann", Password)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await PostAsync("login", "Ann", NewPassword)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await PostAsync("login", "Bob", Password)).StatusCode);

        Assert.Equal(HttpStatusCode.BadRequest, await ResetAsync(token, "another password"));
        Assert.Equal(HttpStatusCode.OK, (await PostAsync("login", "Ann", NewPassword)).StatusCode);
    }

    [Fact]
    public async Task ForgotPassword_DoesNotRevealUnknownEmail()
    {
        await PostAsync("register", "Ann", Password, "ann@dvali.com");

        var unknown = await ForgotAsync("nobody@dvali.com");
        var known = await ForgotAsync("ann@dvali.com");
        // A second email within a minute is not sent either
        var repeated = await ForgotAsync("ann@dvali.com");
        await PostAsync("register", "Bob", Password, "bob@dvali.com");
        await ForgotAsync("bob@dvali.com");

        // Requests are handled in order, so nothing else can follow Bob's email
        await _emails.WaitAsync(2);
        Assert.Equal(["ann@dvali.com", "bob@dvali.com"], _emails.Sent.Select(email => email.To));
        foreach (var response in new[] { unknown, known, repeated })
        {
            Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
            Assert.Empty(await response.Content.ReadAsStringAsync());
        }

        Assert.Equal(HttpStatusCode.BadRequest, (await ForgotAsync("no address")).StatusCode);
    }

    [Fact]
    public async Task ResetLink_UsedAtTheSameTime_WorksOnce()
    {
        await PostAsync("register", "Ann", Password, "ann@dvali.com");
        var token = await RequestTokenAsync("ann@dvali.com");

        var statuses = await Task.WhenAll(Enumerable.Range(0, 20).Select(i => ResetAsync(token, $"new password {i}")));

        var used = Assert.Single(Enumerable.Range(0, 20), i => statuses[i] == HttpStatusCode.NoContent);
        Assert.Equal(19, statuses.Count(status => status == HttpStatusCode.BadRequest));
        Assert.Equal(HttpStatusCode.OK, (await PostAsync("login", "Ann", $"new password {used}")).StatusCode);
    }

    [Fact]
    public async Task ResetLinks_StopWorking()
    {
        await PostAsync("register", "Ann", Password, "ann@dvali.com");
        var first = await RequestTokenAsync("ann@dvali.com");

        await using (var hourLater = Build(_schema, time: new FixedOffsetTime(TimeSpan.FromHours(1)), sender: _emails))
        {
            await hourLater.StartAsync();
            Assert.Equal(HttpStatusCode.BadRequest, await ResetAsync(first, client: hourLater.GetTestClient()));
        }

        await using var minutesLater = Build(_schema, time: new FixedOffsetTime(TimeSpan.FromMinutes(2)), sender: _emails,
            settings: ("ResetPasswordUrl", ResetUrl));
        await minutesLater.StartAsync();
        var second = await RequestTokenAsync("ann@dvali.com", minutesLater.GetTestClient());

        // Using one link also ends the others
        Assert.Equal(HttpStatusCode.NoContent, await ResetAsync(second));
        Assert.Equal(HttpStatusCode.BadRequest, await ResetAsync(first));
    }

    [Fact]
    public async Task ForgotPassword_AfterFailedEmail_CanBeRepeatedAtOnce()
    {
        await PostAsync("register", "Ann", Password, "ann@dvali.com");
        _emails.Failures = 1;
        await ForgotAsync("ann@dvali.com");

        Assert.Equal(HttpStatusCode.NoContent, await ResetAsync(await RequestTokenAsync("ann@dvali.com")));
    }

    [Fact]
    public async Task PasswordReset_IsOffWithoutUrl()
    {
        await using var app = Build(_schema);
        await app.StartAsync();
        _client = app.GetTestClient();

        Assert.Equal(HttpStatusCode.Created, (await PostAsync("register", "Ann", Password, "ann@dvali.com")).StatusCode);
        Assert.Equal(HttpStatusCode.NotImplemented, (await ForgotAsync("ann@dvali.com")).StatusCode);
    }

    [Fact]
    public async Task ResetLink_IsSentWithSmtp()
    {
        using var server = new TcpListener(IPAddress.Loopback, 0);
        server.Start();
        var received = ReceiveEmailAsync(server);
        await using var app = Build(_schema, settings:
        [
            ("ResetPasswordUrl", ResetUrl), ("Smtp:Host", "127.0.0.1"), ("Smtp:EnableSsl", "false"),
            ("Smtp:Port", ((IPEndPoint)server.LocalEndpoint).Port.ToString()), ("Smtp:From", "Dvali <no-reply@dvali.com>")
        ]);
        await app.StartAsync();
        _client = app.GetTestClient();
        await PostAsync("register", "Ann", Password, "ann@dvali.com");

        await ForgotAsync("ann@dvali.com");
        var (commands, message) = await received.WaitAsync(TimeSpan.FromSeconds(20));

        Assert.Contains("MAIL FROM:<no-reply@dvali.com>", commands);
        Assert.Contains("RCPT TO:<ann@dvali.com>", commands);
        // The text is sent as quoted-printable
        var body = Regex.Replace(message.Replace("=\r\n", ""), "=([0-9A-F]{2})",
            match => ((char)Convert.ToByte(match.Groups[1].Value, 16)).ToString());
        var token = body.Split(ResetUrl + "&token=")[1].Split('\r')[0];
        Assert.Contains("within 60 minutes", body);
        Assert.Equal(HttpStatusCode.NoContent, await ResetAsync(token));
    }

    [Theory]
    [InlineData("ResetPasswordUrl", ResetUrl)] // without a mail server
    [InlineData("ResetPasswordUrl", "/reset")]
    [InlineData("ResetPasswordUrl", "javascript:alert(1)")]
    [InlineData("OrganizationEmailDomain", "dvali")]
    [InlineData("OrganizationEmailDomain", "me@dvali.com")]
    [InlineData("OrganizationEmailDomain", "@dvali.com, @other.com")]
    [InlineData("ResetLinkLifetime", "00:00:00")]
    [InlineData("Smtp:From", "nobody")]
    public async Task InvalidEmailOptions_FailAtStartup(string name, string value)
    {
        await using var app = Build(_schema, settings: (name, value));

        await Assert.ThrowsAsync<OptionsValidationException>(() => app.StartAsync());
    }

    private static WebApplication Build(
        string schema, string key = Key, TimeProvider? time = null, string defaultRole = "Viewing",
        IDvlPasswordResetEmailSender? sender = null, params (string Name, string Value)[] settings)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["DvlAuthorization:Key"] = key,
            ["DvlAuthorization:Schema"] = schema,
            ["DvlAuthorization:DefaultRoles:0"] = defaultRole
        });
        builder.Configuration.AddInMemoryCollection(
            settings.ToDictionary(setting => $"DvlAuthorization:{setting.Name}", setting => (string?)setting.Value));
        if (sender is not null)
            builder.Services.AddSingleton(sender);
        if (time is not null)
            builder.Services.AddSingleton(time);

        builder.Services.AddDvlApiExtensions<DbContext>(CreateOptions());
        builder.Services.AddDvlAuthorization(builder.Configuration);
        builder.Services.AddSingleton(EndpointRoleTests.FakeRepository.Create<IDvlRepository<PersonDetail, Guid>>());
        builder.Services.AddControllers()
            .AddApplicationPart(typeof(ProtectedController).Assembly)
            .ConfigureApplicationPartManager(manager =>
            {
                manager.FeatureProviders.Clear();
                manager.FeatureProviders.Add(new TestedControllers());
            });

        var app = builder.Build();
        app.MapControllers();
        return app;
    }

    private static DvlSqlDbContextOptions CreateOptions() => new(TestConfiguration.ConnectionString);

    private sealed class TestedControllers : ControllerFeatureProvider
    {
        protected override bool IsController(TypeInfo type) =>
            type == typeof(ProtectedController).GetTypeInfo() || type == typeof(DvlAuthorizationController).GetTypeInfo()
            || type == typeof(DvlUserRolesController).GetTypeInfo() || type == typeof(DvlPasswordController).GetTypeInfo();
    }

    private sealed class FixedOffsetTime(TimeSpan offset) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => base.GetUtcNow() + offset;
    }

    private sealed class FakeEmailSender : IDvlPasswordResetEmailSender
    {
        private readonly ConcurrentQueue<DvlPasswordResetEmail> _sent = new();

        public IEnumerable<DvlPasswordResetEmail> Sent => _sent;
        public int Failures { get; set; }

        public Task SendAsync(DvlPasswordResetEmail email, CancellationToken cancellationToken = default)
        {
            if (Failures-- > 0)
                throw new InvalidOperationException("The mail server is down.");
            _sent.Enqueue(email);
            return Task.CompletedTask;
        }

        public async Task WaitAsync(int count)
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20));
            while (_sent.Count < count)
                await Task.Delay(10, timeout.Token);
        }
    }

    /// <summary>
    /// A mail server for one email
    /// </summary>
    private static async Task<(string Commands, string Message)> ReceiveEmailAsync(TcpListener server)
    {
        using var client = await server.AcceptTcpClientAsync();
        using var reader = new StreamReader(client.GetStream(), Encoding.ASCII);
        await using var writer = new StreamWriter(client.GetStream(), Encoding.ASCII) { AutoFlush = true, NewLine = "\r\n" };
        var commands = new StringBuilder();
        var message = new StringBuilder();

        await writer.WriteLineAsync("220 test");
        while (await reader.ReadLineAsync() is { } command)
        {
            commands.AppendLine(command);
            if (command != "DATA")
            {
                await writer.WriteLineAsync("250 OK");
                continue;
            }

            await writer.WriteLineAsync("354 Go ahead");
            while (await reader.ReadLineAsync() is { } line && line != ".")
                // A dot at the start of a line is sent twice
                message.Append(line.StartsWith('.') ? line[1..] : line).Append("\r\n");
            await writer.WriteLineAsync("250 OK");
            break;
        }

        return (commands.ToString(), message.ToString());
    }

    private Task<HttpResponseMessage> PostAsync(string path, string userName, string? password, string? email = null) =>
        _client.PostAsJsonAsync($"/auth/{path}",
            new { userName, email = email ?? $"{Guid.NewGuid():N}@example.com", password });

    private Task<HttpResponseMessage> ForgotAsync(string email, HttpClient? client = null) =>
        (client ?? _client).PostAsJsonAsync("/auth/forgot-password", new { email });

    private async Task<string> RequestTokenAsync(string email, HttpClient? client = null)
    {
        var count = _emails.Sent.Count();
        Assert.Equal(HttpStatusCode.Accepted, (await ForgotAsync(email, client)).StatusCode);
        await _emails.WaitAsync(count + 1);
        return QueryHelpers.ParseQuery(new Uri(_emails.Sent.Last().Link).Query)["token"].ToString();
    }

    private async Task<HttpStatusCode> ResetAsync(string token, string newPassword = NewPassword, HttpClient? client = null) =>
        (await (client ?? _client).PostAsJsonAsync("/auth/reset-password", new { token, newPassword })).StatusCode;

    private async Task SignInAsync(string userName)
    {
        var response = await PostAsync("login", userName, Password);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        UseToken((await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("accessToken").GetString()!);
    }

    private void UseToken(string token) =>
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

    private async Task<HttpStatusCode> ViewAsync() =>
        (await _client.PostAsJsonAsync("/protected/Get/ByIds", new { ids = Array.Empty<Guid>() })).StatusCode is var status
        && status == HttpStatusCode.NoContent ? HttpStatusCode.OK : status;

    private async Task<HttpStatusCode> EditAsync() =>
        (await _client.PutAsJsonAsync("/protected/Update/Range", new { entities = Array.Empty<object>() })).StatusCode;

    private async Task RegisterAdminAsync()
    {
        await PostAsync("register", "Boss", Password);
        Assert.True(await UsersAsync(users => users.AddRoleAsync("Boss", "Admin")));
    }

    private async Task<HttpStatusCode> AddRoleAsync(string userName, string? role) =>
        (await _client.PostAsJsonAsync($"/auth/users/{Uri.EscapeDataString(userName)}/roles", new { role })).StatusCode;

    private async Task<HttpStatusCode> RemoveRoleAsync(string userName, string role) =>
        (await _client.DeleteAsync(
            $"/auth/users/{Uri.EscapeDataString(userName)}/roles?role={Uri.EscapeDataString(role)}")).StatusCode;

    private async Task<IEnumerable<string>> RolesAsync(string userName) =>
        (await UsersAsync(users => users.GetRolesAsync(userName)))!.Order(StringComparer.Ordinal);

    private async Task<T> UsersAsync<T>(Func<IDvlUserService, Task<T>> action)
    {
        using var scope = _app.Services.CreateScope();
        return await action(scope.ServiceProvider.GetRequiredService<IDvlUserService>());
    }

    private string Table(string name) => $"{Quote(_schema)}.{Quote(name)}";

    private static string Quote(string name) => CreateOptions().BracketsForNames ? $"\"{name}\"" : name;
}
