using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.DataProtection;
using NextZen.Infrastructure.Employees;
using NextZen.Infrastructure.Persistence;
using NextZen.Modules.Employees;
using NextZen.Modules.Recruitment;
namespace NextZen.Infrastructure.Recruitment;
public sealed record EmployeeConversionRequest(Guid CandidateId,Guid CompanyId,Guid? BranchId,Guid DepartmentId,Guid DesignationId,Guid? EmploymentTypeId,Guid? ManagerId,Guid? WorkLocationId,string WorkEmail,DateOnly JoiningDate,int ProbationMonths);
public interface ICandidateConversionService{Task<Employee> ConvertAsync(EmployeeConversionRequest request,CancellationToken ct);}
public sealed class CandidateConversionService(AppDbContext db,TimeProvider clock,IDataProtectionProvider protection):ICandidateConversionService
{
 public async Task<Employee> ConvertAsync(EmployeeConversionRequest r,CancellationToken ct)
 {
  await using var tx=await db.Database.BeginTransactionAsync(IsolationLevel.Serializable,ct);var candidate=await db.Candidates.IgnoreQueryFilters().SingleAsync(x=>x.Id==r.CandidateId,ct);if(candidate.ConvertedEmployeeId.HasValue){var existing=await db.Employees.IgnoreQueryFilters().SingleOrDefaultAsync(x=>x.Id==candidate.ConvertedEmployeeId,ct);if(existing is not null){await tx.CommitAsync(ct);return existing;}}
  if(await db.Employees.IgnoreQueryFilters().AnyAsync(x=>x.TenantId==candidate.TenantId&&x.WorkEmail==r.WorkEmail,ct))throw new InvalidOperationException("An employee with the same work email already exists.");var sequence=await db.EmployeeNumberSequences.IgnoreQueryFilters().Where(x=>x.TenantId==candidate.TenantId&&x.CompanyId==r.CompanyId&&(x.BranchId==r.BranchId||x.BranchId==null)).OrderByDescending(x=>x.BranchId==r.BranchId).FirstAsync(ct);sequence.CurrentValue=Math.Max(sequence.CurrentValue+1,sequence.StartingNumber);var number=EmployeeNumberFormatter.Format(sequence.CompanyPrefix,sequence.BranchPrefix,sequence.YearMode,sequence.NumericLength,sequence.CurrentValue,clock.GetUtcNow());
  var personalEmail=protection.CreateProtector("NextZen.Candidate.Pii.v1").Unprotect(candidate.EmailProtected);var employee=new Employee{TenantId=candidate.TenantId,CompanyId=r.CompanyId,BranchId=r.BranchId,DepartmentId=r.DepartmentId,DesignationId=r.DesignationId,EmploymentTypeId=r.EmploymentTypeId,ManagerId=r.ManagerId,WorkLocationId=r.WorkLocationId,EmployeeNumber=number,FirstName=candidate.FirstName,LastName=candidate.LastName,WorkEmail=r.WorkEmail.Trim(),PersonalEmail=personalEmail,JoiningDate=r.JoiningDate,ProbationEndDate=r.ProbationMonths>0?r.JoiningDate.AddMonths(r.ProbationMonths):null};db.Add(employee);candidate.ConvertedEmployeeId=employee.Id;var checklist=await db.OnboardingChecklists.SingleOrDefaultAsync(x=>x.CandidateId==candidate.Id,ct);if(checklist is null){checklist=new OnboardingChecklist{TenantId=candidate.TenantId,CandidateId=candidate.Id,JoiningDate=r.JoiningDate};db.Add(checklist);}checklist.EmployeeId=employee.Id;checklist.Status="InProgress";await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return employee;
 }
}
public sealed record RecruitmentNotification(string EventType,Guid TenantId,Guid SubjectId,IReadOnlyDictionary<string,string> Data);
public interface IRecruitmentNotificationPublisher{Task PublishAsync(RecruitmentNotification notification,CancellationToken ct);}
public sealed class LoggingRecruitmentNotificationPublisher(Microsoft.Extensions.Logging.ILogger<LoggingRecruitmentNotificationPublisher> logger):IRecruitmentNotificationPublisher{public Task PublishAsync(RecruitmentNotification n,CancellationToken ct){logger.LogInformation("Recruitment event {EventType} for {SubjectId} in tenant {TenantId}",n.EventType,n.SubjectId,n.TenantId);return Task.CompletedTask;}}
