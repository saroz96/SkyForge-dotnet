using SkyForge.Models.Hms.DiagnosisModel;

namespace SkyForge.DTOs.Hms.DiagnosisDto
{
    public class DiagnosisCodeDto
    {
        public int Id { get; set; }
        public string System { get; set; } = "";
        public string Code { get; set; } = "";
        public string Display { get; set; } = "";
    }

    public class EncounterDiagnosisDto
    {
        public int Id { get; set; }
        public int? DiagnosisCodeId { get; set; }
        public string? Code { get; set; }
        public string? System { get; set; }
        public string Description { get; set; } = "";
        public DiagnosisType Type { get; set; }
        public DiagnosisCertainty Certainty { get; set; }
        public DateTime? OnsetDate { get; set; }
        public string? Notes { get; set; }
    }

    public class EncounterDiagnosisCreateDto
    {
        public int? DiagnosisCodeId { get; set; }
        public string Description { get; set; } = "";
        public DiagnosisType Type { get; set; } = DiagnosisType.Primary;
        public DiagnosisCertainty Certainty { get; set; } = DiagnosisCertainty.Confirmed;
        public DateTime? OnsetDate { get; set; }
        public string? Notes { get; set; }
    }
}