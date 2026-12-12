using System.ComponentModel.DataAnnotations;
using SkyForge.Models.CompanyModel;
using SkyForge.Models.Hms.PatientModel;    // for Gender enum
using SkyForge.Models.Hms.SharedEnums;     // for DoctorType enum

namespace SkyForge.Models.Hms.DoctorModel
{
    public class Doctor
    {
        public int Id { get; set; }

        public Guid CompanyId { get; set; }
        public Company Company { get; set; } = null!;

        // Optional branch scoping (per earlier discussion — add now, cheap)
        public int? BranchId { get; set; }

        // Optional link to login User (not all doctors have system access)
        public Guid? UserId { get; set; }

        [MaxLength(100)] public string DoctorCode { get; set; } = null!;   // e.g. DOC-00001

        [MaxLength(150)] public string FirstName { get; set; } = null!;
        [MaxLength(150)] public string? MiddleName { get; set; }
        [MaxLength(150)] public string LastName  { get; set; } = null!;

        public Gender Gender { get; set; } = Gender.Unknown;
        public DateTime? DateOfBirth { get; set; }
        public string? BloodGroup { get; set; }
        public string? MaritalStatus { get; set; }

        // Professional
        [MaxLength(300)] public string? Qualification   { get; set; }   // MBBS, MD
        [MaxLength(200)] public string? Specialization  { get; set; }   // Cardiology
        [MaxLength(100)] public string? RegistrationNumber { get; set; } // NMC number
        [MaxLength(200)] public string? RegistrationCouncil { get; set; }
        public DateTime? RegistrationValidUntil { get; set; }
        public int? ExperienceYears { get; set; }
        [MaxLength(2000)] public string? Bio { get; set; }
        [MaxLength(2000)] public string? LanguagesSpoken { get; set; }

        // Contact
        [MaxLength(20)]  public string? PrimaryPhone { get; set; }
        [MaxLength(20)]  public string? AlternatePhone { get; set; }
        [MaxLength(200)] public string? Email { get; set; }
        [MaxLength(500)] public string? Address { get; set; }
        [MaxLength(100)] public string? City { get; set; }
        [MaxLength(100)] public string? District { get; set; }
        [MaxLength(100)] public string? State { get; set; }
        [MaxLength(20)]  public string? PostalCode { get; set; }
        [MaxLength(100)] public string? Country { get; set; } = "Nepal";

        // Emergency contact
        [MaxLength(200)] public string? EmergencyContactName { get; set; }
        [MaxLength(50)]  public string? EmergencyContactPhone { get; set; }
        [MaxLength(100)] public string? EmergencyContactRelation { get; set; }

        // Employment
        public DoctorType DoctorType { get; set; } = DoctorType.FullTime;
        public DateTime? JoiningDate { get; set; }
        [MaxLength(100)] public string? EmploymentId { get; set; }

        // Fees
        public decimal ConsultationFee { get; set; }
        public decimal FollowUpFee    { get; set; }
        public decimal EmergencyFee   { get; set; }
        public decimal TeleconsultFee { get; set; }
        public decimal DefaultCommissionPercent { get; set; }   // fallback if no specific rule

        // Bank (for commission payouts)
        [MaxLength(200)] public string? BankName { get; set; }
        [MaxLength(100)] public string? BankAccountNumber { get; set; }
        [MaxLength(200)] public string? BankAccountHolder { get; set; }
        [MaxLength(50)]  public string? BankBranch { get; set; }
        [MaxLength(20)]  public string? BankSwift { get; set; }

        // Media
        public string? PhotoUrl { get; set; }
        public string? SignatureUrl { get; set; }

        // Status
        public bool IsActive { get; set; } = true;
        public bool IsAvailableForAppointments { get; set; } = true;
        [MaxLength(500)] public string? InactiveReason { get; set; }

        // Audit
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public Guid? CreatedByUserId { get; set; }
        public Guid? UpdatedByUserId { get; set; }

        // Navigation
        public ICollection<DoctorSchedule>        Schedules        { get; set; } = new List<DoctorSchedule>();
        public ICollection<DoctorLeave>          Leaves           { get; set; } = new List<DoctorLeave>();
        public ICollection<DoctorDepartment>     Departments      { get; set; } = new List<DoctorDepartment>();
        public ICollection<DoctorCommissionRule> CommissionRules  { get; set; } = new List<DoctorCommissionRule>();
        public ICollection<DoctorDocument>       Documents        { get; set; } = new List<DoctorDocument>();
    }
}