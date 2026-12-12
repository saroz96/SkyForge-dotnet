using System.ComponentModel.DataAnnotations;
using SkyForge.Models.Hms.DoctorModel;
using SkyForge.Models.Hms.PatientModel;
using SkyForge.Models.Hms.SharedEnums;

namespace SkyForge.Models.Hms.AppointmentModel
{
    public class Appointment
    {
        public int Id { get; set; }

        public Guid CompanyId { get; set; }
        public int? BranchId { get; set; }

        // Parties
        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; } = null!;

        public int? DepartmentId { get; set; }
        public Department? Department { get; set; }

        // When
        public DateTime AppointmentDate { get; set; }             // date part
        public TimeSpan SlotStart { get; set; }
        public TimeSpan SlotEnd { get; set; }

        public AppointmentType Type { get; set; } = AppointmentType.Scheduled;
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Booked;

        // Follow-up link (when Type = FollowUp)
        public int? ParentAppointmentId { get; set; }
        public Appointment? ParentAppointment { get; set; }

        // Snapshot of details at booking (in case doctor/patient data changes later)
        [MaxLength(200)] public string? ChiefComplaint { get; set; }
        [MaxLength(1000)] public string? Notes { get; set; }

        // Fees at booking time
        public decimal ConsultationFee { get; set; }

        // Timestamps for state transitions
        public DateTime? CheckedInAt { get; set; }
        public DateTime? CalledAt     { get; set; }
        public DateTime? StartedAt    { get; set; }               // InConsultation
        public DateTime? CompletedAt  { get; set; }
        public DateTime? CancelledAt  { get; set; }
        public DateTime? NoShowAt     { get; set; }

        [MaxLength(500)] public string? CancellationReason { get; set; }
        [MaxLength(500)] public string? RescheduleReason { get; set; }

        // Booked by
        public Guid? BookedByUserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public Guid? UpdatedByUserId { get; set; }

        // Navigation
        public QueueToken? QueueToken { get; set; }
    }
}