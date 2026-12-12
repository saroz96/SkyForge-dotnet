using System.ComponentModel.DataAnnotations;
using SkyForge.Models.Hms.SharedEnums;     // for QueueStatus and PriorityLevel enums

namespace SkyForge.Models.Hms.AppointmentModel
{
    public class QueueToken
    {
        public int Id { get; set; }
        public Guid CompanyId { get; set; }
        public int? BranchId { get; set; }

        public int AppointmentId { get; set; }
        public Appointment Appointment { get; set; } = null!;

        public int DoctorId { get; set; }
        public int PatientId { get; set; }

        public DateTime QueueDate { get; set; }        // date part
        public int TokenNumber { get; set; }           // resets daily
        [MaxLength(20)] public string TokenDisplay { get; set; } = null!;   // "A-15", "D-03"

        public QueueStatus Status { get; set; } = QueueStatus.Waiting;
        public PriorityLevel Priority { get; set; } = PriorityLevel.Normal;
        [MaxLength(500)] public string? PriorityReason { get; set; }

        // State timestamps
        public DateTime EnqueuedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CalledAt        { get; set; }
        public DateTime? InConsultationAt { get; set; }
        public DateTime? CompletedAt     { get; set; }

        public Guid? CalledByUserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}