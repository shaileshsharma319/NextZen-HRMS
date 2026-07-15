using System.Net;
using System.Net.Mail;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;

namespace NextZen.Api.Authentication;

public sealed class SmtpOptions
{
    public const string SectionName = "Smtp";
    public string Host { get; init; } = string.Empty;
    public int Port { get; init; } = 587;
    public bool UseTls { get; init; } = true;
    public string Username { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public string FromAddress { get; init; } = string.Empty;
    public string ResetUrl { get; init; } = string.Empty;
}

public interface IPasswordResetEmailSender
{
    Task SendAsync(string email, string tenantSlug, string token, CancellationToken cancellationToken);
}

public sealed class SmtpPasswordResetEmailSender(IOptions<SmtpOptions> options)
    : IPasswordResetEmailSender
{
    private readonly SmtpOptions _options = options.Value;

    public async Task SendAsync(
        string email, string tenantSlug, string token, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_options.Host) ||
            string.IsNullOrWhiteSpace(_options.FromAddress) ||
            string.IsNullOrWhiteSpace(_options.ResetUrl))
            throw new InvalidOperationException("SMTP password-reset delivery is not configured.");

        var resetUrl = QueryHelpers.AddQueryString(_options.ResetUrl, new Dictionary<string, string?>
        {
            ["tenant"] = tenantSlug,
            ["email"] = email,
            ["token"] = token
        });
        using var message = new MailMessage(
            _options.FromAddress,
            email,
            "Reset your NextZen-HRMS password",
            $"A password reset was requested for your account. Use this link within one hour: {resetUrl}");
        using var client = new SmtpClient(_options.Host, _options.Port)
        {
            EnableSsl = _options.UseTls,
            Credentials = string.IsNullOrWhiteSpace(_options.Username)
                ? CredentialCache.DefaultNetworkCredentials
                : new NetworkCredential(_options.Username, _options.Password)
        };
        await client.SendMailAsync(message, cancellationToken);
    }
}
