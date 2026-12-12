using System.ComponentModel.DataAnnotations;
namespace SkyForge.Models.Hms.PatientModel
{
    public class PatientDiagnosis
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        [MaxLength(200)] public string DiagnosisName { get; set; } = null!;
        [MaxLength(20)]  public string? Icd10Code { get; set; }
        public DateTime DiagnosisDate { get; set; } = DateTime.UtcNow;
        [MaxLength(500)] public string? Notes { get; set; }
        public bool IsPrimary { get; set; }
        public Guid? DoctorUserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}