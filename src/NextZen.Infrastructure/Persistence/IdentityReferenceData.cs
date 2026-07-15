using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NextZen.Modules.Identity;

namespace NextZen.Infrastructure.Persistence;

public static class IdentityReferenceData
{
    public static async Task EnsureAsync(IServiceProvider services, CancellationToken cancellationToken)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();

        foreach (var roleName in SystemRoles.All)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                var result = await roleManager.CreateAsync(new ApplicationRole
                {
                    Name = roleName,
                    Description = $"Built-in {roleName} role",
                    IsSystemRole = true
                });
                if (!result.Succeeded)
                    throw new InvalidOperationException(
                        $"Could not create role {roleName}: {string.Join("; ", result.Errors.Select(x => x.Description))}");
            }
        }

        foreach (var permissionName in SystemPermissions.All)
        {
            if (!await db.Permissions.AnyAsync(x => x.Name == permissionName, cancellationToken))
                db.Permissions.Add(new Permission
                {
                    Name = permissionName,
                    Description = $"Allows {permissionName}"
                });
        }
        await db.SaveChangesAsync(cancellationToken);

        var mappings = new Dictionary<string, string[]>
        {
            [SystemRoles.SuperAdmin] = SystemPermissions.All,
            [SystemRoles.CompanyAdmin] = SystemPermissions.All.Where(x=>x!=SystemPermissions.TenantsManage).ToArray(),
            [SystemRoles.HrAdmin] = [SystemPermissions.OrganizationRead,SystemPermissions.EmployeesRead,SystemPermissions.EmployeesCreate,SystemPermissions.EmployeesUpdate,SystemPermissions.EmployeesExport,SystemPermissions.DocumentsRead,SystemPermissions.DocumentsManage,SystemPermissions.BankDetailsRead,SystemPermissions.BankDetailsManage,SystemPermissions.ManageStatus,SystemPermissions.ShiftsRead,SystemPermissions.ShiftsManage,SystemPermissions.AttendanceRead,SystemPermissions.AttendanceTeam,SystemPermissions.AttendanceManage,SystemPermissions.AttendanceImport,SystemPermissions.AttendanceCorrect,SystemPermissions.AttendanceProcess,SystemPermissions.AttendanceLock,SystemPermissions.AttendanceRegularize,SystemPermissions.AttendanceApprove,SystemPermissions.LeaveRead,SystemPermissions.LeaveTeam,SystemPermissions.LeaveManage,SystemPermissions.LeaveBalanceManage,SystemPermissions.LeaveApprove,SystemPermissions.LeaveCancel,SystemPermissions.LeaveOverride,SystemPermissions.ApprovalsRead,SystemPermissions.ApprovalsManage],
            [SystemRoles.Manager] = [SystemPermissions.OrganizationRead,SystemPermissions.EmployeesRead,SystemPermissions.DocumentsRead,SystemPermissions.ShiftsRead,SystemPermissions.AttendanceRead,SystemPermissions.AttendanceSelf,SystemPermissions.AttendanceTeam,SystemPermissions.AttendanceRegularize,SystemPermissions.AttendanceApprove,SystemPermissions.LeaveRead,SystemPermissions.LeaveSelf,SystemPermissions.LeaveTeam,SystemPermissions.LeaveApply,SystemPermissions.LeaveApprove,SystemPermissions.LeaveCancel,SystemPermissions.ApprovalsRead],
            [SystemRoles.Employee] = [SystemPermissions.AttendanceSelf,SystemPermissions.AttendanceRegularize,SystemPermissions.LeaveRead,SystemPermissions.LeaveSelf,SystemPermissions.LeaveApply,SystemPermissions.LeaveCancel]
        };
        mappings[SystemRoles.HrAdmin] = [..mappings[SystemRoles.HrAdmin],SystemPermissions.AttendanceSelf,SystemPermissions.LeaveSelf,SystemPermissions.LeaveApply,SystemPermissions.LeaveCancel];
        mappings[SystemRoles.HrAdmin] = [..mappings[SystemRoles.HrAdmin],SystemPermissions.PayrollRead,SystemPermissions.PayrollManage,SystemPermissions.PayrollProcess,SystemPermissions.PayrollValidate,SystemPermissions.PayrollApprove,SystemPermissions.PayrollLock,SystemPermissions.PayrollPublish,SystemPermissions.PayrollExport,SystemPermissions.PayslipTeam,SystemPermissions.CompensationSensitiveRead,SystemPermissions.CompensationManage,SystemPermissions.CompensationApprove,SystemPermissions.TaxRead,SystemPermissions.TaxManage,SystemPermissions.LoansRead,SystemPermissions.LoansManage,SystemPermissions.LoansApprove,SystemPermissions.ReimbursementsRead,SystemPermissions.ReimbursementsManage,SystemPermissions.ReimbursementsApprove,SystemPermissions.BankPaymentsRead,SystemPermissions.BankPaymentsManage,SystemPermissions.BankPaymentsApprove,SystemPermissions.SettlementsRead,SystemPermissions.SettlementsManage,SystemPermissions.SettlementsApprove];
        mappings[SystemRoles.Manager] = [..mappings[SystemRoles.Manager],SystemPermissions.LoansRead,SystemPermissions.LoansApprove,SystemPermissions.ReimbursementsRead,SystemPermissions.ReimbursementsApprove];
        mappings[SystemRoles.Employee] = [..mappings[SystemRoles.Employee],SystemPermissions.PayslipSelf,SystemPermissions.LoansRead,SystemPermissions.ReimbursementsRead,SystemPermissions.TaxRead];
        mappings[SystemRoles.HrAdmin] = [..mappings[SystemRoles.HrAdmin],SystemPermissions.RecruitmentRead,SystemPermissions.RecruitmentManage,SystemPermissions.RequisitionsRead,SystemPermissions.RequisitionsCreate,SystemPermissions.RequisitionsApprove,SystemPermissions.JobsRead,SystemPermissions.JobsManage,SystemPermissions.CandidatesRead,SystemPermissions.CandidatesCreate,SystemPermissions.CandidatesUpdate,SystemPermissions.CandidatesDelete,SystemPermissions.CandidateDocumentsRead,SystemPermissions.CandidateDocumentsManage,SystemPermissions.InterviewsRead,SystemPermissions.InterviewsManage,SystemPermissions.InterviewsFeedback,SystemPermissions.AssessmentsRead,SystemPermissions.AssessmentsManage,SystemPermissions.OffersRead,SystemPermissions.OffersManage,SystemPermissions.OffersApprove,SystemPermissions.OffersRelease,SystemPermissions.OffersCompensationRead,SystemPermissions.OnboardingRead,SystemPermissions.OnboardingManage,SystemPermissions.OnboardingTasks,SystemPermissions.BackgroundChecksRead,SystemPermissions.BackgroundChecksManage,SystemPermissions.ReferralsRead,SystemPermissions.ReferralsManage,SystemPermissions.RecruitmentReports];
        mappings[SystemRoles.Manager] = [..mappings[SystemRoles.Manager],SystemPermissions.RequisitionsRead,SystemPermissions.RequisitionsCreate,SystemPermissions.JobsRead,SystemPermissions.InterviewsFeedback,SystemPermissions.OnboardingTasks,SystemPermissions.ReferralsRead];
        mappings[SystemRoles.Employee] = [..mappings[SystemRoles.Employee],SystemPermissions.JobsRead,SystemPermissions.ReferralsRead];
        mappings[SystemRoles.HrAdmin] = [..mappings[SystemRoles.HrAdmin],SystemPermissions.PerformanceRead,SystemPermissions.PerformanceManage,SystemPermissions.PerformanceCyclesManage,SystemPermissions.PerformanceGoalsSelf,SystemPermissions.PerformanceGoalsTeam,SystemPermissions.PerformanceGoalsManage,SystemPermissions.PerformanceReviewsSelf,SystemPermissions.PerformanceReviewsTeam,SystemPermissions.PerformanceReviewsHr,SystemPermissions.PerformanceReviewsReopen,SystemPermissions.PerformanceRatingsManage,SystemPermissions.PerformanceCalibrationRead,SystemPermissions.PerformanceCalibrationManage,SystemPermissions.PerformanceFeedbackSelf,SystemPermissions.PerformanceFeedbackTeam,SystemPermissions.PerformanceFeedbackPrivate,SystemPermissions.PerformanceOneOnOneSelf,SystemPermissions.PerformanceOneOnOneTeam,SystemPermissions.PerformancePipRead,SystemPermissions.PerformancePipManage,SystemPermissions.PerformanceDevelopmentSelf,SystemPermissions.PerformanceDevelopmentTeam,SystemPermissions.PerformanceDevelopmentManage,SystemPermissions.PerformanceSuccessionRead,SystemPermissions.PerformanceSuccessionManage,SystemPermissions.PerformanceReports];
        mappings[SystemRoles.Manager] = [..mappings[SystemRoles.Manager],SystemPermissions.PerformanceRead,SystemPermissions.PerformanceGoalsSelf,SystemPermissions.PerformanceGoalsTeam,SystemPermissions.PerformanceReviewsSelf,SystemPermissions.PerformanceReviewsTeam,SystemPermissions.PerformanceFeedbackSelf,SystemPermissions.PerformanceFeedbackTeam,SystemPermissions.PerformanceFeedbackPrivate,SystemPermissions.PerformanceOneOnOneSelf,SystemPermissions.PerformanceOneOnOneTeam,SystemPermissions.PerformancePipRead,SystemPermissions.PerformanceDevelopmentSelf,SystemPermissions.PerformanceDevelopmentTeam];
        mappings[SystemRoles.Employee] = [..mappings[SystemRoles.Employee],SystemPermissions.PerformanceRead,SystemPermissions.PerformanceGoalsSelf,SystemPermissions.PerformanceReviewsSelf,SystemPermissions.PerformanceFeedbackSelf,SystemPermissions.PerformanceOneOnOneSelf,SystemPermissions.PerformanceDevelopmentSelf];
        foreach (var mapping in mappings)
        {
            var roleId = await db.Roles.Where(x => x.Name == mapping.Key).Select(x => x.Id).SingleAsync(cancellationToken);
            var permissionIds = await db.Permissions.Where(x => mapping.Value.Contains(x.Name)).Select(x => x.Id).ToListAsync(cancellationToken);
            foreach (var permissionId in permissionIds)
                if (!await db.RolePermissions.AnyAsync(x => x.RoleId == roleId && x.PermissionId == permissionId, cancellationToken))
                    db.RolePermissions.Add(new RolePermission { RoleId = roleId, PermissionId = permissionId });
        }
        await db.SaveChangesAsync(cancellationToken);
    }
}
