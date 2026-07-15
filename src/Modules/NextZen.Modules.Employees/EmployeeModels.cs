using NextZen.Shared;

namespace NextZen.Modules.Employees;

public sealed class Employee : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid CompanyId { get; set; }
    public Guid? BranchId { get; set; }
    public Guid? DepartmentId { get; set; }
    public Guid? DesignationId { get; set; }
    public Guid? ManagerId { get; set; }
    public Guid? EmploymentTypeId { get; set; }
    public Guid? GradeId { get; set; }
    public Guid? CostCentreId { get; set; }
    public Guid? WorkLocationId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string WorkEmail { get; set; } = string.Empty;
    public string? PersonalEmail { get; set; }
    public string? Phone { get; set; }
    public string? Gender { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public DateOnly JoiningDate { get; set; }
    public string EmploymentType { get; set; } = "Permanent";
    public string Status { get; set; } = "Active";
    public bool IsActive { get; set; } = true;
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? PostalCode { get; set; }
    public DateOnly? ProbationEndDate { get; set; }
    public DateOnly? ConfirmationDate { get; set; }
    public DateOnly? ResignationDate { get; set; }
    public DateOnly? LastWorkingDate { get; set; }
    public string? ExitReason { get; set; }
    public string? ProfilePhotoPath { get; set; }
}

public abstract class EmployeeSection : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid EmployeeId { get; set; }
}

public sealed class EmergencyContact : EmployeeSection { public string Name { get; set; } = ""; public string Relationship { get; set; } = ""; public string Phone { get; set; } = ""; }
public sealed class EmployeeBankDetail : EmployeeSection { public string BankName { get; set; } = ""; public string AccountHolderName { get; set; } = ""; public string AccountNumberEncrypted { get; set; } = ""; public string AccountNumberLast4 { get; set; } = ""; public string IfscCode { get; set; } = ""; }
public sealed class EmployeeEducation : EmployeeSection { public string Institution { get; set; } = ""; public string Qualification { get; set; } = ""; public int? CompletionYear { get; set; } }
public sealed class PreviousEmployment : EmployeeSection { public string Employer { get; set; } = ""; public string JobTitle { get; set; } = ""; public DateOnly? FromDate { get; set; } public DateOnly? ToDate { get; set; } }
public sealed class EmployeeSkill : EmployeeSection { public string Name { get; set; } = ""; public string? Proficiency { get; set; } }
public sealed class EmployeeCertification : EmployeeSection { public string Name { get; set; } = ""; public string? Issuer { get; set; } public DateOnly? ExpiryDate { get; set; } }
public sealed class EmployeeDependant : EmployeeSection { public string Name { get; set; } = ""; public string Relationship { get; set; } = ""; public DateOnly? DateOfBirth { get; set; } }
public sealed class EmployeeIdentityDocument : EmployeeSection { public string DocumentType { get; set; } = ""; public string MaskedNumber { get; set; } = ""; public string? StoragePath { get; set; } }

public sealed class EmployeeDocument : EmployeeSection
{
    public string Category { get; set; } = "";
    public string OriginalFileName { get; set; } = "";
    public string StorageName { get; set; } = "";
    public string ContentType { get; set; } = "";
    public long Size { get; set; }
    public Guid UploadedBy { get; set; }
    public DateTimeOffset UploadedAt { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class EmployeeHistory : EmployeeSection
{
    public string ChangeType { get; set; } = "";
    public Guid? FromBranchId { get; set; }
    public Guid? ToBranchId { get; set; }
    public Guid? FromDepartmentId { get; set; }
    public Guid? ToDepartmentId { get; set; }
    public Guid? FromDesignationId { get; set; }
    public Guid? ToDesignationId { get; set; }
    public Guid? FromManagerId { get; set; }
    public Guid? ToManagerId { get; set; }
    public DateOnly EffectiveDate { get; set; }
    public string? Reason { get; set; }
}

public sealed class EmployeeNumberSequence : ITenantEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; set; }
    public Guid CompanyId { get; set; }
    public Guid? BranchId { get; set; }
    public string CompanyPrefix { get; set; } = "";
    public string? BranchPrefix { get; set; }
    public int NumericLength { get; set; } = 5;
    public int StartingNumber { get; set; } = 1;
    public string YearMode { get; set; } = "Calendar";
    public int CurrentValue { get; set; }
    public Guid ConcurrencyToken { get; set; } = Guid.NewGuid();
}
