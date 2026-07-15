using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NextZen.Api.Authorization;
using NextZen.Infrastructure.Persistence;
using NextZen.Modules.Identity;
using NextZen.Modules.Organization;
using NextZen.Shared;

namespace NextZen.Api.Controllers;

[ApiController, Route("api/organization")]
[Authorize(Policy = PermissionPolicy.Prefix + SystemPermissions.OrganizationRead)]
public sealed class OrganizationController(AppDbContext db, ICurrentUserContext currentUser) : ControllerBase
{
    [HttpGet("companies")]
    public async Task<IReadOnlyList<CompanyResponse>> Companies(CancellationToken ct) => await db.Companies.AsNoTracking()
        .OrderBy(x => x.Name).Select(x => new CompanyResponse(x.Id, x.TenantId, x.Name, x.Code, x.IsActive, x.ConcurrencyToken)).ToListAsync(ct);

    [HttpPost("companies"), Authorize(Policy = PermissionPolicy.Prefix + SystemPermissions.OrganizationManage)]
    public async Task<ActionResult<CompanyResponse>> CreateCompany(CompanyRequest request, CancellationToken ct)
    {
        var tenantId = ResolveTenant(request.TenantId);
        if (await db.Companies.AnyAsync(x => x.TenantId == tenantId && x.Code == request.Code, ct)) return Conflict("Company code already exists.");
        var company = new Company { TenantId = tenantId, Name = request.Name.Trim(), Code = request.Code.Trim().ToUpperInvariant(), IsActive = request.IsActive };
        db.Companies.Add(company); await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(Companies), new CompanyResponse(company.Id, company.TenantId, company.Name, company.Code, company.IsActive, company.ConcurrencyToken));
    }

    [HttpPut("companies/{id:guid}"), Authorize(Policy = PermissionPolicy.Prefix + SystemPermissions.OrganizationManage)]
    public async Task<ActionResult<CompanyResponse>> UpdateCompany(Guid id,CompanyRequest request,CancellationToken ct){var company=await db.Companies.SingleOrDefaultAsync(x=>x.Id==id,ct);if(company is null)return NotFound();if(request.ConcurrencyToken is null||company.ConcurrencyToken!=request.ConcurrencyToken)return Conflict("The company was changed by another user.");company.Name=request.Name.Trim();company.Code=Code(request.Code);company.IsActive=request.IsActive;await db.SaveChangesAsync(ct);return new CompanyResponse(company.Id,company.TenantId,company.Name,company.Code,company.IsActive,company.ConcurrencyToken);}

    [HttpDelete("companies/{id:guid}"), Authorize(Policy = PermissionPolicy.Prefix + SystemPermissions.OrganizationManage)]
    public async Task<IActionResult> DeleteCompany(Guid id,CancellationToken ct){var company=await db.Companies.SingleOrDefaultAsync(x=>x.Id==id,ct);if(company is null)return NotFound();if(await db.Employees.AnyAsync(x=>x.CompanyId==id,ct))return Conflict("A company with employees cannot be deleted.");db.Remove(company);await db.SaveChangesAsync(ct);return NoContent();}

    [HttpGet("{kind}")]
    public async Task<ActionResult<IReadOnlyList<OrganizationItemResponse>>> List(string kind, Guid? companyId, CancellationToken ct)
    {
        IQueryable<OrganizationItemResponse>? query = kind.ToLowerInvariant() switch
        {
            "branches" => db.Branches.Select(x => new OrganizationItemResponse(x.Id, x.TenantId, x.CompanyId, x.Name, x.Code, true, x.ConcurrencyToken, null, null)),
            "departments" => db.Departments.Select(x => new OrganizationItemResponse(x.Id, x.TenantId, x.CompanyId, x.Name, x.Code, true, x.ConcurrencyToken, null, null)),
            "designations" => db.Designations.Select(x => new OrganizationItemResponse(x.Id, x.TenantId, x.CompanyId, x.Name, x.Code, true, x.ConcurrencyToken, null, null)),
            "employment-types" => db.EmploymentTypes.Select(x => new OrganizationItemResponse(x.Id, x.TenantId, x.CompanyId, x.Name, x.Code, x.IsActive, x.ConcurrencyToken, null, null)),
            "grades" => db.EmployeeGrades.Select(x => new OrganizationItemResponse(x.Id, x.TenantId, x.CompanyId, x.Name, x.Code, x.IsActive, x.ConcurrencyToken, null, null)),
            "cost-centres" => db.CostCentres.Select(x => new OrganizationItemResponse(x.Id, x.TenantId, x.CompanyId, x.Name, x.Code, x.IsActive, x.ConcurrencyToken, null, null)),
            "work-locations" => db.WorkLocations.Select(x => new OrganizationItemResponse(x.Id, x.TenantId, x.CompanyId, x.Name, x.Code, x.IsActive, x.ConcurrencyToken, x.Address, x.TimeZone)),
            "holiday-calendars" => db.HolidayCalendars.Select(x => new OrganizationItemResponse(x.Id, x.TenantId, x.CompanyId, x.Name, x.Code, x.IsActive, x.ConcurrencyToken, null, null)),
            _ => null
        };
        if (query is null) return NotFound();
        if (companyId.HasValue) query = query.Where(x => x.CompanyId == companyId);
        return await query.OrderBy(x => x.Name).ToListAsync(ct);
    }

    [HttpPost("{kind}"), Authorize(Policy = PermissionPolicy.Prefix + SystemPermissions.OrganizationManage)]
    public async Task<ActionResult<OrganizationItemResponse>> Create(string kind, OrganizationItemRequest request, CancellationToken ct)
    {
        var company = await db.Companies.SingleOrDefaultAsync(x => x.Id == request.CompanyId, ct);
        if (company is null) return BadRequest("Company is unavailable.");
        AuditableEntity? entity = kind.ToLowerInvariant() switch
        {
            "branches" => new Branch { TenantId = company.TenantId, CompanyId = company.Id, Name = request.Name.Trim(), Code = Code(request.Code) },
            "departments" => new Department { TenantId = company.TenantId, CompanyId = company.Id, Name = request.Name.Trim(), Code = Code(request.Code) },
            "designations" => new Designation { TenantId = company.TenantId, CompanyId = company.Id, Name = request.Name.Trim(), Code = Code(request.Code) },
            "employment-types" => Master(new EmploymentType(), company, request), "grades" => Master(new EmployeeGrade(), company, request),
            "cost-centres" => Master(new CostCentre(), company, request), "work-locations" => Master(new WorkLocation { Address = request.Address, TimeZone = request.TimeZone }, company, request),
            "holiday-calendars" => Master(new HolidayCalendar(), company, request), _ => null
        };
        if (entity is null) return NotFound();
        db.Add(entity); await db.SaveChangesAsync(ct);
        return Created($"api/organization/{kind}/{entity.Id}", ToResponse(entity));
    }

    [HttpPut("{kind}/{id:guid}"), Authorize(Policy = PermissionPolicy.Prefix + SystemPermissions.OrganizationManage)]
    public async Task<ActionResult<OrganizationItemResponse>> Update(string kind, Guid id, OrganizationItemRequest request, CancellationToken ct)
    {
        var entity = await Find(kind, id, ct); if (entity is null) return NotFound();
        if (request.ConcurrencyToken is null || entity.ConcurrencyToken != request.ConcurrencyToken) return Conflict("The record was changed by another user.");
        switch (entity) { case Branch x: x.Name=request.Name.Trim();x.Code=Code(request.Code); break; case Department x: x.Name=request.Name.Trim();x.Code=Code(request.Code); break; case Designation x: x.Name=request.Name.Trim();x.Code=Code(request.Code); break; case OrganizationMaster x: x.Name=request.Name.Trim(); x.Code=Code(request.Code); x.IsActive=request.IsActive; if(x is WorkLocation w){w.Address=request.Address;w.TimeZone=request.TimeZone;} break; }
        await db.SaveChangesAsync(ct); return ToResponse(entity);
    }

    [HttpDelete("{kind}/{id:guid}"), Authorize(Policy = PermissionPolicy.Prefix + SystemPermissions.OrganizationManage)]
    public async Task<IActionResult> Delete(string kind, Guid id, CancellationToken ct) { var entity=await Find(kind,id,ct); if(entity is null)return NotFound(); db.Remove(entity); await db.SaveChangesAsync(ct); return NoContent(); }

    [HttpGet("holiday-calendars/{calendarId:guid}/holidays")]
    public async Task<object> Holidays(Guid calendarId, CancellationToken ct) => await db.Holidays.Where(x=>x.HolidayCalendarId==calendarId).OrderBy(x=>x.Date).Select(x=>new{x.Id,x.Name,x.Date,x.IsOptional,x.ConcurrencyToken}).ToListAsync(ct);

    [HttpPost("holiday-calendars/{calendarId:guid}/holidays"), Authorize(Policy = PermissionPolicy.Prefix + SystemPermissions.OrganizationManage)]
    public async Task<IActionResult> AddHoliday(Guid calendarId, HolidayRequest request, CancellationToken ct) { var calendar=await db.HolidayCalendars.SingleOrDefaultAsync(x=>x.Id==calendarId,ct); if(calendar is null)return NotFound(); var holiday=new Holiday{TenantId=calendar.TenantId,HolidayCalendarId=calendar.Id,Name=request.Name.Trim(),Date=request.Date,IsOptional=request.IsOptional}; db.Holidays.Add(holiday); await db.SaveChangesAsync(ct); return Created($"api/organization/holiday-calendars/{calendarId}/holidays/{holiday.Id}",new{holiday.Id}); }

    private Guid ResolveTenant(Guid? requested) { if(currentUser.IsSuperAdmin && requested.HasValue)return requested.Value; return currentUser.TenantId ?? throw new UnauthorizedAccessException("Tenant context is required."); }
    private static string Code(string value)=>value.Trim().ToUpperInvariant();
    private static T Master<T>(T x, Company c, OrganizationItemRequest r) where T:OrganizationMaster { x.TenantId=c.TenantId;x.CompanyId=c.Id;x.Name=r.Name.Trim();x.Code=Code(r.Code);x.IsActive=r.IsActive;return x; }
    private async Task<AuditableEntity?> Find(string kind, Guid id, CancellationToken ct)=>kind.ToLowerInvariant() switch {"branches"=>await db.Branches.FindAsync([id],ct),"departments"=>await db.Departments.FindAsync([id],ct),"designations"=>await db.Designations.FindAsync([id],ct),"employment-types"=>await db.EmploymentTypes.FindAsync([id],ct),"grades"=>await db.EmployeeGrades.FindAsync([id],ct),"cost-centres"=>await db.CostCentres.FindAsync([id],ct),"work-locations"=>await db.WorkLocations.FindAsync([id],ct),"holiday-calendars"=>await db.HolidayCalendars.FindAsync([id],ct),_=>null};
    private static OrganizationItemResponse ToResponse(AuditableEntity e)=>e switch { Branch x=>Map(x.Id,x.TenantId,x.CompanyId,x.Name,x.Code,true,x.ConcurrencyToken,null,null), Department x=>Map(x.Id,x.TenantId,x.CompanyId,x.Name,x.Code,true,x.ConcurrencyToken,null,null), Designation x=>Map(x.Id,x.TenantId,x.CompanyId,x.Name,x.Code,true,x.ConcurrencyToken,null,null), WorkLocation x=>Map(x.Id,x.TenantId,x.CompanyId,x.Name,x.Code,x.IsActive,x.ConcurrencyToken,x.Address,x.TimeZone), OrganizationMaster x=>Map(x.Id,x.TenantId,x.CompanyId,x.Name,x.Code,x.IsActive,x.ConcurrencyToken,null,null), _=>throw new InvalidOperationException()};
    private static OrganizationItemResponse Map(Guid id,Guid tenantId,Guid companyId,string name,string code,bool active,Guid token,string? address,string? timeZone)=>new(id,tenantId,companyId,name,code,active,token,address,timeZone);
}
