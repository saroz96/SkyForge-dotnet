using System.ComponentModel.DataAnnotations;
namespace SkyForge.Models.Hms.PatientModel
{
    public class PatientChronicCondition
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        [MaxLength(200)] public string ConditionName { get; set; } = null!;
        public DateTime? DiagnosedDate { get; set; }
        [MaxLength(500)] public string? Notes { get; set; }
        public bool IsActive { get; set; } = true;
        public Guid? RecordedByUserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}