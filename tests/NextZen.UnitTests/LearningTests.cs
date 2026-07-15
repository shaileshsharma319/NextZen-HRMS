using NextZen.Infrastructure.Learning;

namespace NextZen.UnitTests;

public sealed class LearningTests
{
    private readonly LearningRuleService rules=new();
    [Fact] public void Progress_uses_required_lessons_only(){var result=rules.CalculateProgress([(true,100m),(true,50m),(false,0m)]);Assert.Equal(75m,result);}
    [Fact] public void Progress_is_decimal_and_clamped(){var result=rules.CalculateProgress([(true,101m),(true,-1m),(true,33.3333m)]);Assert.Equal(44.4444m,result);}
    [Fact] public void Passing_score_is_inclusive(){Assert.True(rules.HasPassed(80m,80m));Assert.False(rules.HasPassed(79.9999m,80m));}
    [Fact] public void Attempt_limit_is_enforced(){Assert.Throws<InvalidOperationException>(()=>rules.ValidateAttempt(3,3));rules.ValidateAttempt(2,3);}
    [Fact] public void Unlimited_attempts_are_supported(){rules.ValidateAttempt(100,0);}
    [Fact] public void Time_limit_is_enforced(){var start=DateTimeOffset.Parse("2026-07-15T10:00:00Z");Assert.Throws<InvalidOperationException>(()=>rules.ValidateSubmissionWindow(start,start.AddMinutes(31),30));rules.ValidateSubmissionWindow(start,start.AddMinutes(30),30);}
    [Fact] public void Assessment_percent_uses_decimal_rounding(){Assert.Equal(66.6667m,rules.CalculateAssessment(2m,3m));}
}
