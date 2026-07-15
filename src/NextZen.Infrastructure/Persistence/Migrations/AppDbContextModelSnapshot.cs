using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NextZen.Infrastructure.Persistence.Configurations;

namespace NextZen.Infrastructure.Persistence.Migrations;

[DbContext(typeof(AppDbContext))]
public sealed class AppDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("nextzen");
        modelBuilder.HasAnnotation("ProductVersion", "10.0.0");

        modelBuilder.Entity("NextZen.Modules.Organization.Tenant", b =>
        {
            Auditable(b);
            b.Property<string>("Name").HasMaxLength(200).IsRequired();
            b.Property<string>("Slug").HasMaxLength(100).IsRequired();
            b.Property<bool>("IsActive");
            b.HasIndex("Slug").IsUnique();
            b.ToTable("tenants", "nextzen");
        });
        modelBuilder.Entity("NextZen.Modules.Organization.Company", b =>
        {
            Auditable(b);
            b.Property<Guid>("TenantId");
            b.Property<string>("Name").HasMaxLength(200).IsRequired();
            b.Property<string>("Code").HasMaxLength(30).IsRequired();
            b.Property<bool>("IsActive");
            b.HasIndex("TenantId", "Code").IsUnique();
            b.ToTable("companies", "nextzen");
        });
        OrganizationUnit(modelBuilder, "NextZen.Modules.Organization.Branch", "branches");
        OrganizationUnit(modelBuilder, "NextZen.Modules.Organization.Department", "departments");
        OrganizationUnit(modelBuilder, "NextZen.Modules.Organization.Designation", "designations");
        OrganizationMaster(modelBuilder, "NextZen.Modules.Organization.EmploymentType", "employment_types");
        OrganizationMaster(modelBuilder, "NextZen.Modules.Organization.EmployeeGrade", "employee_grades");
        OrganizationMaster(modelBuilder, "NextZen.Modules.Organization.CostCentre", "cost_centres");
        OrganizationMaster(modelBuilder, "NextZen.Modules.Organization.WorkLocation", "work_locations", true);
        OrganizationMaster(modelBuilder, "NextZen.Modules.Organization.HolidayCalendar", "holiday_calendars");
        modelBuilder.Entity("NextZen.Modules.Organization.Holiday", b => { Auditable(b); b.Property<Guid>("TenantId"); b.Property<Guid>("HolidayCalendarId"); b.Property<string>("Name").HasMaxLength(200).IsRequired(); b.Property<DateOnly>("Date"); b.Property<bool>("IsOptional"); b.HasIndex("TenantId","HolidayCalendarId","Date").IsUnique(); b.ToTable("holidays","nextzen"); });

        modelBuilder.Entity("NextZen.Modules.Identity.ApplicationRole", b =>
        {
            b.Property<Guid>("Id");
            b.Property<string>("Name").HasMaxLength(256);
            b.Property<string>("NormalizedName").HasMaxLength(256);
            b.Property<string>("ConcurrencyStamp").IsConcurrencyToken();
            b.Property<string>("Description").HasMaxLength(300);
            b.Property<bool>("IsSystemRole");
            b.HasKey("Id");
            b.HasIndex("NormalizedName").IsUnique().HasDatabaseName("RoleNameIndex");
            b.ToTable("roles", "nextzen");
        });
        modelBuilder.Entity("NextZen.Modules.Identity.Permission", b =>
        {
            b.Property<Guid>("Id");
            b.Property<string>("Name").HasMaxLength(150).IsRequired();
            b.Property<string>("Description").HasMaxLength(300).IsRequired();
            b.HasKey("Id");
            b.HasIndex("Name").IsUnique();
            b.ToTable("permissions", "nextzen");
        });
        modelBuilder.Entity("NextZen.Modules.Identity.RolePermission", b =>
        {
            b.Property<Guid>("RoleId");
            b.Property<Guid>("PermissionId");
            b.HasKey("RoleId", "PermissionId");
            b.HasIndex("PermissionId");
            b.ToTable("role_permissions", "nextzen");
        });
        modelBuilder.Entity("NextZen.Modules.Identity.ApplicationUser", b =>
        {
            b.Property<Guid>("Id");
            b.Property<Guid>("TenantId");
            b.Property<Guid?>("CompanyId");
            b.Property<Guid?>("EmployeeId");
            b.Property<string>("FirstName").HasMaxLength(100).IsRequired();
            b.Property<string>("LastName").HasMaxLength(100).IsRequired();
            b.Property<bool>("IsActive");
            b.Property<bool>("IsDeleted");
            b.Property<DateTimeOffset>("CreatedAt");
            b.Property<DateTimeOffset?>("UpdatedAt");
            b.Property<Guid>("ConcurrencyToken").IsConcurrencyToken();
            b.Property<string>("UserName").HasMaxLength(256);
            b.Property<string>("NormalizedUserName").HasMaxLength(256);
            b.Property<string>("Email").HasMaxLength(256);
            b.Property<string>("NormalizedEmail").HasMaxLength(256);
            b.Property<bool>("EmailConfirmed");
            b.Property<string>("PasswordHash");
            b.Property<string>("SecurityStamp");
            b.Property<string>("ConcurrencyStamp").IsConcurrencyToken();
            b.Property<string>("PhoneNumber");
            b.Property<bool>("PhoneNumberConfirmed");
            b.Property<bool>("TwoFactorEnabled");
            b.Property<DateTimeOffset?>("LockoutEnd");
            b.Property<bool>("LockoutEnabled");
            b.Property<int>("AccessFailedCount");
            b.HasKey("Id");
            b.HasIndex("NormalizedEmail").HasDatabaseName("EmailIndex");
            b.HasIndex("NormalizedUserName").HasDatabaseName("UserNameIndex");
            b.HasIndex("TenantId", "NormalizedUserName").IsUnique();
            b.HasIndex("TenantId", "NormalizedEmail").IsUnique();
            b.HasIndex("TenantId", "CompanyId");
            b.HasIndex("TenantId", "EmployeeId").IsUnique();
            b.ToTable("users", "nextzen");
        });
        modelBuilder.Entity("NextZen.Modules.Identity.ApplicationUserRole", b =>
        {
            b.Property<Guid>("UserId");
            b.Property<Guid>("RoleId");
            b.Property<Guid>("TenantId");
            b.HasKey("UserId", "RoleId");
            b.HasIndex("RoleId");
            b.HasIndex("TenantId", "UserId");
            b.ToTable("user_roles", "nextzen");
        });
        modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserClaim<System.Guid>", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().UseIdentityByDefaultColumn();
            b.Property<Guid>("UserId");
            b.Property<string>("ClaimType");
            b.Property<string>("ClaimValue");
            b.HasKey("Id");
            b.HasIndex("UserId");
            b.ToTable("user_claims", "nextzen");
        });
        modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityRoleClaim<System.Guid>", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().UseIdentityByDefaultColumn();
            b.Property<Guid>("RoleId");
            b.Property<string>("ClaimType");
            b.Property<string>("ClaimValue");
            b.HasKey("Id");
            b.HasIndex("RoleId");
            b.ToTable("role_claims", "nextzen");
        });
        modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserLogin<System.Guid>", b =>
        {
            b.Property<string>("LoginProvider").HasMaxLength(128);
            b.Property<string>("ProviderKey").HasMaxLength(128);
            b.Property<string>("ProviderDisplayName");
            b.Property<Guid>("UserId");
            b.HasKey("LoginProvider", "ProviderKey");
            b.HasIndex("UserId");
            b.ToTable("user_logins", "nextzen");
        });
        modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserToken<System.Guid>", b =>
        {
            b.Property<Guid>("UserId");
            b.Property<string>("LoginProvider").HasMaxLength(128);
            b.Property<string>("Name").HasMaxLength(128);
            b.Property<string>("Value");
            b.HasKey("UserId", "LoginProvider", "Name");
            b.ToTable("user_tokens", "nextzen");
        });
        modelBuilder.Entity("NextZen.Modules.Identity.RefreshToken", b =>
        {
            b.Property<Guid>("Id");
            b.Property<Guid>("TenantId");
            b.Property<Guid>("UserId");
            b.Property<string>("TokenHash").HasMaxLength(128).IsRequired();
            b.Property<string>("FamilyId").HasMaxLength(64).IsRequired();
            b.Property<DateTimeOffset>("ExpiresAt");
            b.Property<DateTimeOffset>("CreatedAt");
            b.Property<string>("CreatedByIp").HasMaxLength(64);
            b.Property<DateTimeOffset?>("RevokedAt");
            b.Property<string>("RevokedByIp").HasMaxLength(64);
            b.Property<string>("ReplacedByTokenHash");
            b.Property<string>("RevocationReason").HasMaxLength(200);
            b.HasKey("Id");
            b.HasIndex("TokenHash").IsUnique();
            b.HasIndex("UserId", "FamilyId");
            b.HasIndex("ExpiresAt");
            b.HasIndex("TenantId");
            b.ToTable("refresh_tokens", "nextzen");
        });
        modelBuilder.Entity("NextZen.Modules.Identity.PasswordResetRequest", b =>
        {
            b.Property<Guid>("Id");
            b.Property<Guid>("TenantId");
            b.Property<Guid>("UserId");
            b.Property<string>("TokenHash").HasMaxLength(128).IsRequired();
            b.Property<DateTimeOffset>("CreatedAt");
            b.Property<DateTimeOffset>("ExpiresAt");
            b.Property<DateTimeOffset?>("UsedAt");
            b.HasKey("Id");
            b.HasIndex("TokenHash").IsUnique();
            b.HasIndex("UserId", "ExpiresAt");
            b.HasIndex("TenantId");
            b.ToTable("password_reset_requests", "nextzen");
        });
        modelBuilder.Entity("NextZen.Modules.Employees.Employee", b =>
        {
            Auditable(b);
            b.Property<Guid>("TenantId");
            b.Property<Guid>("CompanyId");
            b.Property<Guid?>("BranchId");
            b.Property<Guid?>("DepartmentId");
            b.Property<Guid?>("DesignationId");
            b.Property<Guid?>("ManagerId"); b.Property<Guid?>("EmploymentTypeId"); b.Property<Guid?>("GradeId"); b.Property<Guid?>("CostCentreId"); b.Property<Guid?>("WorkLocationId");
            b.Property<string>("EmployeeNumber").HasMaxLength(50).IsRequired();
            b.Property<string>("FirstName").HasMaxLength(100).IsRequired();
            b.Property<string>("LastName").HasMaxLength(100).IsRequired();
            b.Property<string>("WorkEmail").HasMaxLength(256).IsRequired();
            b.Property<string>("PersonalEmail").HasMaxLength(256);
            b.Property<string>("Phone").HasMaxLength(30);
            b.Property<string>("Gender").HasMaxLength(30);
            b.Property<DateOnly?>("DateOfBirth");
            b.Property<DateOnly>("JoiningDate");
            b.Property<string>("EmploymentType").HasMaxLength(50).IsRequired();
            b.Property<string>("Status").HasMaxLength(30).IsRequired();
            b.Property<string>("Address").HasMaxLength(1000);
            b.Property<bool>("IsActive"); b.Property<string>("City").HasMaxLength(100); b.Property<string>("State").HasMaxLength(100); b.Property<string>("PostalCode").HasMaxLength(20); b.Property<DateOnly?>("ProbationEndDate"); b.Property<DateOnly?>("ConfirmationDate"); b.Property<DateOnly?>("ResignationDate"); b.Property<DateOnly?>("LastWorkingDate"); b.Property<string>("ExitReason").HasMaxLength(1000); b.Property<string>("ProfilePhotoPath").HasMaxLength(500);
            b.HasIndex("TenantId", "EmployeeNumber").IsUnique();
            b.HasIndex("TenantId", "CompanyId", "WorkEmail").IsUnique();
            b.HasIndex("TenantId", "CompanyId", "Status");
            b.HasIndex("TenantId", "DepartmentId", "DesignationId");
            b.HasIndex("CompanyId");
            b.HasIndex("BranchId");
            b.ToTable("employees", "nextzen");
        });
        EmployeeSection(modelBuilder,"NextZen.Modules.Employees.EmergencyContact","employee_emergency_contacts",b=>{b.Property<string>("Name").HasMaxLength(200);b.Property<string>("Relationship").HasMaxLength(100);b.Property<string>("Phone").HasMaxLength(30);});
        EmployeeSection(modelBuilder,"NextZen.Modules.Employees.EmployeeBankDetail","employee_bank_details",b=>{b.Property<string>("BankName").HasMaxLength(200);b.Property<string>("AccountHolderName");b.Property<string>("AccountNumberEncrypted").IsRequired();b.Property<string>("AccountNumberLast4").HasMaxLength(4);b.Property<string>("IfscCode").HasMaxLength(30);b.HasIndex("EmployeeId").IsUnique();});
        EmployeeSection(modelBuilder,"NextZen.Modules.Employees.EmployeeEducation","employee_education",b=>{b.Property<string>("Institution").HasMaxLength(300);b.Property<string>("Qualification").HasMaxLength(200);b.Property<int?>("CompletionYear");});
        EmployeeSection(modelBuilder,"NextZen.Modules.Employees.PreviousEmployment","employee_previous_employment",b=>{b.Property<string>("Employer").HasMaxLength(300);b.Property<string>("JobTitle").HasMaxLength(200);b.Property<DateOnly?>("FromDate");b.Property<DateOnly?>("ToDate");});
        EmployeeSection(modelBuilder,"NextZen.Modules.Employees.EmployeeSkill","employee_skills",b=>{b.Property<string>("Name").HasMaxLength(150);b.Property<string>("Proficiency");});
        EmployeeSection(modelBuilder,"NextZen.Modules.Employees.EmployeeCertification","employee_certifications",b=>{b.Property<string>("Name").HasMaxLength(200);b.Property<string>("Issuer");b.Property<DateOnly?>("ExpiryDate");});
        EmployeeSection(modelBuilder,"NextZen.Modules.Employees.EmployeeDependant","employee_dependants",b=>{b.Property<string>("Name").HasMaxLength(200);b.Property<string>("Relationship");b.Property<DateOnly?>("DateOfBirth");});
        EmployeeSection(modelBuilder,"NextZen.Modules.Employees.EmployeeIdentityDocument","employee_identity_documents",b=>{b.Property<string>("DocumentType").HasMaxLength(100);b.Property<string>("MaskedNumber").HasMaxLength(100);b.Property<string>("StoragePath");});
        EmployeeSection(modelBuilder,"NextZen.Modules.Employees.EmployeeDocument","employee_documents",b=>{b.Property<string>("Category").HasMaxLength(100);b.Property<string>("OriginalFileName").HasMaxLength(255);b.Property<string>("StorageName").HasMaxLength(100);b.Property<string>("ContentType").HasMaxLength(150);b.Property<long>("Size");b.Property<Guid>("UploadedBy");b.Property<DateTimeOffset>("UploadedAt");});
        EmployeeSection(modelBuilder,"NextZen.Modules.Employees.EmployeeHistory","employee_history",b=>{b.Property<string>("ChangeType").HasMaxLength(50);b.Property<Guid?>("FromBranchId");b.Property<Guid?>("ToBranchId");b.Property<Guid?>("FromDepartmentId");b.Property<Guid?>("ToDepartmentId");b.Property<Guid?>("FromDesignationId");b.Property<Guid?>("ToDesignationId");b.Property<Guid?>("FromManagerId");b.Property<Guid?>("ToManagerId");b.Property<DateOnly>("EffectiveDate");b.Property<string>("Reason");});
        modelBuilder.Entity("NextZen.Modules.Employees.EmployeeNumberSequence",b=>{b.Property<Guid>("Id");b.Property<Guid>("TenantId");b.Property<Guid>("CompanyId");b.Property<Guid?>("BranchId");b.Property<string>("CompanyPrefix").HasMaxLength(20);b.Property<string>("BranchPrefix").HasMaxLength(20);b.Property<int>("NumericLength");b.Property<int>("StartingNumber");b.Property<string>("YearMode").HasMaxLength(20);b.Property<int>("CurrentValue");b.Property<Guid>("ConcurrencyToken").IsConcurrencyToken();b.HasKey("Id");b.HasIndex("TenantId","CompanyId","BranchId").IsUnique();b.ToTable("employee_number_sequences","nextzen");});
        Stage5Models(modelBuilder);
        modelBuilder.Entity("NextZen.Modules.Audit.AuditLog", b =>
        {
            b.Property<Guid>("Id");
            b.Property<Guid?>("TenantId");
            b.Property<Guid?>("UserId");
            b.Property<string>("Action").HasMaxLength(100).IsRequired();
            b.Property<string>("EntityType").HasMaxLength(150).IsRequired();
            b.Property<string>("EntityId").HasMaxLength(100);
            b.Property<string>("Data").HasColumnType("jsonb");
            b.Property<string>("IpAddress").HasMaxLength(64);
            b.Property<DateTimeOffset>("OccurredAt");
            b.HasKey("Id");
            b.HasIndex("TenantId", "OccurredAt");
            b.HasIndex("UserId", "OccurredAt");
            b.ToTable("audit_logs", "nextzen");
        });

        AddRelationships(modelBuilder);
    }

    private static void Auditable(EntityTypeBuilder b)
    {
        b.Property<Guid>("Id");
        b.Property<DateTimeOffset>("CreatedAt");
        b.Property<Guid?>("CreatedBy");
        b.Property<DateTimeOffset?>("UpdatedAt");
        b.Property<Guid?>("UpdatedBy");
        b.Property<bool>("IsDeleted");
        b.Property<Guid>("ConcurrencyToken").IsConcurrencyToken();
        b.HasKey("Id");
    }

    private static void Stage5Entity(ModelBuilder m,string entity,string table,Action<EntityTypeBuilder> fields)=>m.Entity(entity,b=>{Auditable(b);b.Property<Guid>("TenantId");fields(b);b.ToTable(table,"nextzen");});
    private static void Stage5Models(ModelBuilder m)
    {
        Stage5Entity(m,"NextZen.Modules.Attendance.ShiftDefinition","shifts",b=>{b.Property<Guid>("CompanyId");b.Property<Guid?>("BranchId");b.Property<Guid?>("WorkLocationId");b.Property<string>("Name").HasMaxLength(150);b.Property<string>("Code").HasMaxLength(30);b.Property<TimeOnly>("StartTime");b.Property<TimeOnly>("EndTime");b.Property<string>("TimeZoneId").HasMaxLength(100);foreach(var p in new[]{"GraceInMinutes","GraceOutMinutes","MinimumWorkingMinutes","HalfDayMinutes","OvertimeAfterMinutes"})b.Property<int>(p);b.Property<bool>("CrossesMidnight");b.Property<bool>("IsRotational");b.Property<bool>("IsActive");b.HasIndex("TenantId","CompanyId","Code").IsUnique();});
        Stage5Entity(m,"NextZen.Modules.Attendance.ShiftWeeklyOff","shift_weekly_offs",b=>{b.Property<Guid>("ShiftId");b.Property<DayOfWeek>("DayOfWeek");b.Property<int>("WeekOfMonth");b.HasIndex("TenantId","ShiftId","DayOfWeek","WeekOfMonth").IsUnique();});
        Stage5Entity(m,"NextZen.Modules.Attendance.ShiftAssignment","shift_assignments",b=>{b.Property<Guid>("EmployeeId");b.Property<Guid>("ShiftId");b.Property<DateOnly>("EffectiveFrom");b.Property<DateOnly?>("EffectiveTo");b.Property<string>("Reason").HasMaxLength(500);});
        Stage5Entity(m,"NextZen.Modules.Attendance.AttendancePunch","attendance_punches",b=>{b.Property<Guid>("EmployeeId");b.Property<DateTimeOffset>("PunchedAtUtc");b.Property<string>("Direction").HasMaxLength(10);b.Property<string>("Source").HasMaxLength(30);b.Property<string>("DeviceIdentifier").HasMaxLength(100);b.Property<string>("DeduplicationKey").HasMaxLength(128);b.Property<Guid?>("ImportBatchId");b.HasIndex("TenantId","DeduplicationKey").IsUnique();});
        Stage5Entity(m,"NextZen.Modules.Attendance.DailyAttendance","daily_attendance",b=>{b.Property<Guid>("EmployeeId");b.Property<Guid?>("ShiftId");b.Property<DateOnly>("AttendanceDate");b.Property<DateTimeOffset?>("FirstInUtc");b.Property<DateTimeOffset?>("LastOutUtc");foreach(var p in new[]{"WorkingMinutes","BreakMinutes","LateMinutes","EarlyDepartureMinutes","OvertimeMinutes"})b.Property<int>(p);b.Property<string>("Status").HasMaxLength(30);b.Property<bool>("IsLocked");b.Property<bool>("IsManuallyCorrected");b.Property<string>("Notes").HasMaxLength(1000);b.HasIndex("TenantId","EmployeeId","AttendanceDate").IsUnique();});
        Stage5Entity(m,"NextZen.Modules.Attendance.AttendanceRegularization","attendance_regularizations",b=>{b.Property<Guid>("EmployeeId");b.Property<Guid?>("DailyAttendanceId");b.Property<DateOnly>("AttendanceDate");b.Property<DateTimeOffset?>("RequestedFirstInUtc");b.Property<DateTimeOffset?>("RequestedLastOutUtc");b.Property<string>("Reason").HasMaxLength(1000);b.Property<string>("Status").HasMaxLength(30);b.Property<Guid?>("ApprovalInstanceId");});
        Stage5Entity(m,"NextZen.Modules.Attendance.AttendancePeriodLock","attendance_period_locks",b=>{b.Property<Guid>("CompanyId");b.Property<int>("Year");b.Property<int>("Month");b.Property<bool>("IsLocked");b.Property<DateTimeOffset?>("LockedAtUtc");b.Property<Guid?>("LockedBy");b.HasIndex("TenantId","CompanyId","Year","Month").IsUnique();});
        Stage5Entity(m,"NextZen.Modules.Attendance.OvertimeRequest","overtime_requests",b=>{b.Property<Guid>("EmployeeId");b.Property<DateOnly>("WorkDate");b.Property<int>("RequestedMinutes");b.Property<string>("Reason").HasMaxLength(1000);b.Property<string>("Status").HasMaxLength(30);b.Property<Guid?>("ApprovalInstanceId");});
        Stage5Entity(m,"NextZen.Modules.Attendance.AttendanceImportBatch","attendance_import_batches",b=>{b.Property<string>("FileName").HasMaxLength(255);b.Property<string>("Source").HasMaxLength(30);b.Property<string>("Status").HasMaxLength(30);b.Property<int>("TotalRows");b.Property<int>("SuccessfulRows");b.Property<int>("FailedRows");b.Property<DateTimeOffset>("ImportedAtUtc");});
        Stage5Entity(m,"NextZen.Modules.Attendance.AttendanceImportError","attendance_import_errors",b=>{b.Property<Guid>("BatchId");b.Property<int>("RowNumber");b.Property<string>("RawData");b.Property<string>("ErrorCode").HasMaxLength(50);b.Property<string>("ErrorMessage").HasMaxLength(1000);b.Property<bool>("IsResolved");});
        Stage5Entity(m,"NextZen.Modules.Attendance.LeaveType","leave_types",b=>{b.Property<Guid>("CompanyId");b.Property<string>("Name").HasMaxLength(150);b.Property<string>("Code").HasMaxLength(30);b.Property<bool>("IsPaid");b.Property<bool>("IsCompensatory");b.Property<bool>("IsActive");});
        Stage5Entity(m,"NextZen.Modules.Attendance.LeavePolicy","leave_policies",b=>{b.Property<Guid>("CompanyId");b.Property<Guid>("LeaveTypeId");b.Property<string>("Name").HasMaxLength(200);b.Property<DateOnly>("EffectiveFrom");b.Property<DateOnly?>("EffectiveTo");foreach(var p in new[]{"MonthlyAccrual","AnnualAccrual","OpeningBalance","MaximumBalance","CarryForwardLimit","EncashmentLimit","MinimumRequestDays","MaximumRequestDays","SupportingDocumentAfterDays"})b.Property<decimal>(p);foreach(var p in new[]{"AllowHalfDay","AllowNegativeBalance","SandwichRule","IncludePrefixHolidays","IncludeSuffixHolidays","SupportingDocumentRequired","IsActive"})b.Property<bool>(p);});
        Stage5Entity(m,"NextZen.Modules.Attendance.LeaveBalance","leave_balances",b=>{b.Property<Guid>("EmployeeId");b.Property<Guid>("LeaveTypeId");b.Property<int>("Year");foreach(var p in new[]{"Accrued","Used","Pending","CarriedForward","Encashed"})b.Property<decimal>(p);b.HasIndex("TenantId","EmployeeId","LeaveTypeId","Year").IsUnique();});
        Stage5Entity(m,"NextZen.Modules.Attendance.LeaveBalanceLedger","leave_balance_ledger",b=>{b.Property<Guid>("EmployeeId");b.Property<Guid>("LeaveTypeId");b.Property<Guid?>("LeaveRequestId");b.Property<DateOnly>("TransactionDate");b.Property<string>("TransactionType").HasMaxLength(40);b.Property<decimal>("Quantity");b.Property<decimal>("BalanceAfter");b.Property<string>("Notes").HasMaxLength(500);});
        Stage5Entity(m,"NextZen.Modules.Attendance.LeaveRequest","leave_requests",b=>{b.Property<Guid>("EmployeeId");b.Property<Guid>("LeaveTypeId");b.Property<DateOnly>("FromDate");b.Property<DateOnly>("ToDate");b.Property<decimal>("RequestedDays");b.Property<bool>("IsHalfDay");b.Property<string>("HalfDayPeriod").HasMaxLength(20);b.Property<string>("Reason").HasMaxLength(1000);b.Property<string>("Status").HasMaxLength(30);b.Property<string>("SupportingDocumentPath").HasMaxLength(500);b.Property<Guid?>("ApprovalInstanceId");b.Property<DateTimeOffset?>("CancelledAtUtc");b.Property<DateTimeOffset?>("WithdrawnAtUtc");});
        Stage5Entity(m,"NextZen.Modules.Attendance.ApprovalDefinition","approval_definitions",b=>{b.Property<string>("Name").HasMaxLength(200);b.Property<string>("SubjectType").HasMaxLength(80);b.Property<DateOnly>("EffectiveFrom");b.Property<DateOnly?>("EffectiveTo");b.Property<bool>("IsActive");});
        Stage5Entity(m,"NextZen.Modules.Attendance.ApprovalDefinitionStep","approval_definition_steps",b=>{b.Property<Guid>("DefinitionId");b.Property<int>("Sequence");b.Property<string>("ApproverType").HasMaxLength(30);b.Property<string>("RequiredRole").HasMaxLength(100);b.Property<int>("EscalateAfterHours");});
        Stage5Entity(m,"NextZen.Modules.Attendance.ApprovalInstance","approval_instances",b=>{b.Property<Guid>("DefinitionId");b.Property<string>("SubjectType").HasMaxLength(80);b.Property<Guid>("SubjectId");b.Property<Guid>("RequestedByEmployeeId");b.Property<string>("Status").HasMaxLength(30);b.Property<int>("CurrentSequence");b.Property<DateTimeOffset>("SubmittedAtUtc");b.Property<DateTimeOffset?>("CompletedAtUtc");});
        Stage5Entity(m,"NextZen.Modules.Attendance.ApprovalAction","approval_actions",b=>{b.Property<Guid>("InstanceId");b.Property<int>("Sequence");b.Property<Guid?>("AssignedApproverUserId");b.Property<Guid?>("DelegatedToUserId");b.Property<string>("Action").HasMaxLength(30);b.Property<string>("Comments").HasMaxLength(1000);b.Property<DateTimeOffset?>("ActionedAtUtc");b.Property<DateTimeOffset?>("EscalationDueAtUtc");});
    }

    private static void OrganizationUnit(ModelBuilder modelBuilder, string entity, string table)
    {
        modelBuilder.Entity(entity, b =>
        {
            Auditable(b);
            b.Property<Guid>("TenantId");
            b.Property<Guid>("CompanyId");
            b.Property<string>("Name").HasMaxLength(200).IsRequired();
            b.Property<string>("Code").HasMaxLength(30).IsRequired();
            b.HasIndex("TenantId", "CompanyId", "Code").IsUnique();
            b.HasIndex("TenantId", "CompanyId", "Name");
            b.ToTable(table, "nextzen");
        });
    }

    private static void OrganizationMaster(ModelBuilder modelBuilder,string entity,string table,bool location=false)=>modelBuilder.Entity(entity,b=>{Auditable(b);b.Property<Guid>("TenantId");b.Property<Guid>("CompanyId");b.Property<string>("Name").HasMaxLength(200).IsRequired();b.Property<string>("Code").HasMaxLength(30).IsRequired();b.Property<bool>("IsActive");if(location){b.Property<string>("Address").HasMaxLength(1000);b.Property<string>("TimeZone").HasMaxLength(100);}b.HasIndex("TenantId","CompanyId","Code").IsUnique();b.ToTable(table,"nextzen");});
    private static void EmployeeSection(ModelBuilder modelBuilder,string entity,string table,Action<EntityTypeBuilder> fields)=>modelBuilder.Entity(entity,b=>{Auditable(b);b.Property<Guid>("TenantId");b.Property<Guid>("EmployeeId");fields(b);b.HasIndex("TenantId","EmployeeId");b.ToTable(table,"nextzen");});

    private static void AddRelationships(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity("NextZen.Modules.Organization.Company").HasOne("NextZen.Modules.Organization.Tenant", "Tenant").WithMany("Companies").HasForeignKey("TenantId").OnDelete(DeleteBehavior.Restrict);
        foreach (var entity in new[] { "NextZen.Modules.Organization.Branch", "NextZen.Modules.Organization.Department", "NextZen.Modules.Organization.Designation" })
        {
            modelBuilder.Entity(entity).HasOne("NextZen.Modules.Organization.Tenant", null).WithMany().HasForeignKey("TenantId").OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity(entity).HasOne("NextZen.Modules.Organization.Company", null).WithMany().HasForeignKey("CompanyId").OnDelete(DeleteBehavior.Restrict);
        }
        modelBuilder.Entity("NextZen.Modules.Identity.ApplicationUser").HasOne("NextZen.Modules.Organization.Tenant", null).WithMany().HasForeignKey("TenantId").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity("NextZen.Modules.Identity.ApplicationUser").HasOne("NextZen.Modules.Organization.Company", null).WithMany().HasForeignKey("CompanyId").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity("NextZen.Modules.Identity.ApplicationUser").HasOne("NextZen.Modules.Employees.Employee", null).WithMany().HasForeignKey("EmployeeId").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity("NextZen.Modules.Identity.ApplicationUserRole").HasOne("NextZen.Modules.Identity.ApplicationUser", "User").WithMany("UserRoles").HasForeignKey("UserId").OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity("NextZen.Modules.Identity.ApplicationUserRole").HasOne("NextZen.Modules.Identity.ApplicationRole", "Role").WithMany("UserRoles").HasForeignKey("RoleId").OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity("NextZen.Modules.Identity.ApplicationUserRole").HasOne("NextZen.Modules.Organization.Tenant", null).WithMany().HasForeignKey("TenantId").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity("NextZen.Modules.Identity.RolePermission").HasOne("NextZen.Modules.Identity.ApplicationRole", "Role").WithMany("RolePermissions").HasForeignKey("RoleId").OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity("NextZen.Modules.Identity.RolePermission").HasOne("NextZen.Modules.Identity.Permission", "Permission").WithMany("RolePermissions").HasForeignKey("PermissionId").OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity("NextZen.Modules.Identity.RefreshToken").HasOne("NextZen.Modules.Identity.ApplicationUser", "User").WithMany("RefreshTokens").HasForeignKey("UserId").OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity("NextZen.Modules.Identity.RefreshToken").HasOne("NextZen.Modules.Organization.Tenant", null).WithMany().HasForeignKey("TenantId").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity("NextZen.Modules.Identity.PasswordResetRequest").HasOne("NextZen.Modules.Identity.ApplicationUser", "User").WithMany().HasForeignKey("UserId").OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity("NextZen.Modules.Identity.PasswordResetRequest").HasOne("NextZen.Modules.Organization.Tenant", null).WithMany().HasForeignKey("TenantId").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserClaim<System.Guid>").HasOne("NextZen.Modules.Identity.ApplicationUser", null).WithMany().HasForeignKey("UserId").OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityRoleClaim<System.Guid>").HasOne("NextZen.Modules.Identity.ApplicationRole", null).WithMany().HasForeignKey("RoleId").OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserLogin<System.Guid>").HasOne("NextZen.Modules.Identity.ApplicationUser", null).WithMany().HasForeignKey("UserId").OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserToken<System.Guid>").HasOne("NextZen.Modules.Identity.ApplicationUser", null).WithMany().HasForeignKey("UserId").OnDelete(DeleteBehavior.Cascade);
        foreach (var relation in new[] { ("TenantId", "NextZen.Modules.Organization.Tenant"), ("CompanyId", "NextZen.Modules.Organization.Company"), ("BranchId", "NextZen.Modules.Organization.Branch"), ("DepartmentId", "NextZen.Modules.Organization.Department"), ("DesignationId", "NextZen.Modules.Organization.Designation") })
            modelBuilder.Entity("NextZen.Modules.Employees.Employee").HasOne(relation.Item2, null).WithMany().HasForeignKey(relation.Item1).OnDelete(DeleteBehavior.Restrict);
        foreach(var relation in new[]{("ManagerId","NextZen.Modules.Employees.Employee"),("EmploymentTypeId","NextZen.Modules.Organization.EmploymentType"),("GradeId","NextZen.Modules.Organization.EmployeeGrade"),("CostCentreId","NextZen.Modules.Organization.CostCentre"),("WorkLocationId","NextZen.Modules.Organization.WorkLocation")}) modelBuilder.Entity("NextZen.Modules.Employees.Employee").HasOne(relation.Item2,null).WithMany().HasForeignKey(relation.Item1).OnDelete(DeleteBehavior.Restrict);
        foreach(var entity in new[]{"NextZen.Modules.Organization.EmploymentType","NextZen.Modules.Organization.EmployeeGrade","NextZen.Modules.Organization.CostCentre","NextZen.Modules.Organization.WorkLocation","NextZen.Modules.Organization.HolidayCalendar"}){modelBuilder.Entity(entity).HasOne("NextZen.Modules.Organization.Tenant",null).WithMany().HasForeignKey("TenantId").OnDelete(DeleteBehavior.Restrict);modelBuilder.Entity(entity).HasOne("NextZen.Modules.Organization.Company",null).WithMany().HasForeignKey("CompanyId").OnDelete(DeleteBehavior.Restrict);}
        modelBuilder.Entity("NextZen.Modules.Organization.Holiday").HasOne("NextZen.Modules.Organization.HolidayCalendar","Calendar").WithMany("Holidays").HasForeignKey("HolidayCalendarId").OnDelete(DeleteBehavior.Cascade);
        foreach(var entity in new[]{"NextZen.Modules.Employees.EmergencyContact","NextZen.Modules.Employees.EmployeeBankDetail","NextZen.Modules.Employees.EmployeeEducation","NextZen.Modules.Employees.PreviousEmployment","NextZen.Modules.Employees.EmployeeSkill","NextZen.Modules.Employees.EmployeeCertification","NextZen.Modules.Employees.EmployeeDependant","NextZen.Modules.Employees.EmployeeIdentityDocument","NextZen.Modules.Employees.EmployeeDocument","NextZen.Modules.Employees.EmployeeHistory"}) modelBuilder.Entity(entity).HasOne("NextZen.Modules.Employees.Employee",null).WithMany().HasForeignKey("EmployeeId").OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity("NextZen.Modules.Employees.EmployeeNumberSequence").HasOne("NextZen.Modules.Organization.Company",null).WithMany().HasForeignKey("CompanyId").OnDelete(DeleteBehavior.Restrict);modelBuilder.Entity("NextZen.Modules.Employees.EmployeeNumberSequence").HasOne("NextZen.Modules.Organization.Branch",null).WithMany().HasForeignKey("BranchId").OnDelete(DeleteBehavior.Restrict);
        foreach(var entity in new[]{"ShiftDefinition","ShiftWeeklyOff","ShiftAssignment","AttendancePunch","DailyAttendance","AttendanceRegularization","AttendancePeriodLock","OvertimeRequest","AttendanceImportBatch","AttendanceImportError","LeaveType","LeavePolicy","LeaveBalance","LeaveBalanceLedger","LeaveRequest","ApprovalDefinition","ApprovalDefinitionStep","ApprovalInstance","ApprovalAction"})modelBuilder.Entity("NextZen.Modules.Attendance."+entity).HasOne("NextZen.Modules.Organization.Tenant",null).WithMany().HasForeignKey("TenantId").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity("NextZen.Modules.Attendance.ShiftWeeklyOff").HasOne("NextZen.Modules.Attendance.ShiftDefinition","Shift").WithMany("WeeklyOffs").HasForeignKey("ShiftId").OnDelete(DeleteBehavior.Cascade);modelBuilder.Entity("NextZen.Modules.Attendance.ShiftAssignment").HasOne("NextZen.Modules.Employees.Employee",null).WithMany().HasForeignKey("EmployeeId").OnDelete(DeleteBehavior.Restrict);modelBuilder.Entity("NextZen.Modules.Attendance.ShiftAssignment").HasOne("NextZen.Modules.Attendance.ShiftDefinition",null).WithMany().HasForeignKey("ShiftId").OnDelete(DeleteBehavior.Restrict);
        foreach(var entity in new[]{"AttendancePunch","DailyAttendance","AttendanceRegularization","OvertimeRequest","LeaveBalance","LeaveBalanceLedger","LeaveRequest","ApprovalInstance"})modelBuilder.Entity("NextZen.Modules.Attendance."+entity).HasOne("NextZen.Modules.Employees.Employee",null).WithMany().HasForeignKey(entity=="ApprovalInstance"?"RequestedByEmployeeId":"EmployeeId").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity("NextZen.Modules.Attendance.AttendanceImportError").HasOne("NextZen.Modules.Attendance.AttendanceImportBatch","Batch").WithMany("Errors").HasForeignKey("BatchId").OnDelete(DeleteBehavior.Cascade);modelBuilder.Entity("NextZen.Modules.Attendance.ApprovalDefinitionStep").HasOne("NextZen.Modules.Attendance.ApprovalDefinition","Definition").WithMany("Steps").HasForeignKey("DefinitionId").OnDelete(DeleteBehavior.Cascade);modelBuilder.Entity("NextZen.Modules.Attendance.ApprovalAction").HasOne("NextZen.Modules.Attendance.ApprovalInstance","Instance").WithMany("Actions").HasForeignKey("InstanceId").OnDelete(DeleteBehavior.Cascade);
        Stage6Configuration.Configure(modelBuilder);
        Stage7Configuration.Configure(modelBuilder);
        Stage8Configuration.Configure(modelBuilder);
        Stage9Configuration.Configure(modelBuilder);
        Stage10Configuration.Configure(modelBuilder,new SnapshotUser());
        modelBuilder.Entity("NextZen.Modules.Audit.AuditLog").HasOne("NextZen.Modules.Organization.Tenant", null).WithMany().HasForeignKey("TenantId").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity("NextZen.Modules.Audit.AuditLog").HasOne("NextZen.Modules.Identity.ApplicationUser", null).WithMany().HasForeignKey("UserId").OnDelete(DeleteBehavior.SetNull);
    }

    private sealed class SnapshotUser : ICurrentUserContext
    {
        public Guid? UserId => null;
        public Guid? TenantId => null;
        public bool IsSuperAdmin => false;
    }
}
