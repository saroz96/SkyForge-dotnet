using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SkyForge.Models.Retailer.Purchase
{
    [Table("purchase_bill_item_import_components")]
    public class PurchaseBillItemImportComponent
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; }

        [Required]
        [Column("purchase_bill_item_id")]
        public Guid PurchaseBillItemId { get; set; }

        [ForeignKey("PurchaseBillItemId")]
        public PurchaseBillItem PurchaseBillItem { get; set; } = null!;

        [Required]
        [Column("component_id")]
        public Guid ComponentId { get; set; }

        [ForeignKey("ComponentId")]
        public ImportCostComponent Component { get; set; } = null!;

        [Column("allocated_amount")]
        [Precision(18, 2)]
        public decimal AllocatedAmount { get; set; }
    }
}