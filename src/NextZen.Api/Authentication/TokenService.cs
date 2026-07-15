using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using NextZen.Api.Configuration;
using NextZen.Infrastructure.Persistence;
using NextZen.Modules.Identity;

namespace NextZen.Api.Authentication;

public sealed record IssuedTokens(
    string AccessToken,
    string RefreshToken,
    DateTimeOffset AccessTokenExpiresAt);

public sealed class TokenService(
    AppDbContext db,
    TimeProvider timeProvider,
    IOptions<JwtOptions> options)
{
    private readonly JwtOptions _options = options.Value;

    public async Task<IssuedTokens> IssueAsync(
        ApplicationUser user,
        string? ipAddress,
        CancellationToken cancellationToken,
        string? familyId = null)
    {
        var now = timeProvider.GetUtcNow();
        var roles = await db.UserRoles.IgnoreQueryFilters()
            .Where(link => link.UserId == user.Id)
            .Join(db.Roles, link => link.RoleId, role => role.Id, (_, role) => role.Name!)
            .ToListAsync(cancellationToken);
        var permissions = await db.RolePermissions
            .AsNoTracking()
            .Where(link => roles.Contains(link.Role.Name!))
            .Select(link => link.Permission.Name)
            .Distinct()
            .ToListAsync(cancellationToken);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new("tenant_id", user.TenantId.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));
        claims.AddRange(permissions.Select(permission => new Claim("permission", permission)));

        var expires = now.AddMinutes(_options.AccessTokenMinutes);
        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Key)),
            SecurityAlgorithms.HmacSha512);
        var jwt = new JwtSecurityToken(
            _options.Issuer,
            _options.Audience,
            claims,
            now.UtcDateTime,
            expires.UtcDateTime,
            credentials);

        var rawRefreshToken = Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(64));
        db.RefreshTokens.Add(new RefreshToken
        {
            TenantId = user.TenantId,
            UserId = user.Id,
            TokenHash = Hash(rawRefreshToken),
            FamilyId = familyId ?? Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(24)),
            ExpiresAt = now.AddDays(_options.RefreshTokenDays),
            CreatedAt = now,
            CreatedByIp = ipAddress
        });
        await db.SaveChangesAsync(cancellationToken);

        return new IssuedTokens(
            new JwtSecurityTokenHandler().WriteToken(jwt),
            rawRefreshToken,
            expires);
    }

    public async Task<IssuedTokens?> RotateAsync(
        string rawToken,
        string? ipAddress,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var hash = Hash(rawToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var current = await db.RefreshTokens.IgnoreQueryFilters()
            .Include(token => token.User)
            .SingleOrDefaultAsync(token => token.TokenHash == hash, cancellationToken);

        if (current is null) return null;
        if (current.RevokedAt is not null)
        {
            await RevokeFamilyAsync(current.FamilyId, now, ipAddress, "Refresh token reuse detected", cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return null;
        }
        if (!current.IsActive(now) || !current.User.IsActive || current.User.IsDeleted)
            return null;

        current.RevokedAt = now;
        current.RevokedByIp = ipAddress;
        current.RevocationReason = "Rotated";
        var issued = await IssueAsync(current.User, ipAddress, cancellationToken, current.FamilyId);
        current.ReplacedByTokenHash = Hash(issued.RefreshToken);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return issued;
    }

    public async Task<bool> RevokeAsync(
        string rawToken,
        Guid? requestingUserId,
        bool allowAnyUser,
        string? ipAddress,
        CancellationToken cancellationToken)
    {
        var token = await db.RefreshTokens.IgnoreQueryFilters()
            .SingleOrDefaultAsync(x => x.TokenHash == Hash(rawToken), cancellationToken);
        if (token is null || (!allowAnyUser && token.UserId != requestingUserId))
            return false;
        if (token.RevokedAt is null)
        {
            token.RevokedAt = timeProvider.GetUtcNow();
            token.RevokedByIp = ipAddress;
            token.RevocationReason = "Revoked";
            await db.SaveChangesAsync(cancellationToken);
        }
        return true;
    }

    public async Task RevokeAllForUserAsync(Guid userId, string reason, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var tokens = await db.RefreshTokens.IgnoreQueryFilters()
            .Where(x => x.UserId == userId && x.RevokedAt == null)
            .ToListAsync(cancellationToken);
        foreach (var token in tokens)
        {
            token.RevokedAt = now;
            token.RevocationReason = reason;
        }
        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task RevokeFamilyAsync(
        string familyId, DateTimeOffset now, string? ipAddress, string reason,
        CancellationToken cancellationToken)
    {
        var tokens = await db.RefreshTokens.IgnoreQueryFilters()
            .Where(x => x.FamilyId == familyId && x.RevokedAt == null)
            .ToListAsync(cancellationToken);
        foreach (var token in tokens)
        {
            token.RevokedAt = now;
            token.RevokedByIp = ipAddress;
            token.RevocationReason = reason;
        }
        await db.SaveChangesAsync(cancellationToken);
    }

    public static string Hash(string token) =>
        Convert.ToHexString(SHA512.HashData(Encoding.UTF8.GetBytes(token)));
}
