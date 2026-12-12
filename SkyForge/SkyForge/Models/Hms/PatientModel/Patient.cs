using System.ComponentModel.DataAnnotations;
using SkyForge.Models.CompanyModel;
using SkyForge.Models.Hms.SharedEnums;

namespace SkyForge.Models.Hms.PatientModel
{
    public class Patient
    {
        public int Id { get; set; }

        public Guid CompanyId { get; set; }
        public Company Company { get; set; } = null!;

        [MaxLength(40)] public string Uhid { get; set; } = null!;

        [MaxLength(150)] public string FirstName { get; set; } = null!;
        [MaxLength(150)] public string? MiddleName { get; set; }
        [MaxLength(150)] public string LastName { get; set; } = null!;

        public Gender Gender { get; set; } = Gender.Unknown;
        public DateTime? DateOfBirth { get; set; }
        public bool IsDobEstimated { get; set; }
        public int? AgeYears { get; set; }
        public MaritalStatus MaritalStatus { get; set; } = MaritalStatus.Unknown;
        public BloodGroup BloodGroup { get; set; } = BloodGroup.Unknown;
        public string? Nationality { get; set; }
        public string? Religion { get; set; }
        public string? Occupation { get; set; }
        public string? PreferredLanguage { get; set; }

        [MaxLength(20)] public string? PrimaryPhone { get; set; }
        [MaxLength(200)] public string? PrimaryEmail { get; set; }

        public bool IsSensitiveRecord { get; set; }
        public bool IsDeceased { get; set; }
        public DateTime? DateOfDeath { get; set; }
        public PatientStatus Status { get; set; } = PatientStatus.Active;
        public string? PhotoUrl { get; set; }

        public int? MergedIntoPatientId { get; set; }
        public Patient? MergedIntoPatient { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public Guid? CreatedByUserId { get; set; }
        public Guid? UpdatedByUserId { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }

        public ICollection<PatientContact> Contacts { get; set; } = new List<PatientContact>();
        public ICollection<PatientAddress> Addresses { get; set; } = new List<PatientAddress>();
        public ICollection<PatientEmergencyContact> EmergencyContacts { get; set; } = new List<PatientEmergencyContact>();
        public ICollection<PatientGuardian> Guardians { get; set; } = new List<PatientGuardian>();
        public ICollection<PatientAllergy> Allergies { get; set; } = new List<PatientAllergy>();
        public ICollection<PatientChronicCondition> ChronicConditions { get; set; } = new List<PatientChronicCondition>();
        public ICollection<PatientMedication> Medications { get; set; } = new List<PatientMedication>();
        public ICollection<PatientDiagnosis> Diagnoses { get; set; } = new List<PatientDiagnosis>();
        public ICollection<PatientDocument> Documents { get; set; } = new List<PatientDocument>();
        public ICollection<PatientConsent> Consents { get; set; } = new List<PatientConsent>();
        public ICollection<PatientIdentifier> Identifiers { get; set; } = new List<PatientIdentifier>();
        public ICollection<PatientAuditLog> AuditLogs { get; set; } = new List<PatientAuditLog>();
    }
}