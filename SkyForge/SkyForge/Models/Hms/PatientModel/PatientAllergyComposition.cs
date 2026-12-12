namespace SkyForge.Models.Hms.PatientModel
{
    /// <summary>
    /// Many-to-many join: an allergy can be linked to one or more drug compositions
    /// (from retailer/Composition) in addition to free-text AllergenName.
    /// </summary>
    public class PatientAllergyComposition
    {
        public int Id { get; set; }

        public int PatientAllergyId { get; set; }
        public PatientAllergy PatientAllergy { get; set; } = null!;

        public Guid CompositionId { get; set; }
        public SkyForge.Models.Retailer.CompositionModel.Composition Composition { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}