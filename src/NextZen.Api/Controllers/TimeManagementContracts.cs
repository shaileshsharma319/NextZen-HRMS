using System.ComponentModel.DataAnnotations;

namespace NextZen.Api.Controllers;

public sealed record ShiftRequest(Guid CompanyId,Guid? BranchId,Guid? WorkLocationId,[Required,MaxLength(150)]string Name,[Required,MaxLength(30)]string Code,TimeOnly StartTime,TimeOnly EndTime,[Required]string TimeZoneId,int GraceInMinutes,int GraceOutMinutes,int MinimumWorkingMinutes,int HalfDayMinutes,int OvertimeAfterMinutes,bool IsRotational,bool IsActive,int[] WeeklyOffDays,Guid? ConcurrencyToken=null);
public sealed record ShiftResponse(Guid Id,string Name,string Code,TimeOnly StartTime,TimeOnly EndTime,string TimeZoneId,bool CrossesMidnight,bool IsRotational,bool IsActive,Guid CompanyId,Guid? BranchId,Guid? WorkLocationId,Guid ConcurrencyToken);
public sealed record ShiftAssignmentRequest(Guid EmployeeId,Guid ShiftId,DateOnly EffectiveFrom,DateOnly? EffectiveTo,string? Reason);
public sealed record PunchRequest(Guid? EmployeeId,DateTimeOffset? PunchedAtUtc,string Direction="Auto",string Source="Web",string? DeviceIdentifier=null);
public sealed record AttendanceQuery(Guid? EmployeeId,DateOnly? From,DateOnly? To,string? Status,int Page=1,int PageSize=31);
public sealed record AttendanceCorrectionRequest(DateTimeOffset? FirstInUtc,DateTimeOffset? LastOutUtc,string Status,[Required]string Reason,Guid ConcurrencyToken);
public sealed record RegularizationRequest(DateOnly AttendanceDate,DateTimeOffset? RequestedFirstInUtc,DateTimeOffset? RequestedLastOutUtc,[Required,MaxLength(1000)]string Reason);
public sealed record ProcessAttendanceRequest(Guid CompanyId,int Year,int Month);
public sealed record LockAttendanceRequest(Guid CompanyId,int Year,int Month,bool Locked,Guid? ConcurrencyToken=null);
public sealed record OvertimeRequestDto(DateOnly WorkDate,int RequestedMinutes,[Required]string Reason);
public sealed record LeaveTypeRequest(Guid CompanyId,[Required,MaxLength(150)]string Name,[Required,MaxLength(30)]string Code,bool IsPaid,bool IsCompensatory,bool IsActive=true,Guid? ConcurrencyToken=null);
public sealed record LeavePolicyRequest(Guid CompanyId,Guid LeaveTypeId,[Required]string Name,DateOnly EffectiveFrom,DateOnly? EffectiveTo,decimal MonthlyAccrual,decimal AnnualAccrual,decimal OpeningBalance,decimal MaximumBalance,decimal CarryForwardLimit,decimal EncashmentLimit,decimal MinimumRequestDays,decimal MaximumRequestDays,bool AllowHalfDay,bool AllowNegativeBalance,bool SandwichRule,bool IncludePrefixHolidays,bool IncludeSuffixHolidays,bool SupportingDocumentRequired,decimal SupportingDocumentAfterDays,bool IsActive=true,Guid? ConcurrencyToken=null);
public sealed record ApplyLeaveRequest(Guid LeaveTypeId,DateOnly FromDate,DateOnly ToDate,bool IsHalfDay,string? HalfDayPeriod,[Required,MaxLength(1000)]string Reason,string? SupportingDocumentPath=null,Guid? EmployeeId=null);
public sealed record LeaveDecisionRequest([Required]string Decision,string? Reason);
public sealed record LeaveBalanceAdjustmentRequest(Guid EmployeeId,Guid LeaveTypeId,int Year,decimal Quantity,[Required]string Notes);
public sealed record LeaveAccrualRequest(Guid CompanyId,int Year,int CompletedMonths);
public sealed record LeaveCarryForwardRequest(Guid CompanyId,int FromYear,int ToYear);
public sealed record LeaveEncashmentRequest(Guid EmployeeId,Guid LeaveTypeId,int Year,decimal Quantity,[Required]string Notes);
public sealed record ApprovalActionRequest([Required]string Action,string? Comments,Guid ConcurrencyToken);
public sealed record ApprovalDefinitionRequest([Required]string Name,[Required]string SubjectType,DateOnly EffectiveFrom,DateOnly? EffectiveTo,bool IsActive,IReadOnlyList<ApprovalStepRequest> Steps,Guid? ConcurrencyToken=null);
public sealed record ApprovalStepRequest(int Sequence,[Required]string ApproverType,string? RequiredRole,int EscalateAfterHours);
