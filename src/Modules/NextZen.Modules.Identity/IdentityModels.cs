using Microsoft.AspNetCore.Identity;
using NextZen.Shared;

namespace NextZen.Modules.Identity;

public sealed class ApplicationUser : IdentityUser<Guid>, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid? CompanyId { get; set; }
    public Guid? EmployeeId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAt { get; set; }
    public Guid ConcurrencyToken { get; set; } = Guid.NewGuid();
    public ICollection<ApplicationUserRole> UserRoles { get; set; } = [];
    public ICollection<RefreshToken> RefreshTokens { get; set; } = [];
}

public sealed class ApplicationRole : IdentityRole<Guid>
{
    public string? Description { get; set; }
    public bool IsSystemRole { get; set; }
    public ICollection<ApplicationUserRole> UserRoles { get; set; } = [];
    public ICollection<RolePermission> RolePermissions { get; set; } = [];
}

public sealed class ApplicationUserRole : IdentityUserRole<Guid>, ITenantEntity
{
    public Guid TenantId { get; set; }
    public ApplicationUser User { get; set; } = null!;
    public ApplicationRole Role { get; set; } = null!;
}

public sealed class RefreshToken : ITenantEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; set; }
    public Guid UserId { get; set; }
    public string TokenHash { get; set; } = string.Empty;
    public string FamilyId { get; set; } = string.Empty;
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public string? CreatedByIp { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }
    public string? RevokedByIp { get; set; }
    public string? ReplacedByTokenHash { get; set; }
    public string? RevocationReason { get; set; }
    public ApplicationUser User { get; set; } = null!;
    public bool IsActive(DateTimeOffset now) => RevokedAt is null && ExpiresAt > now;
}

public sealed class PasswordResetRequest : ITenantEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; set; }
    public Guid UserId { get; set; }
    public string TokenHash { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset? UsedAt { get; set; }
    public ApplicationUser User { get; set; } = null!;
}

public sealed class Permission
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ICollection<RolePermission> RolePermissions { get; set; } = [];
}

public sealed class RolePermission
{
    public Guid RoleId { get; set; }
    public Guid PermissionId { get; set; }
    public ApplicationRole Role { get; set; } = null!;
    public Permission Permission { get; set; } = null!;
}

public static class SystemRoles
{
    public const string SuperAdmin = "SuperAdmin";
    public const string CompanyAdmin = "CompanyAdmin";
    public const string HrAdmin = "HRAdmin";
    public const string Manager = "Manager";
    public const string Employee = "Employee";
    public static readonly string[] All = [SuperAdmin, CompanyAdmin, HrAdmin, Manager, Employee];
}

