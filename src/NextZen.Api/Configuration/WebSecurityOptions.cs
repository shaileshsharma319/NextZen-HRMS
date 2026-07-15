using Microsoft.Extensions.Options;

namespace NextZen.Api.Configuration;

public sealed class WebSecurityOptions
{
    public const string SectionName = "WebSecurity";
    public string[] AllowedOrigins { get; init; } = [];
    public long MaxRequestBodyBytes { get; init; } = 1_048_576;
    public int AuthenticationRequestsPerMinute { get; init; } = 10;
    public string DataProtectionKeysPath { get; init; } = ".keys";
    public string TrustedProxyNetwork { get; init; } = "127.0.0.0/8";
}

public sealed class WebSecurityOptionsValidator(IHostEnvironment environment)
    : IValidateOptions<WebSecurityOptions>
{
    public ValidateOptionsResult Validate(string? name, WebSecurityOptions options)
    {
        var failures = new List<string>();
        if (options.MaxRequestBodyBytes is < 1024 or > 10_485_760)
            failures.Add("WebSecurity:MaxRequestBodyBytes must be between 1 KB and 10 MB.");
        if (options.AuthenticationRequestsPerMinute is < 1 or > 1000)
            failures.Add("WebSecurity:AuthenticationRequestsPerMinute must be between 1 and 1000.");
        if (string.IsNullOrWhiteSpace(options.DataProtectionKeysPath))
            failures.Add("WebSecurity:DataProtectionKeysPath is required.");
        if (!System.Net.IPNetwork.TryParse(options.TrustedProxyNetwork, out _))
            failures.Add("WebSecurity:TrustedProxyNetwork must be a valid CIDR network.");
        if (environment.IsProduction() && options.AllowedOrigins.Length == 0)
            failures.Add("At least one WebSecurity:AllowedOrigins value is required in production.");
        if (options.AllowedOrigins.Any(origin => origin == "*"))
            failures.Add("Wildcard CORS origins are not permitted.");
        return failures.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(failures);
    }
}
