using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NextZen.Infrastructure.Payroll;
using NextZen.Infrastructure.Persistence;
using NextZen.Modules.Employees;
using NextZen.Modules.Performance;

namespace NextZen.Infrastructure.Performance;

public interface IPerformanceScoringService
{
    void ValidateGoalWeight(decimal requiredWeight,IEnumerable<PerformanceGoal> goals);
    decimal CalculateGoalScore(IEnumerable<PerformanceGoal> goals);
    decimal CalculateOverall(PerformanceCycle cycle,decimal goalScore,decimal competencyScore);
    int CompetencyGap(int requiredLevel,int currentLevel);
}

public sealed class PerformanceScoringService(IFormulaEvaluator formulas):IPerformanceScoringService
{
    public void ValidateGoalWeight(decimal requiredWeight,IEnumerable<PerformanceGoal> goals)
    {
        var total=goals.Where(x=>!x.IsDeleted).Sum(x=>x.Weightage);
        if(total!=requiredWeight) throw new InvalidOperationException($"Goal weightage must total {requiredWeight:0.####}; current total is {total:0.####}.");
    }
    public decimal CalculateGoalScore(IEnumerable<PerformanceGoal> goals)
    {
        var scored=goals.Where(x=>x.ManagerScore.HasValue&&!x.IsDeleted).ToArray();
        var weight=scored.Sum(x=>x.Weightage);
        return weight==0?0:Math.Round(scored.Sum(x=>x.ManagerScore!.Value*x.Weightage)/weight,4,MidpointRounding.AwayFromZero);
    }
    public decimal CalculateOverall(PerformanceCycle c,decimal goalScore,decimal competencyScore)=>Math.Round(formulas.Evaluate(c.OverallFormula,new Dictionary<string,decimal>{{"GOAL_SCORE",goalScore},{"COMPETENCY_SCORE",competencyScore},{"GOAL_WEIGHT",c.GoalScoreWeight},{"COMPETENCY_WEIGHT",c.CompetencyScoreWeight}}),4,MidpointRounding.AwayFromZero);
    public int CompetencyGap(int requiredLevel,int currentLevel)=>Math.Max(0,requiredLevel-currentLevel);
}

public interface IReportingHierarchyService{Task<bool> CanManageAsync(Guid managerId,Guid employeeId,CancellationToken ct);}
public sealed class ReportingHierarchyService(AppDbContext db):IReportingHierarchyService
{
    public async Task<bool> CanManageAsync(Guid managerId,Guid employeeId,CancellationToken ct)
    {
        if(managerId==employeeId)return true;
        var employees=await db.Employees.AsNoTracking().Select(x=>new{x.Id,x.ManagerId}).ToListAsync(ct);
        var byId=employees.ToDictionary(x=>x.Id,x=>x.ManagerId);var cursor=employeeId;var seen=new HashSet<Guid>();
        while(byId.TryGetValue(cursor,out var parent)&&parent.HasValue&&seen.Add(cursor)){if(parent.Value==managerId)return true;cursor=parent.Value;}
        return false;
    }
}

public interface IPerformanceAccessScope
{
    Task<Guid?> CurrentEmployeeAsync(CancellationToken ct);
    Task<Guid[]> ReportingTreeAsync(CancellationToken ct);
}
public sealed class PerformanceAccessScope(AppDbContext db,ICurrentUserContext current):IPerformanceAccessScope
{
    public Task<Guid?> CurrentEmployeeAsync(CancellationToken ct)=>db.Users.AsNoTracking().Where(x=>x.Id==current.UserId).Select(x=>x.EmployeeId).SingleOrDefaultAsync(ct);
    public async Task<Guid[]> ReportingTreeAsync(CancellationToken ct)
    {
        var root=await CurrentEmployeeAsync(ct);if(!root.HasValue)return [];
        var rows=await db.Employees.AsNoTracking().Select(x=>new{x.Id,x.ManagerId}).ToListAsync(ct);var result=new HashSet<Guid>{root.Value};var queue=new Queue<Guid>();queue.Enqueue(root.Value);
        while(queue.Count>0){var manager=queue.Dequeue();foreach(var child in rows.Where(x=>x.ManagerId==manager&&result.Add(x.Id)))queue.Enqueue(child.Id);}
        return [..result];
    }
}

public interface IPerformanceWorkflowService
{
    Task LaunchCycleAsync(Guid cycleId,CancellationToken ct);
    Task SubmitGoalsAsync(Guid cycleId,Guid employeeId,CancellationToken ct);
    Task FinalizeReviewAsync(Guid reviewId,Guid ratingLevelId,string? overrideReason,CancellationToken ct);
    Task SetCalibrationScoreAsync(Guid entryId,decimal score,string reason,CancellationToken ct);
}

