using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NextZen.Api.Authorization;
using NextZen.Infrastructure.Persistence;
using NextZen.Modules.Employees;
using NextZen.Modules.Identity;
using NextZen.Shared;

namespace NextZen.Api.Controllers;

public sealed record ProfileSectionRequest(string Name, string? SecondaryValue, string? TertiaryValue, DateOnly? FromDate, DateOnly? ToDate, int? Year);
public sealed record BankDetailRequest(string BankName,string AccountHolderName,string AccountNumber,string IfscCode,Guid? ConcurrencyToken);

[ApiController,Route("api/employees/{employeeId:guid}/profile")]
[Authorize(Policy=PermissionPolicy.Prefix+SystemPermissions.EmployeesRead)]
public sealed class EmployeeProfileController(AppDbContext db,IDataProtectionProvider protection):ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(Guid employeeId,CancellationToken ct)
    {
        if(!await db.Employees.AnyAsync(x=>x.Id==employeeId,ct))return NotFound();
        return Ok(new{
            EmergencyContacts=await db.EmergencyContacts.Where(x=>x.EmployeeId==employeeId).Select(x=>new{x.Id,x.Name,x.Relationship,x.Phone,x.ConcurrencyToken}).ToListAsync(ct),
            Education=await db.EmployeeEducations.Where(x=>x.EmployeeId==employeeId).Select(x=>new{x.Id,x.Institution,x.Qualification,x.CompletionYear,x.ConcurrencyToken}).ToListAsync(ct),
            PreviousEmployment=await db.PreviousEmployments.Where(x=>x.EmployeeId==employeeId).Select(x=>new{x.Id,x.Employer,x.JobTitle,x.FromDate,x.ToDate,x.ConcurrencyToken}).ToListAsync(ct),
            Skills=await db.EmployeeSkills.Where(x=>x.EmployeeId==employeeId).Select(x=>new{x.Id,x.Name,x.Proficiency,x.ConcurrencyToken}).ToListAsync(ct),
            Certifications=await db.EmployeeCertifications.Where(x=>x.EmployeeId==employeeId).Select(x=>new{x.Id,x.Name,x.Issuer,x.ExpiryDate,x.ConcurrencyToken}).ToListAsync(ct),
            Dependants=await db.EmployeeDependants.Where(x=>x.EmployeeId==employeeId).Select(x=>new{x.Id,x.Name,x.Relationship,x.DateOfBirth,x.ConcurrencyToken}).ToListAsync(ct),
            IdentityDocuments=await db.EmployeeIdentityDocuments.Where(x=>x.EmployeeId==employeeId).Select(x=>new{x.Id,x.DocumentType,x.MaskedNumber,x.ConcurrencyToken}).ToListAsync(ct)
        });
    }

    [HttpPost("{section}"),Authorize(Policy=PermissionPolicy.Prefix+SystemPermissions.EmployeesUpdate)]
    public async Task<IActionResult> Add(Guid employeeId,string section,ProfileSectionRequest request,CancellationToken ct)
    {
        var employee=await db.Employees.SingleOrDefaultAsync(x=>x.Id==employeeId,ct);if(employee is null)return NotFound();
        EmployeeSection? item=section.ToLowerInvariant() switch{
            "emergency-contacts"=>new EmergencyContact{Name=request.Name,Relationship=request.SecondaryValue??"",Phone=request.TertiaryValue??""},
            "education"=>new EmployeeEducation{Institution=request.Name,Qualification=request.SecondaryValue??"",CompletionYear=request.Year},
            "previous-employment"=>new PreviousEmployment{Employer=request.Name,JobTitle=request.SecondaryValue??"",FromDate=request.FromDate,ToDate=request.ToDate},
            "skills"=>new EmployeeSkill{Name=request.Name,Proficiency=request.SecondaryValue},
            "certifications"=>new EmployeeCertification{Name=request.Name,Issuer=request.SecondaryValue,ExpiryDate=request.ToDate},
            "dependants"=>new EmployeeDependant{Name=request.Name,Relationship=request.SecondaryValue??"",DateOfBirth=request.FromDate},
            "identity-documents"=>new EmployeeIdentityDocument{DocumentType=request.Name,MaskedNumber=Mask(request.SecondaryValue)},_=>null};
        if(item is null)return NotFound();item.EmployeeId=employee.Id;item.TenantId=employee.TenantId;db.Add(item);await db.SaveChangesAsync(ct);return Created($"api/employees/{employeeId}/profile/{section}/{item.Id}",new{item.Id,item.ConcurrencyToken});
    }

    [HttpDelete("{section}/{id:guid}"),Authorize(Policy=PermissionPolicy.Prefix+SystemPermissions.EmployeesUpdate)]
    public async Task<IActionResult> Delete(Guid employeeId,string section,Guid id,CancellationToken ct)
    {
        EmployeeSection? item=section.ToLowerInvariant() switch{"emergency-contacts"=>await db.EmergencyContacts.SingleOrDefaultAsync(x=>x.Id==id&&x.EmployeeId==employeeId,ct),"education"=>await db.EmployeeEducations.SingleOrDefaultAsync(x=>x.Id==id&&x.EmployeeId==employeeId,ct),"previous-employment"=>await db.PreviousEmployments.SingleOrDefaultAsync(x=>x.Id==id&&x.EmployeeId==employeeId,ct),"skills"=>await db.EmployeeSkills.SingleOrDefaultAsync(x=>x.Id==id&&x.EmployeeId==employeeId,ct),"certifications"=>await db.EmployeeCertifications.SingleOrDefaultAsync(x=>x.Id==id&&x.EmployeeId==employeeId,ct),"dependants"=>await db.EmployeeDependants.SingleOrDefaultAsync(x=>x.Id==id&&x.EmployeeId==employeeId,ct),"identity-documents"=>await db.EmployeeIdentityDocuments.SingleOrDefaultAsync(x=>x.Id==id&&x.EmployeeId==employeeId,ct),_=>null};
        if(item is null)return NotFound();db.Remove(item);await db.SaveChangesAsync(ct);return NoContent();
    }

    [HttpGet("bank"),Authorize(Policy=PermissionPolicy.Prefix+SystemPermissions.BankDetailsRead)]
    public async Task<IActionResult> Bank(Guid employeeId,CancellationToken ct){var item=await db.EmployeeBankDetails.Where(x=>x.EmployeeId==employeeId).Select(x=>new{x.Id,x.BankName,x.AccountHolderName,AccountNumber="****"+x.AccountNumberLast4,x.IfscCode,x.ConcurrencyToken}).SingleOrDefaultAsync(ct);return item is null?NotFound():Ok(item);}

    [HttpPut("bank"),Authorize(Policy=PermissionPolicy.Prefix+SystemPermissions.BankDetailsManage)]
    public async Task<IActionResult> SaveBank(Guid employeeId,BankDetailRequest request,CancellationToken ct){var employee=await db.Employees.SingleOrDefaultAsync(x=>x.Id==employeeId,ct);if(employee is null)return NotFound();var item=await db.EmployeeBankDetails.SingleOrDefaultAsync(x=>x.EmployeeId==employeeId,ct);if(item is not null&&item.ConcurrencyToken!=request.ConcurrencyToken)return Conflict("Bank details were changed by another user.");var isNew=item is null;item??=new EmployeeBankDetail{TenantId=employee.TenantId,EmployeeId=employee.Id};item.BankName=request.BankName.Trim();item.AccountHolderName=request.AccountHolderName.Trim();item.AccountNumberEncrypted=protection.CreateProtector("NextZen.EmployeeBank.v1").Protect(request.AccountNumber);item.AccountNumberLast4=request.AccountNumber.Length>=4?request.AccountNumber[^4..]:request.AccountNumber;item.IfscCode=request.IfscCode.Trim().ToUpperInvariant();if(isNew)db.EmployeeBankDetails.Add(item);await db.SaveChangesAsync(ct);return Ok(new{item.Id,item.BankName,item.AccountHolderName,AccountNumber="****"+item.AccountNumberLast4,item.IfscCode,item.ConcurrencyToken});}
    private static string Mask(string? value)=>string.IsNullOrWhiteSpace(value)?"":value.Length<=4?new string('*',value.Length):new string('*',value.Length-4)+value[^4..];
}
