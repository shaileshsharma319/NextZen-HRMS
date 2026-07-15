using NextZen.Infrastructure.Employees;
using Xunit;

namespace NextZen.UnitTests;

public sealed class EmployeeInfrastructureTests
{
    [Fact]
    public void Employee_number_uses_branch_calendar_year_and_padding()
    {
        var value=EmployeeNumberFormatter.Format("nz","mum","Calendar",5,1,new DateTimeOffset(2026,7,14,0,0,0,TimeSpan.Zero));
        Assert.Equal("NZ/MUM/2026/00001",value);
    }

    [Fact]
    public async Task Document_storage_rejects_spoofed_pdf_content()
    {
        var root=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"));
        var configuration=new Microsoft.Extensions.Configuration.ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string,string?>{{"Documents:RootPath",root}}).Build();
        var storage=new LocalDocumentStorage(configuration);
        await Assert.ThrowsAsync<InvalidOperationException>(()=>storage.SaveAsync(new MemoryStream("not-a-pdf"u8.ToArray()),"resume.pdf","application/pdf",CancellationToken.None));
    }
}
