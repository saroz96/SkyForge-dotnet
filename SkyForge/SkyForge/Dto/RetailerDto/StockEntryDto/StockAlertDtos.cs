namespace SkyForge.Dto.RetailerDto.StockEntryDto
{
    public class StockAlertResponseDto
    {
        public bool Success { get; set; }
        public StockAlertSummaryDto Summary { get; set; } = new();
        public List<StockShortageAlertDto> StockShortages { get; set; } = new();
        public List<OverstockAlertDto> Overstocks { get; set; } = new();
        public List<ExpiryAlertDto> ExpiryAlerts { get; set; } = new();
        public AlertMetadataDto Metadata { get; set; } = new();
    }

    public class StockAlertSummaryDto
    {
        public int TotalItems { get; set; }
        public int ShortageCount { get; set; }
        public int OverstockCount { get; set; }
        public int ExpiryCount { get; set; }
        public int ExpiredCount { get; set; }
        public int DangerExpiryCount { get; set; }
        public int WarningExpiryCount { get; set; }
        public decimal TotalShortageValue { get; set; }
        public decimal TotalOverstockValue { get; set; }
        public decimal TotalExpiryRiskValue { get; set; }
        public int CriticalShortageCount { get; set; }
        public int OutOfStockCount { get; set; }
    }

    public class StockShortageAlertDto
    {
        public Guid ItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public string? CategoryName { get; set; }
        public string? UnitName { get; set; }
        public decimal CurrentStock { get; set; }
        public decimal ReorderLevel { get; set; }
        public decimal MinStock { get; set; }
        public decimal NeededStock { get; set; }
        public decimal Price { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal ShortageValue { get; set; }
        public string Severity { get; set; } = "warning"; // 'out_of_stock', 'critical', 'warning'
        public string AlertType { get; set; } = "shortage";
    }

    public class OverstockAlertDto
    {
        public Guid ItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public string? CategoryName { get; set; }
        public string? UnitName { get; set; }
        public decimal CurrentStock { get; set; }
        public decimal MaxStock { get; set; }
        public decimal ReorderLevel { get; set; }
        public decimal ExcessStock { get; set; }
        public decimal Price { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal ExcessValue { get; set; }
        public string Severity { get; set; } = "warning"; // 'critical', 'warning'
        public string AlertType { get; set; } = "overstock";
    }

    public class ExpiryAlertDto
    {
        public Guid StockEntryId { get; set; }
        public Guid ItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public string BatchNumber { get; set; } = string.Empty;
        public DateOnly ExpiryDate { get; set; }
        public int DaysUntilExpiry { get; set; }
        public string ExpiryStatus { get; set; } = string.Empty; // 'expired', 'danger', 'warning', 'safe'
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal RiskValue { get; set; }
        public string? StoreName { get; set; }
        public string? RackName { get; set; }
        public Guid? StoreId { get; set; }
        public Guid? RackId { get; set; }
        public string Severity { get; set; } = "warning"; // 'expired', 'danger', 'warning'
    }

    public class AlertMetadataDto
    {
        public Guid CompanyId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public Guid? FiscalYearId { get; set; }
        public string? FiscalYearName { get; set; }
        public string DateFormat { get; set; } = "english";
        public bool VatEnabled { get; set; }
        public DateTime GeneratedAt { get; set; }
        public string? NepaliDate { get; set; }
    }

    public class StockAlertQueryDto
    {
        public string? CategoryId { get; set; }
        public string? Search { get; set; }
        public string? AlertType { get; set; } // 'all', 'shortage', 'overstock', 'expiry', 'expired'
        public string? Severity { get; set; } // 'all', 'critical', 'warning', 'danger', 'expired', 'out_of_stock'
        public string? ExpiryStatus { get; set; } // 'all', 'expired', 'danger', 'warning'
        public Guid? StoreId { get; set; }
        public Guid? RackId { get; set; }
        public bool IncludeZeroStock { get; set; } = true;
        public int Page { get; set; } = 1;
        public int Limit { get; set; } = 100;
    }
}