using SkyForge.Models.Hms.SharedEnums;

namespace SkyForge.DTOs.Hms.EncounterDto
{
    public class EncounterCreateDto
    {
        public int AppointmentId { get; set; }
    }

    public class EncounterUpdateDto
    {
        public int Id { get; set; }
        public string? ChiefComplaint { get; set; }
        public string? HistoryOfPresentIllness { get; set; }
        public string? PastMedicalHistory { get; set; }
        public string? FamilyHistory { get; set; }
        public string? SocialHistory { get; set; }
        public string? ExaminationFindings { get; set; }
        public string? Assessment { get; set; }
        public string? TreatmentPlan { get; set; }
        public string? FollowUpAdvice { get; set; }
        public DateTime? FollowUpDate { get; set; }
    }

    public class VitalSignsDto
    {
        public int? SystolicBP { get; set; }
        public int? DiastolicBP { get; set; }
        public int? Pulse { get; set; }
        public decimal? Temperature { get; set; }
        public int? RespiratoryRate { get; set; }
        public int? SpO2 { get; set; }
        public decimal? HeightCm { get; set; }
        public decimal? WeightKg { get; set; }
    }

    public class EncounterResponseDto
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; } = null!;
        public string PatientUhid { get; set; } = null!;
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = null!;
        
        public DateTime EncounterDate { get; set; }
        public EncounterType Type { get; set; }
        public EncounterStatus Status { get; set; }

        public string? ChiefComplaint { get; set; }
        public string? HistoryOfPresentIllness { get; set; }
        public string? PastMedicalHistory { get; set; }
        public string? FamilyHistory { get; set; }
        public string? SocialHistory { get; set; }
        public string? ExaminationFindings { get; set; }
        public string? Assessment { get; set; }
        public string? TreatmentPlan { get; set; }
        public string? FollowUpAdvice { get; set; }
        public DateTime? FollowUpDate { get; set; }

        public VitalSignsDto? Vitals { get; set; }
    }
}