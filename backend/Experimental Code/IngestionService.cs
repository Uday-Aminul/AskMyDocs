using Microsoft.Data.SqlTypes;
using Microsoft.Extensions.AI;

namespace AskMyDocs.Rag;

public class IngestionService(AppDbContext db, IEmbeddingGenerator<string, Embedding<float>> embedder)
{
    public async Task<int> IngestAsync(int documentId, Stream file, string extension, CancellationToken ct = default)
    {
        var pages = TextExtractor.Extract(file, extension);
        var chunks = Chunker.Chunk(pages).ToList();
        if (chunks.Count == 0)
            throw new InvalidOperationException("No extractable text (scanned PDF? OCR is out of scope).");

        var entities = new List<DocumentChunk>(chunks.Count);
        for (int i = 0; i < chunks.Count; i += 64)   // embed in batches
        {
            var batch = chunks.Skip(i).Take(64).ToList();
            var vectors = await embedder.GenerateAsync(batch.Select(c => c.Text).ToList(), cancellationToken: ct);
            for (int j = 0; j < batch.Count; j++)
            {
                entities.Add(new DocumentChunk
                {
                    DocumentId = documentId,
                    ChunkIndex = i + j,
                    PageNumber = batch[j].Page,
                    Text = batch[j].Text,
                    Embedding = new SqlVector<float>(vectors[j].Vector)
                });
            }
        }

        db.Set<DocumentChunk>().AddRange(entities);
        await db.SaveChangesAsync(ct);
        return entities.Count;
    }
}
