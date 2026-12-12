namespace SkyForge.Models.Hms.DoctorModel
{
    public class DoctorDepartment
    {
        public int Id { get; set; }

        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; } = null!;

        public int DepartmentId { get; set; }
        public Department Department { get; set; } = null!;    // ← we'll create in Step 2

        public bool IsPrimary { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}