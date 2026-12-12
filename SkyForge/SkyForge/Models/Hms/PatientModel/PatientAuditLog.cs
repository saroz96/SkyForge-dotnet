using System.ComponentModel.DataAnnotations;
using SkyForge.Models.Hms.SharedEnums;

namespace SkyForge.Models.Hms.PatientModel
{
    public class PatientAuditLog
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public AuditAction Action { get; set; }
        [MaxLength(100)] public string? EntityName { get; set; }
        public int? EntityId { get; set; }

        public Guid? UserId { get; set; }
        [MaxLength(100)] public string? UserName { get; set; }
        [MaxLength(100)] public string? IpAddress { get; set; }
        [MaxLength(500)] public string? UserAgent { get; set; }
        public string? ChangesJson { get; set; }
        [MaxLength(1000)] public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}