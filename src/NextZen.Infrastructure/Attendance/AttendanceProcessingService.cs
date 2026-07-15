using Microsoft.EntityFrameworkCore;
using NextZen.Infrastructure.Persistence;
using NextZen.Modules.Attendance;
using NextZen.Modules.Employees;

namespace NextZen.Infrastructure.Attendance;

public interface IAttendanceProcessingService
{
    Task<DailyAttendance> ProcessAsync(Guid employeeId,DateOnly date,bool force,CancellationToken ct);
    Task<int> ProcessMonthAsync(Guid companyId,int year,int month,CancellationToken ct);
}
public sealed class AttendanceProcessingService(AppDbContext db,IAttendanceCalculator calculator):IAttendanceProcessingService
{
    public async Task<DailyAttendance> ProcessAsync(Guid employeeId,DateOnly date,bool force,CancellationToken ct)
    {
        var employee=await db.Employees.SingleOrDefaultAsync(x=>x.Id==employeeId,ct)??throw new KeyNotFoundException("Employee was not found.");if(await IsLocked(employee.CompanyId,date,ct))throw new InvalidOperationException("The attendance period is locked.");var assignment=await db.ShiftAssignments.Where(x=>x.EmployeeId==employeeId&&x.EffectiveFrom<=date&&(x.EffectiveTo==null||x.EffectiveTo>=date)).OrderByDescending(x=>x.EffectiveFrom).FirstOrDefaultAsync(ct)??throw new InvalidOperationException("No effective shift assignment exists.");var shift=await db.Shifts.Include(x=>x.WeeklyOffs).SingleAsync(x=>x.Id==assignment.ShiftId,ct);
        var zone=TimeZoneInfo.FindSystemTimeZoneById(shift.TimeZoneId);var localStart=date.ToDateTime(TimeOnly.MinValue,DateTimeKind.Unspecified);var from=new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(localStart.AddHours(-6),zone),TimeSpan.Zero);var to=new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(localStart.AddDays(2).AddHours(8),zone),TimeSpan.Zero);var punches=await db.AttendancePunches.Where(x=>x.EmployeeId==employeeId&&x.PunchedAtUtc>=from&&x.PunchedAtUtc<=to).Select(x=>x.PunchedAtUtc).ToListAsync(ct);
        var weeklyOff=shift.WeeklyOffs.Any(x=>x.DayOfWeek==date.DayOfWeek&&(x.WeekOfMonth==0||x.WeekOfMonth==(date.Day-1)/7+1));var holiday=await db.Holidays.AnyAsync(x=>x.Date==date,ct);var approvedLeave=await db.LeaveRequests.Join(db.LeaveTypes,r=>r.LeaveTypeId,t=>t.Id,(r,t)=>new{r,t}).Where(x=>x.r.EmployeeId==employeeId&&x.r.Status=="Approved"&&x.r.FromDate<=date&&x.r.ToDate>=date).Select(x=>x.t.IsPaid?AttendanceStatuses.PaidLeave:AttendanceStatuses.UnpaidLeave).FirstOrDefaultAsync(ct);var result=calculator.Calculate(shift,date,punches,holiday,weeklyOff,approvedLeave);
        var daily=await db.DailyAttendances.SingleOrDefaultAsync(x=>x.EmployeeId==employeeId&&x.AttendanceDate==date,ct);if(daily is {IsManuallyCorrected:true}&&!force)return daily;daily??=new DailyAttendance{TenantId=employee.TenantId,EmployeeId=employee.Id,AttendanceDate=date};daily.ShiftId=shift.Id;daily.FirstInUtc=result.FirstInUtc;daily.LastOutUtc=result.LastOutUtc;daily.WorkingMinutes=result.WorkingMinutes;daily.BreakMinutes=result.BreakMinutes;daily.LateMinutes=result.LateMinutes;daily.EarlyDepartureMinutes=result.EarlyDepartureMinutes;daily.OvertimeMinutes=result.OvertimeMinutes;daily.Status=result.Status;if(db.Entry(daily).State==EntityState.Detached)db.DailyAttendances.Add(daily);await db.SaveChangesAsync(ct);return daily;
    }
    public async Task<int> ProcessMonthAsync(Guid companyId,int year,int month,CancellationToken ct){if(month is<1 or>12)throw new ArgumentOutOfRangeException(nameof(month));var employees=await db.Employees.Where(x=>x.CompanyId==companyId&&x.IsActive).Select(x=>x.Id).ToListAsync(ct);var days=DateTime.DaysInMonth(year,month);var count=0;foreach(var employee in employees)for(var day=1;day<=days;day++){await ProcessAsync(employee,new DateOnly(year,month,day),false,ct);count++;}return count;}
    private Task<bool> IsLocked(Guid companyId,DateOnly date,CancellationToken ct)=>db.AttendancePeriodLocks.AnyAsync(x=>x.CompanyId==companyId&&x.Year==date.Year&&x.Month==date.Month&&x.IsLocked,ct);
}
