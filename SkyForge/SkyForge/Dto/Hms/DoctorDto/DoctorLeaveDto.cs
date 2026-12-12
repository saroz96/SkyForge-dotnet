using SkyForge.Models.Hms.DoctorModel;
using SkyForge.Models.Hms.SharedEnums;

namespace SkyForge.DTOs.Hms.DoctorDto
{
    public class DoctorLeaveCreateRequest
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsHalfDay { get; set; }
        public TimeSpan? HalfDayStart { get; set; }
        public TimeSpan? HalfDayEnd { get; set; }
        public LeaveType LeaveType { get; set; } = LeaveType.Casual;
        public string? Reason { get; set; }
    }

    public class DoctorLeaveDecisionRequest
    {
        public bool Approve { get; set; }
        public string? RejectionReason { get; set; }
    }
}