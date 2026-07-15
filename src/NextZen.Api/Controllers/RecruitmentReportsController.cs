using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NextZen.Api.Authorization;
using NextZen.Infrastructure.Persistence;
using NextZen.Modules.Identity;
namespace NextZen.Api.Controllers;
[ApiController,Route("api/recruitment/reports"),Authorize(Policy=PermissionPolicy.Prefix+SystemPermissions.RecruitmentReports)]
public sealed class RecruitmentReportsController(AppDbContext db):ControllerBase
{
 [HttpGet("funnel")]public async Task<object> Funnel(Guid? jobId,DateTimeOffset? from,DateTimeOffset? to,CancellationToken ct){var q=db.JobApplications.AsNoTracking().Where(x=>(!jobId.HasValue||x.JobOpeningId==jobId)&&(!from.HasValue||x.AppliedAtUtc>=from)&&(!to.HasValue||x.AppliedAtUtc<=to));return await q.GroupBy(x=>x.CurrentStageId).Select(x=>new{StageId=x.Key,Count=x.Count()}).ToListAsync(ct);}
 [HttpGet("sources")]public async Task<object> Sources(DateTimeOffset? from,DateTimeOffset? to,CancellationToken ct){var candidates=db.Candidates.AsNoTracking().Where(x=>(!from.HasValue||x.CreatedAt>=from)&&(!to.HasValue||x.CreatedAt<=to));return await candidates.GroupBy(x=>x.Source).Select(x=>new{Source=x.Key,Count=x.Count()}).OrderByDescending(x=>x.Count).ToListAsync(ct);}
 [HttpGet("time-to-hire")]public async Task<object> TimeToHire(CancellationToken ct){var rows=await db.JobApplications.AsNoTracking().Where(x=>x.Status=="Joined").Join(db.CandidateStageHistories,a=>a.Id,h=>h.ApplicationId,(a,h)=>new{a.AppliedAtUtc,h.TransitionedAtUtc}).GroupBy(x=>x.AppliedAtUtc).Select(x=>new{Applied=x.Key,Joined=x.Max(v=>v.TransitionedAtUtc)}).ToListAsync(ct);return rows.Select(x=>new{x.Applied,x.Joined,Days=(x.Joined-x.Applied).TotalDays});}
}
