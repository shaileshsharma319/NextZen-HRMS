using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NextZen.Modules.Employees;
using NextZen.Modules.Organization;

namespace NextZen.Infrastructure.Persistence.Configurations;

public sealed class OrganizationMasterConfiguration : IEntityTypeConfiguration<OrganizationMaster>
{
    public void Configure(EntityTypeBuilder<OrganizationMaster> b)
    {
        b.UseTpcMappingStrategy();
        b.Property(x => x.Name).HasMaxLength(200).IsRequired();
        b.Property(x => x.Code).HasMaxLength(30).IsRequired();
        b.Property(x => x.ConcurrencyToken).IsConcurrencyToken();
    }
}
public sealed class EmploymentTypeConfiguration : IEntityTypeConfiguration<EmploymentType> { public void Configure(EntityTypeBuilder<EmploymentType> b) { b.ToTable("employment_types"); Index(b); } internal static void Index<T>(EntityTypeBuilder<T> b) where T:OrganizationMaster { b.HasIndex(x=>new{x.TenantId,x.CompanyId,x.Code}).IsUnique(); b.HasOne<Company>().WithMany().HasForeignKey(x=>x.CompanyId).OnDelete(DeleteBehavior.Restrict); b.HasOne<Tenant>().WithMany().HasForeignKey(x=>x.TenantId).OnDelete(DeleteBehavior.Restrict); } }
public sealed class EmployeeGradeConfiguration : IEntityTypeConfiguration<EmployeeGrade> { public void Configure(EntityTypeBuilder<EmployeeGrade> b) { b.ToTable("employee_grades"); EmploymentTypeConfiguration.Index(b); } }
public sealed class CostCentreConfiguration : IEntityTypeConfiguration<CostCentre> { public void Configure(EntityTypeBuilder<CostCentre> b) { b.ToTable("cost_centres"); EmploymentTypeConfiguration.Index(b); } }
public sealed class WorkLocationConfiguration : IEntityTypeConfiguration<WorkLocation> { public void Configure(EntityTypeBuilder<WorkLocation> b) { b.ToTable("work_locations"); b.Property(x=>x.Address).HasMaxLength(1000); b.Property(x=>x.TimeZone).HasMaxLength(100); EmploymentTypeConfiguration.Index(b); } }
public sealed class HolidayCalendarConfiguration : IEntityTypeConfiguration<HolidayCalendar> { public void Configure(EntityTypeBuilder<HolidayCalendar> b) { b.ToTable("holiday_calendars"); EmploymentTypeConfiguration.Index(b); } }
public sealed class HolidayConfiguration : IEntityTypeConfiguration<Holiday> { public void Configure(EntityTypeBuilder<Holiday> b) { b.ToTable("holidays"); b.Property(x=>x.Name).HasMaxLength(200).IsRequired(); b.HasIndex(x=>new{x.TenantId,x.HolidayCalendarId,x.Date}).IsUnique(); b.HasOne(x=>x.Calendar).WithMany(x=>x.Holidays).HasForeignKey(x=>x.HolidayCalendarId).OnDelete(DeleteBehavior.Cascade); } }

