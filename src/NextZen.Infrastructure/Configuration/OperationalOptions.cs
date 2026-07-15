using Microsoft.Extensions.Options;
using System.Net.Mail;

namespace NextZen.Infrastructure.Configuration;

public sealed class DatabaseOptions
{
    public const string SectionName = "Database";
    public bool ApplyMigrationsOnStartup { get; init; }
}

public sealed class ProductionSeedOptions
{
    public const string SectionName = "Seed";
    public bool Enabled { get; init; }
    public string TenantName { get; init; } = "Default Tenant";
    public string TenantSlug { get; init; } = "default";
    public string CompanyName { get; init; } = "Default Company";
    public string CompanyCode { get; init; } = "DEFAULT";
    public string BranchName { get; init; } = "Head Office";
    public string BranchCode { get; init; } = "HO";
    public string DepartmentName { get; init; } = "Human Resources";
    public string DepartmentCode { get; init; } = "HR";
    public string DesignationName { get; init; } = "Administrator";
    public string DesignationCode { get; init; } = "ADMIN";
    public string SuperAdminEmail { get; init; } = string.Empty;
    public string SuperAdminPassword { get; init; } = string.Empty;
    public string SuperAdminFirstName { get; init; } = "System";
    public string SuperAdminLastName { get; init; } = "Administrator";
}

public sealed class CleanupOptions
{
    public const string SectionName = "Cleanup";
    public int IntervalMinutes { get; init; } = 60;
    public int RefreshTokenRetentionDays { get; init; } = 30;
    public int AuditLogRetentionDays { get; init; } = 365;
    public int PasswordResetRetentionDays { get; init; } = 7;
}

public sealed class ProductionSeedOptionsValidator : IValidateOptions<ProductionSeedOptions>
{
    public ValidateOptionsResult Validate(string? name, ProductionSeedOptions options)
    {
        if (!options.Enabled) return ValidateOptionsResult.Success;
        var failures = new List<string>();
        if (string.IsNullOrWhiteSpace(options.TenantSlug)) failures.Add("Seed:TenantSlug is required.");
        if (string.IsNullOrWhiteSpace(options.CompanyCode)) failures.Add("Seed:CompanyCode is required.");
        if (!MailAddress.TryCreate(options.SuperAdminEmail, out _)) failures.Add("Seed:SuperAdminEmail must be valid.");
        if (options.SuperAdminPassword.Length < 12 ||
            !options.SuperAdminPassword.Any(char.IsUpper) ||
            !options.SuperAdminPassword.Any(char.IsLower) ||
            !options.SuperAdminPassword.Any(char.IsDigit) ||
            options.SuperAdminPassword.All(char.IsLetterOrDigit))
            failures.Add("Seed:SuperAdminPassword must satisfy the configured Identity password policy.");
        return failures.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(failures);
    }
}

public sealed class CleanupOptionsValidator : IValidateOptions<CleanupOptions>
{
    public ValidateOptionsResult Validate(string? name, CleanupOptions options) =>
        options.IntervalMinutes < 1 || options.AuditLogRetentionDays < 1 ||
        options.RefreshTokenRetentionDays < 1 || options.PasswordResetRetentionDays < 1
            ? ValidateOptionsResult.Fail("Cleanup intervals and retention periods must be positive.")
            : ValidateOptionsResult.Success;
}
