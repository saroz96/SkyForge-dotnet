using SkyForge.Models.Hms.AppointmentModel;
using SkyForge.Models.Hms.SharedEnums;

namespace SkyForge.DTOs.Hms.AppointmentDto
{
    // ─── CREATE ──────────────────────────────────────────────
    public class AppointmentCreateDto
    {
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public int? DepartmentId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public TimeSpan SlotStart { get; set; }
        public TimeSpan SlotEnd { get; set; }
        public AppointmentType Type { get; set; } = AppointmentType.Scheduled;
        public string? ChiefComplaint { get; set; }
        public string? Notes { get; set; }
        public int? ParentAppointmentId { get; set; }
    }

    public class WalkInCreateDto
    {
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public int? DepartmentId { get; set; }
        public string? ChiefComplaint { get; set; }
        public string? Notes { get; set; }
        public PriorityLevel Priority { get; set; } = PriorityLevel.Normal;
        public string? PriorityReason { get; set; }
    }

    // ─── UPDATE / TRANSITION ─────────────────────────────────
    public class AppointmentRescheduleDto
    {
        public DateTime NewDate { get; set; }
        public TimeSpan NewSlotStart { get; set; }
        public TimeSpan NewSlotEnd { get; set; }
        public string? Reason { get; set; }
    }

    public class AppointmentCancelDto
    {
        public string? Reason { get; set; }
    }

    // ─── SEARCH ──────────────────────────────────────────────
    public class AppointmentSearchRequest
    {
        public string? Query { get; set; }
        public DateTime? Date { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public int? DoctorId { get; set; }
        public int? PatientId { get; set; }
        public int? DepartmentId { get; set; }
        public AppointmentStatus? Status { get; set; }
        public AppointmentType? Type { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    // ─── RESPONSES ───────────────────────────────────────────
    public class AppointmentResponseDto
    {
        public int Id { get; set; }
        public Guid CompanyId { get; set; }
        public int? BranchId { get; set; }

        public int PatientId { get; set; }
        public string PatientName { get; set; } = null!;
        public string PatientUhid { get; set; } = null!;
        public string? PatientPhone { get; set; }

        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = null!;
        public string DoctorCode { get; set; } = null!;
        public string? DoctorSpecialization { get; set; }

        public int? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }

        public DateTime AppointmentDate { get; set; }
        public TimeSpan SlotStart { get; set; }
        public TimeSpan SlotEnd { get; set; }

        public AppointmentType Type { get; set; }
        public AppointmentStatus Status { get; set; }

        public string? ChiefComplaint { get; set; }
        public string? Notes { get; set; }
        public decimal ConsultationFee { get; set; }

        public DateTime? CheckedInAt { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public DateTime? CancelledAt { get; set; }
        public string? CancellationReason { get; set; }

        public int? ParentAppointmentId { get; set; }

        public QueueTokenResponseDto? QueueToken { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class AppointmentListItemDto
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; } = null!;
        public string PatientUhid { get; set; } = null!;
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = null!;
        public DateTime AppointmentDate { get; set; }
        public TimeSpan SlotStart { get; set; }
        public TimeSpan SlotEnd { get; set; }
        public AppointmentType Type { get; set; }
        public AppointmentStatus Status { get; set; }
        public string? QueueTokenDisplay { get; set; }
        public QueueStatus? QueueStatus { get; set; }
    }

    public class AppointmentSearchResult
    {
        public List<AppointmentListItemDto> Items { get; set; } = new();
        public int Total { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }

    // ─── QUEUE ───────────────────────────────────────────────
    public class QueueTokenResponseDto
    {
        public int Id { get; set; }
        public int AppointmentId { get; set; }
        public int DoctorId { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; } = null!;
        public string PatientUhid { get; set; } = null!;
        public DateTime QueueDate { get; set; }
        public int TokenNumber { get; set; }
        public string TokenDisplay { get; set; } = null!;
        public QueueStatus Status { get; set; }
        public PriorityLevel Priority { get; set; }
        public string? PriorityReason { get; set; }
        public DateTime EnqueuedAt { get; set; }
        public DateTime? CalledAt { get; set; }
        public DateTime? InConsultationAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public TimeSpan SlotStart { get; set; }
        public TimeSpan SlotEnd { get; set; }
    }

    public class QueuePriorityChangeDto
    {
        public PriorityLevel Priority { get; set; }
        public string? Reason { get; set; }
    }

    // ─── AVAILABILITY ────────────────────────────────────────
    public class AvailableSlotDto
    {
        public TimeSpan Start { get; set; }
        public TimeSpan End { get; set; }
        public string? RoomNumber { get; set; }
    }

    public class SlotCheckRequest
    {
        public DateTime Date { get; set; }
        public TimeSpan SlotStart { get; set; }
    }

    public class SlotCheckResult
    {
        public bool IsFree { get; set; }
        public string? Reason { get; set; }   // "Doctor on leave", "Slot already booked", "Outside schedule"
    }
}