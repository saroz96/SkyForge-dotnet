using System.ComponentModel.DataAnnotations;
using SkyForge.Models.Hms.SharedEnums;

namespace SkyForge.Models.Hms.PatientModel
{
    public class PatientAddress
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public AddressType Type { get; set; }
        [MaxLength(300)] public string AddressLine1 { get; set; } = null!;
        [MaxLength(300)] public string? AddressLine2 { get; set; }
        [MaxLength(100)] public string? City { get; set; }
        [MaxLength(100)] public string? District { get; set; }
        [MaxLength(100)] public string? State { get; set; }
        [MaxLength(20)]  public string? PostalCode { get; set; }
        [MaxLength(100)] public string? Country { get; set; }
        public bool IsPrimary { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}