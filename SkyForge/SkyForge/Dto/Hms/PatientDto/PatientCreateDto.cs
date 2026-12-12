using System.ComponentModel.DataAnnotations;
using SkyForge.Models.Hms.PatientModel;
using SkyForge.Models.Hms.SharedEnums;

namespace SkyForge.DTOs.Hms.PatientDto
{
    public class PatientCreateDto
    {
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

        public List<PatientContactInput> Contacts { get; set; } = new();
        public List<PatientAddressInput> Addresses { get; set; } = new();
        public List<PatientEmergencyContactInput> EmergencyContacts { get; set; } = new();
        public PatientGuardianInput? Guardian { get; set; }
        public List<string> Allergies { get; set; } = new();
        public List<string> ChronicConditions { get; set; } = new();
        public List<PatientIdentifierInput> Identifiers { get; set; } = new();
        public List<ConsentInput> Consents { get; set; } = new();
    }

    public class PatientContactInput
    {
        public ContactType Type { get; set; }
        [Required] public string Value { get; set; } = null!;
        public bool IsPrimary { get; set; }
    }

    public class PatientAddressInput
    {
        public AddressType Type { get; set; }
        [Required] public string AddressLine1 { get; set; } = null!;
        public string? AddressLine2 { get; set; }
        public string? City { get; set; }
        public string? District { get; set; }
        public string? State { get; set; }
        public string? PostalCode { get; set; }
        public string? Country { get; set; }
        public bool IsPrimary { get; set; }
    }

    public class PatientEmergencyContactInput
    {
        [Required] public string FullName { get; set; } = null!;
        public RelationshipType Relationship { get; set; }
        [Required] public string Phone { get; set; } = null!;
        public string? Email { get; set; }
        public bool IsPrimary { get; set; }
    }

    public class PatientGuardianInput
    {
        [Required] public string FullName { get; set; } = null!;
        public RelationshipType Relationship { get; set; }
        [Required] public string Phone { get; set; } = null!;
        public string? Email { get; set; }
        public string? Address { get; set; }
        public bool IsLegalGuardian { get; set; }
    }

    public class PatientIdentifierInput
    {
        public PatientIdentifierType Type { get; set; }
        [Required] public string Value { get; set; } = null!;
        public bool IsPrimary { get; set; }
    }

    public class ConsentInput
    {
        public ConsentType ConsentType { get; set; }
        public string? ConsentVersion { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public string? WitnessName { get; set; }
        public bool SignedByPatient { get; set; }
        public bool SignedByGuardian { get; set; }
        public string? Notes { get; set; }
    }
}