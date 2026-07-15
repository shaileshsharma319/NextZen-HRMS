using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace NextZen.Infrastructure.Persistence.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20260714200000_EmployeeOrganizationAdministration")]
public sealed class EmployeeOrganizationAdministration : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        ALTER TABLE nextzen.employees
          ADD COLUMN "ManagerId" uuid NULL,
          ADD COLUMN "EmploymentTypeId" uuid NULL,
          ADD COLUMN "GradeId" uuid NULL,
          ADD COLUMN "CostCentreId" uuid NULL,
          ADD COLUMN "WorkLocationId" uuid NULL,
          ADD COLUMN "Gender" varchar(30) NULL,
          ADD COLUMN "IsActive" boolean NOT NULL DEFAULT true,
          ADD COLUMN "City" varchar(100) NULL,
          ADD COLUMN "State" varchar(100) NULL,
          ADD COLUMN "PostalCode" varchar(20) NULL,
          ADD COLUMN "ProbationEndDate" date NULL,
          ADD COLUMN "ConfirmationDate" date NULL,
          ADD COLUMN "ResignationDate" date NULL,
          ADD COLUMN "LastWorkingDate" date NULL,
          ADD COLUMN "ExitReason" varchar(1000) NULL,
          ADD COLUMN "ProfilePhotoPath" varchar(500) NULL;

        CREATE TABLE nextzen.employment_types ("Id" uuid PRIMARY KEY,"TenantId" uuid NOT NULL,"CompanyId" uuid NOT NULL,"Name" varchar(200) NOT NULL,"Code" varchar(30) NOT NULL,"IsActive" boolean NOT NULL,"CreatedAt" timestamptz NOT NULL,"CreatedBy" uuid NULL,"UpdatedAt" timestamptz NULL,"UpdatedBy" uuid NULL,"IsDeleted" boolean NOT NULL,"ConcurrencyToken" uuid NOT NULL,FOREIGN KEY("TenantId") REFERENCES nextzen.tenants("Id") ON DELETE RESTRICT,FOREIGN KEY("CompanyId") REFERENCES nextzen.companies("Id") ON DELETE RESTRICT);
        CREATE TABLE nextzen.employee_grades (LIKE nextzen.employment_types INCLUDING ALL);
        CREATE TABLE nextzen.cost_centres (LIKE nextzen.employment_types INCLUDING ALL);
        CREATE TABLE nextzen.work_locations (LIKE nextzen.employment_types INCLUDING ALL);
        ALTER TABLE nextzen.work_locations ADD COLUMN "Address" varchar(1000) NULL, ADD COLUMN "TimeZone" varchar(100) NULL;
        CREATE TABLE nextzen.holiday_calendars (LIKE nextzen.employment_types INCLUDING ALL);
        ALTER TABLE nextzen.employee_grades ADD FOREIGN KEY("TenantId") REFERENCES nextzen.tenants("Id") ON DELETE RESTRICT, ADD FOREIGN KEY("CompanyId") REFERENCES nextzen.companies("Id") ON DELETE RESTRICT;
        ALTER TABLE nextzen.cost_centres ADD FOREIGN KEY("TenantId") REFERENCES nextzen.tenants("Id") ON DELETE RESTRICT, ADD FOREIGN KEY("CompanyId") REFERENCES nextzen.companies("Id") ON DELETE RESTRICT;
        ALTER TABLE nextzen.work_locations ADD FOREIGN KEY("TenantId") REFERENCES nextzen.tenants("Id") ON DELETE RESTRICT, ADD FOREIGN KEY("CompanyId") REFERENCES nextzen.companies("Id") ON DELETE RESTRICT;
        ALTER TABLE nextzen.holiday_calendars ADD FOREIGN KEY("TenantId") REFERENCES nextzen.tenants("Id") ON DELETE RESTRICT, ADD FOREIGN KEY("CompanyId") REFERENCES nextzen.companies("Id") ON DELETE RESTRICT;
        CREATE UNIQUE INDEX "IX_employment_types_TenantId_CompanyId_Code" ON nextzen.employment_types("TenantId","CompanyId","Code");
        CREATE UNIQUE INDEX "IX_employee_grades_TenantId_CompanyId_Code" ON nextzen.employee_grades("TenantId","CompanyId","Code");
        CREATE UNIQUE INDEX "IX_cost_centres_TenantId_CompanyId_Code" ON nextzen.cost_centres("TenantId","CompanyId","Code");
        CREATE UNIQUE INDEX "IX_work_locations_TenantId_CompanyId_Code" ON nextzen.work_locations("TenantId","CompanyId","Code");
        CREATE UNIQUE INDEX "IX_holiday_calendars_TenantId_CompanyId_Code" ON nextzen.holiday_calendars("TenantId","CompanyId","Code");

        CREATE TABLE nextzen.holidays ("Id" uuid PRIMARY KEY,"TenantId" uuid NOT NULL,"HolidayCalendarId" uuid NOT NULL,"Name" varchar(200) NOT NULL,"Date" date NOT NULL,"IsOptional" boolean NOT NULL,"CreatedAt" timestamptz NOT NULL,"CreatedBy" uuid NULL,"UpdatedAt" timestamptz NULL,"UpdatedBy" uuid NULL,"IsDeleted" boolean NOT NULL,"ConcurrencyToken" uuid NOT NULL,FOREIGN KEY("HolidayCalendarId") REFERENCES nextzen.holiday_calendars("Id") ON DELETE CASCADE);
        CREATE UNIQUE INDEX "IX_holidays_TenantId_HolidayCalendarId_Date" ON nextzen.holidays("TenantId","HolidayCalendarId","Date");

        ALTER TABLE nextzen.employees ADD CONSTRAINT "FK_employees_employees_ManagerId" FOREIGN KEY("ManagerId") REFERENCES nextzen.employees("Id") ON DELETE RESTRICT;
        ALTER TABLE nextzen.employees ADD CONSTRAINT "FK_employees_employment_types_EmploymentTypeId" FOREIGN KEY("EmploymentTypeId") REFERENCES nextzen.employment_types("Id") ON DELETE RESTRICT;
        ALTER TABLE nextzen.employees ADD CONSTRAINT "FK_employees_employee_grades_GradeId" FOREIGN KEY("GradeId") REFERENCES nextzen.employee_grades("Id") ON DELETE RESTRICT;
        ALTER TABLE nextzen.employees ADD CONSTRAINT "FK_employees_cost_centres_CostCentreId" FOREIGN KEY("CostCentreId") REFERENCES nextzen.cost_centres("Id") ON DELETE RESTRICT;
        ALTER TABLE nextzen.employees ADD CONSTRAINT "FK_employees_work_locations_WorkLocationId" FOREIGN KEY("WorkLocationId") REFERENCES nextzen.work_locations("Id") ON DELETE RESTRICT;
        CREATE INDEX "IX_employees_ManagerId" ON nextzen.employees("ManagerId"); CREATE INDEX "IX_employees_EmploymentTypeId" ON nextzen.employees("EmploymentTypeId"); CREATE INDEX "IX_employees_GradeId" ON nextzen.employees("GradeId"); CREATE INDEX "IX_employees_CostCentreId" ON nextzen.employees("CostCentreId"); CREATE INDEX "IX_employees_WorkLocationId" ON nextzen.employees("WorkLocationId");

        CREATE TABLE nextzen.employee_emergency_contacts ("Id" uuid PRIMARY KEY,"TenantId" uuid NOT NULL,"EmployeeId" uuid NOT NULL,"Name" varchar(200) NOT NULL,"Relationship" varchar(100) NOT NULL,"Phone" varchar(30) NOT NULL,"CreatedAt" timestamptz NOT NULL,"CreatedBy" uuid NULL,"UpdatedAt" timestamptz NULL,"UpdatedBy" uuid NULL,"IsDeleted" boolean NOT NULL,"ConcurrencyToken" uuid NOT NULL,FOREIGN KEY("EmployeeId") REFERENCES nextzen.employees("Id") ON DELETE CASCADE);
        CREATE TABLE nextzen.employee_bank_details ("Id" uuid PRIMARY KEY,"TenantId" uuid NOT NULL,"EmployeeId" uuid NOT NULL,"BankName" varchar(200) NOT NULL,"AccountHolderName" text NOT NULL,"AccountNumberEncrypted" text NOT NULL,"AccountNumberLast4" varchar(4) NOT NULL,"IfscCode" varchar(30) NOT NULL,"CreatedAt" timestamptz NOT NULL,"CreatedBy" uuid NULL,"UpdatedAt" timestamptz NULL,"UpdatedBy" uuid NULL,"IsDeleted" boolean NOT NULL,"ConcurrencyToken" uuid NOT NULL,FOREIGN KEY("EmployeeId") REFERENCES nextzen.employees("Id") ON DELETE CASCADE);
        CREATE TABLE nextzen.employee_education ("Id" uuid PRIMARY KEY,"TenantId" uuid NOT NULL,"EmployeeId" uuid NOT NULL,"Institution" varchar(300) NOT NULL,"Qualification" varchar(200) NOT NULL,"CompletionYear" integer NULL,"CreatedAt" timestamptz NOT NULL,"CreatedBy" uuid NULL,"UpdatedAt" timestamptz NULL,"UpdatedBy" uuid NULL,"IsDeleted" boolean NOT NULL,"ConcurrencyToken" uuid NOT NULL,FOREIGN KEY("EmployeeId") REFERENCES nextzen.employees("Id") ON DELETE CASCADE);
        CREATE TABLE nextzen.employee_previous_employment ("Id" uuid PRIMARY KEY,"TenantId" uuid NOT NULL,"EmployeeId" uuid NOT NULL,"Employer" varchar(300) NOT NULL,"JobTitle" varchar(200) NOT NULL,"FromDate" date NULL,"ToDate" date NULL,"CreatedAt" timestamptz NOT NULL,"CreatedBy" uuid NULL,"UpdatedAt" timestamptz NULL,"UpdatedBy" uuid NULL,"IsDeleted" boolean NOT NULL,"ConcurrencyToken" uuid NOT NULL,FOREIGN KEY("EmployeeId") REFERENCES nextzen.employees("Id") ON DELETE CASCADE);
        CREATE TABLE nextzen.employee_skills ("Id" uuid PRIMARY KEY,"TenantId" uuid NOT NULL,"EmployeeId" uuid NOT NULL,"Name" varchar(150) NOT NULL,"Proficiency" text NULL,"CreatedAt" timestamptz NOT NULL,"CreatedBy" uuid NULL,"UpdatedAt" timestamptz NULL,"UpdatedBy" uuid NULL,"IsDeleted" boolean NOT NULL,"ConcurrencyToken" uuid NOT NULL,FOREIGN KEY("EmployeeId") REFERENCES nextzen.employees("Id") ON DELETE CASCADE);
        CREATE TABLE nextzen.employee_certifications ("Id" uuid PRIMARY KEY,"TenantId" uuid NOT NULL,"EmployeeId" uuid NOT NULL,"Name" varchar(200) NOT NULL,"Issuer" text NULL,"ExpiryDate" date NULL,"CreatedAt" timestamptz NOT NULL,"CreatedBy" uuid NULL,"UpdatedAt" timestamptz NULL,"UpdatedBy" uuid NULL,"IsDeleted" boolean NOT NULL,"ConcurrencyToken" uuid NOT NULL,FOREIGN KEY("EmployeeId") REFERENCES nextzen.employees("Id") ON DELETE CASCADE);
        CREATE TABLE nextzen.employee_dependants ("Id" uuid PRIMARY KEY,"TenantId" uuid NOT NULL,"EmployeeId" uuid NOT NULL,"Name" varchar(200) NOT NULL,"Relationship" text NOT NULL,"DateOfBirth" date NULL,"CreatedAt" timestamptz NOT NULL,"CreatedBy" uuid NULL,"UpdatedAt" timestamptz NULL,"UpdatedBy" uuid NULL,"IsDeleted" boolean NOT NULL,"ConcurrencyToken" uuid NOT NULL,FOREIGN KEY("EmployeeId") REFERENCES nextzen.employees("Id") ON DELETE CASCADE);
        CREATE TABLE nextzen.employee_identity_documents ("Id" uuid PRIMARY KEY,"TenantId" uuid NOT NULL,"EmployeeId" uuid NOT NULL,"DocumentType" varchar(100) NOT NULL,"MaskedNumber" varchar(100) NOT NULL,"StoragePath" text NULL,"CreatedAt" timestamptz NOT NULL,"CreatedBy" uuid NULL,"UpdatedAt" timestamptz NULL,"UpdatedBy" uuid NULL,"IsDeleted" boolean NOT NULL,"ConcurrencyToken" uuid NOT NULL,FOREIGN KEY("EmployeeId") REFERENCES nextzen.employees("Id") ON DELETE CASCADE);
        CREATE TABLE nextzen.employee_documents ("Id" uuid PRIMARY KEY,"TenantId" uuid NOT NULL,"EmployeeId" uuid NOT NULL,"Category" varchar(100) NOT NULL,"OriginalFileName" varchar(255) NOT NULL,"StorageName" varchar(100) NOT NULL,"ContentType" varchar(150) NOT NULL,"Size" bigint NOT NULL,"UploadedBy" uuid NOT NULL,"UploadedAt" timestamptz NOT NULL,"CreatedAt" timestamptz NOT NULL,"CreatedBy" uuid NULL,"UpdatedAt" timestamptz NULL,"UpdatedBy" uuid NULL,"IsDeleted" boolean NOT NULL,"ConcurrencyToken" uuid NOT NULL,FOREIGN KEY("EmployeeId") REFERENCES nextzen.employees("Id") ON DELETE CASCADE);
        CREATE TABLE nextzen.employee_history ("Id" uuid PRIMARY KEY,"TenantId" uuid NOT NULL,"EmployeeId" uuid NOT NULL,"ChangeType" varchar(50) NOT NULL,"FromBranchId" uuid NULL,"ToBranchId" uuid NULL,"FromDepartmentId" uuid NULL,"ToDepartmentId" uuid NULL,"FromDesignationId" uuid NULL,"ToDesignationId" uuid NULL,"FromManagerId" uuid NULL,"ToManagerId" uuid NULL,"EffectiveDate" date NOT NULL,"Reason" text NULL,"CreatedAt" timestamptz NOT NULL,"CreatedBy" uuid NULL,"UpdatedAt" timestamptz NULL,"UpdatedBy" uuid NULL,"IsDeleted" boolean NOT NULL,"ConcurrencyToken" uuid NOT NULL,FOREIGN KEY("EmployeeId") REFERENCES nextzen.employees("Id") ON DELETE CASCADE);
        CREATE INDEX "IX_employee_emergency_contacts_TenantId_EmployeeId" ON nextzen.employee_emergency_contacts("TenantId","EmployeeId"); CREATE INDEX "IX_employee_bank_details_TenantId_EmployeeId" ON nextzen.employee_bank_details("TenantId","EmployeeId"); CREATE UNIQUE INDEX "IX_employee_bank_details_EmployeeId" ON nextzen.employee_bank_details("EmployeeId"); CREATE INDEX "IX_employee_education_TenantId_EmployeeId" ON nextzen.employee_education("TenantId","EmployeeId"); CREATE INDEX "IX_employee_previous_employment_TenantId_EmployeeId" ON nextzen.employee_previous_employment("TenantId","EmployeeId"); CREATE INDEX "IX_employee_skills_TenantId_EmployeeId" ON nextzen.employee_skills("TenantId","EmployeeId"); CREATE INDEX "IX_employee_certifications_TenantId_EmployeeId" ON nextzen.employee_certifications("TenantId","EmployeeId"); CREATE INDEX "IX_employee_dependants_TenantId_EmployeeId" ON nextzen.employee_dependants("TenantId","EmployeeId"); CREATE INDEX "IX_employee_identity_documents_TenantId_EmployeeId" ON nextzen.employee_identity_documents("TenantId","EmployeeId"); CREATE INDEX "IX_employee_documents_TenantId_EmployeeId_Category" ON nextzen.employee_documents("TenantId","EmployeeId","Category"); CREATE INDEX "IX_employee_history_TenantId_EmployeeId_EffectiveDate" ON nextzen.employee_history("TenantId","EmployeeId","EffectiveDate");

        CREATE TABLE nextzen.employee_number_sequences ("Id" uuid PRIMARY KEY,"TenantId" uuid NOT NULL,"CompanyId" uuid NOT NULL,"BranchId" uuid NULL,"CompanyPrefix" varchar(20) NOT NULL,"BranchPrefix" varchar(20) NULL,"NumericLength" integer NOT NULL,"StartingNumber" integer NOT NULL,"YearMode" varchar(20) NOT NULL,"CurrentValue" integer NOT NULL,"ConcurrencyToken" uuid NOT NULL);
        CREATE UNIQUE INDEX "IX_employee_number_sequences_TenantId_CompanyId_BranchId" ON nextzen.employee_number_sequences("TenantId","CompanyId","BranchId") NULLS NOT DISTINCT;
        ALTER TABLE nextzen.employee_number_sequences ADD FOREIGN KEY("CompanyId") REFERENCES nextzen.companies("Id") ON DELETE RESTRICT, ADD FOREIGN KEY("BranchId") REFERENCES nextzen.branches("Id") ON DELETE RESTRICT;
        """);

    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        DROP TABLE IF EXISTS nextzen.employee_number_sequences,nextzen.employee_history,nextzen.employee_documents,nextzen.employee_identity_documents,nextzen.employee_dependants,nextzen.employee_certifications,nextzen.employee_skills,nextzen.employee_previous_employment,nextzen.employee_education,nextzen.employee_bank_details,nextzen.employee_emergency_contacts,nextzen.holidays CASCADE;
        ALTER TABLE nextzen.employees DROP COLUMN IF EXISTS "ManagerId",DROP COLUMN IF EXISTS "EmploymentTypeId",DROP COLUMN IF EXISTS "GradeId",DROP COLUMN IF EXISTS "CostCentreId",DROP COLUMN IF EXISTS "WorkLocationId",DROP COLUMN IF EXISTS "Gender",DROP COLUMN IF EXISTS "IsActive",DROP COLUMN IF EXISTS "City",DROP COLUMN IF EXISTS "State",DROP COLUMN IF EXISTS "PostalCode",DROP COLUMN IF EXISTS "ProbationEndDate",DROP COLUMN IF EXISTS "ConfirmationDate",DROP COLUMN IF EXISTS "ResignationDate",DROP COLUMN IF EXISTS "LastWorkingDate",DROP COLUMN IF EXISTS "ExitReason",DROP COLUMN IF EXISTS "ProfilePhotoPath";
        DROP TABLE IF EXISTS nextzen.holiday_calendars,nextzen.work_locations,nextzen.cost_centres,nextzen.employee_grades,nextzen.employment_types CASCADE;
        """);
}
