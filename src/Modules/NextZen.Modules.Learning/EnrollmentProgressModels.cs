using NextZen.Shared;

namespace NextZen.Modules.Learning;

public sealed class LearningAssignment : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid CourseId { get; set; }
    public Guid? EmployeeId { get; set; }
    public Guid? DepartmentId { get; set; }
    public Guid? DesignationId { get; set; }
    public Guid? GradeId { get; set; }
    public string AssignmentType { get; set; } = "Individual";
    public bool IsMandatory { get; set; }
    public DateOnly DueDate { get; set; }
    public string Priority { get; set; } = "Normal";
    public string Reason { get; set; } = "";
    public Guid AssignedByUserId { get; set; }
}

public sealed class CourseEnrollment : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid CourseId { get; set; }
    public Guid EmployeeId { get; set; }
    public Guid? BatchId { get; set; }
    public Guid? AssignmentId { get; set; }
    public int EnrollmentNumber { get; set; } = 1;
    public string Source { get; set; } = "Self";
    public string Status { get; set; } = "Enrolled";
    public bool ApprovalRequired { get; set; }
    public Guid? ApprovalInstanceId { get; set; }
    public DateTimeOffset EnrolledAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateOnly? DueDate { get; set; }
    public DateTimeOffset? CancelledAtUtc { get; set; }
    public string? CancellationReason { get; set; }
}

public sealed class TrainingWaitlistEntry : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid BatchId { get; set; }
    public Guid EmployeeId { get; set; }
    public int Position { get; set; }
    public string Status { get; set; } = "Waiting";
    public DateTimeOffset JoinedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? PromotedAtUtc { get; set; }
}

public sealed class CourseProgress : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid EnrollmentId { get; set; }
    public decimal CompletionPercent { get; set; }
    public DateTimeOffset? StartedAtUtc { get; set; }
    public DateTimeOffset? CompletedAtUtc { get; set; }
    public DateTimeOffset? LastAccessedAtUtc { get; set; }
    public int TimeSpentMinutes { get; set; }
    public int Attempts { get; set; }
    public DateTimeOffset? ExpiresAtUtc { get; set; }
    public bool IsOverdue { get; set; }
    public bool RequiresRecertification { get; set; }
}

public sealed class LessonProgress : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid EnrollmentId { get; set; }
    public Guid LessonId { get; set; }
    public decimal CompletionPercent { get; set; }
    public int LastPositionSeconds { get; set; }
    public int TimeSpentMinutes { get; set; }
    public bool IsCompleted { get; set; }
    public DateTimeOffset? CompletedAtUtc { get; set; }
}

public sealed class EnrollmentHistory : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid EnrollmentId { get; set; }
    public string Action { get; set; } = "";
    public string FromStatus { get; set; } = "";
    public string ToStatus { get; set; } = "";
    public string? Reason { get; set; }
}

public sealed class ModuleProgress : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid EnrollmentId { get; set; }
    public Guid ModuleId { get; set; }
    public decimal CompletionPercent { get; set; }
    public bool IsCompleted { get; set; }
    public DateTimeOffset? CompletedAtUtc { get; set; }
}

public sealed class LearningContentAccess : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid LessonId { get; set; }
    public Guid? EmployeeId { get; set; }
    public DateTimeOffset AccessedAtUtc { get; set; }
    public bool WasDownload { get; set; }
}
