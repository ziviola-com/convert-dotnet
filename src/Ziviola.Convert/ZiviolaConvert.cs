using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Ziviola.Convert.Core;

namespace Ziviola.Convert;

/// <summary>
/// Main entry point for the Ziviola Convert API.
/// </summary>
/// <example>
/// var ziviola = new ZiviolaConvert(); // reads ZIVIOLA_CONVERT_API_KEY
/// var result = await ziviola.ConvertAsync("document.docx");
/// await result.SaveToFileAsync("output.pdf");
/// </example>
public sealed class ZiviolaConvert : IDisposable
{
    private readonly ZiviolaTransport _transport;
    public WebhooksClient Webhooks { get; }

    public ZiviolaConvert(
        string? apiKey = null,
        string? accessToken = null,
        string baseUrl = "https://api.ziviola.com",
        TimeSpan? timeout = null,
        bool debug = false)
    {
        var auth = ZiviolaAuth.FromEnvironment("ZIVIOLA_CONVERT_API_KEY", apiKey, accessToken);
        _transport = new ZiviolaTransport(auth, baseUrl, timeout, "ziviola-convert-dotnet/0.1.0");
        Webhooks = new WebhooksClient(_transport, "convert");
    }

    /// <summary>Synchronously convert a document to PDF.</summary>
    public async Task<ConvertResult> ConvertAsync(
        string filePath,
        object? pdfOptions = null,
        CancellationToken ct = default)
    {
        var bytes = await File.ReadAllBytesAsync(filePath, ct);
        return await ConvertAsync(bytes, Path.GetFileName(filePath), pdfOptions, ct);
    }

    /// <summary>Synchronously convert bytes to PDF.</summary>
    public async Task<ConvertResult> ConvertAsync(
        byte[] fileBytes,
        string filename,
        object? pdfOptions = null,
        CancellationToken ct = default)
    {
        using var content = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent(fileBytes);
        fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");
        content.Add(fileContent, "file", filename);

        if (pdfOptions != null)
        {
            var optionsJson = System.Text.Json.JsonSerializer.Serialize(pdfOptions);
            var optionsContent = new StringContent(optionsJson, System.Text.Encoding.UTF8, "application/json");
            content.Add(optionsContent, "pdfOptions");
        }

        var response = await _transport.RequestRawAsync(HttpMethod.Post, "/api/v1/convert/pdf", content, ct);
        return await ConvertResult.FromResponseAsync(response, ct);
    }

    /// <summary>Create a new async conversion job.</summary>
    public async Task<ConvertJob> CreateJobAsync(object? options = null, CancellationToken ct = default)
    {
        var resp = await _transport.RequestAsync(HttpMethod.Post, "/api/v1/convert/jobs",
            options != null ? JsonContent.Create(options) : null, ct);
        var jobId = resp?["id"]?.GetValue<string>() ?? resp?["jobId"]?.GetValue<string>() ?? "";
        return new ConvertJob(_transport, jobId);
    }

    /// <summary>Get a handle to an existing job.</summary>
    public ConvertJobHandle Job(string jobId) => new(_transport, jobId);

    /// <summary>Get current API usage.</summary>
    public Task<UsageSummary> UsageAsync(CancellationToken ct = default) =>
        UsageNormalizer.FetchUsageAsync(_transport, ct);

    public void Dispose() => _transport.Dispose();
}
