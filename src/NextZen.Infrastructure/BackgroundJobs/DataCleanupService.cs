using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NextZen.Infrastructure.Configuration;
using NextZen.Infrastructure.Persistence;

namespace NextZen.Infrastructure.BackgroundJobs;

public sealed class DataCleanupService(
    IServiceScopeFactory scopeFactory,
    IOptions<CleanupOptions> options,
    TimeProvider timeProvider,
    ILogger<DataCleanupService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await CleanupAsync(stoppingToken);
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(options.Value.IntervalMinutes));
        while (await timer.WaitForNextTickAsync(stoppingToken))
            await CleanupAsync(stoppingToken);
    }

    private async Task CleanupAsync(CancellationToken cancellationToken)
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            if (db.Database.ProviderName == "Microsoft.EntityFrameworkCore.InMemory")
                return;
            var now = timeProvider.GetUtcNow();
            var refreshCutoff = now.AddDays(-options.Value.RefreshTokenRetentionDays);
            var auditCutoff = now.AddDays(-options.Value.AuditLogRetentionDays);
            var resetCutoff = now.AddDays(-options.Value.PasswordResetRetentionDays);

            var refreshCount = await db.RefreshTokens.IgnoreQueryFilters()
                .Where(x => x.ExpiresAt < now ||
                    (x.RevokedAt != null && x.RevokedAt < refreshCutoff))
                .ExecuteDeleteAsync(cancellationToken);
            var resetCount = await db.PasswordResetRequests.IgnoreQueryFilters()
                .Where(x => x.ExpiresAt < now ||
                    (x.UsedAt != null && x.UsedAt < resetCutoff))
                .ExecuteDeleteAsync(cancellationToken);
            var auditCount = await db.AuditLogs.IgnoreQueryFilters()
                .Where(x => x.OccurredAt < auditCutoff)
                .ExecuteDeleteAsync(cancellationToken);

            logger.LogInformation(
                "Cleanup completed: {RefreshTokens} refresh tokens, {PasswordResets} reset requests, {AuditLogs} audit logs",
                refreshCount, resetCount, auditCount);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Scheduled data cleanup failed");
        }
    }
}
