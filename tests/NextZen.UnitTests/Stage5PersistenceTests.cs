using Microsoft.EntityFrameworkCore;
using NextZen.Infrastructure.Attendance;
using NextZen.Infrastructure.Persistence;
using NextZen.Modules.Attendance;
using NextZen.Modules.Employees;
using NextZen.Modules.Organization;
using Xunit;

namespace NextZen.UnitTests;

public sealed class Stage5PersistenceTests
{
    [Fact]public async Task Tenant_filter_excludes_other_tenant_attendance()
    {
        var tenantA=Guid.NewGuid();var tenantB=Guid.NewGuid();await using var db=Create(tenantA);db.DailyAttendances.AddRange(new DailyAttendance{TenantId=tenantA,EmployeeId=Guid.NewGuid(),AttendanceDate=new(2026,7,15)},new DailyAttendance{TenantId=tenantB,EmployeeId=Guid.NewGuid(),AttendanceDate=new(2026,7,15)});await db.SaveChangesAsync();Assert.Single(await db.DailyAttendances.ToListAsync());
    }
    [Fact]public async Task Locked_period_rejects_recalculation()
    {
        var tenant=Guid.NewGuid();await using var db=Create(tenant);var company=new Company{TenantId=tenant,Name="C",Code="C"};var employee=new Employee{TenantId=tenant,CompanyId=company.Id,EmployeeNumber="1",FirstName="A",LastName="B",WorkEmail="a@b.test",JoiningDate=new(2026,1,1)};db.AddRange(company,employee,new AttendancePeriodLock{TenantId=tenant,CompanyId=company.Id,Year=2026,Month=7,IsLocked=true});await db.SaveChangesAsync();var service=new AttendanceProcessingService(db,new AttendanceCalculator());await Assert.ThrowsAsync<InvalidOperationException>(()=>service.ProcessAsync(employee.Id,new(2026,7,15),false,CancellationToken.None));
    }
    [Fact]public async Task Leave_service_rejects_negative_balance()
    {
        var tenant=Guid.NewGuid();await using var db=Create(tenant);var company=new Company{TenantId=tenant,Name="C",Code="C"};var employee=new Employee{TenantId=tenant,CompanyId=company.Id,EmployeeNumber="1",FirstName="A",LastName="B",WorkEmail="a@b.test",JoiningDate=new(2026,1,1)};var type=new LeaveType{TenantId=tenant,CompanyId=company.Id,Name="Configured",Code="CFG"};db.AddRange(company,employee,type,new LeavePolicy{TenantId=tenant,CompanyId=company.Id,LeaveTypeId=type.Id,Name="Policy",EffectiveFrom=new(2026,1,1),MaximumBalance=20,MinimumRequestDays=.5m,MaximumRequestDays=10,AllowNegativeBalance=false});await db.SaveChangesAsync();var service=new LeaveManagementService(db,new LeaveCalculator(),TimeProvider.System);await Assert.ThrowsAsync<InvalidOperationException>(()=>service.ApplyAsync(employee.Id,type.Id,new(2026,7,15),new(2026,7,15),false,null,"Test",null,CancellationToken.None));
    }
    [Fact]public async Task Leave_service_rejects_overlapping_request()
    {
        var tenant=Guid.NewGuid();await using var db=Create(tenant);var company=new Company{TenantId=tenant,Name="C",Code="C"};var employee=new Employee{TenantId=tenant,CompanyId=company.Id,EmployeeNumber="1",FirstName="A",LastName="B",WorkEmail="a@b.test",JoiningDate=new(2026,1,1)};var type=new LeaveType{TenantId=tenant,CompanyId=company.Id,Name="Configured",Code="CFG"};db.AddRange(company,employee,type,new LeavePolicy{TenantId=tenant,CompanyId=company.Id,LeaveTypeId=type.Id,Name="Policy",EffectiveFrom=new(2026,1,1),MaximumBalance=20,MinimumRequestDays=.5m,MaximumRequestDays=10},new LeaveBalance{TenantId=tenant,EmployeeId=employee.Id,LeaveTypeId=type.Id,Year=2026,Accrued=10},new LeaveRequest{TenantId=tenant,EmployeeId=employee.Id,LeaveTypeId=type.Id,FromDate=new(2026,7,15),ToDate=new(2026,7,16),RequestedDays=2});await db.SaveChangesAsync();var service=new LeaveManagementService(db,new LeaveCalculator(),TimeProvider.System);await Assert.ThrowsAsync<InvalidOperationException>(()=>service.ApplyAsync(employee.Id,type.Id,new(2026,7,16),new(2026,7,17),false,null,"Overlap",null,CancellationToken.None));
    }
    [Fact]public async Task Single_level_approval_completes_with_history()
    {
        var tenant=Guid.NewGuid();await using var db=Create(tenant);var employee=new Employee{TenantId=tenant,CompanyId=Guid.NewGuid(),EmployeeNumber="1",FirstName="A",LastName="B",WorkEmail="a@b.test",JoiningDate=new(2026,1,1)};var definition=new ApprovalDefinition{TenantId=tenant,Name="Leave",SubjectType="LeaveRequest",EffectiveFrom=new(2020,1,1)};definition.Steps.Add(new ApprovalDefinitionStep{TenantId=tenant,Sequence=1});db.AddRange(employee,definition);await db.SaveChangesAsync();var approver=Guid.NewGuid();var service=new ApprovalWorkflowService(db,TimeProvider.System);var instance=await service.SubmitAsync("LeaveRequest",Guid.NewGuid(),employee.Id,approver,CancellationToken.None);var completed=await service.ActAsync(instance.Id,approver,"Approved","OK",CancellationToken.None);Assert.Equal("Approved",completed.Status);Assert.Equal("Approved",completed.Actions.Single().Action);
    }
    private static AppDbContext Create(Guid tenant){var options=new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;return new AppDbContext(options,new Current(tenant));}
    private sealed class Current(Guid tenant):ICurrentUserContext{public Guid? UserId=>Guid.NewGuid();public Guid? TenantId=>tenant;public bool IsSuperAdmin=>false;}
}
