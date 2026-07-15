using System.Text;
using NextZen.Infrastructure.Attendance;
using NextZen.Modules.Attendance;
using Xunit;

namespace NextZen.UnitTests;

public sealed class LeaveAndImportTests
{
    private readonly LeaveCalculator _calculator=new();
    private static LeavePolicy Policy()=>new(){OpeningBalance=2,MonthlyAccrual=1,AnnualAccrual=3,MaximumBalance=20,CarryForwardLimit=5,MinimumRequestDays=.5m,MaximumRequestDays=10,AllowHalfDay=true};
    [Fact]public void Monthly_and_annual_accrual_are_capped(){Assert.Equal(17,_calculator.Accrual(Policy(),12));}
    [Fact]public void Carry_forward_respects_limit(){Assert.Equal(5,_calculator.CarryForward(Policy(),8));}
    [Fact]public void Sandwich_rule_counts_internal_weekend(){var policy=Policy();policy.SandwichRule=true;var days=_calculator.CalculateDays(policy,new(2026,7,17),new(2026,7,20),false,new HashSet<DateOnly>(),new HashSet<DateOnly>{new(2026,7,18),new(2026,7,19)});Assert.Equal(4,days);}
    [Fact]public void Half_day_requires_policy_permission(){var policy=Policy();policy.AllowHalfDay=false;Assert.Throws<InvalidOperationException>(()=>_calculator.CalculateDays(policy,new(2026,7,15),new(2026,7,15),true,new HashSet<DateOnly>(),new HashSet<DateOnly>()));}
    [Fact]public async Task Csv_reader_accepts_utc_punch_and_rejects_invalid_timestamp(){var reader=new CsvAttendanceImportReader();var valid=new MemoryStream(Encoding.UTF8.GetBytes("employee,timestamp,direction\nNZ/HO/1,2026-07-15T09:00:00Z,In"));var rows=await reader.ReadAsync(valid,CancellationToken.None);Assert.Single(rows);var invalid=new MemoryStream(Encoding.UTF8.GetBytes("employee,timestamp\nNZ/HO/1,not-a-date"));await Assert.ThrowsAsync<InvalidDataException>(()=>reader.ReadAsync(invalid,CancellationToken.None));}
}
