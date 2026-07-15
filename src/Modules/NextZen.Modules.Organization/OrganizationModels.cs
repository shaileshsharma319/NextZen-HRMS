using NextZen.Shared;

namespace NextZen.Modules.Organization;

public sealed class Tenant : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public ICollection<Company> Companies { get; set; } = [];
}

public sealed class Company : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public Tenant Tenant { get; set; } = null!;
}

public sealed class Branch : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
}

public sealed class Department : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
}

public sealed class Designation : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
}

public abstract class OrganizationMaster : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

public sealed class EmploymentType : OrganizationMaster;
public sealed class EmployeeGrade : OrganizationMaster;
public sealed class CostCentre : OrganizationMaster;
public sealed class WorkLocation : OrganizationMaster
{
    public string? Address { get; set; }
    public string? TimeZone { get; set; }
}

public sealed class HolidayCalendar : OrganizationMaster
{
    public ICollection<Holiday> Holidays { get; set; } = [];
}

public sealed class Holiday : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid HolidayCalendarId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public bool IsOptional { get; set; }
    public HolidayCalendar Calendar { get; set; } = null!;
}
