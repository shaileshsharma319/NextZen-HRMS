using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NextZen.Infrastructure.Configuration;

namespace NextZen.Infrastructure.Persistence;

public static class DatabaseBootstrapper
{
    public static async Task InitializeAsync(
        IServiceProvider services,
        CancellationToken cancellationToken)
    {
        await using var scope = services.CreateAsyncScope();
        var databaseOptions = scope.ServiceProvider
            .GetRequiredService<IOptions<DatabaseOptions>>().Value;
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        if (db.Database.ProviderName == "Microsoft.EntityFrameworkCore.InMemory")
            await db.Database.EnsureCreatedAsync(cancellationToken);
        else if (databaseOptions.ApplyMigrationsOnStartup)
            await db.Database.MigrateAsync(cancellationToken);
        else if ((await db.Database.GetPendingMigrationsAsync(cancellationToken)).Any())
            throw new InvalidOperationException(
                "Database migrations are pending. Apply them before starting, or explicitly enable Database:ApplyMigrationsOnStartup.");

        await IdentityReferenceData.EnsureAsync(services, cancellationToken);
        await scope.ServiceProvider.GetRequiredService<ProductionDataSeeder>()
            .SeedAsync(cancellationToken);
    }
}
