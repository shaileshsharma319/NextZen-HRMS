using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using NextZen.Modules.Identity;

namespace NextZen.Infrastructure.Persistence;

public interface ICurrentUserContext
{
    Guid? UserId { get; }
    Guid? TenantId { get; }
    bool IsSuperAdmin { get; }
}

public sealed class HttpCurrentUserContext(IHttpContextAccessor accessor) : ICurrentUserContext
{
    private ClaimsPrincipal? User => accessor.HttpContext?.User;

    public Guid? UserId => ParseClaim(ClaimTypes.NameIdentifier) ?? ParseClaim("sub");

    public Guid? TenantId => ParseClaim("tenant_id");

    public bool IsSuperAdmin =>
        User?.IsInRole(SystemRoles.SuperAdmin) == true;

    private Guid? ParseClaim(string type) =>
        Guid.TryParse(User?.FindFirstValue(type), out var value) ? value : null;
}
