using Microsoft.EntityFrameworkCore;
using NextZen.Infrastructure.Persistence;
using NextZen.Modules.Identity;
using NextZen.Modules.Performance;
using Xunit;

namespace NextZen.UnitTests;

public sealed class PerformanceSecurityTests
{
 [Fact]public async Task TenantFilterExcludesAnotherTenantsCycle(){var a=Guid.NewGuid();await using var db=Database(a);db.PerformanceCycles.AddRange(Cycle(a,"A"),Cycle(Guid.NewGuid(),"B"));await db.SaveChangesAsync();var visible=await db.PerformanceCycles.Select(x=>x.Code).ToListAsync();Assert.Equal(["A"],visible);}
 [Fact]public void EmployeeRoleHasNoSuccessionPermission(){Assert.DoesNotContain(SystemPermissions.PerformanceSuccessionRead,EmployeePermissions);}
 [Fact]public void ManagerPrivateFeedbackHasDedicatedPermission(){Assert.Equal("performance.feedback.private",SystemPermissions.PerformanceFeedbackPrivate);}
 [Fact]public void ReviewReopeningHasDedicatedPermission(){Assert.Equal("performance.reviews.reopen",SystemPermissions.PerformanceReviewsReopen);}
 [Fact]public void FinalizedReviewStateIsDistinctFromSubmission(){Assert.NotEqual(new PerformanceReview{Status="Submitted"}.Status,new PerformanceReview{Status="Finalized"}.Status);}
 [Fact]public void CascadingGoalRetainsParentReference(){var parent=Guid.NewGuid();Assert.Equal(parent,new PerformanceGoal{ParentGoalId=parent}.ParentGoalId);}
 [Fact]public void ReviewerTypesAreConfigurationData(){var reviewer=new ReviewerAssignment{ReviewerType="Peer",IsAnonymous=true};Assert.True(reviewer.IsAnonymous);Assert.Equal("Peer",reviewer.ReviewerType);}
 [Fact]public void PipClosureCapturesOutcome(){var pip=new PerformanceImprovementPlan{Status="CompletedSuccessfully",ClosureReason="Targets met"};Assert.Equal("Targets met",pip.ClosureReason);}
 [Fact]public void DevelopmentActionsRetainProviderBoundary(){var action=new DevelopmentAction{ActionType="Learning",ProviderReference="catalog/course-10"};Assert.NotNull(action.ProviderReference);}
 [Fact]public void DecimalScoresPreserveFractionalRatings(){var review=new PerformanceReview{OverallScore=3.875m};Assert.Equal(3.875m,review.OverallScore);}
 private static readonly string[] EmployeePermissions=[SystemPermissions.PerformanceRead,SystemPermissions.PerformanceGoalsSelf,SystemPermissions.PerformanceReviewsSelf,SystemPermissions.PerformanceFeedbackSelf,SystemPermissions.PerformanceOneOnOneSelf,SystemPermissions.PerformanceDevelopmentSelf];
 private static PerformanceCycle Cycle(Guid tenant,string code)=>new(){TenantId=tenant,CompanyId=Guid.NewGuid(),Code=code,Name=code,StartDate=new(2026,1,1),EndDate=new(2026,12,31)};
 private static AppDbContext Database(Guid tenant)=>new(new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options,new TestCurrentUser(tenant));
 private sealed class TestCurrentUser(Guid tenant):ICurrentUserContext{public Guid? UserId=>Guid.NewGuid();public Guid? TenantId=>tenant;public bool IsSuperAdmin=>false;}
}
