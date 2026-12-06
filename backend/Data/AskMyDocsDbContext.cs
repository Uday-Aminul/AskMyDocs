using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.Models.Domains;
using Microsoft.EntityFrameworkCore;

namespace backend.Data
{
    public class AskMyDocsDbContext : DbContext
    {
        public AskMyDocsDbContext(DbContextOptions<AskMyDocsDbContext> dbContextOptions) : base(dbContextOptions)
        {

        }

        public DbSet<Document> Documents { get; set; }
        public DbSet<DocumentChunk> Chunks => Set<DocumentChunk>();
    }
}