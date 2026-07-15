using NextZen.Shared;

namespace NextZen.Modules.Learning;

public sealed class TrainingProgramme : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid CompanyId { get; set; }
    public Guid CourseId { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Status { get; set; } = "Draft";
    public Guid? CostCentreId { get; set; }
    public decimal BudgetAmount { get; set; }
}

public sealed class TrainingBatch : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid ProgrammeId { get; set; }
    public string Code { get; set; } = "";
    public int Capacity { get; set; }
    public DateTimeOffset RegistrationOpensAtUtc { get; set; }
    public DateTimeOffset RegistrationClosesAtUtc { get; set; }
    public string Status { get; set; } = "Scheduled";
    public decimal Cost { get; set; }
    public Guid? BranchId { get; set; }
    public Guid? WorkLocationId { get; set; }
    public ICollection<TrainingSession> Sessions { get; set; } = [];
}

public sealed class TrainingSession : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid BatchId { get; set; }
    public Guid? InstructorId { get; set; }
    public DateTimeOffset StartsAtUtc { get; set; }
    public DateTimeOffset EndsAtUtc { get; set; }
    public string TimeZoneId { get; set; } = "Asia/Kolkata";
    public string DeliveryMode { get; set; } = "Physical";
    public string? Venue { get; set; }
    public string? MeetingLink { get; set; }
    public string Status { get; set; } = "Scheduled";
    public string? CancellationReason { get; set; }
    public string? CalendarReference { get; set; }
}

public sealed class SessionAttendance : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid SessionId { get; set; }
    public Guid EmployeeId { get; set; }
    public string Status { get; set; } = "Present";
    public int AttendedMinutes { get; set; }
    public string? Remarks { get; set; }
}

public sealed class LearningInstructor : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid? EmployeeId { get; set; }
    public Guid? VendorId { get; set; }
    public string Name { get; set; } = "";
    public string Type { get; set; } = "Internal";
    public string ContactProtected { get; set; } = "";
    public string Expertise { get; set; } = "";
    public decimal Rating { get; set; }
    public decimal CostPerSession { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class TrainingVendor : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public string Name { get; set; } = "";
    public string ContactProtected { get; set; } = "";
    public string Expertise { get; set; } = "";
    public decimal Rating { get; set; }
    public string? ContractReference { get; set; }
    public bool IsActive { get; set; } = true;
}
