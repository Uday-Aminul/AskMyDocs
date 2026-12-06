using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using backend.Models;
using backend.Models.DTOs;
using backend.Repositories.DocumentRepository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentsController : ControllerBase
    {
        private readonly IDocumentRepository _documentRepository;
        private readonly IMapper _mapper;

        public DocumentsController(IDocumentRepository documentRepository, IMapper mapper)
        {
            _documentRepository = documentRepository;
            _mapper = mapper;
        }

        [HttpPost]
        [Route("Upload")]
        public async Task<IActionResult> Upload([FromForm] AddDocumentRequestDto newDocument)
        {
            validateFile(newDocument);
            if (ModelState.IsValid is false)
            {
                return BadRequest(ModelState);
            }
            var DocumentDomain = _mapper.Map<Document>(newDocument);
            DocumentDomain.FileSizeInBytes = newDocument.File.Length;
            DocumentDomain.FileExtension = Path.GetExtension(newDocument.File.FileName);
            DocumentDomain = await _documentRepository.UploadDocumentAsync(DocumentDomain);
            var DocumentDto = _mapper.Map<DocumentDto>(DocumentDomain);
            return Ok(DocumentDto);
        }

        private void validateFile(AddDocumentRequestDto newDocument)
        {
            var extensions = new string[] { ".pdf" };
            if (extensions.Contains(Path.GetExtension(newDocument.File.FileName).ToLowerInvariant()) is false)
            {
                ModelState.AddModelError("File", "Unsupported file extension");
            }
            if (newDocument.File.Length > 10485760)
            {
                ModelState.AddModelError("File", "File size is more than 10mb");
            }
        }
    }
}