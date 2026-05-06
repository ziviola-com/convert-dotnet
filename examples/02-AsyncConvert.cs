// Example 02 — Async Convert
using Ziviola.Convert;
using Ziviola.Convert.Core.Exceptions;

using var ziviola = new ZiviolaConvert();

var job = await ziviola.CreateJobAsync();
job.AttachFile("doc1.docx").AttachFile("doc2.pptx");
var handle = await job.StartAsync();
Console.WriteLine($"Job started: {handle.JobId}");

try
{
    var status = await handle.WaitAsync(
        timeoutMs: 120_000,
        onProgress: s => Console.WriteLine($"Status: {s?["status"]}"));

    var results = await handle.ResultsAsync();
    foreach (var file in results?["files"]?.AsArray() ?? new())
        Console.WriteLine($"Output: {file?["filename"]} → {file?["downloadUrl"]}");
}
catch (JobFailedException ex)
{
    Console.Error.WriteLine($"Job failed: {ex.ErrorMessage}");
}
catch (ZiviolaTimeoutException)
{
    Console.Error.WriteLine("Timed out");
}
