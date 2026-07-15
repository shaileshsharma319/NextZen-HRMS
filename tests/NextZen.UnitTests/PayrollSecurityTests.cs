using NextZen.Modules.Identity;
using NextZen.Modules.Payroll;
using Xunit;
namespace NextZen.UnitTests;
public sealed class PayrollSecurityTests
{
 [Fact]public void Payroll_permissions_are_distinct_from_general_employee_access(){Assert.DoesNotContain(SystemPermissions.CompensationSensitiveRead,new[]{SystemPermissions.EmployeesRead,SystemPermissions.CompensationRead});Assert.Contains(SystemPermissions.BankPaymentsApprove,SystemPermissions.All);Assert.Contains(SystemPermissions.PayrollReopen,SystemPermissions.All);}
 [Fact]public void Monetary_properties_use_decimal_types(){var types=new[]{typeof(SalaryComponent),typeof(EmployeeSalaryStructure),typeof(EmployeePayrollResult),typeof(EmployeeLoan),typeof(TaxProjection),typeof(FullAndFinalSettlement)};foreach(var property in types.SelectMany(x=>x.GetProperties()).Where(x=>x.Name.Contains("Amount")||x.Name.Contains("Salary")||x.Name.Contains("Pay")||x.Name.Contains("Tax")||x.Name.Contains("Ctc")||x.Name.Contains("Contribution")||x.Name.Contains("Deduction")||x.Name.Contains("Income")||x.Name.Contains("Balance")))Assert.True(property.PropertyType==typeof(decimal)||property.PropertyType==typeof(decimal?)||property.PropertyType==typeof(string)||property.PropertyType==typeof(Guid)||property.PropertyType==typeof(Guid?)||property.PropertyType==typeof(DateTimeOffset?)||property.PropertyType==typeof(ICollection<PayrollComponentSnapshot>),$"{property.DeclaringType?.Name}.{property.Name} is not decimal-backed.");}
 [Fact]public void Calculation_snapshots_carry_hash_and_formula_values(){var result=new EmployeePayrollResult{CalculationHash="ABC"};var line=new PayrollComponentSnapshot{FormulaSnapshot="BASIC*0.12m",CalculatedAmount=1200m};result.Components.Add(line);Assert.Equal("ABC",result.CalculationHash);Assert.Equal(1200m,result.Components.Single().CalculatedAmount);}
}
