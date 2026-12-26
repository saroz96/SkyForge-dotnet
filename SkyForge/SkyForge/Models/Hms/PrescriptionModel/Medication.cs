using System.ComponentModel.DataAnnotations;
using SkyForge.Models.Retailer.CompositionModel;
using SkyForge.Models.Retailer.Items;

namespace SkyForge.Models.Hms.PrescriptionModel
{
    public enum MedicationForm
    {
        Tablet, Capsule, Syrup, Suspension, Injection, Infusion,
        Cream, Ointment, Drops, Inhaler, Suppository, Patch, Other
    }

    public class Medication
    {
        public int Id { get; set; }

        [MaxLength(40)] public string RxNormCui { get; set; } = "";
        [MaxLength(300)] public string Name { get; set; } = "";   // "Amoxicillin 500 MG Oral Capsule"
        [MaxLength(200)] public string? GenericName { get; set; }       // "amoxicillin"
        [MaxLength(20)] public string? AtcCode { get; set; }         // "J01CA04"

        public MedicationForm Form { get; set; }
        [MaxLength(50)] public string Strength { get; set; } = "";     // "500 mg"
        [MaxLength(30)] public string? Route { get; set; }           // "Oral"

        public bool IsControlled { get; set; }
        public bool IsAvailableLocally { get; set; } = true;
        public bool IsPregnancyRisk { get; set; }
        public bool IsPediatricSafe { get; set; } = true;
        public bool IsActive { get; set; } = true;

        [MaxLength(500)] public string? AllergyClass { get; set; }      // "penicillin", "sulfonamide", "nsaid"
        public Guid? CompositionId { get; set; }
        public Composition? Composition { get; set; }

        public Guid? ItemId { get; set; }
        public Item? Item { get; set; }

        // ✅ auto-created rows start unreviewed
        public bool NeedsReview { get; set; } = false;
    }
}