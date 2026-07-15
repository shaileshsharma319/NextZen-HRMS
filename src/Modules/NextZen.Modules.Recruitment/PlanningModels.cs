using NextZen.Shared;
namespace NextZen.Modules.Recruitment;

public sealed class ManpowerRequisition:AuditableEntity,ITenantEntity
{
 public Guid TenantId{get;set;} public Guid CompanyId{get;set;} public Guid? BranchId{get;set;} public Guid DepartmentId{get;set;} public Guid DesignationId{get;set;} public Guid? EmploymentTypeId{get;set;} public Guid HiringManagerEmployeeId{get;set;} public Guid? RecruiterUserId{get;set;}
 public string RequisitionNumber{get;set;}=""; public string RequestType{get;set;}="NewPosition"; public string PositionTitle{get;set;}=""; public int VacancyCount{get;set;}=1; public string RequiredSkills{get;set;}=""; public decimal MinimumExperienceYears{get;set;} public decimal MaximumExperienceYears{get;set;} public decimal? MinimumSalary{get;set;} public decimal? MaximumSalary{get;set;} public DateOnly TargetJoiningDate{get;set;} public string BusinessJustification{get;set;}=""; public bool BudgetApproved{get;set;} public string Status{get;set;}="Draft"; public Guid? ApprovalInstanceId{get;set;} public DateTimeOffset? ClosedAtUtc{get;set;} public string? ClosureReason{get;set;}
}
public sealed class RecruitmentPipelineStage:AuditableEntity,ITenantEntity
{
 public Guid TenantId{get;set;} public Guid CompanyId{get;set;} public string Name{get;set;}=""; public string Code{get;set;}=""; public int Sequence{get;set;} public bool RequiresComment{get;set;} public bool IsTerminal{get;set;} public bool IsRejection{get;set;} public bool IsActive{get;set;}=true;
}
public sealed class JobOpening:AuditableEntity,ITenantEntity
{
 public Guid TenantId{get;set;} public Guid CompanyId{get;set;} public Guid RequisitionId{get;set;} public Guid? BranchId{get;set;} public Guid DepartmentId{get;set;} public Guid DesignationId{get;set;} public Guid? EmploymentTypeId{get;set;} public Guid? WorkLocationId{get;set;} public Guid HiringManagerEmployeeId{get;set;} public Guid? RecruiterUserId{get;set;}
 public string JobNumber{get;set;}=""; public string Title{get;set;}=""; public string Description{get;set;}=""; public string Responsibilities{get;set;}=""; public string RequiredQualifications{get;set;}=""; public string RequiredSkills{get;set;}=""; public decimal MinimumExperienceYears{get;set;} public decimal MaximumExperienceYears{get;set;} public decimal? MinimumSalary{get;set;} public decimal? MaximumSalary{get;set;} public bool ShowSalaryPublicly{get;set;} public int VacancyCount{get;set;} public string Visibility{get;set;}="External"; public DateOnly OpensOn{get;set;} public DateOnly? ClosesOn{get;set;} public string Status{get;set;}="Draft"; public bool IsPublished{get;set;} public string PublicSlug{get;set;}="";
}
public sealed class JobOpeningHistory:AuditableEntity,ITenantEntity{public Guid TenantId{get;set;}public Guid JobOpeningId{get;set;}public string Action{get;set;}="";public string SnapshotJson{get;set;}="{}";}
