using System.ComponentModel.DataAnnotations;
using SkyForge.Models.Hms.SharedEnums;

namespace SkyForge.Models.Hms.PatientModel
{
    public class PatientGuardian
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        [MaxLength(200)] public string FullName { get; set; } = null!;
        public RelationshipType Relationship { get; set; } = RelationshipType.Guardian;
        [MaxLength(50)]  public string Phone { get; set; } = null!;
        [MaxLength(200)] public string? Email { get; set; }
        [MaxLength(300)] public string? Address { get; set; }
        public bool IsLegalGuardian { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}