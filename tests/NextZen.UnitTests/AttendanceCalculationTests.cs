using NextZen.Infrastructure.Attendance;
using NextZen.Modules.Attendance;
using Xunit;

namespace NextZen.UnitTests;

public sealed class AttendanceCalculationTests
{
    private readonly AttendanceCalculator _calculator=new();
    private static ShiftDefinition Shift(TimeOnly start,TimeOnly end)=>new(){StartTime=start,EndTime=end,TimeZoneId="UTC",CrossesMidnight=end<=start,GraceInMinutes=10,GraceOutMinutes=5,MinimumWorkingMinutes=480,HalfDayMinutes=240,OvertimeAfterMinutes=540};
    [Fact]public void Normal_day_calculates_first_last_work_and_break(){var result=_calculator.Calculate(Shift(new(9,0),new(18,0)),new(2026,7,15),[At(2026,7,15,9),At(2026,7,15,13),At(2026,7,15,14),At(2026,7,15,18)],false,false);Assert.Equal(480,result.WorkingMinutes);Assert.Equal(60,result.BreakMinutes);Assert.Equal(AttendanceStatuses.Present,result.Status);}
    [Fact]public void Overnight_shift_uses_next_day_end(){var result=_calculator.Calculate(Shift(new(22,0),new(6,0)),new(2026,7,15),[At(2026,7,15,22),At(2026,7,16,6)],false,false);Assert.Equal(480,result.WorkingMinutes);Assert.Equal(AttendanceStatuses.Present,result.Status);}
    [Fact]public void Late_and_early_departure_apply_grace(){var result=_calculator.Calculate(Shift(new(9,0),new(18,0)),new(2026,7,15),[At(2026,7,15,9,25),At(2026,7,15,17,30)],false,false);Assert.Equal(15,result.LateMinutes);Assert.Equal(25,result.EarlyDepartureMinutes);}
    [Fact]public void Short_work_is_half_day(){var result=_calculator.Calculate(Shift(new(9,0),new(18,0)),new(2026,7,15),[At(2026,7,15,9),At(2026,7,15,14)],false,false);Assert.Equal(AttendanceStatuses.HalfDay,result.Status);}
    [Fact]public void Overtime_is_above_configured_threshold(){var result=_calculator.Calculate(Shift(new(9,0),new(18,0)),new(2026,7,15),[At(2026,7,15,9),At(2026,7,15,19)],false,false);Assert.Equal(60,result.OvertimeMinutes);}
    [Fact]public void Single_punch_is_missing_punch(){var result=_calculator.Calculate(Shift(new(9,0),new(18,0)),new(2026,7,15),[At(2026,7,15,9)],false,false);Assert.Equal(AttendanceStatuses.MissingPunch,result.Status);}
    [Theory][InlineData(true,false,"Holiday")][InlineData(false,true,"WeeklyOff")]public void Non_working_day_has_expected_status(bool holiday,bool weekly,string expected){var result=_calculator.Calculate(Shift(new(9,0),new(18,0)),new(2026,7,15),[],holiday,weekly);Assert.Equal(expected,result.Status);}
    private static DateTimeOffset At(int y,int m,int d,int h,int min=0)=>new(y,m,d,h,min,0,TimeSpan.Zero);
}
