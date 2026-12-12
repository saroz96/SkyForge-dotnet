using SkyForge.Models.Hms.DoctorModel;
using SkyForge.Models.Hms.PatientModel;
using SkyForge.Models.Hms.SharedEnums;

namespace SkyForge.DTOs.Hms.DoctorDto
{
    public class DoctorResponseDto
    {
        public int Id { get; set; }
        public Guid CompanyId { get; set; }
        public int? BranchId { get; set; }

        public string DoctorCode { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string? MiddleName { get; set; }
        public string LastName { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public Gender Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }

        public string? Qualification { get; set; }
        public string? Specialization { get; set; }
        public string? RegistrationNumber { get; set; }
        public DateTime? RegistrationValidUntil { get; set; }
        public int? ExperienceYears { get; set; }

        public string? PrimaryPhone { get; set; }
        public string? Email { get; set; }
        public string? City { get; set; }
        public string? District { get; set; }
        public string? Address { get; set; }

        public DoctorType DoctorType { get; set; }
        public DateTime? JoiningDate { get; set; }

        public decimal ConsultationFee { get; set; }
        public decimal FollowUpFee { get; set; }
        public decimal EmergencyFee { get; set; }
        public decimal TeleconsultFee { get; set; }
        public decimal DefaultCommissionPercent { get; set; }

        public string? BankName { get; set; }
        public string? BankAccountNumber { get; set; }

        public string? PhotoUrl { get; set; }
        public string? SignatureUrl { get; set; }

        public bool IsActive { get; set; }
        public bool IsAvailableForAppointments { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public List<DoctorDepartmentResponse> Departments { get; set; } = new();
        public List<DoctorScheduleResponse>   Schedules   { get; set; } = new();
        public List<DoctorDocumentResponse>   Documents   { get; set; } = new();
    }

    public class DoctorListItemDto
    {
        public int Id { get; set; }
        public string DoctorCode { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string? Specialization { get; set; }
        public string? PrimaryPhone { get; set; }
        public string? Email { get; set; }
        public string? PhotoUrl { get; set; }
        public bool IsActive { get; set; }
        public bool IsAvailableForAppointments { get; set; }
        public decimal ConsultationFee { get; set; }
        public string? PrimaryDepartmentName { get; set; }
    }

    public class DoctorDepartmentResponse
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = null!;
        public string DepartmentCode { get; set; } = null!;
        public bool IsPrimary { get; set; }
    }

    public class DoctorScheduleResponse
    {
        public int Id { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public int SlotDurationMinutes { get; set; }
        public int MaxPatients { get; set; }
        public string? RoomNumber { get; set; }
        public ScheduleStatus Status { get; set; }
    }

    public class DoctorDocumentResponse
    {
        public int Id { get; set; }
        public string DocumentType { get; set; } = null!;
        public string FileName { get; set; } = null!;
        public string FileUrl { get; set; } = null!;
        public long FileSizeBytes { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}