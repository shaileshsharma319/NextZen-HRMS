using Microsoft.Extensions.Options;

namespace NextZen.Api.Configuration;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";
    public string Issuer { get; init; } = string.Empty;
    public string Audience { get; init; } = string.Empty;
    public string Key { get; init; } = string.Empty;
    public int AccessTokenMinutes { get; init; } = 15;
    public int RefreshTokenDays { get; init; } = 7;
}

public sealed class JwtOptionsValidator : IValidateOptions<JwtOptions>
{
    public ValidateOptionsResult Validate(string? name, JwtOptions options)
    {
        var failures = new List<string>();
        if (string.IsNullOrWhiteSpace(options.Issuer)) failures.Add("Jwt:Issuer is required.");
        if (string.IsNullOrWhiteSpace(options.Audience)) failures.Add("Jwt:Audience is required.");
        if (options.Key.Length < 64) failures.Add("Jwt:Key must contain at least 64 characters.");
        if (options.AccessTokenMinutes is < 1 or > 60) failures.Add("Jwt:AccessTokenMinutes must be between 1 and 60.");
        if (options.RefreshTokenDays is < 1 or > 30) failures.Add("Jwt:RefreshTokenDays must be between 1 and 30.");
        return failures.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(failures);
    }
}
