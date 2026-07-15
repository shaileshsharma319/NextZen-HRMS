using NextZen.Shared;

namespace NextZen.Modules.Attendance;

public static class AttendanceStatuses
{
    public const string Present="Present",Absent="Absent",HalfDay="HalfDay",WeeklyOff="WeeklyOff",Holiday="Holiday",WorkFromHome="WorkFromHome",OnDuty="OnDuty",PaidLeave="PaidLeave",UnpaidLeave="UnpaidLeave",MissingPunch="MissingPunch";
}

public sealed class AttendancePunch : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid EmployeeId { get; set; }
    public DateTimeOffset PunchedAtUtc { get; set; }
    public string Direction { get; set; } = "Auto";
    public string Source { get; set; } = "Web";
    public string? DeviceIdentifier { get; set; }
    public string DeduplicationKey { get; set; } = "";
    public Guid? ImportBatchId { get; set; }
}

public sealed class DailyAttendance : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid EmployeeId { get; set; }
    public Guid? ShiftId { get; set; }
    public DateOnly AttendanceDate { get; set; }
    public DateTimeOffset? FirstInUtc { get; set; }
    public DateTimeOffset? LastOutUtc { get; set; }
    public int WorkingMinutes { get; set; }
    public int BreakMinutes { get; set; }
    public int LateMinutes { get; set; }
    public int EarlyDepartureMinutes { get; set; }
    public int OvertimeMinutes { get; set; }
    public string Status { get; set; } = AttendanceStatuses.Absent;
    public bool IsLocked { get; set; }
    public bool IsManuallyCorrected { get; set; }
    public string? Notes { get; set; }
}

public sealed class AttendanceRegularization : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid EmployeeId { get; set; }
    public Guid? DailyAttendanceId { get; set; }
    public DateOnly AttendanceDate { get; set; }
    public DateTimeOffset? RequestedFirstInUtc { get; set; }
    public DateTimeOffset? RequestedLastOutUtc { get; set; }
    public string Reason { get; set; } = "";
    public string Status { get; set; } = "Pending";
    public Guid? ApprovalInstanceId { get; set; }
}

public sealed class AttendancePeriodLock : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid CompanyId { get; set; }
    public int Year { get; set; }
    public int Month { get; set; }
    public bool IsLocked { get; set; }
    public DateTimeOffset? LockedAtUtc { get; set; }
    public Guid? LockedBy { get; set; }
}

public sealed class OvertimeRequest : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid EmployeeId { get; set; }
    public DateOnly WorkDate { get; set; }
    public int RequestedMinutes { get; set; }
    public string Reason { get; set; } = "";
    public string Status { get; set; } = "Pending";
    public Guid? ApprovalInstanceId { get; set; }
}

public sealed class AttendanceImportBatch : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public string FileName { get; set; } = "";
    public string Source { get; set; } = "CSV";
    public string Status { get; set; } = "Pending";
    public int TotalRows { get; set; }
    public int SuccessfulRows { get; set; }
    public int FailedRows { get; set; }
    public DateTimeOffset ImportedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public ICollection<AttendanceImportError> Errors { get; set; } = [];
}

public sealed class AttendanceImportError : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid BatchId { get; set; }
    public int RowNumber { get; set; }
    public string RawData { get; set; } = "";
    public string ErrorCode { get; set; } = "";
    public string ErrorMessage { get; set; } = "";
    public bool IsResolved { get; set; }
    public AttendanceImportBatch Batch { get; set; } = null!;
}
