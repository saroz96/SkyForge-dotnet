namespace SkyForge.Models.Hms.EncounterModel
{
    public class VitalSigns
    {
        public int Id { get; set; }
        public int EncounterId { get; set; }
        public Encounter Encounter { get; set; } = null!;

        public int? SystolicBP { get; set; }
        public int? DiastolicBP { get; set; }
        public int? Pulse { get; set; }
        public decimal? Temperature { get; set; }
        public int? RespiratoryRate { get; set; }
        public int? SpO2 { get; set; }
        public decimal? HeightCm { get; set; }
        public decimal? WeightKg { get; set; }
        public decimal? Bmi { get; set; }

        public Guid RecordedByUserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}