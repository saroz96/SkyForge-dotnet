using System.ComponentModel.DataAnnotations;
using SkyForge.Models.Hms.SharedEnums;

namespace SkyForge.Models.Hms.DoctorModel
{
    public class DoctorSchedule
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; } = null!;

        public Guid CompanyId { get; set; }
        public int? BranchId { get; set; }

        // DayOfWeek: 0=Sunday … 6=Saturday (Nepal's week starts Sunday)
        public DayOfWeek DayOfWeek { get; set; }

        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public int SlotDurationMinutes { get; set; } = 15;
        public int MaxPatients { get; set; }

        [MaxLength(100)] public string? RoomNumber { get; set; }
        [MaxLength(100)] public string? Location { get; set; }   // "OPD Block A"

        public ScheduleStatus Status { get; set; } = ScheduleStatus.Active;

        // Optional validity window
        public DateTime? ValidFrom { get; set; }
        public DateTime? ValidTo   { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}