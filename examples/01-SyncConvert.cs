// Example 01 — Sync Convert
using Ziviola.Convert;
using Ziviola.Convert.Core.Exceptions;

using var ziviola = new ZiviolaConvert(); // reads ZIVIOLA_CONVERT_API_KEY

try
{
    var result = await ziviola.ConvertAsync("document.docx");
    await result.SaveToFileAsync("output.pdf");
    Console.WriteLine($"Saved: {result.Filename} ({result.ContentLength} bytes)");
}
catch (AuthenticationException ex)
{
    Console.Error.WriteLine($"Auth error: {ex.Message}");
}
catch (ValidationException ex)
{
    Console.Error.WriteLine($"Validation error: {ex.Message}");
}
catch (ZiviolaException ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
}
