namespace SkyForge.Models.Hms.PrescriptionModel
{
    public class PrescriptionSequence
    {
        public int Id { get; set; }
        public Guid CompanyId { get; set; }
        public int LastNumber { get; set; }
        public int Year { get; set; }   // reset per year
    }
}