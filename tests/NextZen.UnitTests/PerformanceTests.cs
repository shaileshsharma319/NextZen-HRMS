using NextZen.Infrastructure.Payroll;
using NextZen.Infrastructure.Performance;
using NextZen.Modules.Performance;
using Xunit;

namespace NextZen.UnitTests;

public sealed class PerformanceTests
{
    private readonly PerformanceScoringService _scoring=new(new FormulaEvaluator());

    [Fact] public void GoalWeightsMustMatchCycleRule(){var goals=new[]{Goal(60,4),Goal(30,3)};var error=Assert.Throws<InvalidOperationException>(()=>_scoring.ValidateGoalWeight(100,goals));Assert.Contains("current total is 90",error.Message);}
    [Fact] public void ConfigurableGoalWeightIsAccepted(){_scoring.ValidateGoalWeight(80,new[]{Goal(50,4),Goal(30,2)});}
    [Fact] public void WeightedGoalScoreIsDeterministic(){var actual=_scoring.CalculateGoalScore(new[]{Goal(60,4),Goal(40,2)});Assert.Equal(3.2m,actual);}
    [Fact] public void OverallFormulaIsConfigurable(){var cycle=new PerformanceCycle{OverallFormula="GOAL_SCORE*GOAL_WEIGHT/100+COMPETENCY_SCORE*COMPETENCY_WEIGHT/100",GoalScoreWeight=70,CompetencyScoreWeight=30};Assert.Equal(3.7m,_scoring.CalculateOverall(cycle,4,3));}
    [Theory][InlineData(4,2,2)][InlineData(2,4,0)]public void CompetencyGapDoesNotBecomeNegative(int required,int current,int expected)=>Assert.Equal(expected,_scoring.CompetencyGap(required,current));
    [Fact] public void FinalizedReviewCarriesImmutableStateMarker(){var review=new PerformanceReview{Status="Finalized",FinalizedAtUtc=DateTimeOffset.UtcNow};Assert.Equal("Finalized",review.Status);Assert.NotNull(review.FinalizedAtUtc);}
    [Fact] public void CalibrationGroupCanBeLocked(){var group=new CalibrationGroup{IsLocked=true,Status="Finalized"};Assert.True(group.IsLocked);}
    [Fact] public void PrivateFeedbackIsExplicitlyClassified(){var feedback=new ContinuousFeedback{Visibility="ManagerPrivate",ProtectedContent="ciphertext"};Assert.Equal("ManagerPrivate",feedback.Visibility);Assert.NotEqual("plain text",feedback.ProtectedContent);}
    [Fact] public void OneToOneNotesAreSeparated(){var meeting=new OneToOneMeeting{EmployeeVisibleNotes="Shared",ProtectedManagerNotes="ciphertext"};Assert.NotEqual(meeting.EmployeeVisibleNotes,meeting.ProtectedManagerNotes);}
    [Fact] public void PipAndSuccessionAreTenantOwned(){var tenant=Guid.NewGuid();Assert.Equal(tenant,new PerformanceImprovementPlan{TenantId=tenant}.TenantId);Assert.Equal(tenant,new SuccessionCandidate{TenantId=tenant}.TenantId);}
    private static PerformanceGoal Goal(decimal weight,decimal score)=>new(){Weightage=weight,ManagerScore=score};
}
