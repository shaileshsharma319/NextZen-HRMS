using NextZen.Shared;

namespace NextZen.Modules.Attendance;

public sealed class ApprovalDefinition : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public string Name { get; set; } = "";
    public string SubjectType { get; set; } = "";
    public DateOnly EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<ApprovalDefinitionStep> Steps { get; set; } = [];
}

public sealed class ApprovalDefinitionStep : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid DefinitionId { get; set; }
    public int Sequence { get; set; }
    public string ApproverType { get; set; } = "Manager";
    public string? RequiredRole { get; set; }
    public int EscalateAfterHours { get; set; }
    public ApprovalDefinition Definition { get; set; } = null!;
}

public sealed class ApprovalInstance : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid DefinitionId { get; set; }
    public string SubjectType { get; set; } = "";
    public Guid SubjectId { get; set; }
    public Guid RequestedByEmployeeId { get; set; }
    public string Status { get; set; } = "Pending";
    public int CurrentSequence { get; set; } = 1;
    public DateTimeOffset SubmittedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? CompletedAtUtc { get; set; }
    public ICollection<ApprovalAction> Actions { get; set; } = [];
}

public sealed class ApprovalAction : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid InstanceId { get; set; }
    public int Sequence { get; set; }
    public Guid? AssignedApproverUserId { get; set; }
    public Guid? DelegatedToUserId { get; set; }
    public string Action { get; set; } = "Pending";
    public string? Comments { get; set; }
    public DateTimeOffset? ActionedAtUtc { get; set; }
    public DateTimeOffset? EscalationDueAtUtc { get; set; }
    public ApprovalInstance Instance { get; set; } = null!;
}
