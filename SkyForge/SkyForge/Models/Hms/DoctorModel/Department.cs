using System.ComponentModel.DataAnnotations;

namespace SkyForge.Models.Hms.DoctorModel
{
    public class Department
    {
        public int Id { get; set; }
        public Guid CompanyId { get; set; }
        public int? BranchId { get; set; }

        [MaxLength(100)] public string Name { get; set; } = null!;
        [MaxLength(20)]  public string Code { get; set; } = null!;   // OPD, IPD, LAB, RAD, PHARM
        [MaxLength(500)] public string? Description { get; set; }
        public bool IsClinical { get; set; } = true;
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<DoctorDepartment> Doctors { get; set; } = new List<DoctorDepartment>();
    }
}