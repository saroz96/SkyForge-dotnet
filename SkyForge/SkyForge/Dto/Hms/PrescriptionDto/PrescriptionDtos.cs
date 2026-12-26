using SkyForge.Models.Hms.PrescriptionModel;

namespace SkyForge.DTOs.Hms.PrescriptionDto
{
    public class MedicationDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string? GenericName { get; set; }
        public string? AtcCode { get; set; }
        public string Form { get; set; } = "";
        public string Strength { get; set; } = "";
        public string? Route { get; set; }
        public bool IsControlled { get; set; }
        public bool IsPregnancyRisk { get; set; }
        public bool IsPediatricSafe { get; set; }
        public string? AllergyClass { get; set; }
        public string Source { get; set; } = "hms";   // "hms" | "composition" | "item"
        public Guid? CompositionId { get; set; }
        public Guid? ItemId { get; set; }
        public string? BrandName { get; set; }
        public string? Manufacturer { get; set; }
        public bool NeedsReview { get; set; }
    }

    public class PrescriptionItemDto
    {
        public int Id { get; set; }
        public int? MedicationId { get; set; }
        public string DrugName { get; set; } = "";
        public string? GenericName { get; set; }
        public string? Strength { get; set; }
        public string? Form { get; set; }
        public decimal Dose { get; set; }
        public string DoseUnit { get; set; } = "mg";
        public string Route { get; set; } = "Oral";
        public string Frequency { get; set; } = "";
        public int? FrequencyPerDay { get; set; }
        public string? Timing { get; set; }
        public int DurationDays { get; set; }
        public decimal? QuantityToDispense { get; set; }
        public string? Instructions { get; set; }
        public bool IsPrn { get; set; }
        public string? PrnReason { get; set; }
        public bool AllergyOverride { get; set; }
        public string? AllergyOverrideReason { get; set; }
        public int SortOrder { get; set; }
    }

    public class PrescriptionItemInputDto
    {
        public int? MedicationId { get; set; }
        public Guid? CompositionId { get; set; }
        public Guid? ItemId { get; set; }
        public decimal Dose { get; set; }
        public string DoseUnit { get; set; } = "mg";
        public string Route { get; set; } = "Oral";
        public string Frequency { get; set; } = "";
        public int? FrequencyPerDay { get; set; }
        public string? Timing { get; set; }
        public int DurationDays { get; set; }
        public decimal? QuantityToDispense { get; set; }
        public string? Instructions { get; set; }
        public bool IsPrn { get; set; }
        public string? PrnReason { get; set; }
        public bool AllergyOverride { get; set; }
        public string? AllergyOverrideReason { get; set; }
        public int SortOrder { get; set; }
    }

    public class PrescriptionCreateDto
    {
        public string? DiagnosisSummary { get; set; }
        public string? Advice { get; set; }
        public string? FollowUpInstructions { get; set; }
        public List<PrescriptionItemInputDto> Items { get; set; } = new();
    }

    public class PrescriptionDto
    {
        public int Id { get; set; }
        public int EncounterId { get; set; }
        public int PatientId { get; set; }

        public string ClinicName { get; set; } = "";
        public string? ClinicAddress { get; set; }
        public string? ClinicPhone { get; set; }
        public string? ClinicPan { get; set; }

        public string PatientName { get; set; } = "";
        public string PatientUhid { get; set; } = "";
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = "";
        public string? DoctorRegistration { get; set; }
        public int? PatientAgeYears { get; set; }
        public string? PatientGender { get; set; }       // "Male"/"Female"/"Other"
        public string? PatientAddress { get; set; }       // composed from PatientAddress
        public string? PatientPhone { get; set; }
        public string? DoctorQualification { get; set; }
        public string? DoctorSpecialization { get; set; }
        public string? TreatmentPlan { get; set; }

        public string PrescriptionNumber { get; set; } = "";
        public DateTime PrescribedAt { get; set; }
        public string Status { get; set; } = "";
        public string? DiagnosisSummary { get; set; }
        public string? Advice { get; set; }
        public string? FollowUpInstructions { get; set; }
        public DateTime? FollowUpDate { get; set; }

        public string? ChiefComplaint { get; set; }
        public string? ExaminationFindings { get; set; }
        public string? Assessment { get; set; }

        public DateTime? FinalizedAt { get; set; }
        public bool IsPrinted { get; set; }
        public List<PrescriptionItemDto> Items { get; set; } = new();
    }

    public class SafetyWarningDto
    {
        public string Severity { get; set; } = "";   // "error" | "warning" | "info"
        public string Message { get; set; } = "";
        public int? ItemIndex { get; set; }
    }

    public class SafetyCheckResultDto
    {
        public List<SafetyWarningDto> Warnings { get; set; } = new();
        public bool HasBlockingError { get; set; }
    }

    public class MedicationReviewDto
    {
        public string? AllergyClass { get; set; }
        public bool IsPregnancyRisk { get; set; }
        public bool IsPediatricSafe { get; set; }
        public bool IsControlled { get; set; }
        public string? AtcCode { get; set; }
    }
}