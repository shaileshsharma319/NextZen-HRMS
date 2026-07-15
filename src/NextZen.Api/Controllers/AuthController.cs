using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using NextZen.Api.Authentication;
using NextZen.Api.Authorization;
using NextZen.Infrastructure.Persistence;
using NextZen.Modules.Audit;
using NextZen.Modules.Identity;

namespace NextZen.Api.Controllers;

[ApiController]
[Route("api/auth")]
[EnableRateLimiting("authentication")]
public sealed class AuthController(
    AppDbContext db,
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    TokenService tokenService,
    IPasswordResetEmailSender resetEmailSender,
    ILogger<AuthController> logger) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("register")]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status201Created)]
    public async Task<IActionResult> Register(
        RegisterRequest request,
        CancellationToken cancellationToken)
    {
        var tenant = await db.Tenants.IgnoreQueryFilters()
            .SingleOrDefaultAsync(x => x.Slug == request.TenantSlug && x.IsActive && !x.IsDeleted, cancellationToken);
        if (tenant is null) return BadRequestProblem("The tenant is not available.");

        var normalizedEmail = userManager.NormalizeEmail(request.Email);
        if (await db.Users.IgnoreQueryFilters().AnyAsync(
                x => x.TenantId == tenant.Id && x.NormalizedEmail == normalizedEmail, cancellationToken))
            return ConflictProblem("An account with this email already exists.");

        Guid? companyId = null;
        if (!string.IsNullOrWhiteSpace(request.CompanyCode))
        {
            companyId = await db.Companies.IgnoreQueryFilters()
                .Where(x => x.TenantId == tenant.Id && x.Code == request.CompanyCode && x.IsActive && !x.IsDeleted)
                .Select(x => (Guid?)x.Id)
                .SingleOrDefaultAsync(cancellationToken);
            if (companyId is null) return BadRequestProblem("The company is not available.");
        }

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            TenantId = tenant.Id,
            CompanyId = companyId,
            UserName = request.Email.Trim(),
            Email = request.Email.Trim(),
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            EmailConfirmed = false,
            LockoutEnabled = true
        };
        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded) return IdentityProblem(result);

        var employeeRole = await db.Roles.SingleAsync(x => x.Name == SystemRoles.Employee, cancellationToken);
        db.UserRoles.Add(new ApplicationUserRole
        {
            TenantId = tenant.Id,
            UserId = user.Id,
            RoleId = employeeRole.Id
        });
        AddAudit(tenant.Id, user.Id, "auth.register");
        await db.SaveChangesAsync(cancellationToken);

        var tokens = await tokenService.IssueAsync(user, ClientIp(), cancellationToken);
        return StatusCode(StatusCodes.Status201Created,
            await BuildResponseAsync(user, tokens, cancellationToken));
    }

    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var tenantId = await db.Tenants.IgnoreQueryFilters()
            .Where(x => x.Slug == request.TenantSlug && x.IsActive && !x.IsDeleted)
            .Select(x => (Guid?)x.Id)
            .SingleOrDefaultAsync(cancellationToken);
        if (tenantId is null) return UnauthorizedProblem();

        var normalizedEmail = userManager.NormalizeEmail(request.Email);
        var user = await db.Users.IgnoreQueryFilters().SingleOrDefaultAsync(
            x => x.TenantId == tenantId && x.NormalizedEmail == normalizedEmail, cancellationToken);
        if (user is null || !user.IsActive || user.IsDeleted) return UnauthorizedProblem();

        var result = await signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
        if (result.IsLockedOut)
            return Problem(statusCode: StatusCodes.Status423Locked, title: "Account temporarily locked.");
        if (!result.Succeeded) return UnauthorizedProblem();

        var tokens = await tokenService.IssueAsync(user, ClientIp(), cancellationToken);
        await AddAuditAndSaveAsync(user.TenantId, user.Id, "auth.login", cancellationToken);
        return Ok(await BuildResponseAsync(user, tokens, cancellationToken));
    }

    [AllowAnonymous]
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(RefreshRequest request, CancellationToken cancellationToken)
    {
        var tokens = await tokenService.RotateAsync(request.RefreshToken, ClientIp(), cancellationToken);
        return tokens is null ? UnauthorizedProblem() : Ok(tokens);
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(RevokeTokenRequest request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserId();
        var revoked = await tokenService.RevokeAsync(
            request.RefreshToken, userId, false, ClientIp(), cancellationToken);
        if (!revoked) return NotFoundProblem("Refresh token was not found.");
        await AddAuditAndSaveAsync(CurrentTenantId(), userId, "auth.logout", cancellationToken);
        return NoContent();
    }

    [Authorize]
    [Authorize(Roles = SystemRoles.SuperAdmin + "," + SystemRoles.CompanyAdmin)]
    [Authorize(Policy = PermissionPolicy.Prefix + SystemPermissions.UsersManage)]
    [HttpPost("revoke")]
    public async Task<IActionResult> Revoke(RevokeTokenRequest request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserId();
        var revoked = await tokenService.RevokeAsync(
            request.RefreshToken, userId, User.IsInRole(SystemRoles.SuperAdmin), ClientIp(), cancellationToken);
        return revoked ? NoContent() : NotFoundProblem("Refresh token was not found.");
    }

    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword(
        ChangePasswordRequest request,
        CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(CurrentUserId().ToString());
        if (user is null) return UnauthorizedProblem();
        var result = await userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
        if (!result.Succeeded) return IdentityProblem(result);
        await tokenService.RevokeAllForUserAsync(user.Id, "Password changed", cancellationToken);
        await AddAuditAndSaveAsync(user.TenantId, user.Id, "auth.password_changed", cancellationToken);
        return NoContent();
    }

    [AllowAnonymous]
    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(
        ForgotPasswordRequest request,
        CancellationToken cancellationToken)
    {
        var user = await FindUserAsync(request.TenantSlug, request.Email, cancellationToken);
        if (user is not null && user.IsActive && !user.IsDeleted)
        {
            var token = await userManager.GeneratePasswordResetTokenAsync(user);
            var now = DateTimeOffset.UtcNow;
            var existingRequests = await db.PasswordResetRequests.IgnoreQueryFilters()
                .Where(x => x.UserId == user.Id && x.UsedAt == null && x.ExpiresAt > now)
                .ToListAsync(cancellationToken);
            foreach (var existingRequest in existingRequests)
                existingRequest.UsedAt = now;
            db.PasswordResetRequests.Add(new PasswordResetRequest
            {
                TenantId = user.TenantId,
                UserId = user.Id,
                TokenHash = TokenService.Hash(token),
                CreatedAt = now,
                ExpiresAt = now.AddHours(1)
            });
            await db.SaveChangesAsync(cancellationToken);
            try
            {
                await resetEmailSender.SendAsync(
                    user.Email!, request.TenantSlug, token, cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Password reset delivery failed.");
            }
        }
        return Accepted(new { message = "If the account exists, password reset instructions will be sent." });
    }

    [AllowAnonymous]
    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(
        ResetPasswordRequest request,
        CancellationToken cancellationToken)
    {
        var user = await FindUserAsync(request.TenantSlug, request.Email, cancellationToken);
        if (user is null) return BadRequestProblem("The reset request is invalid or expired.");
        var now = DateTimeOffset.UtcNow;
        var resetRequest = await db.PasswordResetRequests.IgnoreQueryFilters()
            .SingleOrDefaultAsync(x => x.UserId == user.Id &&
                x.TokenHash == TokenService.Hash(request.Token) &&
                x.UsedAt == null && x.ExpiresAt > now, cancellationToken);
        if (resetRequest is null) return BadRequestProblem("The reset request is invalid or expired.");
        var result = await userManager.ResetPasswordAsync(user, request.Token, request.NewPassword);
        if (!result.Succeeded) return BadRequestProblem("The reset request is invalid or expired.");
        resetRequest.UsedAt = now;
        await tokenService.RevokeAllForUserAsync(user.Id, "Password reset", cancellationToken);
        await AddAuditAndSaveAsync(user.TenantId, user.Id, "auth.password_reset", cancellationToken);
        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType<UserProfileResponse>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Me(CancellationToken cancellationToken)
    {
        var user = await db.Users.AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == CurrentUserId(), cancellationToken);
        return user is null ? UnauthorizedProblem() : Ok(await BuildProfileAsync(user, cancellationToken));
    }

    private async Task<ApplicationUser?> FindUserAsync(
        string tenantSlug, string email, CancellationToken cancellationToken)
    {
        var normalizedEmail = userManager.NormalizeEmail(email);
        return await db.Users.IgnoreQueryFilters()
            .Where(user => user.NormalizedEmail == normalizedEmail)
            .Join(db.Tenants.IgnoreQueryFilters().Where(tenant => tenant.Slug == tenantSlug),
                user => user.TenantId, tenant => tenant.Id, (user, tenant) => user)
            .SingleOrDefaultAsync(cancellationToken);
    }

    private async Task<AuthResponse> BuildResponseAsync(
        ApplicationUser user, IssuedTokens tokens, CancellationToken cancellationToken) =>
        new(tokens.AccessToken, tokens.RefreshToken, tokens.AccessTokenExpiresAt,
            await BuildProfileAsync(user, cancellationToken));

    private async Task<UserProfileResponse> BuildProfileAsync(
        ApplicationUser user, CancellationToken cancellationToken)
    {
        var tenantSlug = await db.Tenants.IgnoreQueryFilters()
            .Where(x => x.Id == user.TenantId).Select(x => x.Slug).SingleAsync(cancellationToken);
        var companyCode = user.CompanyId is null ? null : await db.Companies.IgnoreQueryFilters()
            .Where(x => x.Id == user.CompanyId).Select(x => x.Code).SingleOrDefaultAsync(cancellationToken);
        var roles = await db.UserRoles.IgnoreQueryFilters()
            .Where(link => link.UserId == user.Id)
            .Join(db.Roles, link => link.RoleId, role => role.Id, (_, role) => role.Name!)
            .ToListAsync(cancellationToken);
        var permissions = await db.RolePermissions.AsNoTracking()
            .Where(x => roles.Contains(x.Role.Name!))
            .Select(x => x.Permission.Name).Distinct().ToListAsync(cancellationToken);
        return new UserProfileResponse(
            user.Email!, user.FirstName, user.LastName, tenantSlug, companyCode, roles, permissions);
    }

    private void AddAudit(Guid? tenantId, Guid? userId, string action) =>
        db.AuditLogs.Add(new AuditLog
        {
            TenantId = tenantId,
            UserId = userId,
            Action = action,
            EntityType = "Authentication",
            EntityId = userId?.ToString(),
            IpAddress = ClientIp(),
            OccurredAt = DateTimeOffset.UtcNow
        });

    private async Task AddAuditAndSaveAsync(
        Guid? tenantId, Guid? userId, string action, CancellationToken cancellationToken)
    {
        AddAudit(tenantId, userId, action);
        await db.SaveChangesAsync(cancellationToken);
    }

    private Guid CurrentUserId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!);

    private Guid? CurrentTenantId() =>
        Guid.TryParse(User.FindFirstValue("tenant_id"), out var value) ? value : null;

    private string? ClientIp() => HttpContext.Connection.RemoteIpAddress?.ToString();

    private ObjectResult UnauthorizedProblem() =>
        Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Invalid credentials.");

    private ObjectResult BadRequestProblem(string title) =>
        Problem(statusCode: StatusCodes.Status400BadRequest, title: title);

    private ObjectResult ConflictProblem(string title) =>
        Problem(statusCode: StatusCodes.Status409Conflict, title: title);

    private ObjectResult NotFoundProblem(string title) =>
        Problem(statusCode: StatusCodes.Status404NotFound, title: title);

    private ObjectResult IdentityProblem(IdentityResult result) =>
        Problem(
            statusCode: StatusCodes.Status400BadRequest,
            title: "The request could not be completed.",
            extensions: new Dictionary<string, object?>
            {
                ["errors"] = result.Errors.Select(x => x.Description).ToArray()
            });
}
