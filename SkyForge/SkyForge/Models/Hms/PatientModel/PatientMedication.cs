using System.ComponentModel.DataAnnotations;
namespace SkyForge.Models.Hms.PatientModel
{
    public class PatientMedication
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        [MaxLength(200)] public string MedicationName { get; set; } = null!;
        [MaxLength(100)] public string? Dose { get; set; }
        [MaxLength(100)] public string? Frequency { get; set; }
        [MaxLength(100)] public string? Route { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsOngoing { get; set; } = true;
        [MaxLength(500)] public string? Notes { get; set; }
        public Guid? PrescribedByUserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
    }
}