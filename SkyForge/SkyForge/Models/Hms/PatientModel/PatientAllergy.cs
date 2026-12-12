using System.ComponentModel.DataAnnotations;
using SkyForge.Models.Hms.SharedEnums;

namespace SkyForge.Models.Hms.PatientModel
{
    public class PatientAllergy
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public AllergyType Type { get; set; }
        [MaxLength(200)] public string AllergenName { get; set; } = null!;
        public AllergySeverity Severity { get; set; } = AllergySeverity.Mild;
        [MaxLength(500)] public string? Reaction { get; set; }
        public DateTime? OnsetDate { get; set; }
        public bool IsActive { get; set; } = true;
        public Guid? RecordedByUserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // many-to-many link (see PatientAllergyComposition)
        public ICollection<PatientAllergyComposition> Compositions { get; set; } = new List<PatientAllergyComposition>();
    }
}