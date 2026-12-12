using System.ComponentModel.DataAnnotations;
using SkyForge.Models.Hms.PatientModel;
using SkyForge.Models.Hms.SharedEnums;

namespace SkyForge.DTOs.Hms.PatientDto
{
    public class PatientUpdateDto
    {
        [Required] public int Id { get; set; }

        [Required, MaxLength(150)] public string FirstName { get; set; } = null!;
        [MaxLength(150)] public string? MiddleName { get; set; }
        [Required, MaxLength(150)] public string LastName { get; set; } = null!;

        public Gender Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public bool IsDobEstimated { get; set; }
        public int? AgeYears { get; set; }
        public MaritalStatus MaritalStatus { get; set; }
        public BloodGroup BloodGroup { get; set; }
        public string? Nationality { get; set; }
        public string? Religion { get; set; }
        public string? Occupation { get; set; }
        public string? PreferredLanguage { get; set; }
        public string? PrimaryPhone { get; set; }
        public string? PrimaryEmail { get; set; }
        public bool IsSensitiveRecord { get; set; }
        public bool IsDeceased { get; set; }
        public DateTime? DateOfDeath { get; set; }
        public string? PhotoUrl { get; set; }

        // Child collections — replace-all strategy
        public List<PatientContactInput> Contacts { get; set; } = new();
        public List<PatientAddressInput> Addresses { get; set; } = new();
        public List<PatientEmergencyContactInput> EmergencyContacts { get; set; } = new();
        public PatientGuardianInput? Guardian { get; set; }
        public List<PatientIdentifierInput> Identifiers { get; set; } = new();
    }
}