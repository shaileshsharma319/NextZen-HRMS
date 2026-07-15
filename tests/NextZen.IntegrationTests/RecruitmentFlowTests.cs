using System.Net;
using Microsoft.Extensions.DependencyInjection;
using NextZen.Infrastructure.Persistence;
using NextZen.Modules.Organization;
using NextZen.Modules.Recruitment;
using Xunit;
namespace NextZen.IntegrationTests;
public sealed class RecruitmentFlowTests(NextZenApiFactory factory):IClassFixture<NextZenApiFactory>
{
 [Fact]public async Task Public_careers_returns_only_published_external_jobs(){var suffix=Guid.NewGuid().ToString("N");await using(var scope=factory.Services.CreateAsyncScope()){var db=scope.ServiceProvider.GetRequiredService<AppDbContext>();var tenant=new Tenant{Name="Careers",Slug="careers-"+suffix};var company=new Company{TenantId=tenant.Id,Name="C",Code="C"+suffix[..6]};var requisition=new ManpowerRequisition{TenantId=tenant.Id,CompanyId=company.Id,DepartmentId=Guid.NewGuid(),DesignationId=Guid.NewGuid(),HiringManagerEmployeeId=Guid.NewGuid(),RequisitionNumber="R"+suffix,PositionTitle="Engineer",TargetJoiningDate=new(2026,8,1)};db.AddRange(tenant,company,requisition,new JobOpening{TenantId=tenant.Id,CompanyId=company.Id,RequisitionId=requisition.Id,DepartmentId=requisition.DepartmentId,DesignationId=requisition.DesignationId,HiringManagerEmployeeId=requisition.HiringManagerEmployeeId,JobNumber="J"+suffix,Title="Public Engineer",PublicSlug="public-"+suffix,Visibility="External",Status="Open",IsPublished=true,OpensOn=new(2026,1,1),VacancyCount=1},new JobOpening{TenantId=tenant.Id,CompanyId=company.Id,RequisitionId=requisition.Id,DepartmentId=requisition.DepartmentId,DesignationId=requisition.DesignationId,HiringManagerEmployeeId=requisition.HiringManagerEmployeeId,JobNumber="I"+suffix,Title="Internal Role",PublicSlug="internal-"+suffix,Visibility="Internal",Status="Open",IsPublished=true,OpensOn=new(2026,1,1),VacancyCount=1});await db.SaveChangesAsync();}using var client=factory.CreateClient();var response=await client.GetAsync($"/api/careers?tenantSlug=careers-{suffix}");Assert.Equal(HttpStatusCode.OK,response.StatusCode);var body=await response.Content.ReadAsStringAsync();Assert.Contains("Public Engineer",body);Assert.DoesNotContain("Internal Role",body);}
}
