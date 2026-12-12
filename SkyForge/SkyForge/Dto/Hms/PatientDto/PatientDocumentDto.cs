using SkyForge.Models.Hms.PatientModel;
using SkyForge.Models.Hms.SharedEnums;

namespace SkyForge.DTOs.Hms.PatientDto
{
    public class PatientDocumentUploadRequest
    {
        public DocumentType DocumentType { get; set; }
        public string? Description { get; set; }
        public bool IsSensitive { get; set; }
    }
}