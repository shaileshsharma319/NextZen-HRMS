using Microsoft.EntityFrameworkCore;
using NextZen.Infrastructure.Persistence;
using NextZen.Modules.Attendance;

namespace NextZen.Infrastructure.Attendance;

public interface IApprovalWorkflowService
{
    Task<ApprovalInstance> SubmitAsync(string subjectType,Guid subjectId,Guid employeeId,Guid? managerUserId,CancellationToken ct);
    Task<ApprovalInstance> ActAsync(Guid instanceId,Guid userId,string action,string? comments,CancellationToken ct);
}
public sealed class ApprovalWorkflowService(AppDbContext db,TimeProvider clock):IApprovalWorkflowService
{
    public async Task<ApprovalInstance> SubmitAsync(string subjectType,Guid subjectId,Guid employeeId,Guid? managerUserId,CancellationToken ct)
    {
        var today=DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);var definition=await db.ApprovalDefinitions.Include(x=>x.Steps).Where(x=>x.SubjectType==subjectType&&x.IsActive&&x.EffectiveFrom<=today&&(x.EffectiveTo==null||x.EffectiveTo>=today)).OrderByDescending(x=>x.EffectiveFrom).FirstOrDefaultAsync(ct)??throw new InvalidOperationException($"No active approval workflow exists for {subjectType}.");
        var first=definition.Steps.OrderBy(x=>x.Sequence).FirstOrDefault()??throw new InvalidOperationException("Approval workflow has no steps.");var instance=new ApprovalInstance{TenantId=definition.TenantId,DefinitionId=definition.Id,SubjectType=subjectType,SubjectId=subjectId,RequestedByEmployeeId=employeeId,CurrentSequence=first.Sequence};instance.Actions.Add(new ApprovalAction{TenantId=definition.TenantId,Sequence=first.Sequence,AssignedApproverUserId=managerUserId,EscalationDueAtUtc=first.EscalateAfterHours>0?clock.GetUtcNow().AddHours(first.EscalateAfterHours):null});db.ApprovalInstances.Add(instance);await db.SaveChangesAsync(ct);return instance;
    }
    public async Task<ApprovalInstance> ActAsync(Guid instanceId,Guid userId,string action,string? comments,CancellationToken ct)
    {
        if(action is not("Approved" or "Rejected"))throw new InvalidOperationException("Approval action must be Approved or Rejected.");var instance=await db.ApprovalInstances.Include(x=>x.Actions).SingleOrDefaultAsync(x=>x.Id==instanceId,ct)??throw new KeyNotFoundException("Approval request was not found.");if(instance.Status!="Pending")throw new InvalidOperationException("Approval request is no longer pending.");var current=instance.Actions.Single(x=>x.Sequence==instance.CurrentSequence);if(current.AssignedApproverUserId.HasValue&&current.AssignedApproverUserId!=userId&&current.DelegatedToUserId!=userId)throw new UnauthorizedAccessException("This approval is assigned to another user.");current.Action=action;current.Comments=comments;current.ActionedAtUtc=clock.GetUtcNow();if(action=="Rejected"){instance.Status="Rejected";instance.CompletedAtUtc=clock.GetUtcNow();await db.SaveChangesAsync(ct);return instance;}
        var next=await db.ApprovalDefinitionSteps.Where(x=>x.DefinitionId==instance.DefinitionId&&x.Sequence>instance.CurrentSequence).OrderBy(x=>x.Sequence).FirstOrDefaultAsync(ct);if(next is null){instance.Status="Approved";instance.CompletedAtUtc=clock.GetUtcNow();}else{instance.CurrentSequence=next.Sequence;instance.Actions.Add(new ApprovalAction{TenantId=instance.TenantId,Sequence=next.Sequence,EscalationDueAtUtc=next.EscalateAfterHours>0?clock.GetUtcNow().AddHours(next.EscalateAfterHours):null});}await db.SaveChangesAsync(ct);return instance;
    }
}
