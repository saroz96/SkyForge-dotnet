using System.ComponentModel.DataAnnotations;

namespace SkyForge.Dto.RetailerDto.PurchaseBillDto
{
    /// <summary>
    /// Master definition returned by the import cost component API.
    /// Used by AddPurchase.jsx to render the import cost rows.
    /// </summary>
    public class ImportCostComponentDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Code { get; set; }
        public string ComponentType { get; set; } = "Expense";

        public bool IsVatApplicable { get; set; }
        public bool IsCapitalizable { get; set; }
        public bool IncludeInCifValue { get; set; }
        public string CalculationBasis { get; set; } = "Cif";
        public bool IncludeInVatBase { get; set; }
        public bool IsSystem { get; set; }
        public bool IsActive { get; set; } = true;
        public int SortOrder { get; set; }

        public Guid? DefaultAccountId { get; set; }
        public Guid? PayableAccountId { get; set; }
        public string? DefaultAccountName { get; set; }
        public string? PayableAccountName { get; set; }
    }

    /// <summary>
    /// Input model for creating/updating an import cost component master.
    /// </summary>
    public class ImportCostComponentInputDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(50)]
        public string? Code { get; set; }

        [StringLength(50)]
        public string ComponentType { get; set; } = "Expense";

        public bool IsVatApplicable { get; set; }
        public bool IsCapitalizable { get; set; } = true;
        public bool IncludeInCifValue { get; set; }
        public string? CalculationBasis { get; set; } = "Cif";
        public bool IncludeInVatBase { get; set; }
        public bool IsActive { get; set; } = true;
        public int SortOrder { get; set; }

        public Guid? DefaultAccountId { get; set; }
        public Guid? PayableAccountId { get; set; }
    }

    /// <summary>
    /// One component amount sent from AddPurchase.jsx.
    /// </summary>
    public class ImportComponentInputDto
    {
        [Required]
        public Guid ComponentId { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Amount { get; set; }

        [Range(0, 100)]
        public decimal? Percentage { get; set; }

        [StringLength(200)]
        public string? Remarks { get; set; }
    }

    /// <summary>
    /// Result returned after saving components and recalculating landed cost.
    /// </summary>
    public class ImportComponentSaveResultDto
    {
        public Guid PurchaseBillId { get; set; }
        public int ComponentsSaved { get; set; }
        public decimal TotalCapitalizedCost { get; set; }
        public decimal TotalImportVat { get; set; }
        public List<ItemLandedCostDto> Items { get; set; } = new();
    }

    public class ItemLandedCostDto
    {
        public Guid PurchaseBillItemId { get; set; }
        public decimal ItemCifShare { get; set; }
        public decimal AllocatedCapitalized { get; set; }
        public decimal AllocatedImportVat { get; set; }
        public decimal LandedCostPerUnit { get; set; }
    }

    /// <summary>
    /// Result of the default-component seeding endpoint.
    /// </summary>
    public class ImportComponentSeedResultDto
    {
        public int CreatedCount { get; set; }
        public List<ImportCostComponentDto> Components { get; set; } = new();
    }
}
