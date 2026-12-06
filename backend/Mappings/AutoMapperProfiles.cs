using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using backend.Models.Domains;
using backend.Models.DTOs;

namespace backend.Mappings
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<AddDocumentRequestDto, Document>();
            CreateMap<Document, DocumentDto>();
        }
    }
}