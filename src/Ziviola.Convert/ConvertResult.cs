namespace Ziviola.Convert;

/// <summary>Result of a synchronous conversion. Holds the PDF bytes.</summary>
public sealed class ConvertResult
{
    private readonly byte[] _bytes;

    internal ConvertResult(byte[] bytes, string filename, string contentType)
    {
        _bytes = bytes;
        Filename = filename;
        ContentType = contentType;
        ContentLength = bytes.Length;
    }

    public string Filename { get; }
    public string ContentType { get; }
    public long ContentLength { get; }

    public byte[] ToByteArray() => _bytes;
    public Stream ToStream() => new MemoryStream(_bytes, writable: false);

    public async Task SaveToFileAsync(string path, CancellationToken ct = default)
    {
        await File.WriteAllBytesAsync(path, _bytes, ct);
    }

    internal static async Task<ConvertResult> FromResponseAsync(HttpResponseMessage response, CancellationToken ct)
    {
        var bytes = await response.Content.ReadAsByteArrayAsync(ct);
        var contentType = response.Content.Headers.ContentType?.ToString() ?? "application/pdf";
        string filename = "output.pdf";
        if (response.Content.Headers.ContentDisposition?.FileNameStar is { } fn)
            filename = fn;
        else if (response.Content.Headers.ContentDisposition?.FileName is { } fn2)
            filename = fn2.Trim('"');
        return new ConvertResult(bytes, filename, contentType);
    }
}
