using NextZen.Infrastructure.Enterprise;using NextZen.Modules.Enterprise;
namespace NextZen.UnitTests;
public sealed class EnterpriseOperationsTests
{
 [Fact]public void Stock_cannot_become_negative(){var s=new StockCalculator();Assert.Throws<InvalidOperationException>(()=>s.Validate(2,-3));Assert.Equal(7,s.Available(10,3));}
 [Fact]public void Booking_rejects_overlap_and_invalid_period(){var b=new BookingRules();Assert.Throws<InvalidOperationException>(()=>b.Validate(DateTimeOffset.UtcNow,DateTimeOffset.UtcNow.AddHours(1),true));Assert.Throws<InvalidOperationException>(()=>b.Validate(DateTimeOffset.UtcNow,DateTimeOffset.UtcNow,false));}
 [Fact]public void Csv_export_escapes_formula_and_delimiters_as_quoted_data(){var bytes=new ReportExportService().Csv([new Dictionary<string,object?>{{"Name","a,b"},{"Value","=1+1"}}]);var text=System.Text.Encoding.UTF8.GetString(bytes);Assert.Contains("\"a,b\"",text);Assert.Contains("\"'=1+1\"",text);}
 [Fact]public void Protected_enterprise_fields_exist(){Assert.NotNull(typeof(EnterpriseAsset).GetProperty("SerialNumberProtected"));Assert.NotNull(typeof(ApiClient).GetProperty("SecretHash"));Assert.NotNull(typeof(WebhookSubscription).GetProperty("SecretProtected"));Assert.NotNull(typeof(BackupJob).GetProperty("StorageReferenceProtected"));}
 [Fact]public void All_enterprise_entities_are_tenant_owned(){var types=typeof(EnterpriseAsset).Assembly.GetTypes().Where(x=>x.IsClass&&!x.IsAbstract&&x.Namespace==typeof(EnterpriseAsset).Namespace);Assert.All(types,x=>Assert.NotNull(x.GetProperty("TenantId")));}
}
