using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SkyForge.Models.AccountModel;

namespace SkyForge.Models.Retailer.Purchase
{
    [Table("import_cost_components")]
    public class ImportCostComponent
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; }

        [Required]
        [Column("company_id")]
        public Guid CompanyId { get; set; }

        [Required]
        [Column("name")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Column("code")]
        [StringLength(50)]
        public string? Code { get; set; }

        [Required]
        [Column("component_type")]
        [StringLength(50)]
        public string ComponentType { get; set; } = "Expense";

        [Column("is_vat_applicable")]
        public bool IsVatApplicable { get; set; } = false;

        [Column("is_capitalizable")]
        public bool IsCapitalizable { get; set; } = true;

        [Column("include_in_cif_value")]
        public bool IncludeInCifValue { get; set; } = false;

        /// <summary>
        /// Percentage base used when this component is entered as a percentage.
        /// Cif = CIF only, CifPlusCustoms = CIF + customs duty,
        /// VatBase = CIF + customs duty + excise duty + other VAT-base charges.
        /// </summary>
        [Column("calculation_basis")]
        [StringLength(30)]
        public string CalculationBasis { get; set; } = "Cif";

        /// <summary>
        /// Whether this component forms part of the assessable value on which
        /// Import VAT is charged. Duty, excise and other customs charges are true;
        /// Import VAT itself is false.
        /// </summary>
        [Column("include_in_vat_base")]
        public bool IncludeInVatBase { get; set; } = false;

        [Column("is_system")]
        public bool IsSystem { get; set; } = false;

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("sort_order")]
        public int SortOrder { get; set; } = 0;

        [Column("default_account_id")]
        public Guid? DefaultAccountId { get; set; }

        [ForeignKey("DefaultAccountId")]
        public Account? DefaultAccount { get; set; }

        /// <summary>
        /// Optional liability account. When configured, credit purchases credit this
        /// account instead of the supplier for this component. Cash purchases credit cash.
        /// </summary>
        [Column("payable_account_id")]
        public Guid? PayableAccountId { get; set; }

        [ForeignKey("PayableAccountId")]
        public Account? PayableAccount { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}