using System.ComponentModel.DataAnnotations;

namespace SkyForge.Models.Hms.DiagnosisModel
{
    public class DiagnosisCode
    {
        public int Id { get; set; }

        [MaxLength(20)]  public string System  { get; set; } = "ICD-10";  // "ICD-10" | "SNOMED-CT"
        [MaxLength(20)]  public string Code    { get; set; } = "";       // "E11.9"
        [MaxLength(500)] public string Display { get; set; } = "";       // "Type 2 diabetes mellitus..."

        public bool IsActive { get; set; } = true;
    }
}