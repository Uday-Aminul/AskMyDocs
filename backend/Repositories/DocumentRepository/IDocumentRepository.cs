using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.Models.Domains;

namespace backend.Repositories.DocumentRepository
{
    public interface IDocumentRepository
    {
        Task<Document> UploadDocumentAsync(Document newDocument);
    }
}