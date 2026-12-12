using SkyForge.Models.Hms.DoctorModel;
using SkyForge.Models.Hms.SharedEnums;

namespace SkyForge.DTOs.Hms.DoctorDto
{
    public class DoctorCommissionRuleCreateRequest
    {
        public CommissionType Type { get; set; }
        public decimal Value { get; set; }
        public int? DepartmentId { get; set; }
        public int? ServiceId { get; set; }
        public DateTime? EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
    }

    public class DoctorCommissionRuleResponse
    {
        public int Id { get; set; }
        public CommissionType Type { get; set; }
        public decimal Value { get; set; }
        public int? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public int? ServiceId { get; set; }
        public string? ServiceName { get; set; }
        public DateTime? EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public bool IsActive { get; set; }
    }
}