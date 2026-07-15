using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NextZen.Api.Authentication;
using NextZen.Infrastructure.Persistence;
using NextZen.Modules.Organization;
using Xunit;

namespace NextZen.IntegrationTests;

public sealed class NextZenApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, configuration) =>
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:PostgreSQL"] = "Host=localhost;Database=tests;Username=tests;Password=tests",
                ["ConnectionStrings:Redis"] = "localhost:6379",
                ["Jwt:Issuer"] = "NextZen.Tests",
                ["Jwt:Audience"] = "NextZen.Tests",
                ["Jwt:Key"] = new string('k', 80),
                ["Jwt:AccessTokenMinutes"] = "15",
                ["Jwt:RefreshTokenDays"] = "7",
                ["WebSecurity:AuthenticationRequestsPerMinute"] = "1000"
            }));
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();
            services.RemoveAll<AppDbContext>();
            services.AddDbContext<AppDbContext>(options => options
                .UseInMemoryDatabase($"nextzen-tests-{Guid.NewGuid()}")
                .ConfigureWarnings(warnings =>
                    warnings.Ignore(InMemoryEventId.TransactionIgnoredWarning)));
        });
    }
}

public sealed class AuthenticationFlowTests(NextZenApiFactory factory)
    : IClassFixture<NextZenApiFactory>
{
    [Fact]
    public async Task Register_Login_Refresh_AndLogout_WorkAsAFlow()
    {
        await AddTenantAsync();
        using var client = factory.CreateClient();
        var register = await client.PostAsJsonAsync("/api/auth/register", new RegisterRequest(
            "acme", "Ada", "Lovelace", "ada@example.test", "StrongPassword1!", null));
        Assert.Equal(HttpStatusCode.Created, register.StatusCode);
        var registered = await register.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(registered);
        Assert.NotEqual(registered.RefreshToken, TokenService.Hash(registered.RefreshToken));

        var login = await client.PostAsJsonAsync("/api/auth/login",
            new LoginRequest("acme", "ada@example.test", "StrongPassword1!"));
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        var loggedIn = await login.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(loggedIn);

        var refresh = await client.PostAsJsonAsync("/api/auth/refresh",
            new RefreshRequest(loggedIn.RefreshToken));
        Assert.Equal(HttpStatusCode.OK, refresh.StatusCode);
        var rotated = await refresh.Content.ReadFromJsonAsync<IssuedTokens>();
        Assert.NotNull(rotated);
        Assert.NotEqual(loggedIn.RefreshToken, rotated.RefreshToken);

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", rotated.AccessToken);
        var forbiddenRevoke = await client.PostAsJsonAsync("/api/auth/revoke",
            new RevokeTokenRequest(rotated.RefreshToken));
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenRevoke.StatusCode);

        var logout = await client.PostAsJsonAsync("/api/auth/logout",
            new RevokeTokenRequest(rotated.RefreshToken));
        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);

        var reused = await client.PostAsJsonAsync("/api/auth/refresh",
            new RefreshRequest(loggedIn.RefreshToken));
        Assert.Equal(HttpStatusCode.Unauthorized, reused.StatusCode);
    }

    [Fact]
    public async Task InvalidPassword_IsRejected()
    {
        await AddTenantAsync();
        using var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login",
            new LoginRequest("acme", "missing@example.test", "WrongPassword1!"));
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task RepeatedInvalidPasswords_LockTheAccount()
    {
        await AddTenantAsync();
        using var client = factory.CreateClient();
        var email = $"lock-{Guid.NewGuid():N}@example.test";
        var register = await client.PostAsJsonAsync("/api/auth/register", new RegisterRequest(
            "acme", "Locked", "User", email, "StrongPassword1!", null));
        Assert.Equal(HttpStatusCode.Created, register.StatusCode);

        for (var attempt = 0; attempt < 5; attempt++)
            await client.PostAsJsonAsync("/api/auth/login",
                new LoginRequest("acme", email, "WrongPassword1!"));

        var locked = await client.PostAsJsonAsync("/api/auth/login",
            new LoginRequest("acme", email, "StrongPassword1!"));
        Assert.Equal((HttpStatusCode)423, locked.StatusCode);
    }

    [Fact]
    public async Task ForgotPassword_DoesNotRevealUnknownAccounts()
    {
        await AddTenantAsync();
        using var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/forgot-password",
            new ForgotPasswordRequest("acme", "unknown@example.test"));
        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
    }

    private async Task AddTenantAsync()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        if (!await db.Tenants.IgnoreQueryFilters().AnyAsync(x => x.Slug == "acme"))
        {
            db.Tenants.Add(new Tenant { Name = "Acme", Slug = "acme" });
            await db.SaveChangesAsync();
        }
    }
}
