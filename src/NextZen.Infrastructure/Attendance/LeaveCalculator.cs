using NextZen.Modules.Attendance;

namespace NextZen.Infrastructure.Attendance;

public interface ILeaveCalculator
{
    decimal CalculateDays(LeavePolicy policy,DateOnly from,DateOnly to,bool halfDay,IReadOnlySet<DateOnly> holidays,IReadOnlySet<DateOnly> weeklyOffs);
    decimal Accrual(LeavePolicy policy,int completedMonths);
    decimal CarryForward(LeavePolicy policy,decimal closingBalance);
}
public sealed class LeaveCalculator:ILeaveCalculator
{
    public decimal CalculateDays(LeavePolicy policy,DateOnly from,DateOnly to,bool halfDay,IReadOnlySet<DateOnly> holidays,IReadOnlySet<DateOnly> weeklyOffs)
    {
        if(to<from)throw new InvalidOperationException("Leave end date cannot precede start date.");if(halfDay){if(from!=to||!policy.AllowHalfDay)throw new InvalidOperationException("Half-day leave is not allowed by this policy.");return .5m;}
        decimal days=0;for(var day=from;day<=to;day=day.AddDays(1)){var nonWorking=holidays.Contains(day)||weeklyOffs.Contains(day);if(!nonWorking||policy.SandwichRule)days++;}
        if(policy.IncludePrefixHolidays){for(var d=from.AddDays(-1);holidays.Contains(d)||weeklyOffs.Contains(d);d=d.AddDays(-1))days++;}if(policy.IncludeSuffixHolidays){for(var d=to.AddDays(1);holidays.Contains(d)||weeklyOffs.Contains(d);d=d.AddDays(1))days++;}
        if(days<policy.MinimumRequestDays||days>policy.MaximumRequestDays)throw new InvalidOperationException("Requested duration is outside policy limits.");return days;
    }
    public decimal Accrual(LeavePolicy policy,int completedMonths)=>Math.Min(policy.MaximumBalance,policy.OpeningBalance+policy.AnnualAccrual+policy.MonthlyAccrual*Math.Clamp(completedMonths,0,12));
    public decimal CarryForward(LeavePolicy policy,decimal closingBalance)=>Math.Max(0,Math.Min(closingBalance,policy.CarryForwardLimit));
}
