using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SkyForge.Models.Retailer.Purchase
{
    [Table("purchase_bill_import_components")]
    public class PurchaseBillImportComponent
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; }

        [Required]
        [Column("purchase_bill_id")]
        public Guid PurchaseBillId { get; set; }

        [ForeignKey("PurchaseBillId")]
        public PurchaseBill PurchaseBill { get; set; } = null!;

        [Required]
        [Column("component_id")]
        public Guid ComponentId { get; set; }

        [ForeignKey("ComponentId")]
        public ImportCostComponent Component { get; set; } = null!;

        [Column("amount")]
        [Precision(18, 2)]
        public decimal Amount { get; set; }

        [Column("percentage")]
        [Precision(5, 2)]
        public decimal? Percentage { get; set; }

        [Column("basis_amount")]
        [Precision(18, 2)]
        public decimal? BasisAmount { get; set; }

        [Column("remarks")]
        [StringLength(200)]
        public string? Remarks { get; set; }
    }
}