public sealed class PerformanceWorkflowService(AppDbContext db,IPerformanceScoringService scoring,IPerformanceNotificationPublisher notifications):IPerformanceWorkflowService
{
    public async Task LaunchCycleAsync(Guid cycleId,CancellationToken ct)
    {
        var cycle=await db.PerformanceCycles.SingleAsync(x=>x.Id==cycleId,ct);
        if(cycle.Status!="Draft")throw new InvalidOperationException("Only a draft cycle can be launched.");
        if(cycle.StartDate>=cycle.EndDate)throw new InvalidOperationException("Cycle dates are invalid.");
        var existing=await db.CycleEmployeeAssignments.Where(x=>x.CycleId==cycle.Id).Select(x=>x.EmployeeId).ToListAsync(ct);
        var rules=await db.CycleApplicabilities.AsNoTracking().Where(x=>x.CycleId==cycle.Id).ToListAsync(ct);
        var employees=await db.Employees.AsNoTracking().Where(x=>x.CompanyId==cycle.CompanyId&&x.IsActive&&!existing.Contains(x.Id)).ToListAsync(ct);
        var includes=rules.Where(x=>!x.IsExclusion).ToArray();var excludes=rules.Where(x=>x.IsExclusion).ToArray();
        var eligible=employees.Where(e=>(includes.Length==0||includes.Any(r=>Matches(r,e)))&&!excludes.Any(r=>Matches(r,e))).Select(x=>x.Id).ToArray();
        db.CycleEmployeeAssignments.AddRange(eligible.Select(id=>new CycleEmployeeAssignment{TenantId=cycle.TenantId,CycleId=cycle.Id,EmployeeId=id}));
        foreach(var employee in employees.Where(x=>eligible.Contains(x.Id)))
        {
            var review=new PerformanceReview{TenantId=cycle.TenantId,CycleId=cycle.Id,EmployeeId=employee.Id};
            review.Reviewers.Add(new ReviewerAssignment{TenantId=cycle.TenantId,ReviewerEmployeeId=employee.Id,ReviewerType="Self",Sequence=1});
            if(employee.ManagerId.HasValue)review.Reviewers.Add(new ReviewerAssignment{TenantId=cycle.TenantId,ReviewerEmployeeId=employee.ManagerId.Value,ReviewerType="Manager",Sequence=2});
            db.PerformanceReviews.Add(review);
        }
        cycle.Status="Launched";cycle.LaunchedAtUtc=DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(ct);await notifications.PublishAsync("performance.cycle.launched",cycle.Id,ct);
    }
    private static bool Matches(CycleApplicability r,NextZen.Modules.Employees.Employee e)=>(!r.BranchId.HasValue||r.BranchId==e.BranchId)&&(!r.DepartmentId.HasValue||r.DepartmentId==e.DepartmentId)&&(!r.GradeId.HasValue||r.GradeId==e.GradeId)&&(!r.EmploymentTypeId.HasValue||r.EmploymentTypeId==e.EmploymentTypeId);
    public async Task SubmitGoalsAsync(Guid cycleId,Guid employeeId,CancellationToken ct)
    {
        var cycle=await db.PerformanceCycles.SingleAsync(x=>x.Id==cycleId,ct);if(cycle.IsLocked)throw new InvalidOperationException("The performance cycle is locked.");
        var goals=await db.PerformanceGoals.Where(x=>x.CycleId==cycleId&&x.EmployeeId==employeeId).ToListAsync(ct);scoring.ValidateGoalWeight(cycle.RequiredGoalWeight,goals);
        foreach(var goal in goals)goal.Status="PendingApproval";
        await db.SaveChangesAsync(ct);await notifications.PublishAsync("performance.goals.submitted",employeeId,ct);
    }
    public async Task FinalizeReviewAsync(Guid reviewId,Guid ratingLevelId,string? overrideReason,CancellationToken ct)
    {
        var review=await db.PerformanceReviews.SingleAsync(x=>x.Id==reviewId,ct);if(review.Status=="Finalized")throw new InvalidOperationException("A finalized review is immutable.");
        var scaleLevel=await db.RatingLevels.SingleAsync(x=>x.Id==ratingLevelId,ct);
        if(review.OverallScore.HasValue&&(review.OverallScore<scaleLevel.MinimumScore||review.OverallScore>scaleLevel.MaximumScore)&&string.IsNullOrWhiteSpace(overrideReason))throw new InvalidOperationException("A rating override reason is required.");
        review.FinalRatingLevelId=ratingLevelId;review.OverrideReason=overrideReason;review.Status="Finalized";review.FinalizedAtUtc=DateTimeOffset.UtcNow;
        db.ReviewHistory.Add(new ReviewHistory{TenantId=review.TenantId,ReviewId=review.Id,Action="Finalized",FromStatus="InReview",ToStatus="Finalized",Reason=overrideReason});await db.SaveChangesAsync(ct);
    }
    public async Task SetCalibrationScoreAsync(Guid entryId,decimal score,string reason,CancellationToken ct)
    {
        var entry=await db.CalibrationEntries.SingleAsync(x=>x.Id==entryId,ct);var group=await db.CalibrationGroups.SingleAsync(x=>x.Id==entry.CalibrationGroupId,ct);
        if(group.IsLocked)throw new InvalidOperationException("The calibration group is locked.");if(string.IsNullOrWhiteSpace(reason))throw new InvalidOperationException("A calibration change reason is required.");
        db.CalibrationHistory.Add(new CalibrationHistory{TenantId=entry.TenantId,CalibrationEntryId=entry.Id,PreviousScore=entry.ProposedScore,NewScore=score,Reason=reason});entry.ProposedScore=score;entry.ChangeReason=reason;await db.SaveChangesAsync(ct);
    }
}

public interface IProtectedPerformanceContent{string Protect(string value);string Unprotect(string value);}
public sealed class ProtectedPerformanceContent(IDataProtectionProvider provider):IProtectedPerformanceContent
{
    private readonly IDataProtector _protector=provider.CreateProtector("NextZen.Performance.PrivateContent.v1");
    public string Protect(string value)=>_protector.Protect(value);public string Unprotect(string value)=>_protector.Unprotect(value);
}

public interface IPerformanceNotificationPublisher{Task PublishAsync(string eventName,Guid subjectId,CancellationToken ct);}
public sealed class LoggingPerformanceNotificationPublisher(ILogger<LoggingPerformanceNotificationPublisher> logger):IPerformanceNotificationPublisher
{
    public Task PublishAsync(string eventName,Guid subjectId,CancellationToken ct){logger.LogInformation("Performance notification {EventName} for {SubjectId}",eventName,subjectId);return Task.CompletedTask;}
}
