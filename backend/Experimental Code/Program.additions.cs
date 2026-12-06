// ---- add to Program.cs ----
// dotnet add package Microsoft.EntityFrameworkCore.SqlServer          (10.x)
// dotnet add package Microsoft.Extensions.AI
// dotnet add package Microsoft.Extensions.AI.OpenAI
// dotnet add package UglyToad.PdfPig
// dotnet add package DocumentFormat.OpenXml

using Microsoft.Extensions.AI;
using OpenAI;

builder.Services.AddSingleton<IEmbeddingGenerator<string, Embedding<float>>>(_ =>
    new OpenAIClient(builder.Configuration["OpenAI:ApiKey"])
        .GetEmbeddingClient("text-embedding-3-small")
        .AsIEmbeddingGenerator());

builder.Services.AddScoped<IngestionService>();

builder.Services.AddHttpClient<QaService>(c =>
{
    c.BaseAddress = new Uri("https://api.deepseek.com/");
    c.DefaultRequestHeaders.Authorization =
        new("Bearer", builder.Configuration["DeepSeek:ApiKey"]);
    c.Timeout = TimeSpan.FromSeconds(90);
});

// ---- in your existing upload endpoint, after saving the file/record ----
// await using var stream = file.OpenReadStream();
// await ingestion.IngestAsync(doc.Id, stream, Path.GetExtension(file.FileName), ct);
//
// ---- appsettings / user-secrets ----
// "OpenAI":   { "ApiKey": "..." },
// "DeepSeek": { "ApiKey": "...", "Model": "deepseek-flash" }
