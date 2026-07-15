using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NextZen.Api.Authorization;
using NextZen.Infrastructure.Employees;
using NextZen.Infrastructure.Persistence;
using NextZen.Modules.Employees;
using NextZen.Modules.Identity;

namespace NextZen.Api.Controllers;

[ApiController,Route("api/employees/{employeeId:guid}/documents")]
[Authorize(Policy=PermissionPolicy.Prefix+SystemPermissions.DocumentsRead)]
public sealed class EmployeeDocumentsController(AppDbContext db,ICurrentUserContext currentUser,IDocumentStorage storage):ControllerBase
{
    [HttpGet]
    public async Task<object> List(Guid employeeId,CancellationToken ct)=>await db.EmployeeDocuments.Where(x=>x.EmployeeId==employeeId).OrderByDescending(x=>x.UploadedAt).Select(x=>new{x.Id,x.Category,x.OriginalFileName,x.ContentType,x.Size,x.UploadedAt,x.UploadedBy,x.ConcurrencyToken}).ToListAsync(ct);

    [HttpPost,RequestSizeLimit(10_485_760),Authorize(Policy=PermissionPolicy.Prefix+SystemPermissions.DocumentsManage)]
    public async Task<IActionResult> Upload(Guid employeeId,[FromForm]string category,[FromForm]IFormFile file,CancellationToken ct)
    {var employee=await db.Employees.SingleOrDefaultAsync(x=>x.Id==employeeId,ct);if(employee is null)return NotFound();await using var stream=file.OpenReadStream();var stored=await storage.SaveAsync(stream,file.FileName,file.ContentType,ct);var document=new EmployeeDocument{TenantId=employee.TenantId,EmployeeId=employee.Id,Category=category.Trim(),OriginalFileName=Path.GetFileName(file.FileName),StorageName=stored.StorageName,ContentType=stored.ContentType,Size=stored.Size,UploadedBy=currentUser.UserId??Guid.Empty};db.EmployeeDocuments.Add(document);try{await db.SaveChangesAsync(ct);}catch{await storage.DeleteAsync(stored.StorageName,ct);throw;}return Created($"api/employees/{employeeId}/documents/{document.Id}",new{document.Id});}

    [HttpGet("{id:guid}/content")]
    public async Task<IActionResult> Download(Guid employeeId,Guid id,CancellationToken ct){var document=await db.EmployeeDocuments.AsNoTracking().SingleOrDefaultAsync(x=>x.Id==id&&x.EmployeeId==employeeId,ct);if(document is null)return NotFound();return File(await storage.OpenReadAsync(document.StorageName,ct),document.ContentType,document.OriginalFileName);}

    [HttpDelete("{id:guid}"),Authorize(Policy=PermissionPolicy.Prefix+SystemPermissions.DocumentsManage)]
    public async Task<IActionResult> Delete(Guid employeeId,Guid id,CancellationToken ct){var document=await db.EmployeeDocuments.SingleOrDefaultAsync(x=>x.Id==id&&x.EmployeeId==employeeId,ct);if(document is null)return NotFound();db.Remove(document);await db.SaveChangesAsync(ct);await storage.DeleteAsync(document.StorageName,ct);return NoContent();}
}
