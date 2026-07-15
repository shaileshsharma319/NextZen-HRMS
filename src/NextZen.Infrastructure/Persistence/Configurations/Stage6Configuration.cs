using Microsoft.EntityFrameworkCore;
using NextZen.Modules.Payroll;
using NextZen.Modules.Employees;
using NextZen.Modules.Organization;

namespace NextZen.Infrastructure.Persistence.Configurations;

internal static class Stage6Configuration
{
    internal static void Configure(ModelBuilder b)
    {
        Table<PayrollCalendar>(b,"payroll_calendars"); Table<PayrollPeriod>(b,"payroll_periods"); Table<PayGroup>(b,"pay_groups");
        Table<SalaryComponent>(b,"salary_components"); Table<StatutoryRule>(b,"statutory_rules"); Table<SalaryTemplate>(b,"salary_templates");
        Table<SalaryTemplateComponent>(b,"salary_template_components"); Table<EmployeeSalaryStructure>(b,"employee_salary_structures");
        Table<EmployeeSalaryComponent>(b,"employee_salary_components"); Table<SalaryRevision>(b,"salary_revisions"); Table<SalaryImportBatch>(b,"salary_import_batches");
        Table<PayrollRun>(b,"payroll_runs"); Table<PayrollInput>(b,"payroll_inputs"); Table<EmployeePayrollResult>(b,"employee_payroll_results");
        Table<PayrollComponentSnapshot>(b,"payroll_component_snapshots"); Table<PayslipDocument>(b,"payslip_documents"); Table<LoanType>(b,"loan_types");
        Table<EmployeeLoan>(b,"employee_loans"); Table<LoanInstallment>(b,"loan_installments"); Table<LoanLedger>(b,"loan_ledger");
        Table<ReimbursementType>(b,"reimbursement_types"); Table<ReimbursementClaim>(b,"reimbursement_claims"); Table<VariablePay>(b,"variable_pay");
        Table<TaxDeclaration>(b,"tax_declarations"); Table<TaxProjection>(b,"tax_projections"); Table<BankPaymentBatch>(b,"bank_payment_batches");
        Table<BankPaymentItem>(b,"bank_payment_items"); Table<FullAndFinalSettlement>(b,"full_and_final_settlements");

        b.Entity<PayrollCalendar>().HasIndex(x=>new{x.TenantId,x.CompanyId,x.Name}).IsUnique();
        b.Entity<PayrollPeriod>().HasIndex(x=>new{x.TenantId,x.CalendarId,x.StartDate,x.EndDate}).IsUnique();
        b.Entity<PayGroup>().HasIndex(x=>new{x.TenantId,x.CompanyId,x.Code}).IsUnique();
        b.Entity<SalaryComponent>().HasIndex(x=>new{x.TenantId,x.CompanyId,x.Code,x.EffectiveFrom}).IsUnique();
        b.Entity<StatutoryRule>().HasIndex(x=>new{x.TenantId,x.CompanyId,x.RuleType,x.TaxRegime,x.EffectiveFrom});
        b.Entity<SalaryTemplate>().HasIndex(x=>new{x.TenantId,x.CompanyId,x.Code,x.EffectiveFrom}).IsUnique();
        b.Entity<SalaryTemplateComponent>().HasIndex(x=>new{x.TenantId,x.TemplateId,x.ComponentId}).IsUnique();
        b.Entity<EmployeeSalaryStructure>().HasIndex(x=>new{x.TenantId,x.EmployeeId,x.EffectiveFrom}).IsUnique();
        b.Entity<EmployeeSalaryComponent>().HasIndex(x=>new{x.TenantId,x.StructureId,x.ComponentId}).IsUnique();
        b.Entity<SalaryRevision>().HasIndex(x=>new{x.TenantId,x.EmployeeId,x.EffectiveDate});
        b.Entity<PayrollRun>().HasIndex(x=>new{x.TenantId,x.PeriodId,x.PayGroupId,x.Version}).IsUnique();
        b.Entity<PayrollInput>().HasIndex(x=>new{x.TenantId,x.RunId,x.EmployeeId,x.InputType});
        b.Entity<EmployeePayrollResult>().HasIndex(x=>new{x.TenantId,x.RunId,x.EmployeeId}).IsUnique();
        b.Entity<PayrollComponentSnapshot>().HasIndex(x=>new{x.TenantId,x.ResultId,x.Code});
        b.Entity<PayslipDocument>().HasIndex(x=>new{x.TenantId,x.ResultId}).IsUnique();
        b.Entity<LoanType>().HasIndex(x=>new{x.TenantId,x.CompanyId,x.Code}).IsUnique();
        b.Entity<EmployeeLoan>().HasIndex(x=>new{x.TenantId,x.EmployeeId,x.Status});
        b.Entity<LoanInstallment>().HasIndex(x=>new{x.TenantId,x.LoanId,x.InstallmentNumber}).IsUnique();
        b.Entity<LoanLedger>().HasIndex(x=>new{x.TenantId,x.LoanId,x.TransactionDate});
        b.Entity<ReimbursementType>().HasIndex(x=>new{x.TenantId,x.CompanyId,x.Code}).IsUnique();
        b.Entity<ReimbursementClaim>().HasIndex(x=>new{x.TenantId,x.EmployeeId,x.Status,x.ExpenseDate});
        b.Entity<VariablePay>().HasIndex(x=>new{x.TenantId,x.EmployeeId,x.EffectiveDate,x.Status});
        b.Entity<TaxDeclaration>().HasIndex(x=>new{x.TenantId,x.EmployeeId,x.FinancialYearStart,x.TaxRegime,x.DeclarationType});
        b.Entity<TaxProjection>().HasIndex(x=>new{x.TenantId,x.EmployeeId,x.FinancialYearStart,x.TaxRegime}).IsUnique();
        b.Entity<BankPaymentBatch>().HasIndex(x=>new{x.TenantId,x.PayrollRunId,x.ProviderCode}).IsUnique();
        b.Entity<BankPaymentItem>().HasIndex(x=>new{x.TenantId,x.BatchId,x.EmployeeId}).IsUnique();
        b.Entity<FullAndFinalSettlement>().HasIndex(x=>new{x.TenantId,x.EmployeeId,x.LastWorkingDate}).IsUnique();

        Money(b); Relationships(b); Lengths(b);
    }

