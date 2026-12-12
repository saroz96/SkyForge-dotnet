using System.ComponentModel.DataAnnotations;

namespace SkyForge.Models.Hms.DoctorModel
{
    public class DoctorDocument
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; } = null!;

        [MaxLength(100)] public string DocumentType { get; set; } = null!;  // Degree, NMC, ID, Signature, Other
        [MaxLength(300)] public string FileName { get; set; } = null!;
        [MaxLength(500)] public string FileUrl { get; set; } = null!;
        [MaxLength(100)] public string? ContentType { get; set; }
        public long FileSizeBytes { get; set; }
        [MaxLength(500)] public string? Description { get; set; }
        public DateTime? ExpiryDate { get; set; }

        public Guid UploadedByUserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}