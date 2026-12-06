using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.SqlTypes;

namespace backend.Models.Domains
{
    public class DocumentChunk
    {
        public int Id { get; set; }
        public int DocumentId { get; set; }      // Id of existing uploaded-file entity
        public int ChunkIndex { get; set; }
        public int? PageNumber { get; set; }     // null for DOCX (no fixed pages)
        public string Text { get; set; } = "";

        // Dimension must match the embedding model (text-embedding-3-small = 1536)
        [Column(TypeName = "vector(1536)")]
        public SqlVector<float> Embedding { get; set; }
    }
}