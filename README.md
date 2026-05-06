# Ziviola.Convert (.NET)

Official .NET SDK for the [Ziviola](https://ziviola.com) Convert API — convert documents to PDF.

## Requirements

- .NET 8+

## Installation

```bash
dotnet add package Ziviola.Convert
```

## Quick Start

```csharp
using Ziviola.Convert;

using var ziviola = new ZiviolaConvert(); // reads ZIVIOLA_CONVERT_API_KEY

var result = await ziviola.ConvertAsync("document.docx");
await result.SaveToFileAsync("output.pdf");
```

## Async Jobs

```csharp
var job = await ziviola.CreateJobAsync();
job.AttachFile("doc1.docx").AttachFile("doc2.pptx");
var handle = await job.StartAsync();
var status = await handle.WaitAsync();
```

## Webhook Verification

```csharp
using Ziviola.Convert.Core;

bool valid = WebhookVerifier.VerifyWebhookSignature(payload, signature, secret);
```

## Environment Variables

| Variable | Description |
|---|---|
| `ZIVIOLA_CONVERT_API_KEY` | Your Ziviola API key |

## License

MIT
