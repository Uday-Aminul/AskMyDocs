using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.Data.SqlTypes;

namespace AskMyDocs.Rag;

public class DocumentChunk
{
    public int Id { get; set; }
    public int DocumentId { get; set; }      // Id of your existing uploaded-file entity
    public int ChunkIndex { get; set; }
    public int? PageNumber { get; set; }     // null for DOCX (no fixed pages)
    public string Text { get; set; } = "";

    // Dimension must match the embedding model (text-embedding-3-small = 1536)
    [Column(TypeName = "vector(1536)")]
    public SqlVector<float> Embedding { get; set; }
}

// In your existing DbContext add:
//   public DbSet<DocumentChunk> Chunks => Set<DocumentChunk>();
// then: dotnet ef migrations add AddChunks && dotnet ef database update