public sealed class EmployeeSectionConfiguration : IEntityTypeConfiguration<EmployeeSection>
{
    public void Configure(EntityTypeBuilder<EmployeeSection> b) { b.UseTpcMappingStrategy(); b.Property(x=>x.ConcurrencyToken).IsConcurrencyToken(); b.HasIndex(x=>new{x.TenantId,x.EmployeeId}); b.HasOne<Employee>().WithMany().HasForeignKey(x=>x.EmployeeId).OnDelete(DeleteBehavior.Cascade); }
}
public sealed class EmergencyContactConfiguration : IEntityTypeConfiguration<EmergencyContact> { public void Configure(EntityTypeBuilder<EmergencyContact>b){b.ToTable("employee_emergency_contacts");b.Property(x=>x.Name).HasMaxLength(200);b.Property(x=>x.Relationship).HasMaxLength(100);b.Property(x=>x.Phone).HasMaxLength(30);} }
public sealed class BankDetailConfiguration : IEntityTypeConfiguration<EmployeeBankDetail> { public void Configure(EntityTypeBuilder<EmployeeBankDetail>b){b.ToTable("employee_bank_details");b.Property(x=>x.BankName).HasMaxLength(200);b.Property(x=>x.AccountNumberEncrypted).IsRequired();b.Property(x=>x.AccountNumberLast4).HasMaxLength(4);b.Property(x=>x.IfscCode).HasMaxLength(30);b.HasIndex(x=>x.EmployeeId).IsUnique();} }
public sealed class EducationConfiguration : IEntityTypeConfiguration<EmployeeEducation> { public void Configure(EntityTypeBuilder<EmployeeEducation>b){b.ToTable("employee_education");b.Property(x=>x.Institution).HasMaxLength(300);b.Property(x=>x.Qualification).HasMaxLength(200);} }
public sealed class PreviousEmploymentConfiguration : IEntityTypeConfiguration<PreviousEmployment> { public void Configure(EntityTypeBuilder<PreviousEmployment>b){b.ToTable("employee_previous_employment");b.Property(x=>x.Employer).HasMaxLength(300);b.Property(x=>x.JobTitle).HasMaxLength(200);} }
public sealed class SkillConfiguration : IEntityTypeConfiguration<EmployeeSkill> { public void Configure(EntityTypeBuilder<EmployeeSkill>b){b.ToTable("employee_skills");b.Property(x=>x.Name).HasMaxLength(150);} }
public sealed class CertificationConfiguration : IEntityTypeConfiguration<EmployeeCertification> { public void Configure(EntityTypeBuilder<EmployeeCertification>b){b.ToTable("employee_certifications");b.Property(x=>x.Name).HasMaxLength(200);} }
public sealed class DependantConfiguration : IEntityTypeConfiguration<EmployeeDependant> { public void Configure(EntityTypeBuilder<EmployeeDependant>b){b.ToTable("employee_dependants");b.Property(x=>x.Name).HasMaxLength(200);} }
public sealed class IdentityDocumentConfiguration : IEntityTypeConfiguration<EmployeeIdentityDocument> { public void Configure(EntityTypeBuilder<EmployeeIdentityDocument>b){b.ToTable("employee_identity_documents");b.Property(x=>x.DocumentType).HasMaxLength(100);b.Property(x=>x.MaskedNumber).HasMaxLength(100);} }
public sealed class EmployeeDocumentConfiguration : IEntityTypeConfiguration<EmployeeDocument> { public void Configure(EntityTypeBuilder<EmployeeDocument>b){b.ToTable("employee_documents");b.Property(x=>x.Category).HasMaxLength(100);b.Property(x=>x.OriginalFileName).HasMaxLength(255);b.Property(x=>x.StorageName).HasMaxLength(100);b.Property(x=>x.ContentType).HasMaxLength(150);b.HasIndex(x=>new{x.TenantId,x.EmployeeId,x.Category});} }
public sealed class EmployeeHistoryConfiguration : IEntityTypeConfiguration<EmployeeHistory> { public void Configure(EntityTypeBuilder<EmployeeHistory>b){b.ToTable("employee_history");b.Property(x=>x.ChangeType).HasMaxLength(50);b.HasIndex(x=>new{x.TenantId,x.EmployeeId,x.EffectiveDate});} }
public sealed class EmployeeNumberSequenceConfiguration : IEntityTypeConfiguration<EmployeeNumberSequence> { public void Configure(EntityTypeBuilder<EmployeeNumberSequence>b){b.ToTable("employee_number_sequences");b.HasKey(x=>x.Id);b.Property(x=>x.ConcurrencyToken).IsConcurrencyToken();b.Property(x=>x.CompanyPrefix).HasMaxLength(20);b.Property(x=>x.BranchPrefix).HasMaxLength(20);b.Property(x=>x.YearMode).HasMaxLength(20);b.HasIndex(x=>new{x.TenantId,x.CompanyId,x.BranchId}).IsUnique();b.HasOne<Company>().WithMany().HasForeignKey(x=>x.CompanyId).OnDelete(DeleteBehavior.Restrict);b.HasOne<Branch>().WithMany().HasForeignKey(x=>x.BranchId).OnDelete(DeleteBehavior.Restrict);} }
