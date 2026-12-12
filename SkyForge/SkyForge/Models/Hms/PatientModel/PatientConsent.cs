using System.ComponentModel.DataAnnotations;
using SkyForge.Models.Hms.SharedEnums;

namespace SkyForge.Models.Hms.PatientModel
{
    public class PatientConsent
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public ConsentType ConsentType { get; set; }
        public ConsentStatus Status { get; set; } = ConsentStatus.Granted;
        [MaxLength(50)] public string? ConsentVersion { get; set; }
        public DateTime GrantedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ExpiresAt { get; set; }
        public DateTime? WithdrawnAt { get; set; }
        [MaxLength(100)] public string? WitnessName { get; set; }
        public bool SignedByPatient { get; set; }
        public bool SignedByGuardian { get; set; }
        public string? SignatureImageUrl { get; set; }
        public string? ConsentFormUrl { get; set; }
        public Guid RecordedByUserId { get; set; }
        [MaxLength(500)] public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}