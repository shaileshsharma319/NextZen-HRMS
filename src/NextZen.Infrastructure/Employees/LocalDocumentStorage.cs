namespace NextZen.Infrastructure.Employees;

using Microsoft.Extensions.Configuration;

public sealed record StoredFile(string StorageName, string ContentType, long Size);
public interface IDocumentStorage
{
    Task<StoredFile> SaveAsync(Stream content, string originalName, string contentType, CancellationToken cancellationToken);
    Task<Stream> OpenReadAsync(string storageName, CancellationToken cancellationToken);
    Task DeleteAsync(string storageName, CancellationToken cancellationToken);
}

public sealed class LocalDocumentStorage(IConfiguration configuration) : IDocumentStorage
{
    private static readonly Dictionary<string, string[]> Allowed = new(StringComparer.OrdinalIgnoreCase)
    {
        [".pdf"] = ["application/pdf"], [".jpg"] = ["image/jpeg"],
        [".jpeg"] = ["image/jpeg"], [".png"] = ["image/png"],
        [".docx"] = ["application/vnd.openxmlformats-officedocument.wordprocessingml.document"],
        [".pptx"] = ["application/vnd.openxmlformats-officedocument.presentationml.presentation"],
        [".mp4"] = ["video/mp4"]
    };
    private readonly string _root = Path.GetFullPath(
        configuration["Documents:RootPath"] ?? "storage/documents");
    private readonly long _maximumBytes = configuration.GetValue("Documents:MaximumBytes", 10_485_760L);

    public async Task<StoredFile> SaveAsync(Stream content, string originalName, string contentType, CancellationToken cancellationToken)
    {
        var extension = Path.GetExtension(Path.GetFileName(originalName));
        if (!Allowed.TryGetValue(extension, out var mimeTypes) || !mimeTypes.Contains(contentType))
            throw new InvalidOperationException("The document type is not allowed.");
        if (!content.CanSeek) throw new InvalidOperationException("The document stream must be seekable.");
        if (content.Length is 0 || content.Length > _maximumBytes)
            throw new InvalidOperationException($"Document size must be between 1 and {_maximumBytes} bytes.");
        var header = new byte[Math.Min(8, (int)content.Length)];
        await content.ReadExactlyAsync(header, cancellationToken);
        content.Position = 0;
        if (!HasExpectedSignature(extension, header))
            throw new InvalidOperationException("The document content does not match its file type.");
        Directory.CreateDirectory(_root);
        var storageName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var path = SafePath(storageName);
        await using var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, true);
        await content.CopyToAsync(output, cancellationToken);
        return new StoredFile(storageName, contentType, output.Length);
    }
    public Task<Stream> OpenReadAsync(string storageName, CancellationToken cancellationToken) =>
        Task.FromResult<Stream>(new FileStream(SafePath(storageName), FileMode.Open, FileAccess.Read, FileShare.Read, 81920, true));
    public Task DeleteAsync(string storageName, CancellationToken cancellationToken) { File.Delete(SafePath(storageName)); return Task.CompletedTask; }
    private string SafePath(string name)
    {
        if (name != Path.GetFileName(name)) throw new InvalidOperationException("Invalid storage name.");
        var path = Path.GetFullPath(Path.Combine(_root, name));
        if (!path.StartsWith(_root + Path.DirectorySeparatorChar, StringComparison.Ordinal))
            throw new InvalidOperationException("Invalid storage path.");
        return path;
    }

    private static bool HasExpectedSignature(string extension, ReadOnlySpan<byte> header) =>
        extension.ToLowerInvariant() switch
        {
            ".pdf" => header.StartsWith("%PDF"u8),
            ".png" => header.StartsWith([0x89, 0x50, 0x4E, 0x47]),
            ".jpg" or ".jpeg" => header.StartsWith([0xFF, 0xD8, 0xFF]),
            ".docx" or ".pptx" => header.StartsWith([0x50, 0x4B, 0x03, 0x04]),
            ".mp4" => header.Length >= 8 && header[4..8].SequenceEqual("ftyp"u8),
            _ => false
        };
}
