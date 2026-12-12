using System.ComponentModel.DataAnnotations;

namespace SkyForge.DTOs.Hms.DoctorDto
{
    public class DoctorUpdateDto : DoctorCreateDto
    {
        [Required] public int Id { get; set; }
        public string? InactiveReason { get; set; }
    }
}