using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.Data;
using backend.Models.Domains;

namespace backend.Repositories.DocumentRepository
{
    public class DocumentRepository : IDocumentRepository
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly AskMyDocsDbContext _dbContext;
        public DocumentRepository(IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor, AskMyDocsDbContext dbContext)
        {
            _webHostEnvironment = webHostEnvironment;
            _httpContextAccessor = httpContextAccessor;
            _dbContext = dbContext;
        }

        public async Task<Document> UploadDocumentAsync(Document newDocument)
        {
            var documentLocation = Path.Combine(_webHostEnvironment.ContentRootPath, $"Documents/{newDocument.File.FileName}");
            using var fileStream = new FileStream(documentLocation, FileMode.Create);
            await newDocument.File.CopyToAsync(fileStream);
            var filePath = $"{_httpContextAccessor.HttpContext.Request.Scheme}://{_httpContextAccessor.HttpContext.Request.Host}{_httpContextAccessor.HttpContext.Request.PathBase}/Documents/{newDocument.File.FileName}";
            newDocument.FilePath = filePath;
            await _dbContext.Documents.AddAsync(newDocument);
            await _dbContext.SaveChangesAsync();
            return newDocument;
        }
    }
}