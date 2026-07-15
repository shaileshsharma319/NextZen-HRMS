using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace NextZen.Infrastructure.Persistence.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20260714180000_InitialEnterpriseSchema")]
public sealed class InitialEnterpriseSchema : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            """
            CREATE SCHEMA IF NOT EXISTS nextzen;

            CREATE TABLE nextzen.tenants (
                "Id" uuid PRIMARY KEY,
                "Name" varchar(200) NOT NULL,
                "Slug" varchar(100) NOT NULL,
                "IsActive" boolean NOT NULL,
                "CreatedAt" timestamptz NOT NULL,
                "CreatedBy" uuid NULL,
                "UpdatedAt" timestamptz NULL,
                "UpdatedBy" uuid NULL,
                "IsDeleted" boolean NOT NULL,
                "ConcurrencyToken" uuid NOT NULL
            );
            CREATE UNIQUE INDEX "IX_tenants_Slug" ON nextzen.tenants ("Slug");

            CREATE TABLE nextzen.companies (
                "Id" uuid PRIMARY KEY,
                "TenantId" uuid NOT NULL,
                "Name" varchar(200) NOT NULL,
                "Code" varchar(30) NOT NULL,
                "IsActive" boolean NOT NULL,
                "CreatedAt" timestamptz NOT NULL,
                "CreatedBy" uuid NULL,
                "UpdatedAt" timestamptz NULL,
                "UpdatedBy" uuid NULL,
                "IsDeleted" boolean NOT NULL,
                "ConcurrencyToken" uuid NOT NULL,
                CONSTRAINT "FK_companies_tenants_TenantId" FOREIGN KEY ("TenantId")
                    REFERENCES nextzen.tenants ("Id") ON DELETE RESTRICT
            );
            CREATE UNIQUE INDEX "IX_companies_TenantId_Code"
                ON nextzen.companies ("TenantId", "Code");

            CREATE TABLE nextzen.branches (
                "Id" uuid PRIMARY KEY,
                "TenantId" uuid NOT NULL,
                "CompanyId" uuid NOT NULL,
                "Name" varchar(200) NOT NULL,
                "Code" varchar(30) NOT NULL,
                "CreatedAt" timestamptz NOT NULL,
                "CreatedBy" uuid NULL,
                "UpdatedAt" timestamptz NULL,
                "UpdatedBy" uuid NULL,
                "IsDeleted" boolean NOT NULL,
                "ConcurrencyToken" uuid NOT NULL,
                CONSTRAINT "FK_branches_tenants_TenantId" FOREIGN KEY ("TenantId")
                    REFERENCES nextzen.tenants ("Id") ON DELETE RESTRICT,
                CONSTRAINT "FK_branches_companies_CompanyId" FOREIGN KEY ("CompanyId")
                    REFERENCES nextzen.companies ("Id") ON DELETE RESTRICT
            );
            CREATE UNIQUE INDEX "IX_branches_TenantId_CompanyId_Code"
                ON nextzen.branches ("TenantId", "CompanyId", "Code");
            CREATE INDEX "IX_branches_TenantId_CompanyId_Name"
                ON nextzen.branches ("TenantId", "CompanyId", "Name");
            CREATE INDEX "IX_branches_CompanyId" ON nextzen.branches ("CompanyId");

            CREATE TABLE nextzen.departments (
                "Id" uuid PRIMARY KEY,
                "TenantId" uuid NOT NULL,
                "CompanyId" uuid NOT NULL,
                "Name" varchar(200) NOT NULL,
                "Code" varchar(30) NOT NULL,
                "CreatedAt" timestamptz NOT NULL,
                "CreatedBy" uuid NULL,
                "UpdatedAt" timestamptz NULL,
                "UpdatedBy" uuid NULL,
                "IsDeleted" boolean NOT NULL,
                "ConcurrencyToken" uuid NOT NULL,
                CONSTRAINT "FK_departments_tenants_TenantId" FOREIGN KEY ("TenantId")
                    REFERENCES nextzen.tenants ("Id") ON DELETE RESTRICT,
                CONSTRAINT "FK_departments_companies_CompanyId" FOREIGN KEY ("CompanyId")
                    REFERENCES nextzen.companies ("Id") ON DELETE RESTRICT
            );
            CREATE UNIQUE INDEX "IX_departments_TenantId_CompanyId_Code"
                ON nextzen.departments ("TenantId", "CompanyId", "Code");
            CREATE INDEX "IX_departments_TenantId_CompanyId_Name"
                ON nextzen.departments ("TenantId", "CompanyId", "Name");
            CREATE INDEX "IX_departments_CompanyId" ON nextzen.departments ("CompanyId");

            CREATE TABLE nextzen.designations (
                "Id" uuid PRIMARY KEY,
                "TenantId" uuid NOT NULL,
                "CompanyId" uuid NOT NULL,
                "Name" varchar(200) NOT NULL,
                "Code" varchar(30) NOT NULL,
                "CreatedAt" timestamptz NOT NULL,
                "CreatedBy" uuid NULL,
                "UpdatedAt" timestamptz NULL,
                "UpdatedBy" uuid NULL,
                "IsDeleted" boolean NOT NULL,
                "ConcurrencyToken" uuid NOT NULL,
                CONSTRAINT "FK_designations_tenants_TenantId" FOREIGN KEY ("TenantId")
                    REFERENCES nextzen.tenants ("Id") ON DELETE RESTRICT,
                CONSTRAINT "FK_designations_companies_CompanyId" FOREIGN KEY ("CompanyId")
                    REFERENCES nextzen.companies ("Id") ON DELETE RESTRICT
            );
            CREATE UNIQUE INDEX "IX_designations_TenantId_CompanyId_Code"
                ON nextzen.designations ("TenantId", "CompanyId", "Code");
            CREATE INDEX "IX_designations_TenantId_CompanyId_Name"
                ON nextzen.designations ("TenantId", "CompanyId", "Name");
            CREATE INDEX "IX_designations_CompanyId" ON nextzen.designations ("CompanyId");

            CREATE TABLE nextzen.roles (
                "Id" uuid PRIMARY KEY,
                "Name" varchar(256) NULL,
                "NormalizedName" varchar(256) NULL,
                "ConcurrencyStamp" text NULL,
                "Description" varchar(300) NULL,
                "IsSystemRole" boolean NOT NULL
            );
            CREATE UNIQUE INDEX "RoleNameIndex" ON nextzen.roles ("NormalizedName");

            CREATE TABLE nextzen.permissions (
                "Id" uuid PRIMARY KEY,
                "Name" varchar(150) NOT NULL,
                "Description" varchar(300) NOT NULL
            );
            CREATE UNIQUE INDEX "IX_permissions_Name" ON nextzen.permissions ("Name");

            CREATE TABLE nextzen.role_permissions (
                "RoleId" uuid NOT NULL,
                "PermissionId" uuid NOT NULL,
                PRIMARY KEY ("RoleId", "PermissionId"),
                CONSTRAINT "FK_role_permissions_roles_RoleId" FOREIGN KEY ("RoleId")
                    REFERENCES nextzen.roles ("Id") ON DELETE CASCADE,
                CONSTRAINT "FK_role_permissions_permissions_PermissionId" FOREIGN KEY ("PermissionId")
                    REFERENCES nextzen.permissions ("Id") ON DELETE CASCADE
            );
            CREATE INDEX "IX_role_permissions_PermissionId"
                ON nextzen.role_permissions ("PermissionId");

            CREATE TABLE nextzen.users (
                "Id" uuid PRIMARY KEY,
                "TenantId" uuid NOT NULL,
                "CompanyId" uuid NULL,
                "FirstName" varchar(100) NOT NULL,
                "LastName" varchar(100) NOT NULL,
                "IsActive" boolean NOT NULL,
                "IsDeleted" boolean NOT NULL,
                "CreatedAt" timestamptz NOT NULL,
                "UpdatedAt" timestamptz NULL,
                "ConcurrencyToken" uuid NOT NULL,
                "UserName" varchar(256) NULL,
                "NormalizedUserName" varchar(256) NULL,
                "Email" varchar(256) NULL,
                "NormalizedEmail" varchar(256) NULL,
                "EmailConfirmed" boolean NOT NULL,
                "PasswordHash" text NULL,
                "SecurityStamp" text NULL,
                "ConcurrencyStamp" text NULL,
                "PhoneNumber" text NULL,
                "PhoneNumberConfirmed" boolean NOT NULL,
                "TwoFactorEnabled" boolean NOT NULL,
                "LockoutEnd" timestamptz NULL,
                "LockoutEnabled" boolean NOT NULL,
                "AccessFailedCount" integer NOT NULL,
                CONSTRAINT "FK_users_tenants_TenantId" FOREIGN KEY ("TenantId")
                    REFERENCES nextzen.tenants ("Id") ON DELETE RESTRICT,
                CONSTRAINT "FK_users_companies_CompanyId" FOREIGN KEY ("CompanyId")
                    REFERENCES nextzen.companies ("Id") ON DELETE RESTRICT
            );
            CREATE INDEX "EmailIndex" ON nextzen.users ("NormalizedEmail");
            CREATE INDEX "UserNameIndex" ON nextzen.users ("NormalizedUserName");
            CREATE UNIQUE INDEX "IX_users_TenantId_NormalizedUserName"
                ON nextzen.users ("TenantId", "NormalizedUserName");
            CREATE UNIQUE INDEX "IX_users_TenantId_NormalizedEmail"
                ON nextzen.users ("TenantId", "NormalizedEmail");
            CREATE INDEX "IX_users_TenantId_CompanyId"
                ON nextzen.users ("TenantId", "CompanyId");
            CREATE INDEX "IX_users_CompanyId" ON nextzen.users ("CompanyId");

            CREATE TABLE nextzen.user_roles (
                "UserId" uuid NOT NULL,
                "RoleId" uuid NOT NULL,
                "TenantId" uuid NOT NULL,
                PRIMARY KEY ("UserId", "RoleId"),
                CONSTRAINT "FK_user_roles_users_UserId" FOREIGN KEY ("UserId")
                    REFERENCES nextzen.users ("Id") ON DELETE CASCADE,
                CONSTRAINT "FK_user_roles_roles_RoleId" FOREIGN KEY ("RoleId")
                    REFERENCES nextzen.roles ("Id") ON DELETE CASCADE,
                CONSTRAINT "FK_user_roles_tenants_TenantId" FOREIGN KEY ("TenantId")
                    REFERENCES nextzen.tenants ("Id") ON DELETE RESTRICT
            );
            CREATE INDEX "IX_user_roles_RoleId" ON nextzen.user_roles ("RoleId");
            CREATE INDEX "IX_user_roles_TenantId_UserId"
                ON nextzen.user_roles ("TenantId", "UserId");

            CREATE TABLE nextzen.user_claims (
                "Id" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                "UserId" uuid NOT NULL,
                "ClaimType" text NULL,
                "ClaimValue" text NULL,
                CONSTRAINT "FK_user_claims_users_UserId" FOREIGN KEY ("UserId")
                    REFERENCES nextzen.users ("Id") ON DELETE CASCADE
            );
            CREATE INDEX "IX_user_claims_UserId" ON nextzen.user_claims ("UserId");

            CREATE TABLE nextzen.role_claims (
                "Id" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                "RoleId" uuid NOT NULL,
                "ClaimType" text NULL,
                "ClaimValue" text NULL,
                CONSTRAINT "FK_role_claims_roles_RoleId" FOREIGN KEY ("RoleId")
                    REFERENCES nextzen.roles ("Id") ON DELETE CASCADE
            );
            CREATE INDEX "IX_role_claims_RoleId" ON nextzen.role_claims ("RoleId");

            CREATE TABLE nextzen.user_logins (
                "LoginProvider" varchar(128) NOT NULL,
                "ProviderKey" varchar(128) NOT NULL,
                "ProviderDisplayName" text NULL,
                "UserId" uuid NOT NULL,
                PRIMARY KEY ("LoginProvider", "ProviderKey"),
                CONSTRAINT "FK_user_logins_users_UserId" FOREIGN KEY ("UserId")
                    REFERENCES nextzen.users ("Id") ON DELETE CASCADE
            );
            CREATE INDEX "IX_user_logins_UserId" ON nextzen.user_logins ("UserId");

            CREATE TABLE nextzen.user_tokens (
                "UserId" uuid NOT NULL,
                "LoginProvider" varchar(128) NOT NULL,
                "Name" varchar(128) NOT NULL,
                "Value" text NULL,
                PRIMARY KEY ("UserId", "LoginProvider", "Name"),
                CONSTRAINT "FK_user_tokens_users_UserId" FOREIGN KEY ("UserId")
                    REFERENCES nextzen.users ("Id") ON DELETE CASCADE
            );

            CREATE TABLE nextzen.refresh_tokens (
                "Id" uuid PRIMARY KEY,
                "TenantId" uuid NOT NULL,
                "UserId" uuid NOT NULL,
                "TokenHash" varchar(128) NOT NULL,
                "FamilyId" varchar(64) NOT NULL,
                "ExpiresAt" timestamptz NOT NULL,
                "CreatedAt" timestamptz NOT NULL,
                "CreatedByIp" varchar(64) NULL,
                "RevokedAt" timestamptz NULL,
                "RevokedByIp" varchar(64) NULL,
                "ReplacedByTokenHash" text NULL,
                "RevocationReason" varchar(200) NULL,
                CONSTRAINT "FK_refresh_tokens_users_UserId" FOREIGN KEY ("UserId")
                    REFERENCES nextzen.users ("Id") ON DELETE CASCADE,
                CONSTRAINT "FK_refresh_tokens_tenants_TenantId" FOREIGN KEY ("TenantId")
                    REFERENCES nextzen.tenants ("Id") ON DELETE RESTRICT
            );
            CREATE UNIQUE INDEX "IX_refresh_tokens_TokenHash"
                ON nextzen.refresh_tokens ("TokenHash");
            CREATE INDEX "IX_refresh_tokens_UserId_FamilyId"
                ON nextzen.refresh_tokens ("UserId", "FamilyId");
            CREATE INDEX "IX_refresh_tokens_ExpiresAt"
                ON nextzen.refresh_tokens ("ExpiresAt");
            CREATE INDEX "IX_refresh_tokens_TenantId"
                ON nextzen.refresh_tokens ("TenantId");

            CREATE TABLE nextzen.password_reset_requests (
                "Id" uuid PRIMARY KEY,
                "TenantId" uuid NOT NULL,
                "UserId" uuid NOT NULL,
                "TokenHash" varchar(128) NOT NULL,
                "CreatedAt" timestamptz NOT NULL,
                "ExpiresAt" timestamptz NOT NULL,
                "UsedAt" timestamptz NULL,
                CONSTRAINT "FK_password_reset_requests_users_UserId" FOREIGN KEY ("UserId")
                    REFERENCES nextzen.users ("Id") ON DELETE CASCADE,
                CONSTRAINT "FK_password_reset_requests_tenants_TenantId" FOREIGN KEY ("TenantId")
                    REFERENCES nextzen.tenants ("Id") ON DELETE RESTRICT
            );
            CREATE UNIQUE INDEX "IX_password_reset_requests_TokenHash"
                ON nextzen.password_reset_requests ("TokenHash");
            CREATE INDEX "IX_password_reset_requests_UserId_ExpiresAt"
                ON nextzen.password_reset_requests ("UserId", "ExpiresAt");
            CREATE INDEX "IX_password_reset_requests_TenantId"
                ON nextzen.password_reset_requests ("TenantId");

            CREATE TABLE nextzen.employees (
                "Id" uuid PRIMARY KEY,
                "TenantId" uuid NOT NULL,
                "CompanyId" uuid NOT NULL,
                "BranchId" uuid NULL,
                "DepartmentId" uuid NULL,
                "DesignationId" uuid NULL,
                "EmployeeNumber" varchar(50) NOT NULL,
                "FirstName" varchar(100) NOT NULL,
                "LastName" varchar(100) NOT NULL,
                "WorkEmail" varchar(256) NOT NULL,
                "PersonalEmail" varchar(256) NULL,
                "Phone" varchar(30) NULL,
                "DateOfBirth" date NULL,
                "JoiningDate" date NOT NULL,
                "EmploymentType" varchar(50) NOT NULL,
                "Status" varchar(30) NOT NULL,
                "Address" varchar(1000) NULL,
                "CreatedAt" timestamptz NOT NULL,
                "CreatedBy" uuid NULL,
                "UpdatedAt" timestamptz NULL,
                "UpdatedBy" uuid NULL,
                "IsDeleted" boolean NOT NULL,
                "ConcurrencyToken" uuid NOT NULL,
                CONSTRAINT "FK_employees_tenants_TenantId" FOREIGN KEY ("TenantId")
                    REFERENCES nextzen.tenants ("Id") ON DELETE RESTRICT,
                CONSTRAINT "FK_employees_companies_CompanyId" FOREIGN KEY ("CompanyId")
                    REFERENCES nextzen.companies ("Id") ON DELETE RESTRICT,
                CONSTRAINT "FK_employees_branches_BranchId" FOREIGN KEY ("BranchId")
                    REFERENCES nextzen.branches ("Id") ON DELETE RESTRICT,
                CONSTRAINT "FK_employees_departments_DepartmentId" FOREIGN KEY ("DepartmentId")
                    REFERENCES nextzen.departments ("Id") ON DELETE RESTRICT,
                CONSTRAINT "FK_employees_designations_DesignationId" FOREIGN KEY ("DesignationId")
                    REFERENCES nextzen.designations ("Id") ON DELETE RESTRICT
            );
            CREATE UNIQUE INDEX "IX_employees_TenantId_EmployeeNumber"
                ON nextzen.employees ("TenantId", "EmployeeNumber");
            CREATE UNIQUE INDEX "IX_employees_TenantId_CompanyId_WorkEmail"
                ON nextzen.employees ("TenantId", "CompanyId", "WorkEmail");
            CREATE INDEX "IX_employees_TenantId_CompanyId_Status"
                ON nextzen.employees ("TenantId", "CompanyId", "Status");
            CREATE INDEX "IX_employees_TenantId_DepartmentId_DesignationId"
                ON nextzen.employees ("TenantId", "DepartmentId", "DesignationId");
            CREATE INDEX "IX_employees_CompanyId" ON nextzen.employees ("CompanyId");
            CREATE INDEX "IX_employees_BranchId" ON nextzen.employees ("BranchId");
            CREATE INDEX "IX_employees_DepartmentId" ON nextzen.employees ("DepartmentId");
            CREATE INDEX "IX_employees_DesignationId" ON nextzen.employees ("DesignationId");

            CREATE TABLE nextzen.audit_logs (
                "Id" uuid PRIMARY KEY,
                "TenantId" uuid NULL,
                "UserId" uuid NULL,
                "Action" varchar(100) NOT NULL,
                "EntityType" varchar(150) NOT NULL,
                "EntityId" varchar(100) NULL,
                "Data" jsonb NULL,
                "IpAddress" varchar(64) NULL,
                "OccurredAt" timestamptz NOT NULL,
                CONSTRAINT "FK_audit_logs_tenants_TenantId" FOREIGN KEY ("TenantId")
                    REFERENCES nextzen.tenants ("Id") ON DELETE RESTRICT,
                CONSTRAINT "FK_audit_logs_users_UserId" FOREIGN KEY ("UserId")
                    REFERENCES nextzen.users ("Id") ON DELETE SET NULL
            );
            CREATE INDEX "IX_audit_logs_TenantId_OccurredAt"
                ON nextzen.audit_logs ("TenantId", "OccurredAt");
            CREATE INDEX "IX_audit_logs_UserId_OccurredAt"
                ON nextzen.audit_logs ("UserId", "OccurredAt");
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("DROP SCHEMA IF EXISTS nextzen CASCADE;");
    }
}
