using System.ComponentModel.DataAnnotations;
using SkyForge.Models.Hms.DoctorModel;
using SkyForge.Models.Hms.EncounterModel;
using SkyForge.Models.Hms.PatientModel;
using SkyForge.Models.CompanyModel;
namespace SkyForge.Models.Hms.PrescriptionModel
{
    public enum PrescriptionStatus { Draft, Finalized, Cancelled, Amended }

    public class Prescription
    {
        public int Id { get; set; }
        public Guid CompanyId { get; set; }

        public int EncounterId { get; set; }
        public Encounter Encounter { get; set; } = null!;

        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; } = null!;

        [MaxLength(30)] public string PrescriptionNumber { get; set; } = "";
        public DateTime PrescribedAt { get; set; } = DateTime.UtcNow;
        public PrescriptionStatus Status { get; set; } = PrescriptionStatus.Draft;

        [MaxLength(1000)] public string? DiagnosisSummary { get; set; }
        [MaxLength(1000)] public string? Advice { get; set; }
        [MaxLength(1000)] public string? FollowUpInstructions { get; set; }

        public DateTime? FinalizedAt { get; set; }
        public Guid? FinalizedByUserId { get; set; }
        [MaxLength(64)] public string? DigitalSignatureHash { get; set; }

        public bool IsPrinted { get; set; }
        public DateTime? PrintedAt { get; set; }

        public ICollection<PrescriptionItem> Items { get; set; } = new List<PrescriptionItem>();

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public Company Company { get; set; } = null!;
    }

    public class PrescriptionItem
    {
        public int Id { get; set; }
        public int PrescriptionId { get; set; }
        public Prescription Prescription { get; set; } = null!;

        public int? MedicationId { get; set; }
        public Medication Medication { get; set; } = null!;

        // Snapshots
        [MaxLength(300)] public string DrugName { get; set; } = "";
        [MaxLength(200)] public string? GenericName { get; set; }
        [MaxLength(50)] public string? Strength { get; set; }
        [MaxLength(20)] public string? Form { get; set; }

        // Structured dosage
        public decimal Dose { get; set; }                       // 500
        [MaxLength(20)] public string DoseUnit { get; set; } = "mg";   // mg, ml, tablet
        [MaxLength(30)] public string Route { get; set; } = "Oral";
        [MaxLength(50)] public string Frequency { get; set; } = "";     // "TID"
        public int? FrequencyPerDay { get; set; }               // 3
        [MaxLength(100)] public string? Timing { get; set; }    // "After meals"
        public int DurationDays { get; set; }
        public decimal? QuantityToDispense { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        [MaxLength(500)] public string? Instructions { get; set; }
        public bool IsPrn { get; set; }
        [MaxLength(200)] public string? PrnReason { get; set; }

        public int SortOrder { get; set; }

        // Safety override
        public bool AllergyOverride { get; set; }
        [MaxLength(500)] public string? AllergyOverrideReason { get; set; }
    }
}