using System.ComponentModel.DataAnnotations;
using SkyForge.Models.Hms.SharedEnums;

namespace SkyForge.Models.Hms.PatientModel
{
    public class PatientDocument
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public DocumentType DocumentType { get; set; }
        [MaxLength(300)] public string FileName { get; set; } = null!;
        [MaxLength(500)] public string FileUrl { get; set; } = null!;
        [MaxLength(100)] public string? ContentType { get; set; }
        public long FileSizeBytes { get; set; }
        [MaxLength(500)] public string? Description { get; set; }
        public bool IsSensitive { get; set; }
        public Guid UploadedByUserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}