using SkyForge.Models.AccountModel;
using SkyForge.Models.CompanyModel;
using SkyForge.Models.FiscalYearModel;
using SkyForge.Models.Retailer.SettingsModel;
using SkyForge.Models.UnitModel;
using SkyForge.Models.UserModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SkyForge.Models.Retailer.Purchase
{
    [Table("purchase_bills")]
    public class PurchaseBill
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; }

        [Required]
        [Column("company_id")]
        public Guid CompanyId { get; set; }

        [ForeignKey("CompanyId")]
        public Company Company { get; set; } = null!;

        [Column("first_printed")]
        public bool FirstPrinted { get; set; } = false;

        [Column("print_count")]
        public int PrintCount { get; set; } = 0;

        [Column("purchase_sales_type")]
        [StringLength(50)]
        public string? PurchaseSalesType { get; set; }

        [Column("type")]
        [StringLength(50)]
        public string? Type { get; set; }

        [Column("original_copies")]
        public int OriginalCopies { get; set; } = 1;

        [Required]
        [Column("user_id")]
        public Guid UserId { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; } = null!;

        [Required]
        [Column("bill_number")]
        [StringLength(100)]
        public string BillNumber { get; set; } = string.Empty;

        [Column("party_bill_number")]
        [StringLength(100)]
        public string? PartyBillNumber { get; set; }

        [Column("account_id")]
        public Guid? AccountId { get; set; }

        [ForeignKey("AccountId")]
        public Account? Account { get; set; }

        [Column("vat_account_id")]
        public Guid? VatAccountId { get; set; }

        [ForeignKey("VatAccountId")]
        public Account? VatAccount { get; set; }

        [Column("purchase_account_id")]
        public Guid? PurchaseAccountId { get; set; }

        [ForeignKey("PurchaseAccountId")]
        public Account? PurchaseAccount { get; set; }

        [Column("round_off_account_id")]
        public Guid? RoundOffAccountId { get; set; }

        [ForeignKey("RoundOffAccountId")]
        public Account? RoundOffAccount { get; set; }

        [Column("unit_id")]
        public Guid? UnitId { get; set; }

        [ForeignKey("UnitId")]
        public Unit? Unit { get; set; }

        [Column("settings_id")]
        public Guid? SettingsId { get; set; }

        [ForeignKey("SettingsId")]
        public Settings? Settings { get; set; }

        [Required]
        [Column("fiscal_year_id")]
        public Guid FiscalYearId { get; set; }

        [ForeignKey("FiscalYearId")]
        public FiscalYear FiscalYear { get; set; } = null!;

        [Column("sub_total")]
        [Precision(18, 2)]
        public decimal? SubTotal { get; set; }

        [Column("non_vat_purchase")]
        [Precision(18, 2)]
        public decimal? NonVatPurchase { get; set; }

        [Column("taxable_amount")]
        [Precision(18, 2)]
        public decimal? TaxableAmount { get; set; }

        [Column("total_cc_amount")]
        [Precision(18, 2)]
        public decimal? TotalCcAmount { get; set; }

        [Column("discount_percentage")]
        [Precision(5, 2)]
        public decimal? DiscountPercentage { get; set; }

        [Column("discount_amount")]
        [Precision(18, 2)]
        public decimal? DiscountAmount { get; set; }

        [Column("vat_percentage")]
        [Precision(5, 2)]
        public decimal VatPercentage { get; set; } = 13;

        [Column("vat_amount")]
        [Precision(18, 2)]
        public decimal? VatAmount { get; set; }

        [Column("total_amount")]
        [Precision(18, 2)]
        public decimal? TotalAmount { get; set; }

        [Column("is_vat_exempt")]
        public bool IsVatExempt { get; set; } = false;

        [Column("is_vat_all")]
        [StringLength(50)]
        public string? IsVatAll { get; set; }

        [Column("round_off_amount")]
        [Precision(18, 2)]
        public decimal? RoundOffAmount { get; set; }

        [Column("payment_mode")]
        [StringLength(50)]
        public string? PaymentMode { get; set; }

        public string? NepaliDate { get; set; }
        public string? TransactionDateNepali { get; set; }

        [Column("date")]
        public DateTime Date { get; set; }

        [Column("transaction_date")]
        public DateTime TransactionDate { get; set; }

        // ===== IMPORT SUPPORT =====
        [Column("is_import")]
        public bool IsImport { get; set; } = false;

        [Column("import_country")]
        [StringLength(100)]
        public string? ImportCountry { get; set; }

        [Column("import_declaration_no")]
        [StringLength(100)]
        public string? ImportDeclarationNo { get; set; }

        [Column("declaration_date")]
        public DateTime? DeclarationDate { get; set; }

        [Column("port_of_loading")]
        [StringLength(100)]
        public string? PortOfLoading { get; set; }

        [Column("port_of_discharge")]
        [StringLength(100)]
        public string? PortOfDischarge { get; set; }

        [Column("vessel_or_flight_no")]
        [StringLength(100)]
        public string? VesselOrFlightNo { get; set; }

        [Column("shipping_bill_no")]
        [StringLength(100)]
        public string? ShippingBillNo { get; set; }

        [Column("foreign_currency")]
        [StringLength(10)]
        public string? ForeignCurrency { get; set; }

        [Column("foreign_cif_amount")]
        [Precision(18, 2)]
        public decimal? ForeignCifAmount { get; set; }

        [Column("exchange_rate")]
        [Precision(18, 4)]
        public decimal? ExchangeRate { get; set; }

        [Column("cif_value")]
        [Precision(18, 2)]
        public decimal? CifValue { get; set; }

        public virtual ICollection<PurchaseBillItem> Items { get; set; } = new List<PurchaseBillItem>();

        public virtual ICollection<PurchaseBillImportComponent> ImportComponents { get; set; } = new List<PurchaseBillImportComponent>();

        // Index for unique constraint
        [Index("IX_PurchaseBill_BillNumber_Company_FiscalYear", IsUnique = true,
            Name = "IX_PurchaseBill_BillNumber_Company_FiscalYear")]
        public class PurchaseBillIndex
        {
            [Column("bill_number")]
            public string BillNumber { get; set; } = string.Empty;

            [Column("company_id")]
            public Guid CompanyId { get; set; }

            [Column("fiscal_year_id")]
            public Guid FiscalYearId { get; set; }
        }
    }
}
