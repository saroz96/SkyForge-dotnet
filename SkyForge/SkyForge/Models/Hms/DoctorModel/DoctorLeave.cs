using System.ComponentModel.DataAnnotations;
using SkyForge.Models.Hms.SharedEnums;
namespace SkyForge.Models.Hms.DoctorModel
{
    public class DoctorLeave
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; } = null!;

        public Guid CompanyId { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsHalfDay { get; set; }
        public TimeSpan? HalfDayStart { get; set; }
        public TimeSpan? HalfDayEnd { get; set; }

        public LeaveType LeaveType { get; set; } = LeaveType.Casual;
        public LeaveStatus Status  { get; set; } = LeaveStatus.Pending;

        [MaxLength(500)] public string? Reason { get; set; }
        [MaxLength(500)] public string? RejectionReason { get; set; }

        public Guid? RequestedByUserId { get; set; }
        public Guid? ApprovedByUserId  { get; set; }
        public DateTime? ApprovedAt    { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}