using SkyForge.Models.Hms.PatientModel;
using SkyForge.Models.Hms.SharedEnums;


namespace SkyForge.DTOs.Hms.PatientDto
{
    public class PatientResponseDto
    {
        public int Id { get; set; }
        public Guid CompanyId { get; set; }
        public string Uhid { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string? MiddleName { get; set; }
        public string LastName { get; set; } = null!;
        public Gender Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public int? AgeYears { get; set; }
        public MaritalStatus MaritalStatus { get; set; }
        public BloodGroup BloodGroup { get; set; }
        public string? PrimaryPhone { get; set; }
        public string? PrimaryEmail { get; set; }
        public bool IsSensitiveRecord { get; set; }
        public bool IsDeceased { get; set; }
        public PatientStatus Status { get; set; }
        public string? PhotoUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public List<PatientContactResponse> Contacts { get; set; } = new();
        public List<PatientAddressResponse> Addresses { get; set; } = new();
        public List<PatientEmergencyContactResponse> EmergencyContacts { get; set; } = new();
        public List<PatientGuardianResponse> Guardians { get; set; } = new();
        public List<PatientAllergyResponse> Allergies { get; set; } = new();
        public List<PatientChronicConditionResponse> ChronicConditions { get; set; } = new();
        public List<PatientMedicationResponse> Medications { get; set; } = new();
        public List<PatientDiagnosisResponse> Diagnoses { get; set; } = new();
        public List<PatientConsentResponse> Consents { get; set; } = new();
        public List<PatientIdentifierResponse> Identifiers { get; set; } = new();
        public List<PatientDocumentResponse> Documents { get; set; } = new();
    }

    public class PatientListItemDto
    {
        public int Id { get; set; }
        public string Uhid { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string? PrimaryPhone { get; set; }
        public Gender Gender { get; set; }
        public int? AgeYears { get; set; }
        public PatientStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class PatientContactResponse
    {
        public int Id { get; set; }
        public ContactType Type { get; set; }
        public string Value { get; set; } = null!;
        public bool IsPrimary { get; set; }
    }

    public class PatientAddressResponse
    {
        public int Id { get; set; }
        public AddressType Type { get; set; }
        public string AddressLine1 { get; set; } = null!;
        public string? AddressLine2 { get; set; }
        public string? City { get; set; }
        public string? District { get; set; }
        public string? State { get; set; }
        public string? PostalCode { get; set; }
        public string? Country { get; set; }
        public bool IsPrimary { get; set; }
    }

    public class PatientEmergencyContactResponse
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public RelationshipType Relationship { get; set; }
        public string Phone { get; set; } = null!;
        public string? Email { get; set; }
        public bool IsPrimary { get; set; }
    }

    public class PatientGuardianResponse
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public RelationshipType Relationship { get; set; }
        public string Phone { get; set; } = null!;
        public string? Email { get; set; }
        public string? Address { get; set; }
        public bool IsLegalGuardian { get; set; }
    }

    public class PatientAllergyResponse
    {
        public int Id { get; set; }
        public AllergyType Type { get; set; }
        public string AllergenName { get; set; } = null!;
        public AllergySeverity Severity { get; set; }
        public string? Reaction { get; set; }
        public bool IsActive { get; set; }
    }

    public class PatientChronicConditionResponse
    {
        public int Id { get; set; }
        public string ConditionName { get; set; } = null!;
        public DateTime? DiagnosedDate { get; set; }
        public string? Notes { get; set; }
        public bool IsActive { get; set; }
    }

    public class PatientMedicationResponse
    {
        public int Id { get; set; }
        public string MedicationName { get; set; } = null!;
        public string? Dose { get; set; }
        public string? Frequency { get; set; }
        public string? Route { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsOngoing { get; set; }
    }

    public class PatientDiagnosisResponse
    {
        public int Id { get; set; }
        public string DiagnosisName { get; set; } = null!;
        public string? Icd10Code { get; set; }
        public DateTime DiagnosisDate { get; set; }
        public bool IsPrimary { get; set; }
    }

    public class PatientConsentResponse
    {
        public int Id { get; set; }
        public ConsentType ConsentType { get; set; }
        public ConsentStatus Status { get; set; }
        public string? ConsentVersion { get; set; }
        public DateTime GrantedAt { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public DateTime? WithdrawnAt { get; set; }
        public bool SignedByPatient { get; set; }
        public bool SignedByGuardian { get; set; }
    }

    public class PatientIdentifierResponse
    {
        public int Id { get; set; }
        public PatientIdentifierType Type { get; set; }
        public string Value { get; set; } = null!;
        public bool IsPrimary { get; set; }
    }

    public class PatientDocumentResponse
    {
        public int Id { get; set; }
        public DocumentType DocumentType { get; set; }
        public string FileName { get; set; } = null!;
        public string FileUrl { get; set; } = null!;
        public string? ContentType { get; set; }
        public long FileSizeBytes { get; set; }
        public string? Description { get; set; }
        public bool IsSensitive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}