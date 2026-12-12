using SkyForge.Models.Hms.DoctorModel;
using SkyForge.Models.Hms.PatientModel;
using SkyForge.Models.Hms.SharedEnums;

namespace SkyForge.DTOs.Hms.DoctorDto
{
    public class DoctorSearchRequest
    {
        public string? Query { get; set; }          // name/phone/email/code
        public int? DepartmentId { get; set; }
        public DoctorType? DoctorType { get; set; }
        public bool? IsActive { get; set; }
        public Gender? Gender { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    public class DoctorSearchResult
    {
        public List<DoctorListItemDto> Items { get; set; } = new();
        public int Total { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}