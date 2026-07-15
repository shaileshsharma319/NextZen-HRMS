using NextZen.Shared;

namespace NextZen.Modules.Performance;

public sealed class ContinuousFeedback : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid FromEmployeeId { get; set; }
    public Guid ToEmployeeId { get; set; }
    public string Type { get; set; } = "Feedback";
    public string Category { get; set; } = "General";
    public string Visibility { get; set; } = "EmployeeAndManager";
    public string ProtectedContent { get; set; } = "";
    public bool IsAcknowledged { get; set; }
    public DateTimeOffset? AcknowledgedAtUtc { get; set; }
}

public sealed class FeedbackRequest : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid RequestedByEmployeeId { get; set; }
    public Guid RequestedFromEmployeeId { get; set; }
    public Guid SubjectEmployeeId { get; set; }
    public string Prompt { get; set; } = "";
    public DateTimeOffset DueAtUtc { get; set; }
    public string Status { get; set; } = "Pending";
    public Guid? FeedbackId { get; set; }
}

public sealed class OneToOneMeeting : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid EmployeeId { get; set; }
    public Guid ManagerEmployeeId { get; set; }
    public DateTimeOffset ScheduledAtUtc { get; set; }
    public string TimeZoneId { get; set; } = "Asia/Kolkata";
    public string Agenda { get; set; } = "";
    public string EmployeeVisibleNotes { get; set; } = "";
    public string ProtectedManagerNotes { get; set; } = "";
    public string Status { get; set; } = "Scheduled";
    public Guid? FollowUpMeetingId { get; set; }
    public ICollection<OneToOneActionItem> ActionItems { get; set; } = [];
}

public sealed class OneToOneActionItem : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid MeetingId { get; set; }
    public string Description { get; set; } = "";
    public Guid OwnerEmployeeId { get; set; }
    public DateOnly DueDate { get; set; }
    public string Status { get; set; } = "Open";
}
