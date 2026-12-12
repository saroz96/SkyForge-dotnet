using System.ComponentModel.DataAnnotations;
using SkyForge.Models.Hms.SharedEnums;

namespace SkyForge.Models.Hms.PatientModel
{
    public class PatientContact
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public ContactType Type { get; set; }
        [MaxLength(50)] public string Value { get; set; } = null!;
        public bool IsPrimary { get; set; }
        public bool IsVerified { get; set; }
        public DateTime? VerifiedAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}