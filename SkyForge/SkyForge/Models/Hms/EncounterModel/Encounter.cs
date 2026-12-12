using System.ComponentModel.DataAnnotations;
using SkyForge.Models.Hms.AppointmentModel;
using SkyForge.Models.Hms.DoctorModel;
using SkyForge.Models.Hms.PatientModel;
using SkyForge.Models.Hms.SharedEnums;

namespace SkyForge.Models.Hms.EncounterModel
{
    public class Encounter
    {
        public int Id { get; set; }
        public Guid CompanyId { get; set; }

        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; } = null!;

        public int? AppointmentId { get; set; }
        public Appointment? Appointment { get; set; }

        public DateTime EncounterDate { get; set; } = DateTime.UtcNow;
        public EncounterType Type { get; set; } = EncounterType.OPD;

        // Clinical Data
        [MaxLength(1000)] public string? ChiefComplaint { get; set; }
        [MaxLength(4000)] public string? HistoryOfPresentIllness { get; set; }
        [MaxLength(4000)] public string? PastMedicalHistory { get; set; }
        [MaxLength(2000)] public string? FamilyHistory { get; set; }
        [MaxLength(2000)] public string? SocialHistory { get; set; }
        [MaxLength(4000)] public string? ExaminationFindings { get; set; }
        [MaxLength(4000)] public string? Assessment { get; set; }
        [MaxLength(4000)] public string? TreatmentPlan { get; set; }
        [MaxLength(1000)] public string? FollowUpAdvice { get; set; }
        public DateTime? FollowUpDate { get; set; }

        // Workflow
        public EncounterStatus Status { get; set; } = EncounterStatus.Draft;

        // Audit
        public DateTime? FinalizedAt { get; set; }
        public Guid? FinalizedByUserId { get; set; }
        public string? AmendmentReason { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public VitalSigns? Vitals { get; set; }
    }
}