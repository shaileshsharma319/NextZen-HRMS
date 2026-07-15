using NextZen.Api.Authentication;
using NextZen.Api.Configuration;
using NextZen.Modules.Identity;
using NextZen.Infrastructure.Configuration;
using Xunit;

namespace NextZen.UnitTests;

public sealed class AuthenticationTests
{
    [Fact]
    public void RefreshTokenHash_IsDeterministic_AndDoesNotContainToken()
    {
        const string token = "a-raw-secret-refresh-token";
        var first = TokenService.Hash(token);
        var second = TokenService.Hash(token);

        Assert.Equal(first, second);
        Assert.DoesNotContain(token, first, StringComparison.Ordinal);
        Assert.Equal(128, first.Length);
    }

    [Fact]
    public void RefreshToken_IsActive_OnlyBeforeExpiryAndBeforeRevocation()
    {
        var now = DateTimeOffset.UtcNow;
        var token = new RefreshToken { ExpiresAt = now.AddMinutes(1) };

        Assert.True(token.IsActive(now));
        token.RevokedAt = now;
        Assert.False(token.IsActive(now));
    }

    [Fact]
    public void JwtValidator_RejectsShortSigningKeys()
    {
        var result = new JwtOptionsValidator().Validate(null, new JwtOptions
        {
            Issuer = "issuer",
            Audience = "audience",
            Key = "too-short"
        });

        Assert.True(result.Failed);
    }

    [Fact]
    public void ProductionSeedValidator_AllowsDisabledBootstrapWithoutCredentials()
    {
        var result = new ProductionSeedOptionsValidator()
            .Validate(null, new ProductionSeedOptions { Enabled = false });

        Assert.True(result.Succeeded);
    }

    [Fact]
    public void ProductionSeedValidator_RejectsWeakAdministratorConfiguration()
    {
        var result = new ProductionSeedOptionsValidator().Validate(null,
            new ProductionSeedOptions
            {
                Enabled = true,
                SuperAdminEmail = "invalid",
                SuperAdminPassword = "weak"
            });

        Assert.True(result.Failed);
    }
}
