using System.ComponentModel.DataAnnotations;

namespace SkyForge.Models.Hms.AppointmentModel
{
    public class AppointmentAuditLog
    {
        public int Id { get; set; }
        public int AppointmentId { get; set; }

        [MaxLength(50)] public string Action { get; set; } = null!;   // Created, Confirmed, CheckedIn, Called, Completed, Cancelled, NoShow, PriorityChanged, Rescheduled
        [MaxLength(1000)] public string? Details { get; set; }

        public Guid? UserId { get; set; }
        [MaxLength(100)] public string? UserName { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}