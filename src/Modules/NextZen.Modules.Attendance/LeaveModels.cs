using NextZen.Shared;

namespace NextZen.Modules.Attendance;

public sealed class LeaveType : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid CompanyId { get; set; }
    public string Name { get; set; } = "";
    public string Code { get; set; } = "";
    public bool IsPaid { get; set; }
    public bool IsCompensatory { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class LeavePolicy : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid CompanyId { get; set; }
    public Guid LeaveTypeId { get; set; }
    public string Name { get; set; } = "";
    public DateOnly EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }
    public decimal MonthlyAccrual { get; set; }
    public decimal AnnualAccrual { get; set; }
    public decimal OpeningBalance { get; set; }
    public decimal MaximumBalance { get; set; }
    public decimal CarryForwardLimit { get; set; }
    public decimal EncashmentLimit { get; set; }
    public decimal MinimumRequestDays { get; set; } = 0.5m;
    public decimal MaximumRequestDays { get; set; } = 365;
    public bool AllowHalfDay { get; set; }
    public bool AllowNegativeBalance { get; set; }
    public bool SandwichRule { get; set; }
    public bool IncludePrefixHolidays { get; set; }
    public bool IncludeSuffixHolidays { get; set; }
    public bool SupportingDocumentRequired { get; set; }
    public decimal SupportingDocumentAfterDays { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class LeaveBalance : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid EmployeeId { get; set; }
    public Guid LeaveTypeId { get; set; }
    public int Year { get; set; }
    public decimal Accrued { get; set; }
    public decimal Used { get; set; }
    public decimal Pending { get; set; }
    public decimal CarriedForward { get; set; }
    public decimal Encashed { get; set; }
    public decimal Available => Accrued + CarriedForward - Used - Pending - Encashed;
}

public sealed class LeaveBalanceLedger : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid EmployeeId { get; set; }
    public Guid LeaveTypeId { get; set; }
    public Guid? LeaveRequestId { get; set; }
    public DateOnly TransactionDate { get; set; }
    public string TransactionType { get; set; } = "";
    public decimal Quantity { get; set; }
    public decimal BalanceAfter { get; set; }
    public string? Notes { get; set; }
}

public sealed class LeaveRequest : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid EmployeeId { get; set; }
    public Guid LeaveTypeId { get; set; }
    public DateOnly FromDate { get; set; }
    public DateOnly ToDate { get; set; }
    public decimal RequestedDays { get; set; }
    public bool IsHalfDay { get; set; }
    public string? HalfDayPeriod { get; set; }
    public string Reason { get; set; } = "";
    public string Status { get; set; } = "Pending";
    public string? SupportingDocumentPath { get; set; }
    public Guid? ApprovalInstanceId { get; set; }
    public DateTimeOffset? CancelledAtUtc { get; set; }
    public DateTimeOffset? WithdrawnAtUtc { get; set; }
}
