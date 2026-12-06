using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlTypes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;

namespace AskMyDocs.Rag;

public record Citation(int Number, int DocumentId, int? Page, string Snippet);
public record AnswerResult(string Answer, List<Citation> Citations);

public class QaService(
    AppDbContext db,
    IEmbeddingGenerator<string, Embedding<float>> embedder,
    HttpClient http,
    IConfiguration cfg)
{
    const string SystemPrompt =
        "You answer questions using ONLY the numbered sources provided. " +
        "After each claim, cite the source number like [1]. " +
        "If the sources do not contain the answer, reply exactly: I couldn't find this in your documents.";

    public async Task<AnswerResult> AskAsync(string question, List<int> documentIds, int topK = 6, CancellationToken ct = default)
    {
        // 1. embed the question
        var qv = new SqlVector<float>(await embedder.GenerateVectorAsync(question, cancellationToken: ct));

        // 2. exact cosine search, limited to the allowed documents
        var top = await db.Set<DocumentChunk>()
            .Where(c => documentIds.Contains(c.DocumentId))
            .OrderBy(c => EF.Functions.VectorDistance("cosine", c.Embedding, qv))
            .Take(topK)
            .Select(c => new { c.DocumentId, c.PageNumber, c.Text })
            .ToListAsync(ct);

        if (top.Count == 0)
            return new AnswerResult("No documents to search.", new());

        // 3. build the grounded prompt
        var sb = new StringBuilder("Sources:\n");
        for (int i = 0; i < top.Count; i++)
        {
            var page = top[i].PageNumber is int p ? $", page {p}" : "";
            sb.AppendLine($"[{i + 1}] (document {top[i].DocumentId}{page})\n{top[i].Text}\n");
        }
        sb.AppendLine($"Question: {question}");

        // 4. call DeepSeek (OpenAI-compatible endpoint)
        var body = new
        {
            model = cfg["DeepSeek:Model"] ?? "deepseek-flash",
            messages = new object[]
            {
                new { role = "system", content = SystemPrompt },
                new { role = "user", content = sb.ToString() }
            },
            stream = false
        };
        using var resp = await http.PostAsJsonAsync("chat/completions", body, ct);
        resp.EnsureSuccessStatusCode();
        using var json = await JsonDocument.ParseAsync(await resp.Content.ReadAsStreamAsync(ct), cancellationToken: ct);
        var answer = json.RootElement.GetProperty("choices")[0]
                         .GetProperty("message").GetProperty("content").GetString() ?? "";

        // 5. keep only citations the model actually used, and only valid ones
        var used = Regex.Matches(answer, @"\[(\d+)\]")
            .Select(m => int.Parse(m.Groups[1].Value))
            .Where(n => n >= 1 && n <= top.Count)
            .Distinct().OrderBy(n => n);

        var citations = used.Select(n => new Citation(
            n, top[n - 1].DocumentId, top[n - 1].PageNumber,
            top[n - 1].Text.Length > 200 ? top[n - 1].Text[..200] + "…" : top[n - 1].Text)).ToList();

        return new AnswerResult(answer, citations);
    }
}
