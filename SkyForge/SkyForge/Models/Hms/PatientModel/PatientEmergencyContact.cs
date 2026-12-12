using System.ComponentModel.DataAnnotations;
using SkyForge.Models.Hms.SharedEnums;

namespace SkyForge.Models.Hms.PatientModel
{
    public class PatientEmergencyContact
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        [MaxLength(200)] public string FullName { get; set; } = null!;
        public RelationshipType Relationship { get; set; } = RelationshipType.Other;
        [MaxLength(50)]  public string Phone { get; set; } = null!;
        [MaxLength(200)] public string? Email { get; set; }
        public bool IsPrimary { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}