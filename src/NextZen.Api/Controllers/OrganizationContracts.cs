using System.ComponentModel.DataAnnotations;

namespace NextZen.Api.Controllers;

public sealed record OrganizationItemResponse(Guid Id, Guid TenantId, Guid CompanyId, string Name, string Code, bool IsActive, Guid ConcurrencyToken, string? Address = null, string? TimeZone = null);
public sealed record CompanyResponse(Guid Id, Guid TenantId, string Name, string Code, bool IsActive, Guid ConcurrencyToken);
public sealed record CompanyRequest(Guid? TenantId, [Required, MaxLength(160)] string Name, [Required, MaxLength(32)] string Code, bool IsActive = true, Guid? ConcurrencyToken = null);
public sealed record OrganizationItemRequest(Guid CompanyId, [Required, MaxLength(160)] string Name, [Required, MaxLength(32)] string Code, bool IsActive = true, string? Address = null, string? TimeZone = null, Guid? ConcurrencyToken = null);
public sealed record HolidayRequest([Required, MaxLength(160)] string Name, DateOnly Date, bool IsOptional);
