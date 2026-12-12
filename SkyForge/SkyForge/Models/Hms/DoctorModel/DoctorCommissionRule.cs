using System.ComponentModel.DataAnnotations;
using SkyForge.Models.Hms.SharedEnums;

namespace SkyForge.Models.Hms.DoctorModel
{
    public class DoctorCommissionRule
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; } = null!;

        public Guid CompanyId { get; set; }

        public CommissionType Type { get; set; }
        public decimal Value { get; set; }         // 30 for 30%, or fixed amount

        // Optional scope — null means "applies to all"
        public int? DepartmentId { get; set; }
        public int? ServiceId { get; set; }

        public DateTime? EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}