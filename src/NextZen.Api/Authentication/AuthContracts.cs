using System.ComponentModel.DataAnnotations;

namespace NextZen.Api.Authentication;

public sealed record RegisterRequest(
    [Required, MaxLength(100)] string TenantSlug,
    [Required, MaxLength(100)] string FirstName,
    [Required, MaxLength(100)] string LastName,
    [Required, EmailAddress, MaxLength(256)] string Email,
    [Required, MinLength(12), MaxLength(128)] string Password,
    [MaxLength(30)] string? CompanyCode);

public sealed record LoginRequest(
    [Required, MaxLength(100)] string TenantSlug,
    [Required, EmailAddress] string Email,
    [Required] string Password);

public sealed record RefreshRequest([Required] string RefreshToken);
public sealed record RevokeTokenRequest([Required] string RefreshToken);
public sealed record ChangePasswordRequest([Required] string CurrentPassword, [Required, MinLength(12)] string NewPassword);
public sealed record ForgotPasswordRequest([Required, MaxLength(100)] string TenantSlug, [Required, EmailAddress] string Email);
public sealed record ResetPasswordRequest([Required, MaxLength(100)] string TenantSlug, [Required, EmailAddress] string Email, [Required] string Token, [Required, MinLength(12)] string NewPassword);

public sealed record AuthResponse(
    string AccessToken,
    string RefreshToken,
    DateTimeOffset AccessTokenExpiresAt,
    UserProfileResponse User);

public sealed record UserProfileResponse(
    string Email,
    string FirstName,
    string LastName,
    string TenantSlug,
    string? CompanyCode,
    IReadOnlyCollection<string> Roles,
    IReadOnlyCollection<string> Permissions);
