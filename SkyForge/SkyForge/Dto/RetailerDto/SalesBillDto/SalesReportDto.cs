namespace SkyForge.Dto.RetailerDto.SalesBillDto
{
    public class SalesReportRequestDTO
    {
        public Guid CompanyId { get; set; }
        public Guid FiscalYearId { get; set; }
        public DateTime FromDate { get; set; }   // English date (inclusive)
        public DateTime ToDate { get; set; }     // English date (inclusive, end-of-day)
        public string? PaymentMode { get; set; } // optional: "cash" | "credit"
        public Guid? AccountId { get; set; }     // optional: filter by party
        public bool? IsVatExempt { get; set; }   // optional
    }

    public class SalesReportRowDTO
    {
        public Guid BillId { get; set; }
        public string BillNumber { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public DateTime TransactionDate { get; set; }
        public string? NepaliDate { get; set; }
        public string? PaymentMode { get; set; }
        public string? AccountName { get; set; }
        public decimal SubTotal { get; set; }
        public decimal NonVatSales { get; set; }
        public decimal TaxableAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal VatAmount { get; set; }
        public decimal RoundOffAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal CashReceivedAmount { get; set; }
        public decimal CashRemainingAmount { get; set; }
        public string? CashSettlementStatus { get; set; }
        public bool IsVatExempt { get; set; }
        public int ItemCount { get; set; }
        public string? CreatedBy { get; set; }
    }

    public class SalesReportSummaryDTO
    {
        public int BillCount { get; set; }
        public decimal TotalSubTotal { get; set; }
        public decimal TotalNonVatSales { get; set; }
        public decimal TotalTaxableAmount { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalVatAmount { get; set; }
        public decimal TotalRoundOff { get; set; }
        public decimal GrandTotal { get; set; }
        public decimal TotalCashReceived { get; set; }
        public decimal TotalCashRemaining { get; set; }
        public decimal CashSalesTotal { get; set; }
        public decimal CreditSalesTotal { get; set; }
    }

    public class SalesReportResponseDTO
    {
        public SalesReportRequestDTO Filter { get; set; } = new();
        public SalesReportSummaryDTO Summary { get; set; } = new();
        public List<SalesReportRowDTO> Rows { get; set; } = new();

        // Optional: daily breakdown for charting
        public List<SalesDailyBreakdownDTO> DailyBreakdown { get; set; } = new();
    }

    public class SalesDailyBreakdownDTO
    {
        public DateTime Date { get; set; }
        public int BillCount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal VatAmount { get; set; }
    }
}