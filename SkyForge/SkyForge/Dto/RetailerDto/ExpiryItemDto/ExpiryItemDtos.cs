namespace SkyForge.Dto.RetailerDto.ExpiryItemDto
{
    public class ExpiryItemResponseDto
    {
        public bool Success { get; set; }
        public ExpiryItemDataDto Data { get; set; } = new();
    }

    public class ExpiryItemDataDto
    {
        public List<ExpiryItemRowDto> Items { get; set; } = new();
        public ExpiryItemTotalsDto Totals { get; set; } = new();
        public CompanyInfoDto Company { get; set; } = new();
        public FiscalYearInfoDto? CurrentFiscalYear { get; set; }
        public string CurrentCompanyName { get; set; } = string.Empty;
        public string CompanyDateFormat { get; set; } = "english";
        public bool VatEnabled { get; set; }
        public bool IsVatExempt { get; set; }
        public bool IsAdminOrSupervisor { get; set; }
        public ExpiryItemSummaryDto Summary { get; set; } = new();
    }

    public class ExpiryItemRowDto
    {
        public Guid StockEntryId { get; set; }
        public Guid ItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public string? CategoryName { get; set; }
        public string? UnitName { get; set; }
        public string BatchNumber { get; set; } = string.Empty;
        public string? NepaliDate { get; set; }
        public DateTime Date { get; set; }
        public DateOnly ExpiryDate { get; set; }
        public string ExpiryDateAd { get; set; } = string.Empty;
        public string ExpiryDateBs { get; set; } = string.Empty;
        public int DaysUntilExpiry { get; set; }
        public string ExpiryStatus { get; set; } = string.Empty; // expired/danger/warning/safe
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal PuPrice { get; set; }
        public decimal Mrp { get; set; }
        public decimal RiskValue { get; set; }
        public string? StoreName { get; set; }
        public string? RackName { get; set; }
        public Guid? StoreId { get; set; }
        public Guid? RackId { get; set; }
        public string? UserName { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ExpiryItemTotalsDto
    {
        public int TotalItems { get; set; }
        public decimal TotalQuantity { get; set; }
        public decimal TotalRiskValue { get; set; }
        public decimal TotalMrpValue { get; set; }
        public decimal TotalPurchaseValue { get; set; }
    }

    public class ExpiryItemSummaryDto
    {
        public int ExpiredCount { get; set; }
        public int DangerCount { get; set; }
        public int WarningCount { get; set; }
        public int TotalCount { get; set; }
    }

    public class ExpiryItemQueryDto
    {
        public string? FromDate { get; set; }      // AD yyyy-MM-dd
        public string? ToDate { get; set; }        // AD yyyy-MM-dd
        public string? Search { get; set; }
        public string? ExpiryStatus { get; set; }  // all | expired | danger | warning
        public Guid? CategoryId { get; set; }
        public Guid? StoreId { get; set; }
        public Guid? RackId { get; set; }
        public int Page { get; set; } = 1;
        public int Limit { get; set; } = 500;
    }

    public class CompanyInfoDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Pan { get; set; }
        public string? Phone { get; set; }
        public string? DateFormat { get; set; }
        public bool VatEnabled { get; set; }
        public bool IsVatExempt { get; set; }
    }

    public class FiscalYearInfoDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string? StartDateNepali { get; set; }
        public string? EndDateNepali { get; set; }
        public bool IsActive { get; set; }
    }
}