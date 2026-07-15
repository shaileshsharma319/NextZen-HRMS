using Microsoft.EntityFrameworkCore;
using NextZen.Infrastructure.Persistence;
using NextZen.Modules.Payroll;
namespace NextZen.Infrastructure.Payroll;
public interface IPayrollProcessingService{Task<PayrollRun> CalculateAsync(Guid runId,bool recalculate,CancellationToken ct);Task ValidateAsync(Guid runId,CancellationToken ct);Task TransitionAsync(Guid runId,string action,CancellationToken ct);}
public sealed class PayrollProcessingService(AppDbContext db,IPayrollCalculator calculator,TimeProvider clock):IPayrollProcessingService
{
 public async Task<PayrollRun> CalculateAsync(Guid runId,bool recalculate,CancellationToken ct)
 {
  var source=await db.PayrollRuns.SingleOrDefaultAsync(x=>x.Id==runId,ct)??throw new KeyNotFoundException("Payroll run not found.");
  if(source.Status is "Locked" or "Published")throw new InvalidOperationException("Locked or published payroll cannot be recalculated.");
  var run=source;
  if(await db.EmployeePayrollResults.AnyAsync(x=>x.RunId==runId,ct)){if(!recalculate)throw new InvalidOperationException("Payroll already has calculation results.");run=new PayrollRun{TenantId=source.TenantId,CompanyId=source.CompanyId,PeriodId=source.PeriodId,PayGroupId=source.PayGroupId,Version=source.Version+1,Status="Open"};db.PayrollRuns.Add(run);await db.SaveChangesAsync(ct);}
  var period=await db.PayrollPeriods.SingleAsync(x=>x.Id==run.PeriodId,ct);
  var employees=await db.Employees.Where(x=>x.CompanyId==run.CompanyId&&x.IsActive&&x.JoiningDate<=period.EndDate&&(x.LastWorkingDate==null||x.LastWorkingDate>=period.StartDate)).ToListAsync(ct);
  foreach(var employee in employees)
  {
   var structure=await db.EmployeeSalaryStructures.Include(x=>x.Components).Where(x=>x.EmployeeId==employee.Id&&x.Status=="Approved"&&x.EffectiveFrom<=period.EndDate&&(x.EffectiveTo==null||x.EffectiveTo>=period.StartDate)).OrderByDescending(x=>x.EffectiveFrom).FirstOrDefaultAsync(ct);
   if(structure is null){Append(run,"MissingSalaryStructure",employee.EmployeeNumber);continue;}
   var ids=structure.Components.Select(c=>c.ComponentId).ToList();var definitions=await db.SalaryComponents.Where(x=>ids.Contains(x.Id)).ToDictionaryAsync(x=>x.Id,ct);
   var attendance=await db.DailyAttendances.Where(x=>x.EmployeeId==employee.Id&&x.AttendanceDate>=period.StartDate&&x.AttendanceDate<=period.EndDate).ToListAsync(ct);
   var calendarDays=period.EndDate.DayNumber-period.StartDate.DayNumber+1;var payableDays=attendance.Sum(x=>x.Status switch{"Present" or "Holiday" or "WeeklyOff" or "PaidLeave" or "WorkFromHome" or "OnDuty"=>1m,"HalfDay"=>.5m,_=>0m});
   var inputs=await db.PayrollInputs.Where(x=>x.RunId==source.Id&&x.EmployeeId==employee.Id).ToListAsync(ct);var loanIds=db.EmployeeLoans.Where(x=>x.EmployeeId==employee.Id).Select(x=>x.Id);var installments=await db.LoanInstallments.Where(x=>loanIds.Contains(x.LoanId)&&x.Status=="Scheduled"&&x.DueDate>=period.StartDate&&x.DueDate<=period.EndDate).ToListAsync(ct);var claims=await db.ReimbursementClaims.Where(x=>x.EmployeeId==employee.Id&&x.Status=="Approved"&&(x.PayrollRunId==null||x.PayrollRunId==source.Id)).ToListAsync(ct);var variablePay=await db.VariablePay.Where(x=>x.EmployeeId==employee.Id&&x.Status=="Approved"&&x.EffectiveDate>=period.StartDate&&x.EffectiveDate<=period.EndDate).ToListAsync(ct);
   var calculation=calculator.Calculate(new(employee.Id,structure.Id,calendarDays,payableDays,structure.Components,definitions,inputs,installments,claims,variablePay));var result=new EmployeePayrollResult{TenantId=run.TenantId,RunId=run.Id,EmployeeId=employee.Id,SalaryStructureId=structure.Id,CalendarDays=calendarDays,PayableDays=payableDays,GrossEarnings=calculation.Gross,TotalDeductions=calculation.Deductions,EmployerContributions=calculation.EmployerContributions,Reimbursements=calculation.Reimbursements,NetPay=calculation.NetPay,CalculationHash=calculation.Hash};foreach(var c in calculation.Components)result.Components.Add(new PayrollComponentSnapshot{TenantId=run.TenantId,ComponentId=c.ComponentId,Code=c.Code,Name=c.Name,Category=c.Category,BaseAmount=c.BaseAmount,Rate=c.Rate,Quantity=c.Quantity,CalculatedAmount=c.Amount,FormulaSnapshot=c.Formula,Priority=c.Priority});db.EmployeePayrollResults.Add(result);
  }
  run.Status="Calculated";run.CalculatedAtUtc=clock.GetUtcNow();await db.SaveChangesAsync(ct);return run;
 }
 public async Task ValidateAsync(Guid runId,CancellationToken ct){var run=await db.PayrollRuns.SingleAsync(x=>x.Id==runId,ct);if(run.Status!="Calculated")throw new InvalidOperationException("Only calculated payroll can be validated.");if(await db.EmployeePayrollResults.AnyAsync(x=>x.RunId==runId&&x.NetPay<0,ct))throw new InvalidOperationException("Payroll contains negative net pay.");if(run.ExceptionsJson!="[]")throw new InvalidOperationException("Payroll contains unresolved exceptions.");run.Status="Validated";run.ValidatedAtUtc=clock.GetUtcNow();await db.SaveChangesAsync(ct);}
 public async Task TransitionAsync(Guid runId,string action,CancellationToken ct){var run=await db.PayrollRuns.SingleAsync(x=>x.Id==runId,ct);switch(action){case"Approved"when run.Status=="Validated":run.Status="Approved";run.ApprovedAtUtc=clock.GetUtcNow();break;case"Locked"when run.Status=="Approved":run.Status="Locked";run.LockedAtUtc=clock.GetUtcNow();break;case"Published"when run.Status=="Locked":run.Status="Published";run.PublishedAtUtc=clock.GetUtcNow();break;case"Reopened"when run.Status=="Locked":run.Status="Approved";run.LockedAtUtc=null;break;case"RolledBack"when run.Status is "Calculated" or "Validated":run.Status="Open";break;default:throw new InvalidOperationException("Invalid payroll workflow transition.");}await db.SaveChangesAsync(ct);}
 private static void Append(PayrollRun run,string code,string value){var list=System.Text.Json.JsonSerializer.Deserialize<List<string>>(run.ExceptionsJson)??[];list.Add($"{code}:{value}");run.ExceptionsJson=System.Text.Json.JsonSerializer.Serialize(list);}
}
