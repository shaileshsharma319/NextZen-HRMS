using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.DataProtection;
using NextZen.Modules.Enterprise;
namespace NextZen.Infrastructure.Enterprise;
public interface IEnterpriseProtector{string Protect(string value);string Unprotect(string value);}
public sealed class EnterpriseProtector(IDataProtectionProvider provider):IEnterpriseProtector{private readonly IDataProtector p=provider.CreateProtector("NextZen.Enterprise.Protected.v1");public string Protect(string value)=>p.Protect(value);public string Unprotect(string value)=>p.Unprotect(value);}
public interface IStockCalculator{decimal Available(decimal onHand,decimal reserved);void Validate(decimal onHand,decimal delta);}
public sealed class StockCalculator:IStockCalculator{public decimal Available(decimal onHand,decimal reserved)=>Math.Max(0,onHand-reserved);public void Validate(decimal onHand,decimal delta){if(onHand+delta<0)throw new InvalidOperationException("Stock cannot become negative.");}}
public interface IBookingRules{void Validate(DateTimeOffset startUtc,DateTimeOffset endUtc,bool overlaps);}
public sealed class BookingRules:IBookingRules{public void Validate(DateTimeOffset startUtc,DateTimeOffset endUtc,bool overlaps){if(startUtc>=endUtc)throw new InvalidOperationException("Booking period is invalid.");if(overlaps)throw new InvalidOperationException("The resource is already booked for this period.");}}
public interface IReportExportService{byte[] Csv(IEnumerable<IReadOnlyDictionary<string,object?>> rows);}
public sealed class ReportExportService:IReportExportService{public byte[] Csv(IEnumerable<IReadOnlyDictionary<string,object?>> rows){var data=rows.ToArray();if(data.Length==0)return [];var keys=data[0].Keys.ToArray();var lines=new List<string>{string.Join(',',keys.Select(Escape))};lines.AddRange(data.Select(r=>string.Join(',',keys.Select(k=>Escape(r.GetValueOrDefault(k)?.ToString()??"")))));return Encoding.UTF8.GetBytes(string.Join(Environment.NewLine,lines));}private static string Escape(string value){var safe=value.Length>0&&value[0] is '=' or '+' or '-' or '@'?"'"+value:value;return $"\"{safe.Replace("\"","\"\"")}\"";}}
public interface IWebhookSignatureService{string Sign(string secret,string payload);}
public sealed class WebhookSignatureService:IWebhookSignatureService{public string Sign(string secret,string payload)=>Convert.ToHexString(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret),Encoding.UTF8.GetBytes(payload)));}
public interface IPluginContract{string Key{get;}Version Version{get;}void Configure(IServiceProvider services);}
