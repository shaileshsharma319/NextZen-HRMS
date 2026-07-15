using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using NextZen.Infrastructure.Configuration;
using NextZen.Modules.Identity;
using NextZen.Modules.Employees;
using NextZen.Modules.Attendance;
using NextZen.Modules.Organization;
using NextZen.Modules.Recruitment;

namespace NextZen.Infrastructure.Persistence;

public sealed class ProductionDataSeeder(
    AppDbContext db,
    UserManager<ApplicationUser> userManager,
    IOptions<ProductionSeedOptions> options)
{
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var seed = options.Value;
        if (!seed.Enabled) return;

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var tenant = await db.Tenants.IgnoreQueryFilters()
            .SingleOrDefaultAsync(x => x.Slug == seed.TenantSlug, cancellationToken);
        if (tenant is null)
        {
            tenant = new Tenant { Name = seed.TenantName, Slug = seed.TenantSlug, IsActive = true };
            db.Tenants.Add(tenant);
            await db.SaveChangesAsync(cancellationToken);
        }

        var company = await db.Companies.IgnoreQueryFilters()
            .SingleOrDefaultAsync(x => x.TenantId == tenant.Id && x.Code == seed.CompanyCode, cancellationToken);
        if (company is null)
        {
            company = new Company
            {
                TenantId = tenant.Id, Name = seed.CompanyName, Code = seed.CompanyCode, IsActive = true
            };
            db.Companies.Add(company);
            await db.SaveChangesAsync(cancellationToken);
        }

        if (!await db.Branches.IgnoreQueryFilters().AnyAsync(
                x => x.TenantId == tenant.Id && x.CompanyId == company.Id && x.Code == seed.BranchCode,
                cancellationToken))
            db.Branches.Add(new Branch
            {
                TenantId = tenant.Id, CompanyId = company.Id,
                Name = seed.BranchName, Code = seed.BranchCode
            });
        if (!await db.Departments.IgnoreQueryFilters().AnyAsync(
                x => x.TenantId == tenant.Id && x.CompanyId == company.Id && x.Code == seed.DepartmentCode,
                cancellationToken))
            db.Departments.Add(new Department
            {
                TenantId = tenant.Id, CompanyId = company.Id,
                Name = seed.DepartmentName, Code = seed.DepartmentCode
            });
        if (!await db.Designations.IgnoreQueryFilters().AnyAsync(
                x => x.TenantId == tenant.Id && x.CompanyId == company.Id && x.Code == seed.DesignationCode,
                cancellationToken))
            db.Designations.Add(new Designation
            {
                TenantId = tenant.Id, CompanyId = company.Id,
                Name = seed.DesignationName, Code = seed.DesignationCode
            });
        await db.SaveChangesAsync(cancellationToken);
        foreach(var subject in new[]{"LeaveRequest","AttendanceRegularization","OvertimeRequest","SalaryRevision","PayrollRun","EmployeeLoan","ReimbursementClaim","BankPaymentBatch","FullAndFinalSettlement","ManpowerRequisition","CandidateOffer"})
            if(!await db.ApprovalDefinitions.IgnoreQueryFilters().AnyAsync(x=>x.TenantId==tenant.Id&&x.SubjectType==subject,cancellationToken))
            {
                var definition=new ApprovalDefinition{TenantId=tenant.Id,Name=$"Default {subject} approval",SubjectType=subject,EffectiveFrom=new DateOnly(2020,1,1),IsActive=true};
                var sensitive=subject is "SalaryRevision" or "PayrollRun" or "BankPaymentBatch" or "FullAndFinalSettlement" or "CandidateOffer";
                definition.Steps.Add(new ApprovalDefinitionStep{TenantId=tenant.Id,Sequence=1,ApproverType=sensitive?"Role":"Manager",RequiredRole=sensitive?SystemRoles.HrAdmin:null,EscalateAfterHours=48});
                db.ApprovalDefinitions.Add(definition);
            }
        await db.SaveChangesAsync(cancellationToken);
        var pipeline=new[]{("APPLIED","Applied",1,false,false,false),("SCREENING","Screening",2,false,false,false),("SHORTLISTED","Shortlisted",3,false,false,false),("ASSESSMENT","Assessment",4,false,false,false),("TECHNICAL_INTERVIEW","Technical Interview",5,false,false,false),("MANAGER_INTERVIEW","Manager Interview",6,false,false,false),("HR_INTERVIEW","HR Interview",7,false,false,false),("SELECTED","Selected",8,true,false,false),("OFFER_PENDING","Offer Pending",9,false,false,false),("OFFER_RELEASED","Offer Released",10,false,false,false),("OFFER_ACCEPTED","Offer Accepted",11,true,false,false),("OFFER_DECLINED","Offer Declined",12,true,true,true),("ON_HOLD","On Hold",13,true,false,false),("REJECTED","Rejected",14,true,true,true),("JOINED","Joined",15,true,false,true)};
        foreach(var stage in pipeline)if(!await db.RecruitmentPipelineStages.IgnoreQueryFilters().AnyAsync(x=>x.TenantId==tenant.Id&&x.CompanyId==company.Id&&x.Code==stage.Item1,cancellationToken))db.RecruitmentPipelineStages.Add(new RecruitmentPipelineStage{TenantId=tenant.Id,CompanyId=company.Id,Code=stage.Item1,Name=stage.Item2,Sequence=stage.Item3,RequiresComment=stage.Item4,IsRejection=stage.Item5,IsTerminal=stage.Item6});
        await db.SaveChangesAsync(cancellationToken);
        var branch = await db.Branches.IgnoreQueryFilters().SingleAsync(x => x.TenantId == tenant.Id && x.CompanyId == company.Id && x.Code == seed.BranchCode, cancellationToken);
        if (!await db.EmployeeNumberSequences.IgnoreQueryFilters().AnyAsync(x => x.TenantId == tenant.Id && x.CompanyId == company.Id && x.BranchId == branch.Id, cancellationToken))
            db.EmployeeNumberSequences.Add(new EmployeeNumberSequence { TenantId = tenant.Id, CompanyId = company.Id, BranchId = branch.Id, CompanyPrefix = "NZ", BranchPrefix = branch.Code, NumericLength = 5, StartingNumber = 1, YearMode = "Calendar" });
        await db.SaveChangesAsync(cancellationToken);

        var normalizedEmail = userManager.NormalizeEmail(seed.SuperAdminEmail);
        var administrator = await db.Users.IgnoreQueryFilters().SingleOrDefaultAsync(
            x => x.TenantId == tenant.Id && x.NormalizedEmail == normalizedEmail, cancellationToken);
        if (administrator is null)
        {
            administrator = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                TenantId = tenant.Id,
                CompanyId = company.Id,
                UserName = seed.SuperAdminEmail,
                Email = seed.SuperAdminEmail,
                EmailConfirmed = true,
                FirstName = seed.SuperAdminFirstName,
                LastName = seed.SuperAdminLastName,
                IsActive = true,
                LockoutEnabled = true
            };
            var result = await userManager.CreateAsync(administrator, seed.SuperAdminPassword);
            if (!result.Succeeded)
                throw new InvalidOperationException(
                    $"Initial administrator creation failed: {string.Join("; ", result.Errors.Select(x => x.Description))}");
        }

        var roleId = await db.Roles.Where(x => x.Name == SystemRoles.SuperAdmin)
            .Select(x => x.Id).SingleAsync(cancellationToken);
        if (!await db.UserRoles.IgnoreQueryFilters().AnyAsync(
                x => x.UserId == administrator.Id && x.RoleId == roleId, cancellationToken))
        {
            db.UserRoles.Add(new ApplicationUserRole
            {
                TenantId = tenant.Id, UserId = administrator.Id, RoleId = roleId
            });
            await db.SaveChangesAsync(cancellationToken);
        }
        await transaction.CommitAsync(cancellationToken);
    }
}
