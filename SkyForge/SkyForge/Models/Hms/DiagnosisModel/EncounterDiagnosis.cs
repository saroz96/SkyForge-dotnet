using System.ComponentModel.DataAnnotations;
using SkyForge.Models.Hms.EncounterModel;

namespace SkyForge.Models.Hms.DiagnosisModel
{
    public enum DiagnosisType      { Primary, Secondary, Differential, RuleOut }
    public enum DiagnosisCertainty { Suspected, Provisional, Confirmed, RuledOut }

    public class EncounterDiagnosis
    {
        public int Id { get; set; }

        public int EncounterId { get; set; }
        public Encounter Encounter { get; set; } = null!;

        public int? DiagnosisCodeId { get; set; }
        public DiagnosisCode? DiagnosisCode { get; set; }

        // Snapshot — never rely on the catalog for display
        [MaxLength(20)]  public string? Code    { get; set; }
        [MaxLength(20)]  public string? System  { get; set; }
        [MaxLength(500)] public string  Description { get; set; } = "";

        public DiagnosisType      Type      { get; set; } = DiagnosisType.Primary;
        public DiagnosisCertainty Certainty { get; set; } = DiagnosisCertainty.Confirmed;

        public DateTime? OnsetDate { get; set; }
        [MaxLength(1000)] public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}