public static class SystemPermissions
{
    public const string UsersRead = "users.read";
    public const string UsersManage = "users.manage";
    public const string RolesManage = "roles.manage";
    public const string TenantsManage = "tenants.manage";
    public const string EmployeesRead = "employees.read";
    public const string OrganizationRead = "organization.read";
    public const string OrganizationManage = "organization.manage";
    public const string EmployeesCreate = "employees.create";
    public const string EmployeesUpdate = "employees.update";
    public const string EmployeesDelete = "employees.delete";
    public const string EmployeesRestore = "employees.restore";
    public const string EmployeesExport = "employees.export";
    public const string DocumentsRead = "employees.documents.read";
    public const string DocumentsManage = "employees.documents.manage";
    public const string BankDetailsRead = "employees.bankdetails.read";
    public const string BankDetailsManage = "employees.bankdetails.manage";
    public const string CompensationRead = "employees.compensation.read";
    public const string ManageStatus = "employees.manage_status";
    public const string ShiftsRead="shifts.read",ShiftsManage="shifts.manage";
    public const string AttendanceRead="attendance.read",AttendanceSelf="attendance.self",AttendanceTeam="attendance.team",AttendanceManage="attendance.manage",AttendanceImport="attendance.import",AttendanceCorrect="attendance.correct",AttendanceProcess="attendance.process",AttendanceLock="attendance.lock",AttendanceRegularize="attendance.regularize",AttendanceApprove="attendance.approve";
    public const string LeaveRead="leave.read",LeaveSelf="leave.self",LeaveTeam="leave.team",LeaveManage="leave.manage",LeaveBalanceManage="leave.balance.manage",LeaveApply="leave.apply",LeaveApprove="leave.approve",LeaveCancel="leave.cancel",LeaveOverride="leave.override";
    public const string ApprovalsRead="approvals.read",ApprovalsManage="approvals.manage";
    public const string PayrollRead="payroll.read",PayrollManage="payroll.manage",PayrollProcess="payroll.process",PayrollValidate="payroll.validate",PayrollApprove="payroll.approve",PayrollLock="payroll.lock",PayrollReopen="payroll.reopen",PayrollPublish="payroll.publish",PayrollExport="payroll.export",PayslipSelf="payroll.payslip.self",PayslipTeam="payroll.payslip.team";
    public const string CompensationSensitiveRead="compensation.read",CompensationManage="compensation.manage",CompensationApprove="compensation.approve";
    public const string TaxRead="tax.read",TaxManage="tax.manage",LoansRead="loans.read",LoansManage="loans.manage",LoansApprove="loans.approve";
    public const string ReimbursementsRead="reimbursements.read",ReimbursementsManage="reimbursements.manage",ReimbursementsApprove="reimbursements.approve";
    public const string BankPaymentsRead="bankpayments.read",BankPaymentsManage="bankpayments.manage",BankPaymentsApprove="bankpayments.approve";
    public const string SettlementsRead="settlements.read",SettlementsManage="settlements.manage",SettlementsApprove="settlements.approve";
    public const string RecruitmentRead="recruitment.read",RecruitmentManage="recruitment.manage",RequisitionsRead="requisitions.read",RequisitionsCreate="requisitions.create",RequisitionsApprove="requisitions.approve",JobsRead="jobs.read",JobsManage="jobs.manage";
    public const string CandidatesRead="candidates.read",CandidatesCreate="candidates.create",CandidatesUpdate="candidates.update",CandidatesDelete="candidates.delete",CandidateDocumentsRead="candidates.documents.read",CandidateDocumentsManage="candidates.documents.manage";
    public const string InterviewsRead="interviews.read",InterviewsManage="interviews.manage",InterviewsFeedback="interviews.feedback",AssessmentsRead="assessments.read",AssessmentsManage="assessments.manage";
    public const string OffersRead="offers.read",OffersManage="offers.manage",OffersApprove="offers.approve",OffersRelease="offers.release",OffersCompensationRead="offers.compensation.read";
    public const string OnboardingRead="onboarding.read",OnboardingManage="onboarding.manage",OnboardingTasks="onboarding.tasks",BackgroundChecksRead="backgroundchecks.read",BackgroundChecksManage="backgroundchecks.manage",ReferralsRead="referrals.read",ReferralsManage="referrals.manage",RecruitmentReports="recruitment.reports";
    public const string PerformanceRead="performance.read",PerformanceManage="performance.manage",PerformanceCyclesManage="performance.cycles.manage";
    public const string PerformanceGoalsSelf="performance.goals.self",PerformanceGoalsTeam="performance.goals.team",PerformanceGoalsManage="performance.goals.manage";
    public const string PerformanceReviewsSelf="performance.reviews.self",PerformanceReviewsTeam="performance.reviews.team",PerformanceReviewsHr="performance.reviews.hr",PerformanceReviewsReopen="performance.reviews.reopen",PerformanceRatingsManage="performance.ratings.manage";
    public const string PerformanceCalibrationRead="performance.calibration.read",PerformanceCalibrationManage="performance.calibration.manage";
    public const string PerformanceFeedbackSelf="performance.feedback.self",PerformanceFeedbackTeam="performance.feedback.team",PerformanceFeedbackPrivate="performance.feedback.private";
    public const string PerformanceOneOnOneSelf="performance.oneonone.self",PerformanceOneOnOneTeam="performance.oneonone.team";
    public const string PerformancePipRead="performance.pip.read",PerformancePipManage="performance.pip.manage";
    public const string PerformanceDevelopmentSelf="performance.development.self",PerformanceDevelopmentTeam="performance.development.team",PerformanceDevelopmentManage="performance.development.manage";
    public const string PerformanceSuccessionRead="performance.succession.read",PerformanceSuccessionManage="performance.succession.manage",PerformanceReports="performance.reports";
    public const string LearningRead="learning.read",LearningManage="learning.manage",LearningCatalogRead="learning.catalog.read",LearningCatalogManage="learning.catalog.manage",LearningContentManage="learning.content.manage",LearningAssign="learning.assign",LearningEnrolSelf="learning.enrol.self",LearningEnrolTeam="learning.enrol.team";
    public const string LearningProgressSelf="learning.progress.self",LearningProgressTeam="learning.progress.team",LearningProgressManage="learning.progress.manage",LearningAssessmentsRead="learning.assessments.read",LearningAssessmentsManage="learning.assessments.manage",LearningAssessmentsEvaluate="learning.assessments.evaluate";
    public const string LearningCertificatesSelf="learning.certificates.self",LearningCertificatesManage="learning.certificates.manage",LearningSkillsSelf="learning.skills.self",LearningSkillsTeam="learning.skills.team",LearningSkillsManage="learning.skills.manage",LearningCertificationsSelf="learning.certifications.self",LearningCertificationsManage="learning.certifications.manage";
    public const string LearningPathsRead="learning.paths.read",LearningPathsManage="learning.paths.manage",LearningRequestsSelf="learning.requests.self",LearningRequestsTeam="learning.requests.team",LearningRequestsApprove="learning.requests.approve",LearningInstructorsManage="learning.instructors.manage",LearningVendorsManage="learning.vendors.manage",LearningFeedbackSelf="learning.feedback.self",LearningFeedbackManage="learning.feedback.manage",LearningReports="learning.reports";
    public const string AssetsRead="assets.read",AssetsManage="assets.manage",AssetsAllocate="assets.allocate",AssetsMaintain="assets.maintain",AssetsReports="assets.reports";
    public const string ProcurementRead="procurement.read",ProcurementManage="procurement.manage",ProcurementRequest="procurement.request",ProcurementApprove="procurement.approve",PurchaseOrdersManage="purchaseorders.manage",ProcurementVendorsManage="procurement.vendors.manage";
    public const string InventoryRead="inventory.read",InventoryManage="inventory.manage",InventoryTransact="inventory.transact",InventoryReports="inventory.reports",LicensesRead="licenses.read",LicensesManage="licenses.manage";
    public const string VisitorsRead="visitors.read",VisitorsManage="visitors.manage",FacilitiesRead="facilities.read",FacilitiesManage="facilities.manage",RoomsBook="rooms.book",VehiclesRead="vehicles.read",VehiclesManage="vehicles.manage",VehiclesBook="vehicles.book";
    public const string AnnouncementsRead="announcements.read",AnnouncementsManage="announcements.manage",NotificationsSelf="notifications.self",NotificationsManage="notifications.manage";
    public const string DashboardsRead="dashboards.read",DashboardsManage="dashboards.manage",KpisRead="kpis.read",KpisManage="kpis.manage",ReportsRead="reports.read",ReportsBuild="reports.build",ReportsSchedule="reports.schedule",ReportsExport="reports.export",ExecutiveReports="reports.executive";
    public const string BackupsRead="backups.read",BackupsManage="backups.manage",RestoreApprove="restore.approve",SettingsRead="settings.read",SettingsManage="settings.manage",AuditExplore="audit.explore",FeatureFlagsManage="featureflags.manage",LocalizationManage="localization.manage",BrandingManage="branding.manage",TimeZonesManage="timezones.manage";
    public const string ApiClientsManage="api.clients.manage",WebhooksManage="webhooks.manage",PluginsManage="plugins.manage",TenantAdminDashboard="tenants.dashboard";
    public static readonly string[] All = [UsersRead, UsersManage, RolesManage, TenantsManage,
        OrganizationRead, OrganizationManage, EmployeesRead, EmployeesCreate, EmployeesUpdate,
        EmployeesDelete, EmployeesRestore, EmployeesExport, DocumentsRead, DocumentsManage,
        BankDetailsRead, BankDetailsManage, CompensationRead, ManageStatus,ShiftsRead,ShiftsManage,
        AttendanceRead,AttendanceSelf,AttendanceTeam,AttendanceManage,AttendanceImport,AttendanceCorrect,AttendanceProcess,AttendanceLock,AttendanceRegularize,AttendanceApprove,
        LeaveRead,LeaveSelf,LeaveTeam,LeaveManage,LeaveBalanceManage,LeaveApply,LeaveApprove,LeaveCancel,LeaveOverride,ApprovalsRead,ApprovalsManage,
        PayrollRead,PayrollManage,PayrollProcess,PayrollValidate,PayrollApprove,PayrollLock,PayrollReopen,PayrollPublish,PayrollExport,PayslipSelf,PayslipTeam,
        CompensationSensitiveRead,CompensationManage,CompensationApprove,TaxRead,TaxManage,LoansRead,LoansManage,LoansApprove,
        ReimbursementsRead,ReimbursementsManage,ReimbursementsApprove,BankPaymentsRead,BankPaymentsManage,BankPaymentsApprove,SettlementsRead,SettlementsManage,SettlementsApprove,
        RecruitmentRead,RecruitmentManage,RequisitionsRead,RequisitionsCreate,RequisitionsApprove,JobsRead,JobsManage,CandidatesRead,CandidatesCreate,CandidatesUpdate,CandidatesDelete,CandidateDocumentsRead,CandidateDocumentsManage,InterviewsRead,InterviewsManage,InterviewsFeedback,AssessmentsRead,AssessmentsManage,OffersRead,OffersManage,OffersApprove,OffersRelease,OffersCompensationRead,OnboardingRead,OnboardingManage,OnboardingTasks,BackgroundChecksRead,BackgroundChecksManage,ReferralsRead,ReferralsManage,RecruitmentReports,
        PerformanceRead,PerformanceManage,PerformanceCyclesManage,PerformanceGoalsSelf,PerformanceGoalsTeam,PerformanceGoalsManage,PerformanceReviewsSelf,PerformanceReviewsTeam,PerformanceReviewsHr,PerformanceReviewsReopen,PerformanceRatingsManage,PerformanceCalibrationRead,PerformanceCalibrationManage,PerformanceFeedbackSelf,PerformanceFeedbackTeam,PerformanceFeedbackPrivate,PerformanceOneOnOneSelf,PerformanceOneOnOneTeam,PerformancePipRead,PerformancePipManage,PerformanceDevelopmentSelf,PerformanceDevelopmentTeam,PerformanceDevelopmentManage,PerformanceSuccessionRead,PerformanceSuccessionManage,PerformanceReports,
        LearningRead,LearningManage,LearningCatalogRead,LearningCatalogManage,LearningContentManage,LearningAssign,LearningEnrolSelf,LearningEnrolTeam,LearningProgressSelf,LearningProgressTeam,LearningProgressManage,LearningAssessmentsRead,LearningAssessmentsManage,LearningAssessmentsEvaluate,LearningCertificatesSelf,LearningCertificatesManage,LearningSkillsSelf,LearningSkillsTeam,LearningSkillsManage,LearningCertificationsSelf,LearningCertificationsManage,LearningPathsRead,LearningPathsManage,LearningRequestsSelf,LearningRequestsTeam,LearningRequestsApprove,LearningInstructorsManage,LearningVendorsManage,LearningFeedbackSelf,LearningFeedbackManage,LearningReports,
        AssetsRead,AssetsManage,AssetsAllocate,AssetsMaintain,AssetsReports,ProcurementRead,ProcurementManage,ProcurementRequest,ProcurementApprove,PurchaseOrdersManage,ProcurementVendorsManage,InventoryRead,InventoryManage,InventoryTransact,InventoryReports,LicensesRead,LicensesManage,VisitorsRead,VisitorsManage,FacilitiesRead,FacilitiesManage,RoomsBook,VehiclesRead,VehiclesManage,VehiclesBook,AnnouncementsRead,AnnouncementsManage,NotificationsSelf,NotificationsManage,DashboardsRead,DashboardsManage,KpisRead,KpisManage,ReportsRead,ReportsBuild,ReportsSchedule,ReportsExport,ExecutiveReports,BackupsRead,BackupsManage,RestoreApprove,SettingsRead,SettingsManage,AuditExplore,FeatureFlagsManage,LocalizationManage,BrandingManage,TimeZonesManage,ApiClientsManage,WebhooksManage,PluginsManage,TenantAdminDashboard];
}
