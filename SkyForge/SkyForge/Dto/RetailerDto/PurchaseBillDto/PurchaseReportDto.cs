using System;

namespace SkyForge.Dto.RetailerDto.PurchaseBillDto
{
    public class PurchaseReportRequestDTO
    {
        public Guid CompanyId { get; set; }
        public Guid FiscalYearId { get; set; }
        public DateTime FromDate { get; set; }     // AD date, inclusive
        public DateTime ToDate { get; set; }       // AD date, inclusive
        public string? PaymentMode { get; set; }   // "cash" | "credit" | null
        public bool? IsVatExempt { get; set; }     // null = all
        public bool? IsImport { get; set; }        // null = all, true = import-only
    }

    public class PurchaseReportRowDTO
    {
        public Guid BillId { get; set; }
        public string BillNumber { get; set; } = string.Empty;
        public string? PartyBillNumber { get; set; }
        public DateTime Date { get; set; }
        public DateTime TransactionDate { get; set; }
        public string? NepaliDate { get; set; }
        public string? PaymentMode { get; set; }
        public string? AccountName { get; set; }
        public decimal SubTotal { get; set; }
        public decimal NonVatPurchase { get; set; }
        public decimal TaxableAmount { get; set; }
        public decimal TotalCcAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal VatAmount { get; set; }
        public decimal RoundOffAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public bool IsVatExempt { get; set; }
        public bool IsImport { get; set; }
        public string? ImportCountry { get; set; }
        public decimal? CifValue { get; set; }
        public int ItemCount { get; set; }
        public string? CreatedBy { get; set; }
    }

    public class PurchaseReportSummaryDTO
    {
        public int BillCount { get; set; }
        public decimal TotalSubTotal { get; set; }
        public decimal TotalNonVatPurchase { get; set; }
        public decimal TotalTaxableAmount { get; set; }
        public decimal TotalCcAmount { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalVatAmount { get; set; }
        public decimal TotalRoundOff { get; set; }
        public decimal GrandTotal { get; set; }
        public decimal CashPurchaseTotal { get; set; }
        public decimal CreditPurchaseTotal { get; set; }
        public decimal ImportTotal { get; set; }
        public decimal LocalTotal { get; set; }
    }

    public class PurchaseDailyBreakdownDTO
    {
        public DateTime Date { get; set; }
        public int BillCount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal VatAmount { get; set; }
    }

    public class PurchaseReportResponseDTO
    {
        public PurchaseReportRequestDTO Filter { get; set; } = new();
        public PurchaseReportSummaryDTO Summary { get; set; } = new();
        public List<PurchaseReportRowDTO> Rows { get; set; } = new();
        public List<PurchaseDailyBreakdownDTO> DailyBreakdown { get; set; } = new();
    }
}