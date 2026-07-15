using NextZen.Modules.Attendance;

namespace NextZen.Infrastructure.Attendance;

public sealed record AttendanceCalculation(DateTimeOffset? FirstInUtc,DateTimeOffset? LastOutUtc,int WorkingMinutes,int BreakMinutes,int LateMinutes,int EarlyDepartureMinutes,int OvertimeMinutes,string Status);

public interface IAttendanceCalculator
{
    AttendanceCalculation Calculate(ShiftDefinition shift,DateOnly date,IReadOnlyList<DateTimeOffset> punches,bool holiday,bool weeklyOff,string? overrideStatus=null);
}

public sealed class AttendanceCalculator:IAttendanceCalculator
{
    public AttendanceCalculation Calculate(ShiftDefinition shift,DateOnly date,IReadOnlyList<DateTimeOffset> punches,bool holiday,bool weeklyOff,string? overrideStatus=null)
    {
        if(overrideStatus is AttendanceStatuses.WorkFromHome or AttendanceStatuses.OnDuty or AttendanceStatuses.PaidLeave or AttendanceStatuses.UnpaidLeave)return new(null,null,0,0,0,0,0,overrideStatus);
        if(holiday)return new(null,null,0,0,0,0,0,AttendanceStatuses.Holiday);if(weeklyOff)return new(null,null,0,0,0,0,0,AttendanceStatuses.WeeklyOff);
        var zone=TimeZoneInfo.FindSystemTimeZoneById(shift.TimeZoneId);var localStart=date.ToDateTime(shift.StartTime,DateTimeKind.Unspecified);var endDate=shift.CrossesMidnight||shift.EndTime<=shift.StartTime?date.AddDays(1):date;var localEnd=endDate.ToDateTime(shift.EndTime,DateTimeKind.Unspecified);
        var scheduledStart=new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(localStart,zone),TimeSpan.Zero);var scheduledEnd=new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(localEnd,zone),TimeSpan.Zero);var ordered=punches.Where(x=>x>=scheduledStart.AddHours(-6)&&x<=scheduledEnd.AddHours(8)).OrderBy(x=>x).ToArray();
        if(ordered.Length==0)return new(null,null,0,0,0,0,0,AttendanceStatuses.Absent);if(ordered.Length==1)return new(ordered[0],null,0,0,Math.Max(0,(int)(ordered[0]-scheduledStart).TotalMinutes-shift.GraceInMinutes),0,0,AttendanceStatuses.MissingPunch);
        var work=0;for(var i=0;i+1<ordered.Length;i+=2)work+=Math.Max(0,(int)(ordered[i+1]-ordered[i]).TotalMinutes);var span=Math.Max(0,(int)(ordered[^1]-ordered[0]).TotalMinutes);var breaks=Math.Max(0,span-work);var late=Math.Max(0,(int)(ordered[0]-scheduledStart).TotalMinutes-shift.GraceInMinutes);var early=Math.Max(0,(int)(scheduledEnd-ordered[^1]).TotalMinutes-shift.GraceOutMinutes);var overtime=Math.Max(0,work-shift.OvertimeAfterMinutes);var status=work<shift.HalfDayMinutes?AttendanceStatuses.Absent:work<shift.MinimumWorkingMinutes?AttendanceStatuses.HalfDay:AttendanceStatuses.Present;
        return new(ordered[0],ordered[^1],work,breaks,late,early,overtime,status);
    }
}
