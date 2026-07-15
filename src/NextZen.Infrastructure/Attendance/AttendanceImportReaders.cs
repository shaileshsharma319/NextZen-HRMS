using System.IO.Compression;
using System.Xml.Linq;

namespace NextZen.Infrastructure.Attendance;

public sealed record ImportedPunch(int RowNumber,string EmployeeNumber,DateTimeOffset PunchedAtUtc,string Direction,string? DeviceIdentifier,string RawData);
public interface IAttendanceImportReader { string Format { get; } Task<IReadOnlyList<ImportedPunch>> ReadAsync(Stream stream,CancellationToken ct); }
public interface IBiometricPunchProvider { string Vendor { get; } Task<IReadOnlyList<ImportedPunch>> PullAsync(DateTimeOffset fromUtc,DateTimeOffset toUtc,CancellationToken ct); }

public sealed class CsvAttendanceImportReader:IAttendanceImportReader
{
    public string Format=>"CSV";
    public async Task<IReadOnlyList<ImportedPunch>> ReadAsync(Stream stream,CancellationToken ct){using var reader=new StreamReader(stream,leaveOpen:true);var result=new List<ImportedPunch>();var row=0;while(await reader.ReadLineAsync(ct) is { } line){row++;if(row==1&&line.Contains("employee",StringComparison.OrdinalIgnoreCase))continue;var values=Parse(line);if(values.Count<2||!DateTimeOffset.TryParse(values[1],System.Globalization.CultureInfo.InvariantCulture,System.Globalization.DateTimeStyles.AssumeUniversal|System.Globalization.DateTimeStyles.AdjustToUniversal,out var timestamp))throw new InvalidDataException($"Invalid attendance data at row {row}.");result.Add(new(row,values[0].Trim(),timestamp,values.Count>2?values[2].Trim():"Auto",values.Count>3?values[3].Trim():null,line));}return result;}
    private static List<string> Parse(string line){var values=new List<string>();var current=new System.Text.StringBuilder();var quoted=false;for(var i=0;i<line.Length;i++){var c=line[i];if(c=='"'&&quoted&&i+1<line.Length&&line[i+1]=='"'){current.Append('"');i++;}else if(c=='"')quoted=!quoted;else if(c==','&&!quoted){values.Add(current.ToString());current.Clear();}else current.Append(c);}values.Add(current.ToString());return values;}
}

public sealed class ExcelAttendanceImportReader:IAttendanceImportReader
{
    public string Format=>"XLSX";
    public Task<IReadOnlyList<ImportedPunch>> ReadAsync(Stream stream,CancellationToken ct){using var zip=new ZipArchive(stream,ZipArchiveMode.Read,true);var shared=ReadShared(zip);var sheet=zip.GetEntry("xl/worksheets/sheet1.xml")??throw new InvalidDataException("The workbook has no first worksheet.");using var input=sheet.Open();var doc=XDocument.Load(input);XNamespace ns="http://schemas.openxmlformats.org/spreadsheetml/2006/main";var rows=doc.Descendants(ns+"row").Skip(1);var result=new List<ImportedPunch>();foreach(var row in rows){ct.ThrowIfCancellationRequested();var cells=row.Elements(ns+"c").Select(c=>Value(c,ns,shared)).ToArray();var number=(int?)row.Attribute("r")??0;if(cells.Length<2||!TryTimestamp(cells[1],out var timestamp))throw new InvalidDataException($"Invalid spreadsheet data at row {number}.");result.Add(new(number,cells[0],timestamp.ToUniversalTime(),cells.Length>2?cells[2]:"Auto",cells.Length>3?cells[3]:null,string.Join('|',cells)));}return Task.FromResult<IReadOnlyList<ImportedPunch>>(result);}
    private static string[] ReadShared(ZipArchive zip){var entry=zip.GetEntry("xl/sharedStrings.xml");if(entry is null)return[];using var input=entry.Open();var doc=XDocument.Load(input);XNamespace ns="http://schemas.openxmlformats.org/spreadsheetml/2006/main";return doc.Descendants(ns+"si").Select(x=>string.Concat(x.Descendants(ns+"t").Select(t=>t.Value))).ToArray();}
    private static string Value(XElement cell,XNamespace ns,string[] shared){var value=cell.Element(ns+"v")?.Value??"";return cell.Attribute("t")?.Value=="s"&&int.TryParse(value,out var index)&&index<shared.Length?shared[index]:value;}
    private static bool TryTimestamp(string value,out DateTimeOffset timestamp){if(DateTimeOffset.TryParse(value,System.Globalization.CultureInfo.InvariantCulture,System.Globalization.DateTimeStyles.AssumeUniversal|System.Globalization.DateTimeStyles.AdjustToUniversal,out timestamp))return true;if(double.TryParse(value,System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out var serial)){timestamp=new DateTimeOffset(DateTime.SpecifyKind(DateTime.FromOADate(serial),DateTimeKind.Utc));return true;}timestamp=default;return false;}
}
