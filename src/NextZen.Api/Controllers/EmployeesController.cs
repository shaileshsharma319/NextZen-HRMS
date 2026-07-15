using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NextZen.Api.Authorization;
using NextZen.Infrastructure.Employees;
using NextZen.Infrastructure.Persistence;
using NextZen.Modules.Audit;
using NextZen.Modules.Employees;
using NextZen.Modules.Identity;
using NextZen.Shared;

namespace NextZen.Api.Controllers;

[ApiController, Route("api/employees")]
[Authorize(Policy = PermissionPolicy.Prefix + SystemPermissions.EmployeesRead)]
public sealed class EmployeesController(AppDbContext db, ICurrentUserContext currentUser, IEmployeeNumberGenerator numbers) : ControllerBase
{
    [HttpGet]
    public async Task<PageResult<EmployeeResponse>> List([FromQuery] EmployeeQuery request, CancellationToken ct)
    {
        var page=Math.Max(1,request.Page); var size=Math.Clamp(request.PageSize,1,100); var query=db.Employees.AsNoTracking();
        if(!string.IsNullOrWhiteSpace(request.Search)){var term=$"%{request.Search.Trim()}%";query=query.Where(x=>EF.Functions.ILike(x.EmployeeNumber,term)||EF.Functions.ILike(x.FirstName,term)||EF.Functions.ILike(x.LastName,term)||EF.Functions.ILike(x.WorkEmail,term));}
        if(request.CompanyId.HasValue)query=query.Where(x=>x.CompanyId==request.CompanyId); if(request.BranchId.HasValue)query=query.Where(x=>x.BranchId==request.BranchId);
        if(request.DepartmentId.HasValue)query=query.Where(x=>x.DepartmentId==request.DepartmentId); if(request.DesignationId.HasValue)query=query.Where(x=>x.DesignationId==request.DesignationId);
        if(request.ManagerId.HasValue)query=query.Where(x=>x.ManagerId==request.ManagerId); if(!string.IsNullOrWhiteSpace(request.Status))query=query.Where(x=>x.Status==request.Status);
        if(request.IsActive.HasValue)query=query.Where(x=>x.IsActive==request.IsActive);
        query=(request.Sort.ToLowerInvariant(),request.Descending) switch {("name",false)=>query.OrderBy(x=>x.FirstName).ThenBy(x=>x.LastName),("name",true)=>query.OrderByDescending(x=>x.FirstName).ThenByDescending(x=>x.LastName),("joiningdate",false)=>query.OrderBy(x=>x.JoiningDate),("joiningdate",true)=>query.OrderByDescending(x=>x.JoiningDate),(_,true)=>query.OrderByDescending(x=>x.EmployeeNumber),_=>query.OrderBy(x=>x.EmployeeNumber)};
        var total=await query.CountAsync(ct); var items=await query.Skip((page-1)*size).Take(size).Select(Project()).ToListAsync(ct);
        return new PageResult<EmployeeResponse>(items,total,page,size);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<EmployeeResponse>> Get(Guid id,CancellationToken ct){var item=await db.Employees.AsNoTracking().Where(x=>x.Id==id).Select(Project()).SingleOrDefaultAsync(ct);return item is null?NotFound():item;}

    [HttpGet("export"),Authorize(Policy=PermissionPolicy.Prefix+SystemPermissions.EmployeesExport)]
    public async Task<IActionResult> Export(CancellationToken ct){var rows=await db.Employees.AsNoTracking().OrderBy(x=>x.EmployeeNumber).Select(x=>new{x.EmployeeNumber,x.FirstName,x.LastName,x.WorkEmail,x.Status,x.JoiningDate}).ToListAsync(ct);static string Csv(string value)=>$"\"{value.Replace("\"","\"\"")}\"";var content=new System.Text.StringBuilder("Employee Number,First Name,Last Name,Work Email,Status,Joining Date\r\n");foreach(var x in rows)content.AppendLine(string.Join(',',Csv(x.EmployeeNumber),Csv(x.FirstName),Csv(x.LastName),Csv(x.WorkEmail),Csv(x.Status),x.JoiningDate.ToString("yyyy-MM-dd")));return File(System.Text.Encoding.UTF8.GetBytes(content.ToString()),"text/csv","employees.csv");}

    [HttpPost, Authorize(Policy = PermissionPolicy.Prefix + SystemPermissions.EmployeesCreate)]
    public async Task<ActionResult<EmployeeResponse>> Create(EmployeeRequest request,CancellationToken ct)
    {
        var company=await db.Companies.SingleOrDefaultAsync(x=>x.Id==request.CompanyId,ct);if(company is null)return BadRequest("Company is unavailable.");
        if(await db.Employees.AnyAsync(x=>x.WorkEmail==request.WorkEmail,ct))return Conflict("Work email already exists.");
        if(!await ReferencesValid(request,ct))return BadRequest("One or more organization assignments are invalid.");
        var employee=new Employee{TenantId=company.TenantId,CompanyId=company.Id,BranchId=request.BranchId,DepartmentId=request.DepartmentId,DesignationId=request.DesignationId,ManagerId=request.ManagerId,EmploymentTypeId=request.EmploymentTypeId,GradeId=request.GradeId,CostCentreId=request.CostCentreId,WorkLocationId=request.WorkLocationId,EmployeeNumber=await numbers.NextAsync(company.Id,request.BranchId,ct),FirstName=request.FirstName.Trim(),LastName=request.LastName.Trim(),WorkEmail=request.WorkEmail.Trim().ToLowerInvariant(),PersonalEmail=request.PersonalEmail,Phone=request.Phone,Gender=request.Gender,DateOfBirth=request.DateOfBirth,JoiningDate=request.JoiningDate,Address=request.Address,City=request.City,State=request.State,PostalCode=request.PostalCode,ProbationEndDate=request.ProbationEndDate};
        db.Employees.Add(employee);AddAudit(employee,"EmployeeCreated",new{employee.EmployeeNumber,employee.WorkEmail});await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(Get),new{id=employee.Id},Map(employee));
    }

    [HttpPut("{id:guid}"), Authorize(Policy = PermissionPolicy.Prefix + SystemPermissions.EmployeesUpdate)]
    public async Task<ActionResult<EmployeeResponse>> Update(Guid id,EmployeeRequest request,CancellationToken ct)
    {
        var employee=await db.Employees.SingleOrDefaultAsync(x=>x.Id==id,ct);if(employee is null)return NotFound();if(request.ConcurrencyToken is null||employee.ConcurrencyToken!=request.ConcurrencyToken)return Conflict("The employee was changed by another user.");
        if(employee.CompanyId!=request.CompanyId)return BadRequest("Use the assignment endpoint to transfer an employee."); if(!await ReferencesValid(request,ct))return BadRequest("One or more organization assignments are invalid.");
        var before=new{employee.FirstName,employee.LastName,employee.WorkEmail,employee.Phone};employee.FirstName=request.FirstName.Trim();employee.LastName=request.LastName.Trim();employee.WorkEmail=request.WorkEmail.Trim().ToLowerInvariant();employee.PersonalEmail=request.PersonalEmail;employee.Phone=request.Phone;employee.Gender=request.Gender;employee.DateOfBirth=request.DateOfBirth;employee.Address=request.Address;employee.City=request.City;employee.State=request.State;employee.PostalCode=request.PostalCode;employee.ProbationEndDate=request.ProbationEndDate;
        AddAudit(employee,"EmployeeUpdated",new{Before=before,After=new{employee.FirstName,employee.LastName,employee.WorkEmail,employee.Phone}});await db.SaveChangesAsync(ct);return Map(employee);
    }

    [HttpDelete("{id:guid}"), Authorize(Policy = PermissionPolicy.Prefix + SystemPermissions.EmployeesDelete)]
    public async Task<IActionResult> Delete(Guid id,CancellationToken ct){var employee=await db.Employees.SingleOrDefaultAsync(x=>x.Id==id,ct);if(employee is null)return NotFound();db.Employees.Remove(employee);AddAudit(employee,"EmployeeDeleted",null);await db.SaveChangesAsync(ct);return NoContent();}

    [HttpPost("{id:guid}/restore"), Authorize(Policy = PermissionPolicy.Prefix + SystemPermissions.EmployeesRestore)]
    public async Task<IActionResult> Restore(Guid id,CancellationToken ct){var employee=await db.Employees.IgnoreQueryFilters().SingleOrDefaultAsync(x=>x.Id==id&&x.IsDeleted,ct);if(employee is null||(!currentUser.IsSuperAdmin&&employee.TenantId!=currentUser.TenantId))return NotFound();employee.IsDeleted=false;employee.IsActive=true;AddAudit(employee,"EmployeeRestored",null);await db.SaveChangesAsync(ct);return Ok(Map(employee));}

    [HttpPost("{id:guid}/assignment"), Authorize(Policy = PermissionPolicy.Prefix + SystemPermissions.EmployeesUpdate)]
    public async Task<IActionResult> Assignment(Guid id,EmploymentChangeRequest request,CancellationToken ct)
    {
        var allowed=new[]{"Transfer","Promotion","ManagerChange"};if(!allowed.Contains(request.ChangeType,StringComparer.OrdinalIgnoreCase))return BadRequest("Unsupported assignment change.");var e=await db.Employees.SingleOrDefaultAsync(x=>x.Id==id,ct);if(e is null)return NotFound();if(e.ConcurrencyToken!=request.ConcurrencyToken)return Conflict("The employee was changed by another user.");
        var history=new EmployeeHistory{TenantId=e.TenantId,EmployeeId=e.Id,ChangeType=request.ChangeType,FromBranchId=e.BranchId,ToBranchId=request.BranchId,FromDepartmentId=e.DepartmentId,ToDepartmentId=request.DepartmentId,FromDesignationId=e.DesignationId,ToDesignationId=request.DesignationId,FromManagerId=e.ManagerId,ToManagerId=request.ManagerId,EffectiveDate=request.EffectiveDate,Reason=request.Reason};
        e.BranchId=request.BranchId??e.BranchId;e.DepartmentId=request.DepartmentId??e.DepartmentId;e.DesignationId=request.DesignationId??e.DesignationId;e.ManagerId=request.ManagerId??e.ManagerId;db.EmployeeHistories.Add(history);AddAudit(e,"EmployeeAssignmentChanged",history);await db.SaveChangesAsync(ct);return Ok(Map(e));
    }

    [HttpPost("{id:guid}/status"), Authorize(Policy = PermissionPolicy.Prefix + SystemPermissions.ManageStatus)]
    public async Task<IActionResult> Status(Guid id,StatusChangeRequest request,CancellationToken ct){var allowed=new[]{"Active","Inactive","Probation","Confirmed","Resigned","Exited"};if(!allowed.Contains(request.Status,StringComparer.OrdinalIgnoreCase))return BadRequest("Unsupported status.");var e=await db.Employees.SingleOrDefaultAsync(x=>x.Id==id,ct);if(e is null)return NotFound();if(e.ConcurrencyToken!=request.ConcurrencyToken)return Conflict("The employee was changed by another user.");var old=e.Status;e.Status=request.Status;e.IsActive=request.Status is "Active" or "Probation" or "Confirmed";if(request.Status=="Confirmed")e.ConfirmationDate=request.EffectiveDate;if(request.Status=="Resigned")e.ResignationDate=request.EffectiveDate;if(request.Status=="Exited"){e.LastWorkingDate=request.LastWorkingDate??request.EffectiveDate;e.ExitReason=request.Reason;}db.EmployeeHistories.Add(new EmployeeHistory{TenantId=e.TenantId,EmployeeId=e.Id,ChangeType="Status",EffectiveDate=request.EffectiveDate,Reason=$"{old} -> {request.Status}: {request.Reason}"});AddAudit(e,"EmployeeStatusChanged",new{Old=old,New=request.Status});await db.SaveChangesAsync(ct);return Ok(Map(e));}

    [HttpGet("{id:guid}/history")]
    public async Task<object> History(Guid id,CancellationToken ct)=>await db.EmployeeHistories.AsNoTracking().Where(x=>x.EmployeeId==id).OrderByDescending(x=>x.EffectiveDate).Select(x=>new{x.Id,x.ChangeType,x.EffectiveDate,x.Reason,x.FromBranchId,x.ToBranchId,x.FromDepartmentId,x.ToDepartmentId,x.FromDesignationId,x.ToDesignationId,x.FromManagerId,x.ToManagerId}).ToListAsync(ct);

    [HttpPost("{id:guid}/link-user/{userId:guid}"),Authorize(Policy=PermissionPolicy.Prefix+SystemPermissions.UsersManage)]
    public async Task<IActionResult> LinkUser(Guid id,Guid userId,CancellationToken ct){var employee=await db.Employees.SingleOrDefaultAsync(x=>x.Id==id,ct);var account=await db.Users.IgnoreQueryFilters().SingleOrDefaultAsync(x=>x.Id==userId&&!x.IsDeleted,ct);if(employee is null||account is null||employee.TenantId!=account.TenantId)return BadRequest("Employee and user must belong to the same tenant.");if(await db.Users.IgnoreQueryFilters().AnyAsync(x=>x.EmployeeId==id&&x.Id!=userId,ct))return Conflict("Employee is already linked to another account.");account.EmployeeId=id;await db.SaveChangesAsync(ct);return NoContent();}

    private async Task<bool> ReferencesValid(EmployeeRequest r,CancellationToken ct)=>
        (!r.BranchId.HasValue||await db.Branches.AnyAsync(x=>x.Id==r.BranchId&&x.CompanyId==r.CompanyId,ct))&&(!r.DepartmentId.HasValue||await db.Departments.AnyAsync(x=>x.Id==r.DepartmentId&&x.CompanyId==r.CompanyId,ct))&&(!r.DesignationId.HasValue||await db.Designations.AnyAsync(x=>x.Id==r.DesignationId&&x.CompanyId==r.CompanyId,ct))&&(!r.ManagerId.HasValue||await db.Employees.AnyAsync(x=>x.Id==r.ManagerId&&x.CompanyId==r.CompanyId,ct));
    private void AddAudit(Employee e,string action,object? data)=>db.AuditLogs.Add(new AuditLog{TenantId=e.TenantId,UserId=currentUser.UserId,Action=action,EntityType="Employee",EntityId=e.Id.ToString(),Data=data is null?null:JsonSerializer.Serialize(data),IpAddress=HttpContext.Connection.RemoteIpAddress?.ToString()});
    private static System.Linq.Expressions.Expression<Func<Employee,EmployeeResponse>> Project()=>x=>new EmployeeResponse(x.Id,x.EmployeeNumber,x.FirstName,x.LastName,x.WorkEmail,x.PersonalEmail,x.Phone,x.Gender,x.DateOfBirth,x.JoiningDate,x.Status,x.IsActive,x.CompanyId,x.BranchId,x.DepartmentId,x.DesignationId,x.ManagerId,x.EmploymentTypeId,x.GradeId,x.CostCentreId,x.WorkLocationId,x.Address,x.City,x.State,x.PostalCode,x.ProbationEndDate,x.ConfirmationDate,x.ResignationDate,x.LastWorkingDate,x.ExitReason,x.ConcurrencyToken);
    private static EmployeeResponse Map(Employee x)=>new(x.Id,x.EmployeeNumber,x.FirstName,x.LastName,x.WorkEmail,x.PersonalEmail,x.Phone,x.Gender,x.DateOfBirth,x.JoiningDate,x.Status,x.IsActive,x.CompanyId,x.BranchId,x.DepartmentId,x.DesignationId,x.ManagerId,x.EmploymentTypeId,x.GradeId,x.CostCentreId,x.WorkLocationId,x.Address,x.City,x.State,x.PostalCode,x.ProbationEndDate,x.ConfirmationDate,x.ResignationDate,x.LastWorkingDate,x.ExitReason,x.ConcurrencyToken);
}
