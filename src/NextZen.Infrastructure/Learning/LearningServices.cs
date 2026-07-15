using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NextZen.Infrastructure.Employees;
using NextZen.Infrastructure.Performance;
using NextZen.Infrastructure.Persistence;
using NextZen.Modules.Learning;

namespace NextZen.Infrastructure.Learning;

public interface ILearningAccessScope
{
    Task<Guid?> CurrentEmployeeAsync(CancellationToken ct);
    Task<bool> CanAccessEmployeeAsync(Guid employeeId, bool broadAccess, CancellationToken ct);
    Task<Guid[]> ReportingTreeAsync(CancellationToken ct);
}

public sealed class LearningAccessScope(IPerformanceAccessScope hierarchy) : ILearningAccessScope
{
    public Task<Guid?> CurrentEmployeeAsync(CancellationToken ct) => hierarchy.CurrentEmployeeAsync(ct);
    public Task<Guid[]> ReportingTreeAsync(CancellationToken ct) => hierarchy.ReportingTreeAsync(ct);
    public async Task<bool> CanAccessEmployeeAsync(Guid employeeId, bool broadAccess, CancellationToken ct) =>
        broadAccess || (await hierarchy.ReportingTreeAsync(ct)).Contains(employeeId);
}

public interface ILearningRuleService
{
    decimal CalculateProgress(IEnumerable<(bool Required, decimal Percent)> lessons);
    decimal CalculateAssessment(decimal earned, decimal available);
    bool HasPassed(decimal percentage, decimal passingPercentage);
    void ValidateAttempt(int existingAttempts, int attemptLimit);
    void ValidateSubmissionWindow(DateTimeOffset startedAtUtc, DateTimeOffset nowUtc, int timeLimitMinutes);
}

public sealed class LearningRuleService : ILearningRuleService
{
    public decimal CalculateProgress(IEnumerable<(bool Required, decimal Percent)> lessons)
    {
        var required = lessons.Where(x => x.Required).ToArray();
        return required.Length == 0 ? 0 : Math.Round(required.Average(x => Math.Clamp(x.Percent, 0, 100)), 4, MidpointRounding.AwayFromZero);
    }
    public decimal CalculateAssessment(decimal earned, decimal available) => available <= 0 ? 0 : Math.Round(earned / available * 100m, 4, MidpointRounding.AwayFromZero);
    public bool HasPassed(decimal percentage, decimal passingPercentage) => percentage >= passingPercentage;
    public void ValidateAttempt(int existingAttempts, int attemptLimit) { if (attemptLimit > 0 && existingAttempts >= attemptLimit) throw new InvalidOperationException("Assessment attempt limit reached."); }
    public void ValidateSubmissionWindow(DateTimeOffset startedAtUtc, DateTimeOffset nowUtc, int timeLimitMinutes) { if (timeLimitMinutes > 0 && nowUtc > startedAtUtc.AddMinutes(timeLimitMinutes)) throw new InvalidOperationException("Assessment time limit expired."); }
}

public interface IProtectedLearningContent { string Protect(string value); string Unprotect(string value); }
public sealed class ProtectedLearningContent(IDataProtectionProvider provider) : IProtectedLearningContent
{
    private readonly IDataProtector protector = provider.CreateProtector("NextZen.Learning.ProtectedContent.v1");
    public string Protect(string value) => protector.Protect(value);
    public string Unprotect(string value) => protector.Unprotect(value);
}

public interface ILearningStorage : IDocumentStorage { }
public sealed class LocalLearningStorage(LocalDocumentStorage inner) : ILearningStorage
{
    public Task<StoredFile> SaveAsync(Stream content, string fileName, string contentType, CancellationToken ct) => inner.SaveAsync(content, fileName, contentType, ct);
    public Task<Stream> OpenReadAsync(string storageName, CancellationToken ct) => inner.OpenReadAsync(storageName, ct);
    public Task DeleteAsync(string storageName, CancellationToken ct) => inner.DeleteAsync(storageName, ct);
}

public interface ILearningCalendarProvider { Task<string?> UpsertAsync(TrainingSession session, CancellationToken ct); Task CancelAsync(string reference, CancellationToken ct); }
public sealed class NullLearningCalendarProvider : ILearningCalendarProvider
{
    public Task<string?> UpsertAsync(TrainingSession session, CancellationToken ct) => Task.FromResult<string?>(null);
    public Task CancelAsync(string reference, CancellationToken ct) => Task.CompletedTask;
}
public interface ILearningNotificationPublisher { Task PublishAsync(string eventName, Guid subjectId, CancellationToken ct); }
public sealed class LoggingLearningNotificationPublisher(ILogger<LoggingLearningNotificationPublisher> logger) : ILearningNotificationPublisher
{
    public Task PublishAsync(string eventName, Guid subjectId, CancellationToken ct) { logger.LogInformation("Learning event {EventName} for {SubjectId}", eventName, subjectId); return Task.CompletedTask; }
}

public interface ICertificateNumberService { Task<string> NextAsync(Guid tenantId, string prefix, CancellationToken ct); string HashVerificationCode(string code); }
public sealed class CertificateNumberService(AppDbContext db) : ICertificateNumberService
{
    public async Task<string> NextAsync(Guid tenantId, string prefix, CancellationToken ct)
    {
        var year = DateTimeOffset.UtcNow.Year;
        var count = await db.LearningCertificates.CountAsync(x => x.TenantId == tenantId && x.IssuedOn.Year == year, ct);
        return $"{prefix.Trim().ToUpperInvariant()}-{year}-{count + 1:000000}";
    }
    public string HashVerificationCode(string code) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(code)));
}
