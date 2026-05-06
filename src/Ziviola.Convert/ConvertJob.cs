using System.Net.Http.Json;
using Ziviola.Convert.Core;

namespace Ziviola.Convert;

/// <summary>Builder for an async conversion job.</summary>
public sealed class ConvertJob
{
    private readonly ZiviolaTransport _transport;
    private readonly List<Func<Task>> _pending = new();

    public string JobId { get; }

    internal ConvertJob(ZiviolaTransport transport, string jobId)
    {
        _transport = transport;
        JobId = jobId;
    }

    public ConvertJob AttachFile(string filePath, string? filename = null, string? contentType = null)
    {
        _pending.Add(async () =>
        {
            var bytes = await File.ReadAllBytesAsync(filePath);
            var fn = filename ?? Path.GetFileName(filePath);
            var ct = contentType ?? MimeTypes.GetMimeType(filePath);
            await PresignedUpload.UploadAsync(
                _transport,
                $"/api/v1/convert/jobs/{JobId}/inputs",
                new { input = new { source = "upload", contentType = ct, filename = fn } },
                bytes, ct, "inputId");
        });
        return this;
    }

    public ConvertJob AttachUrl(string url, object? options = null)
    {
        _pending.Add(async () =>
        {
            await _transport.RequestAsync(HttpMethod.Post, $"/api/v1/convert/jobs/{JobId}/inputs",
                JsonContent.Create(new { input = new { source = "url", url, options } }));
        });
        return this;
    }

    public ConvertJob AttachInline(string content, object? options = null)
    {
        _pending.Add(async () =>
        {
            await _transport.RequestAsync(HttpMethod.Post, $"/api/v1/convert/jobs/{JobId}/inputs",
                JsonContent.Create(new { input = new { source = "inline", content, options } }));
        });
        return this;
    }

    public async Task<ConvertJobHandle> StartAsync(CancellationToken ct = default)
    {
        foreach (var fn in _pending)
            await fn();

        await _transport.RequestAsync(HttpMethod.Post, $"/api/v1/convert/jobs/{JobId}/start", null, ct);
        return new ConvertJobHandle(_transport, JobId);
    }

    private static class MimeTypes
    {
        public static string GetMimeType(string path) => Path.GetExtension(path).ToLowerInvariant() switch
        {
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            ".doc" => "application/msword",
            ".pptx" => "application/vnd.openxmlformats-officedocument.presentationml.presentation",
            ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            ".pdf" => "application/pdf",
            ".html" or ".htm" => "text/html",
            _ => "application/octet-stream",
        };
    }
}
