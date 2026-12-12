namespace SkyForge.DTOs.Hms.DoctorDto
{
    public class DoctorScheduleCreateRequest
    {
        public DayOfWeek DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public int SlotDurationMinutes { get; set; } = 15;
        public int MaxPatients { get; set; }
        public string? RoomNumber { get; set; }
        public string? Location { get; set; }
        public DateTime? ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
    }
}