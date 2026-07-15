using System.Data;
using Microsoft.EntityFrameworkCore;
using NextZen.Infrastructure.Persistence;

namespace NextZen.Infrastructure.Employees;

public interface IEmployeeNumberGenerator
{
    Task<string> NextAsync(Guid companyId, Guid? branchId, CancellationToken cancellationToken);
}

public sealed class EmployeeNumberGenerator(AppDbContext db, TimeProvider timeProvider)
    : IEmployeeNumberGenerator
{
    public async Task<string> NextAsync(Guid companyId, Guid? branchId, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(
            IsolationLevel.Serializable, cancellationToken);
        var sequence = await db.EmployeeNumberSequences
            .Where(x => x.CompanyId == companyId && x.BranchId == branchId)
            .SingleOrDefaultAsync(cancellationToken)
            ?? await db.EmployeeNumberSequences
                .Where(x => x.CompanyId == companyId && x.BranchId == null)
                .SingleOrDefaultAsync(cancellationToken)
            ?? throw new InvalidOperationException("Employee numbering is not configured for this company.");
        sequence.CurrentValue = Math.Max(sequence.CurrentValue + 1, sequence.StartingNumber);
        sequence.ConcurrencyToken = Guid.NewGuid();
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return EmployeeNumberFormatter.Format(sequence.CompanyPrefix, sequence.BranchPrefix,
            sequence.YearMode, sequence.NumericLength, sequence.CurrentValue, timeProvider.GetUtcNow());
    }

}

public static class EmployeeNumberFormatter
{
    public static string Format(string companyPrefix,string? branchPrefix,string yearMode,int numericLength,int value,DateTimeOffset date)
    {
        if(string.IsNullOrWhiteSpace(companyPrefix))throw new ArgumentException("Company prefix is required.",nameof(companyPrefix));
        if(numericLength is < 3 or > 10)throw new ArgumentOutOfRangeException(nameof(numericLength));
        var year=yearMode.Equals("Financial",StringComparison.OrdinalIgnoreCase)?FinancialYear(date):date.Year.ToString();
        return string.Join("/",new[]{companyPrefix.Trim().ToUpperInvariant(),branchPrefix?.Trim().ToUpperInvariant(),year,value.ToString($"D{numericLength}")}.Where(x=>!string.IsNullOrWhiteSpace(x)));
    }
    private static string FinancialYear(DateTimeOffset date){var start=date.Month>=4?date.Year:date.Year-1;return $"{start}-{(start+1)%100:D2}";}
}
