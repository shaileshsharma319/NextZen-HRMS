using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NextZen.Api.Authentication;
using NextZen.Api.Controllers;
using NextZen.Infrastructure.Persistence;
using NextZen.Modules.Employees;
using NextZen.Modules.Identity;
using NextZen.Modules.Organization;
using Xunit;

namespace NextZen.IntegrationTests;

public sealed class EmployeeFlowTests(NextZenApiFactory factory):IClassFixture<NextZenApiFactory>
{
    [Fact]
    public async Task Hr_admin_can_create_list_update_and_soft_delete_employee()
    {
        var setup=await SetupAsync();using var client=factory.CreateClient();
        var register=await client.PostAsJsonAsync("/api/auth/register",new RegisterRequest(setup.Slug,"Harper","Admin",setup.Email,"StrongPassword1!",setup.CompanyCode));
        Assert.Equal(HttpStatusCode.Created,register.StatusCode);await PromoteAsync(setup.Email,setup.TenantId);
        var login=await client.PostAsJsonAsync("/api/auth/login",new LoginRequest(setup.Slug,setup.Email,"StrongPassword1!"));var tokens=await login.Content.ReadFromJsonAsync<AuthResponse>();Assert.NotNull(tokens);client.DefaultRequestHeaders.Authorization=new AuthenticationHeaderValue("Bearer",tokens.AccessToken);
        var request=new EmployeeRequest(setup.CompanyId,setup.BranchId,null,null,null,null,null,null,null,"Grace","Hopper","grace@example.test",null,null,null,null,new DateOnly(2026,7,14),null,null,null,null,null);
        var created=await client.PostAsJsonAsync("/api/employees",request);Assert.Equal(HttpStatusCode.Created,created.StatusCode);var employee=await created.Content.ReadFromJsonAsync<EmployeeResponse>();Assert.NotNull(employee);Assert.StartsWith("NZ/HO/",employee.EmployeeNumber);
        var list=await client.GetAsync("/api/employees?search=Grace");Assert.Equal(HttpStatusCode.OK,list.StatusCode);
        var updated=request with{FirstName="Amazing",ConcurrencyToken=employee.ConcurrencyToken};var update=await client.PutAsJsonAsync($"/api/employees/{employee.Id}",updated);Assert.Equal(HttpStatusCode.OK,update.StatusCode);var current=await update.Content.ReadFromJsonAsync<EmployeeResponse>();Assert.NotNull(current);
        var deleted=await client.DeleteAsync($"/api/employees/{employee.Id}");Assert.Equal(HttpStatusCode.NoContent,deleted.StatusCode);Assert.Equal(HttpStatusCode.NotFound,(await client.GetAsync($"/api/employees/{employee.Id}")).StatusCode);
    }

    private async Task<(Guid TenantId,Guid CompanyId,Guid BranchId,string Slug,string CompanyCode,string Email)> SetupAsync(){await using var scope=factory.Services.CreateAsyncScope();var db=scope.ServiceProvider.GetRequiredService<AppDbContext>();var suffix=Guid.NewGuid().ToString("N");var tenant=new Tenant{Name="Test",Slug="t"+suffix};var company=new Company{TenantId=tenant.Id,Name="Test",Code="C"+suffix[..8]};var branch=new Branch{TenantId=tenant.Id,CompanyId=company.Id,Name="Head Office",Code="HO"};db.AddRange(tenant,company,branch);db.EmployeeNumberSequences.Add(new EmployeeNumberSequence{TenantId=tenant.Id,CompanyId=company.Id,BranchId=branch.Id,CompanyPrefix="NZ",BranchPrefix="HO",CurrentValue=0,StartingNumber=1});await db.SaveChangesAsync();return(tenant.Id,company.Id,branch.Id,tenant.Slug,company.Code,$"hr-{suffix}@example.test");}
    private async Task PromoteAsync(string email,Guid tenantId){await using var scope=factory.Services.CreateAsyncScope();var db=scope.ServiceProvider.GetRequiredService<AppDbContext>();var user=await db.Users.IgnoreQueryFilters().SingleAsync(x=>x.Email==email);var employeeRole=await db.Roles.SingleAsync(x=>x.Name==SystemRoles.Employee);var hrRole=await db.Roles.SingleAsync(x=>x.Name==SystemRoles.HrAdmin);var link=await db.UserRoles.IgnoreQueryFilters().SingleAsync(x=>x.UserId==user.Id&&x.RoleId==employeeRole.Id);db.UserRoles.Remove(link);db.UserRoles.Add(new ApplicationUserRole{TenantId=tenantId,UserId=user.Id,RoleId=hrRole.Id});await db.SaveChangesAsync();}
}
