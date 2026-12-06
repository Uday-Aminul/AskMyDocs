using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.Models;

namespace backend.Repositories.DocumentRepository
{
    public interface IDocumentRepository
    {
        Task<Document> UploadDocumentAsync(Document newDocument);
    }
}