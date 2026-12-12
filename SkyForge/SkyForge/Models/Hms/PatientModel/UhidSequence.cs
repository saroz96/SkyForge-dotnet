namespace SkyForge.Models.Hms.PatientModel
{
    public class UhidSequence
    {
        public int Id { get; set; }
        public Guid CompanyId { get; set; }
        public long LastNumber { get; set; }
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}