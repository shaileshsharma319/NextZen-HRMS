using NextZen.Shared;

namespace NextZen.Modules.Learning;

public sealed class LearningCourse : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid CompanyId { get; set; }
    public string Code { get; set; } = "";
    public string Title { get; set; } = "";
    public string Category { get; set; } = "General";
    public string Difficulty { get; set; } = "Beginner";
    public string DeliveryMode { get; set; } = "SelfPaced";
    public bool IsMandatory { get; set; }
    public string Status { get; set; } = "Draft";
    public int CurrentVersion { get; set; } = 1;
    public DateOnly? ValidFrom { get; set; }
    public DateOnly? ValidTo { get; set; }
    public DateTimeOffset? PublishedAtUtc { get; set; }
    public DateTimeOffset? ArchivedAtUtc { get; set; }
    public ICollection<CourseVersion> Versions { get; set; } = [];
}

public sealed class CourseVersion : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid CourseId { get; set; }
    public int Version { get; set; }
    public string Description { get; set; } = "";
    public decimal DurationHours { get; set; }
    public string SkillsJson { get; set; } = "[]";
    public string CompetenciesJson { get; set; } = "[]";
    public string CompletionRuleJson { get; set; } = "{}";
    public bool IsPublished { get; set; }
    public DateTimeOffset? PublishedAtUtc { get; set; }
    public ICollection<CourseModule> Modules { get; set; } = [];
}

public sealed class CoursePrerequisite : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid CourseId { get; set; }
    public Guid PrerequisiteCourseId { get; set; }
    public bool MustBeCompleted { get; set; } = true;
}

public sealed class CourseTarget : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid CourseId { get; set; }
    public Guid? DepartmentId { get; set; }
    public Guid? DesignationId { get; set; }
    public Guid? GradeId { get; set; }
    public Guid? WorkLocationId { get; set; }
}

public sealed class CourseModule : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid CourseVersionId { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public int SortOrder { get; set; }
    public bool IsRequired { get; set; } = true;
    public ICollection<CourseLesson> Lessons { get; set; } = [];
}

public sealed class CourseLesson : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid ModuleId { get; set; }
    public string Title { get; set; } = "";
    public string ContentType { get; set; } = "Document";
    public string? ExternalUrl { get; set; }
    public string? StorageName { get; set; }
    public string? FileName { get; set; }
    public string? MimeType { get; set; }
    public long? Size { get; set; }
    public string? Sha256 { get; set; }
    public int SortOrder { get; set; }
    public int EstimatedMinutes { get; set; }
    public bool IsRequired { get; set; } = true;
    public bool AllowDownload { get; set; }
    public int ContentVersion { get; set; } = 1;
}
