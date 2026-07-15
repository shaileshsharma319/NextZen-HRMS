using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using NextZen.Infrastructure.Persistence;
using NextZen.Infrastructure.BackgroundJobs;
using NextZen.Infrastructure.Configuration;
using NextZen.Infrastructure.Employees;
using NextZen.Infrastructure.Attendance;
using NextZen.Infrastructure.Payroll;
using NextZen.Infrastructure.Recruitment;
using NextZen.Infrastructure.Performance;
using NextZen.Infrastructure.Learning;
using NextZen.Infrastructure.Enterprise;
using NextZen.Modules.Identity;
using Npgsql;
using StackExchange.Redis;

namespace NextZen.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddNextZenInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        var postgres = RequirePostgresConnection(configuration);
        var redis = configuration.GetConnectionString("Redis")
            ?? throw new InvalidOperationException("ConnectionStrings:Redis is required.");
        var redisOptions = ConfigurationOptions.Parse(redis);
        if (environment.IsProduction() && string.IsNullOrWhiteSpace(redisOptions.Password))
            throw new InvalidOperationException("Redis authentication is required in production.");

        services.AddHttpContextAccessor();
        services.AddSingleton<TimeProvider>(TimeProvider.System);
        services.AddSingleton<IValidateOptions<ProductionSeedOptions>, ProductionSeedOptionsValidator>();
        services.AddSingleton<IValidateOptions<CleanupOptions>, CleanupOptionsValidator>();
        services.AddOptions<DatabaseOptions>()
            .Bind(configuration.GetSection(DatabaseOptions.SectionName))
            .ValidateOnStart();
        services.AddOptions<ProductionSeedOptions>()
            .Bind(configuration.GetSection(ProductionSeedOptions.SectionName))
            .ValidateOnStart();
        services.AddOptions<CleanupOptions>()
            .Bind(configuration.GetSection(CleanupOptions.SectionName))
            .ValidateOnStart();
        services.AddScoped<ICurrentUserContext, HttpCurrentUserContext>();
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(postgres, npgsql =>
                npgsql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)));

        services.AddIdentityCore<ApplicationUser>(options =>
        {
            options.Password.RequiredLength = 12;
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Lockout.AllowedForNewUsers = true;
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            options.User.RequireUniqueEmail = false;
            options.SignIn.RequireConfirmedEmail = false;
        })
        .AddRoles<ApplicationRole>()
        .AddEntityFrameworkStores<AppDbContext>()
        .AddSignInManager()
        .AddDefaultTokenProviders();

        services.Configure<DataProtectionTokenProviderOptions>(options =>
            options.TokenLifespan = TimeSpan.FromHours(1));
        services.AddSingleton<IConnectionMultiplexer>(
            _ => ConnectionMultiplexer.Connect(redisOptions));
        services.AddScoped<ProductionDataSeeder>();
        services.AddHostedService<DataCleanupService>();
        services.AddScoped<IEmployeeNumberGenerator, EmployeeNumberGenerator>();
        services.AddSingleton<LocalDocumentStorage>();
        services.AddSingleton<IDocumentStorage>(sp=>sp.GetRequiredService<LocalDocumentStorage>());
        services.AddSingleton<ILearningStorage, LocalLearningStorage>();
        services.AddScoped<IAttendanceCalculator, AttendanceCalculator>();
        services.AddScoped<ILeaveCalculator, LeaveCalculator>();
        services.AddScoped<IApprovalWorkflowService, ApprovalWorkflowService>();
        services.AddScoped<IAttendanceProcessingService, AttendanceProcessingService>();
        services.AddScoped<ILeaveManagementService, LeaveManagementService>();
        services.AddSingleton<IAttendanceImportReader, CsvAttendanceImportReader>();
        services.AddSingleton<IAttendanceImportReader, ExcelAttendanceImportReader>();
        services.AddSingleton<IFormulaEvaluator, FormulaEvaluator>();
        services.AddSingleton<IPayrollCalculator, PayrollCalculator>();
        services.AddScoped<IPayrollProcessingService, PayrollProcessingService>();
        services.AddScoped<ITaxProjectionService, TaxProjectionService>();
        services.AddScoped<ILoanService, LoanService>();
        services.AddSingleton<ISettlementCalculator, SettlementCalculator>();
        services.AddSingleton<IPayslipPdfGenerator, BasicPayslipPdfGenerator>();
        services.AddSingleton<IPayrollReportExporter, CsvPayrollReportExporter>();
        services.AddSingleton<IBankPaymentExportProvider, GenericBankCsvExportProvider>();
        services.AddScoped<ICandidateService, CandidateService>();
        services.AddScoped<IRecruitmentPipelineService, RecruitmentPipelineService>();
        services.AddScoped<IInterviewSchedulingService, InterviewSchedulingService>();
        services.AddScoped<ICandidateConversionService, CandidateConversionService>();
        services.AddSingleton<IRecruitmentCalendarProvider, NullRecruitmentCalendarProvider>();
        services.AddSingleton<IOfferDocumentGenerator, TextOfferDocumentGenerator>();
        services.AddSingleton<IElectronicSignatureProvider, NoOpElectronicSignatureProvider>();
        services.AddSingleton<IRecruitmentNotificationPublisher, LoggingRecruitmentNotificationPublisher>();
        services.AddSingleton<IPerformanceScoringService, PerformanceScoringService>();
        services.AddScoped<IReportingHierarchyService, ReportingHierarchyService>();
        services.AddScoped<IPerformanceAccessScope, PerformanceAccessScope>();
        services.AddScoped<IPerformanceWorkflowService, PerformanceWorkflowService>();
        services.AddSingleton<IProtectedPerformanceContent, ProtectedPerformanceContent>();
        services.AddSingleton<IPerformanceNotificationPublisher, LoggingPerformanceNotificationPublisher>();
        services.AddScoped<ILearningAccessScope, LearningAccessScope>();
        services.AddSingleton<ILearningRuleService, LearningRuleService>();
        services.AddSingleton<IProtectedLearningContent, ProtectedLearningContent>();
        services.AddSingleton<ILearningCalendarProvider, NullLearningCalendarProvider>();
        services.AddSingleton<ILearningNotificationPublisher, LoggingLearningNotificationPublisher>();
        services.AddScoped<ICertificateNumberService, CertificateNumberService>();
        services.AddSingleton<IEnterpriseProtector,EnterpriseProtector>();
        services.AddSingleton<IStockCalculator,StockCalculator>();
        services.AddSingleton<IBookingRules,BookingRules>();
        services.AddSingleton<IReportExportService,ReportExportService>();
        services.AddSingleton<IWebhookSignatureService,WebhookSignatureService>();

        return services;
    }

    private static string RequirePostgresConnection(IConfiguration configuration)
    {
        var value = configuration.GetConnectionString("PostgreSQL")
            ?? throw new InvalidOperationException("ConnectionStrings:PostgreSQL is required.");
        try
        {
            var parsed = new NpgsqlConnectionStringBuilder(value);
            if (string.IsNullOrWhiteSpace(parsed.Host) ||
                string.IsNullOrWhiteSpace(parsed.Database) ||
                string.IsNullOrWhiteSpace(parsed.Username) ||
                string.IsNullOrWhiteSpace(parsed.Password))
                throw new InvalidOperationException("PostgreSQL host, database, username, and password are required.");
        }
        catch (ArgumentException exception)
        {
            throw new InvalidOperationException("ConnectionStrings:PostgreSQL is invalid.", exception);
        }
        return value;
    }
}
