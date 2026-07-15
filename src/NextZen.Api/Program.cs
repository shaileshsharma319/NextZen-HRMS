using System.Security.Claims;
using System.Net;
using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.CookiePolicy;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using NextZen.Api.Authentication;
using NextZen.Api.Authorization;
using NextZen.Api.Configuration;
using NextZen.Api.Health;
using NextZen.Api.Infrastructure;
using NextZen.Infrastructure;
using NextZen.Infrastructure.Persistence;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration));

builder.Services.AddSingleton<Microsoft.Extensions.Options.IValidateOptions<JwtOptions>, JwtOptionsValidator>();
builder.Services.AddSingleton<Microsoft.Extensions.Options.IValidateOptions<WebSecurityOptions>, WebSecurityOptionsValidator>();
builder.Services.AddOptions<JwtOptions>()
    .Bind(builder.Configuration.GetSection(JwtOptions.SectionName))
    .ValidateOnStart();
builder.Services.AddOptions<WebSecurityOptions>()
    .Bind(builder.Configuration.GetSection(WebSecurityOptions.SectionName))
    .ValidateOnStart();
builder.Services.AddOptions<SmtpOptions>()
    .Bind(builder.Configuration.GetSection(SmtpOptions.SectionName))
    .Validate(options => !builder.Environment.IsProduction() ||
        (!string.IsNullOrWhiteSpace(options.Host) &&
         !string.IsNullOrWhiteSpace(options.FromAddress) &&
         !string.IsNullOrWhiteSpace(options.ResetUrl)),
        "SMTP host, from address, and reset URL are required in production.")
    .ValidateOnStart();

var webSecurity = builder.Configuration.GetSection(WebSecurityOptions.SectionName)
    .Get<WebSecurityOptions>() ?? new WebSecurityOptions();
builder.WebHost.ConfigureKestrel(options =>
    options.Limits.MaxRequestBodySize = webSecurity.MaxRequestBodyBytes);

var keyDirectory = Path.GetFullPath(webSecurity.DataProtectionKeysPath, builder.Environment.ContentRootPath);
Directory.CreateDirectory(keyDirectory);
builder.Services.AddDataProtection()
    .SetApplicationName("NextZen-HRMS")
    .PersistKeysToFileSystem(new DirectoryInfo(keyDirectory));

builder.Services.Configure<CookiePolicyOptions>(options =>
{
    options.HttpOnly = HttpOnlyPolicy.Always;
    options.Secure = CookieSecurePolicy.Always;
    options.MinimumSameSitePolicy = SameSiteMode.Strict;
});
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
    options.KnownIPNetworks.Add(IPNetwork.Parse(webSecurity.TrustedProxyNetwork));
});
builder.Services.AddCors(options => options.AddPolicy("web", policy =>
    policy.WithOrigins(webSecurity.AllowedOrigins)
        .WithMethods("GET", "POST", "PUT", "PATCH", "DELETE")
        .WithHeaders("Authorization", "Content-Type", CorrelationIdMiddleware.HeaderName)
        .SetPreflightMaxAge(TimeSpan.FromHours(1))));
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("authentication", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = webSecurity.AuthenticationRequestsPerMinute,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
});

builder.Services.AddNextZenInfrastructure(builder.Configuration, builder.Environment);
var jwt = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
    ?? throw new InvalidOperationException("Jwt configuration is required.");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30),
            NameClaimType = ClaimTypes.NameIdentifier,
            RoleClaimType = ClaimTypes.Role
        };
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var subject = context.Principal?.FindFirstValue("sub");
                var tenant = context.Principal?.FindFirstValue("tenant_id");
                if (!Guid.TryParse(subject, out var userId) || !Guid.TryParse(tenant, out var tenantId))
                {
                    context.Fail("Required identity claims are missing.");
                    return;
                }
                var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
                var valid = await db.Users.IgnoreQueryFilters().AnyAsync(
                    user => user.Id == userId && user.TenantId == tenantId &&
                            user.IsActive && !user.IsDeleted,
                    context.HttpContext.RequestAborted);
                if (!valid) context.Fail("The account is not active.");
            }
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
builder.Services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();
builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<IPasswordResetEmailSender, SmtpPasswordResetEmailSender>();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var details = new ValidationProblemDetails(context.ModelState)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "One or more validation errors occurred.",
            Instance = context.HttpContext.Request.Path
        };
        details.Extensions["traceId"] = context.HttpContext.TraceIdentifier;
        return new BadRequestObjectResult(details);
    };
});
builder.Services.AddHealthChecks()
    .AddCheck<ApplicationHealthCheck>("application", tags: ["live"])
    .AddCheck<PostgreSqlHealthCheck>("postgres", tags: ["ready"])
    .AddCheck<RedisHealthCheck>("redis", tags: ["ready"]);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "NextZen HRMS API",
        Version = "v1",
        Description = "HTTP API for the NextZen-HRMS modular monolith."
    });
    options.AddSecurityDefinition("bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Enter a valid JWT access token."
    });
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("bearer", document)] = []
    });
});

var app = builder.Build();
app.UseForwardedHeaders();
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseExceptionHandler();
app.UseSerilogRequestLogging(options =>
{
    options.EnrichDiagnosticContext = (diagnostics, context) =>
    {
        diagnostics.Set("CorrelationId", context.TraceIdentifier);
        diagnostics.Set("ClientIp", context.Connection.RemoteIpAddress?.ToString());
    };
});
if (app.Environment.IsProduction())
{
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseCookiePolicy();
app.UseCors("web");
app.UseRateLimiter();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

var healthOptions = new HealthCheckOptions { ResponseWriter = HealthResponseWriter.WriteAsync };
app.MapHealthChecks("/health", healthOptions);
app.MapHealthChecks("/health/application", new HealthCheckOptions
{
    Predicate = check => check.Name == "application",
    ResponseWriter = HealthResponseWriter.WriteAsync
});
app.MapHealthChecks("/health/postgres", new HealthCheckOptions
{
    Predicate = check => check.Name == "postgres",
    ResponseWriter = HealthResponseWriter.WriteAsync
});
app.MapHealthChecks("/health/redis", new HealthCheckOptions
{
    Predicate = check => check.Name == "redis",
    ResponseWriter = HealthResponseWriter.WriteAsync
});
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready"),
    ResponseWriter = HealthResponseWriter.WriteAsync
});
app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("live"),
    ResponseWriter = HealthResponseWriter.WriteAsync
});
app.MapGet("/", () => Results.Ok(new { service = "NextZen HRMS API", status = "running" }))
    .ExcludeFromDescription();

await DatabaseBootstrapper.InitializeAsync(app.Services, CancellationToken.None);
app.Run();

public partial class Program
{
}
