using NextZen.Shared;

namespace NextZen.Modules.Performance;

public sealed class Competency : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Category { get; set; } = "Core";
    public string Description { get; set; } = "";
    public bool IsActive { get; set; } = true;
    public ICollection<CompetencyLevel> Levels { get; set; } = [];
}

public sealed class CompetencyLevel : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid CompetencyId { get; set; }
    public int Level { get; set; }
    public string Label { get; set; } = "";
    public string ProficiencyDescription { get; set; } = "";
}

public sealed class DesignationCompetency : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid DesignationId { get; set; }
    public Guid CompetencyId { get; set; }
    public int RequiredLevel { get; set; }
    public decimal Weightage { get; set; }
    public DateOnly EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }
}

public sealed class EmployeeCompetencyAssignment : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid EmployeeId { get; set; }
    public Guid CompetencyId { get; set; }
    public int CurrentLevel { get; set; }
    public int TargetLevel { get; set; }
    public DateOnly EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }
}

public sealed class PerformanceReview : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid CycleId { get; set; }
    public Guid EmployeeId { get; set; }
    public string Status { get; set; } = "NotStarted";
    public decimal? GoalScore { get; set; }
    public decimal? CompetencyScore { get; set; }
    public decimal? OverallScore { get; set; }
    public Guid? FinalRatingLevelId { get; set; }
    public decimal? PreCalibrationScore { get; set; }
    public decimal? CalibratedScore { get; set; }
    public string? OverrideReason { get; set; }
    public DateTimeOffset? SubmittedAtUtc { get; set; }
    public DateTimeOffset? FinalizedAtUtc { get; set; }
    public DateTimeOffset? AcknowledgedAtUtc { get; set; }
    public ICollection<ReviewerAssignment> Reviewers { get; set; } = [];
    public ICollection<ReviewSection> Sections { get; set; } = [];
}

public sealed class ReviewerAssignment : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid ReviewId { get; set; }
    public Guid ReviewerEmployeeId { get; set; }
    public string ReviewerType { get; set; } = "Manager";
    public bool IsAnonymous { get; set; }
    public int Sequence { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTimeOffset? SubmittedAtUtc { get; set; }
}

public sealed class ReviewSection : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid ReviewId { get; set; }
    public Guid ReviewerAssignmentId { get; set; }
    public string SectionType { get; set; } = "Goals";
    public decimal Score { get; set; }
    public string ProtectedContent { get; set; } = "";
}

public sealed class ReviewHistory : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid ReviewId { get; set; }
    public string Action { get; set; } = "";
    public string FromStatus { get; set; } = "";
    public string ToStatus { get; set; } = "";
    public string? Reason { get; set; }
    public string SnapshotJson { get; set; } = "{}";
}