    private static void Table<T>(ModelBuilder b,string table) where T:NextZen.Shared.AuditableEntity
    { b.Entity<T>().ToTable(table); b.Entity<T>().Property(x=>x.ConcurrencyToken).IsConcurrencyToken(); b.Entity<T>().HasOne<Tenant>().WithMany().HasForeignKey("TenantId").OnDelete(DeleteBehavior.Restrict); }

    private static void Money(ModelBuilder b)
    {
        foreach(var entity in b.Model.GetEntityTypes().Where(x=>x.ClrType.Namespace==typeof(PayrollRun).Namespace))
        foreach(var property in entity.GetProperties().Where(x=>x.ClrType==typeof(decimal)||x.ClrType==typeof(decimal?)))
        {
            property.SetPrecision(18);
            property.SetScale(2);
        }
    }

    private static void Relationships(ModelBuilder b)
    {
        b.Entity<SalaryComponent>().HasOne<SalaryComponent>().WithMany().HasForeignKey(x=>x.PercentageBaseComponentId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<PayrollPeriod>().HasOne<PayrollCalendar>().WithMany().HasForeignKey(x=>x.CalendarId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<PayGroup>().HasOne<PayrollCalendar>().WithMany().HasForeignKey(x=>x.CalendarId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<SalaryTemplateComponent>().HasOne<SalaryTemplate>().WithMany(x=>x.Components).HasForeignKey(x=>x.TemplateId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<SalaryTemplateComponent>().HasOne<SalaryComponent>().WithMany().HasForeignKey(x=>x.ComponentId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<EmployeeSalaryStructure>().HasOne<Employee>().WithMany().HasForeignKey(x=>x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<EmployeeSalaryStructure>().HasOne<SalaryTemplate>().WithMany().HasForeignKey(x=>x.TemplateId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<EmployeeSalaryComponent>().HasOne<EmployeeSalaryStructure>().WithMany(x=>x.Components).HasForeignKey(x=>x.StructureId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<EmployeeSalaryComponent>().HasOne<SalaryComponent>().WithMany().HasForeignKey(x=>x.ComponentId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<SalaryRevision>().HasOne<Employee>().WithMany().HasForeignKey(x=>x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<SalaryRevision>().HasOne<EmployeeSalaryStructure>().WithMany().HasForeignKey(x=>x.PreviousStructureId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<SalaryRevision>().HasOne<EmployeeSalaryStructure>().WithMany().HasForeignKey(x=>x.NewStructureId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<PayrollRun>().HasOne<PayrollPeriod>().WithMany().HasForeignKey(x=>x.PeriodId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<PayrollInput>().HasOne<PayrollRun>().WithMany().HasForeignKey(x=>x.RunId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<PayrollInput>().HasOne<Employee>().WithMany().HasForeignKey(x=>x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<EmployeePayrollResult>().HasOne<PayrollRun>().WithMany().HasForeignKey(x=>x.RunId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<EmployeePayrollResult>().HasOne<Employee>().WithMany().HasForeignKey(x=>x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<EmployeePayrollResult>().HasOne<EmployeeSalaryStructure>().WithMany().HasForeignKey(x=>x.SalaryStructureId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<EmployeePayrollResult>().HasMany(x=>x.Components).WithOne().HasForeignKey(x=>x.ResultId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<PayslipDocument>().HasOne<EmployeePayrollResult>().WithMany().HasForeignKey(x=>x.ResultId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<EmployeeLoan>().HasOne<LoanType>().WithMany().HasForeignKey(x=>x.LoanTypeId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<EmployeeLoan>().HasOne<Employee>().WithMany().HasForeignKey(x=>x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<LoanInstallment>().HasOne<EmployeeLoan>().WithMany().HasForeignKey(x=>x.LoanId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<LoanLedger>().HasOne<EmployeeLoan>().WithMany().HasForeignKey(x=>x.LoanId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<ReimbursementClaim>().HasOne<ReimbursementType>().WithMany().HasForeignKey(x=>x.TypeId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<ReimbursementClaim>().HasOne<Employee>().WithMany().HasForeignKey(x=>x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<VariablePay>().HasOne<Employee>().WithMany().HasForeignKey(x=>x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<TaxDeclaration>().HasOne<Employee>().WithMany().HasForeignKey(x=>x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<TaxProjection>().HasOne<Employee>().WithMany().HasForeignKey(x=>x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<BankPaymentBatch>().HasMany(x=>x.Items).WithOne().HasForeignKey(x=>x.BatchId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<BankPaymentBatch>().HasOne<PayrollRun>().WithMany().HasForeignKey(x=>x.PayrollRunId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<BankPaymentItem>().HasOne<Employee>().WithMany().HasForeignKey(x=>x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<BankPaymentItem>().HasOne<EmployeePayrollResult>().WithMany().HasForeignKey(x=>x.PayrollResultId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<FullAndFinalSettlement>().HasOne<Employee>().WithMany().HasForeignKey(x=>x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
    }

    private static void Lengths(ModelBuilder b)
    {
        foreach(var entity in b.Model.GetEntityTypes().Where(x=>x.ClrType.Namespace==typeof(PayrollRun).Namespace))
        foreach(var property in entity.GetProperties().Where(x=>x.ClrType==typeof(string)&&x.GetMaxLength()==null)) property.SetMaxLength(property.Name.EndsWith("Json")||property.Name.Contains("Snapshot")?16000:property.Name.Contains("Description")||property.Name.Contains("Reason")||property.Name.Contains("Notes")?1000:255);
    }
}
