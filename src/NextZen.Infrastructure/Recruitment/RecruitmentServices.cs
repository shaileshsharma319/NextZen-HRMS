using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.DataProtection;
using NextZen.Infrastructure.Persistence;
using NextZen.Modules.Recruitment;
namespace NextZen.Infrastructure.Recruitment;

public interface ICandidateService{Task<Candidate> CreateAsync(Guid tenantId,string firstName,string lastName,string email,string mobile,string source,bool consent,CancellationToken ct);Task<JobApplication> ApplyAsync(Guid candidateId,Guid jobId,CancellationToken ct);}
public sealed class CandidateService(AppDbContext db,TimeProvider clock,IDataProtectionProvider protection):ICandidateService
{
 public async Task<Candidate> CreateAsync(Guid tenantId,string firstName,string lastName,string email,string mobile,string source,bool consent,CancellationToken ct)
 {
  var normalized=email.Trim().ToUpperInvariant();var mobileHash=Hash(NormalizeMobile(mobile));
  if(await db.Candidates.IgnoreQueryFilters().AnyAsync(x=>x.TenantId==tenantId&&(x.EmailNormalized==normalized||x.MobileHash==mobileHash),ct))throw new InvalidOperationException("A candidate with the same email or mobile number already exists.");
  await using var tx=await db.Database.BeginTransactionAsync(IsolationLevel.Serializable,ct);var year=clock.GetUtcNow().Year;var count=await db.Candidates.IgnoreQueryFilters().CountAsync(x=>x.TenantId==tenantId&&x.CandidateNumber.StartsWith($"CAN/{year}/"),ct);var protector=protection.CreateProtector("NextZen.Candidate.Pii.v1");var candidate=new Candidate{TenantId=tenantId,CandidateNumber=$"CAN/{year}/{count+1:D6}",FirstName=firstName.Trim(),LastName=lastName.Trim(),EmailNormalized=normalized,EmailProtected=protector.Protect(email.Trim()),MobileHash=mobileHash,MobileProtected=protector.Protect(mobile.Trim()),Source=source,ConsentGiven=consent,ConsentAtUtc=consent?clock.GetUtcNow():null,RetainUntilUtc=clock.GetUtcNow().AddYears(2)};db.Add(candidate);await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return candidate;
 }
 public async Task<JobApplication> ApplyAsync(Guid candidateId,Guid jobId,CancellationToken ct){var candidate=await db.Candidates.IgnoreQueryFilters().SingleAsync(x=>x.Id==candidateId&&!x.IsDeleted,ct);if(candidate.IsWithdrawn)throw new InvalidOperationException("A withdrawn candidate cannot apply.");var job=await db.JobOpenings.IgnoreQueryFilters().SingleAsync(x=>x.Id==jobId&&x.TenantId==candidate.TenantId&&!x.IsDeleted&&x.Status=="Open",ct);var previous=await db.JobApplications.IgnoreQueryFilters().Where(x=>x.TenantId==candidate.TenantId&&!x.IsDeleted&&x.CandidateId==candidateId&&x.JobOpeningId==jobId).OrderByDescending(x=>x.ReapplicationNumber).FirstOrDefaultAsync(ct);if(previous?.Status=="Active")throw new InvalidOperationException("An active application already exists.");var stage=await db.RecruitmentPipelineStages.IgnoreQueryFilters().Where(x=>x.TenantId==candidate.TenantId&&!x.IsDeleted&&x.CompanyId==job.CompanyId&&x.IsActive).OrderBy(x=>x.Sequence).FirstAsync(ct);var application=new JobApplication{TenantId=candidate.TenantId,CandidateId=candidateId,JobOpeningId=jobId,CurrentStageId=stage.Id,ReapplicationNumber=(previous?.ReapplicationNumber??0)+1};db.Add(application);db.CandidateStageHistories.Add(new CandidateStageHistory{TenantId=candidate.TenantId,ApplicationId=application.Id,ToStageId=stage.Id,Comment="Application received"});await db.SaveChangesAsync(ct);return application;}
 public static string Hash(string value)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value.Trim().ToUpperInvariant())));
 private static string NormalizeMobile(string value)=>new(value.Where(char.IsDigit).ToArray());
}
public interface IRecruitmentPipelineService{Task<JobApplication> MoveAsync(Guid applicationId,Guid stageId,string? comment,string? reason,CancellationToken ct);}
public sealed class RecruitmentPipelineService(AppDbContext db,TimeProvider clock):IRecruitmentPipelineService
{
 public async Task<JobApplication> MoveAsync(Guid applicationId,Guid stageId,string? comment,string? reason,CancellationToken ct){var app=await db.JobApplications.SingleOrDefaultAsync(x=>x.Id==applicationId,ct)??throw new KeyNotFoundException("Application not found.");if(app.Status!="Active")throw new InvalidOperationException("Only active applications can move stages.");var from=await db.RecruitmentPipelineStages.SingleAsync(x=>x.Id==app.CurrentStageId,ct);var to=await db.RecruitmentPipelineStages.SingleAsync(x=>x.Id==stageId&&x.IsActive,ct);if(to.CompanyId!=from.CompanyId)throw new InvalidOperationException("Pipeline stage belongs to another company.");if(to.RequiresComment&&string.IsNullOrWhiteSpace(comment))throw new InvalidOperationException("A transition comment is required.");if((to.IsRejection||to.Code=="ON_HOLD")&&string.IsNullOrWhiteSpace(reason))throw new InvalidOperationException("A rejection or on-hold reason is required.");app.CurrentStageId=to.Id;if(to.IsTerminal)app.Status=to.Code=="JOINED"?"Joined":"Closed";db.CandidateStageHistories.Add(new CandidateStageHistory{TenantId=app.TenantId,ApplicationId=app.Id,FromStageId=from.Id,ToStageId=to.Id,Comment=comment?.Trim()??"",Reason=reason,TransitionedAtUtc=clock.GetUtcNow()});await db.SaveChangesAsync(ct);return app;}
}
