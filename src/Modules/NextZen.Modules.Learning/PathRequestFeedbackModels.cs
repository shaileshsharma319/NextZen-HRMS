using NextZen.Shared;

namespace NextZen.Modules.Learning;

public sealed class LearningPath : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid CompanyId { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public int Version { get; set; } = 1;
    public string Status { get; set; } = "Draft";
    public string TargetRoles { get; set; } = "";
    public string TargetSkillsJson { get; set; } = "[]";
    public string CompletionRuleJson { get; set; } = "{}";
    public Guid? CertificateTemplateId { get; set; }
    public ICollection<LearningPathCourse> Courses { get; set; } = [];
}

public sealed class LearningPathCourse : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid PathId { get; set; }
    public Guid CourseId { get; set; }
    public Guid? PrerequisitePathCourseId { get; set; }
    public int SortOrder { get; set; }
    public bool IsMandatory { get; set; } = true;
}

public sealed class LearningPathEnrollment : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid PathId { get; set; }
    public Guid EmployeeId { get; set; }
    public int PathVersion { get; set; }
    public decimal CompletionPercent { get; set; }
    public string Status { get; set; } = "Assigned";
    public DateTimeOffset AssignedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? CompletedAtUtc { get; set; }
}

public sealed class TrainingRequest : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid EmployeeId { get; set; }
    public Guid? CourseId { get; set; }
    public string RequestedProvider { get; set; } = "";
    public string BusinessJustification { get; set; } = "";
    public string SkillGapReason { get; set; } = "";
    public decimal EstimatedCost { get; set; }
    public string RequestType { get; set; } = "EmployeeRequest";
    public string Status { get; set; } = "PendingApproval";
    public Guid? ApprovalInstanceId { get; set; }
    public string? DecisionReason { get; set; }
}

public sealed class TrainingRequestHistory : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid RequestId { get; set; }
    public string Action { get; set; } = "";
    public string FromStatus { get; set; } = "";
    public string ToStatus { get; set; } = "";
    public string? Reason { get; set; }
}

public sealed class LearningFeedback : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid EmployeeId { get; set; }
    public Guid? CourseId { get; set; }
    public Guid? SessionId { get; set; }
    public Guid? InstructorId { get; set; }
    public string FeedbackType { get; set; } = "Immediate";
    public decimal CourseRating { get; set; }
    public decimal ContentRating { get; set; }
    public decimal TrainerRating { get; set; }
    public decimal EffectivenessScore { get; set; }
    public string CommentsProtected { get; set; } = "";
    public bool IsAnonymous { get; set; }
    public bool IsManagerEffectivenessReview { get; set; }
}
