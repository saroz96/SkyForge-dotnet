using System.ComponentModel.DataAnnotations;
using SkyForge.Models.Hms.DoctorModel;
using SkyForge.Models.Hms.PatientModel;
using SkyForge.Models.Hms.SharedEnums;

namespace SkyForge.DTOs.Hms.DoctorDto
{
    public class DoctorCreateDto
    {
        [Required, MaxLength(150)] public string FirstName { get; set; } = null!;
        [MaxLength(150)] public string? MiddleName { get; set; }
        [Required, MaxLength(150)] public string LastName { get; set; } = null!;

        public Gender Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }

        public string? Qualification { get; set; }
        public string? Specialization { get; set; }
        public string? RegistrationNumber { get; set; }
        public string? RegistrationCouncil { get; set; }
        public DateTime? RegistrationValidUntil { get; set; }
        public int? ExperienceYears { get; set; }
        public string? Bio { get; set; }
        public string? LanguagesSpoken { get; set; }

        public string? PrimaryPhone { get; set; }
        public string? AlternatePhone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? District { get; set; }
        public string? State { get; set; }
        public string? PostalCode { get; set; }
        public string? Country { get; set; }

        public string? EmergencyContactName { get; set; }
        public string? EmergencyContactPhone { get; set; }
        public string? EmergencyContactRelation { get; set; }

        public DoctorType DoctorType { get; set; } = DoctorType.FullTime;
        public DateTime? JoiningDate { get; set; }
        public string? EmploymentId { get; set; }

        public decimal ConsultationFee { get; set; }
        public decimal FollowUpFee { get; set; }
        public decimal EmergencyFee { get; set; }
        public decimal TeleconsultFee { get; set; }
        public decimal DefaultCommissionPercent { get; set; }

        public string? BankName { get; set; }
        public string? BankAccountNumber { get; set; }
        public string? BankAccountHolder { get; set; }
        public string? BankBranch { get; set; }
        public string? BankSwift { get; set; }

        public string? PhotoUrl { get; set; }
        public string? SignatureUrl { get; set; }

        public bool IsActive { get; set; } = true;
        public bool IsAvailableForAppointments { get; set; } = true;

        // Related
        public Guid? UserId { get; set; }
        public int? BranchId { get; set; }
        public List<int> DepartmentIds { get; set; } = new();
        public int? PrimaryDepartmentId { get; set; }
    }
}