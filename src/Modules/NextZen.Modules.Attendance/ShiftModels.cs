using NextZen.Shared;

namespace NextZen.Modules.Attendance;

public sealed class ShiftDefinition : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid CompanyId { get; set; }
    public Guid? BranchId { get; set; }
    public Guid? WorkLocationId { get; set; }
    public string Name { get; set; } = "";
    public string Code { get; set; } = "";
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public string TimeZoneId { get; set; } = "UTC";
    public int GraceInMinutes { get; set; }
    public int GraceOutMinutes { get; set; }
    public int MinimumWorkingMinutes { get; set; }
    public int HalfDayMinutes { get; set; }
    public int OvertimeAfterMinutes { get; set; }
    public bool CrossesMidnight { get; set; }
    public bool IsRotational { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<ShiftWeeklyOff> WeeklyOffs { get; set; } = [];
}

public sealed class ShiftWeeklyOff : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid ShiftId { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public int WeekOfMonth { get; set; }
    public ShiftDefinition Shift { get; set; } = null!;
}

public sealed class ShiftAssignment : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid EmployeeId { get; set; }
    public Guid ShiftId { get; set; }
    public DateOnly EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }
    public string? Reason { get; set; }
}
