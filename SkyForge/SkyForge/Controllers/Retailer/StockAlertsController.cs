using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkyForge.Data;
using SkyForge.Dto.RetailerDto.StockEntryDto;
using SkyForge.Models.CompanyModel;
using SkyForge.Models.Retailer.Items;
using System.Security.Claims;

namespace SkyForge.Controllers.Retailer
{
    [Route("api/retailer")]
    [ApiController]
    [Authorize]
    public class StockAlertsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<StockAlertsController> _logger;

        public StockAlertsController(
            ApplicationDbContext context,
            ILogger<StockAlertsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// GET: api/retailer/stock-alerts
        /// Returns stock shortage, overstock and near-expiry alerts.
        /// Expiry data is read directly from the stored ExpiryStatus / DaysUntilExpiry
        /// columns (maintained daily by the background job).
        /// </summary>
        [HttpGet("stock-alerts")]
        public async Task<IActionResult> GetStockAlerts([FromQuery] StockAlertQueryDto query)
        {
            try
            {
                _logger.LogInformation("=== GetStockAlerts Started ===");

                // 1. Extract claims
                var userId = User.FindFirst("userId")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var companyId = User.FindFirst("currentCompany")?.Value;
                var companyName = User.FindFirst("currentCompanyName")?.Value;
                var tradeTypeClaim = User.FindFirst("tradeType")?.Value;
                var fiscalYearIdClaim = User.FindFirst("currentFiscalYear")?.Value;

                // 2. Validate claims
                if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out _))
                {
                    return Unauthorized(new
                    {
                        success = false,
                        error = "Invalid user token. Please login again.",
                        redirectTo = "/login"
                    });
                }

                if (string.IsNullOrEmpty(companyId) || !Guid.TryParse(companyId, out Guid companyIdGuid))
                {
                    return BadRequest(new
                    {
                        success = false,
                        error = "No company selected. Please select a company first.",
                        redirectTo = "/user-dashboard"
                    });
                }

                if (string.IsNullOrEmpty(tradeTypeClaim) ||
                    !Enum.TryParse<TradeType>(tradeTypeClaim, out var tradeType) ||
                    tradeType != TradeType.Retailer)
                {
                    return StatusCode(403, new
                    {
                        success = false,
                        error = "Access denied. This is a Retailer-only feature.",
                        redirectTo = "/user-dashboard"
                    });
                }

                // 3. Company
                var company = await _context.Companies
                    .Where(c => c.Id == companyIdGuid)
                    .Select(c => new { c.Id, c.Name, c.DateFormat, c.VatEnabled })
                    .FirstOrDefaultAsync();

                if (company == null)
                {
                    return NotFound(new { success = false, error = "Company not found" });
                }

                // 4. Fiscal year
                Models.FiscalYearModel.FiscalYear? currentFiscalYear = null;
                if (!string.IsNullOrEmpty(fiscalYearIdClaim) && Guid.TryParse(fiscalYearIdClaim, out Guid fyId))
                {
                    currentFiscalYear = await _context.FiscalYears
                        .FirstOrDefaultAsync(f => f.Id == fyId && f.CompanyId == companyIdGuid);
                }
                if (currentFiscalYear == null)
                {
                    currentFiscalYear = await _context.FiscalYears
                        .FirstOrDefaultAsync(f => f.CompanyId == companyIdGuid && f.IsActive);
                }
                if (currentFiscalYear == null)
                {
                    currentFiscalYear = await _context.FiscalYears
                        .Where(f => f.CompanyId == companyIdGuid)
                        .OrderByDescending(f => f.StartDate)
                        .FirstOrDefaultAsync();
                }

                // 5. Shortage / Overstock (item-level, based on summed stock entries)
                var itemQuery = _context.Items
                    .Where(i => i.CompanyId == companyIdGuid && i.Status == "active");

                if (!string.IsNullOrWhiteSpace(query.CategoryId) && Guid.TryParse(query.CategoryId, out Guid catId))
                {
                    itemQuery = itemQuery.Where(i => i.CategoryId == catId);
                }

                if (!string.IsNullOrWhiteSpace(query.Search))
                {
                    var term = query.Search.Trim().ToLower();
                    itemQuery = itemQuery.Where(i =>
                        i.Name.ToLower().Contains(term) ||
                        i.BarcodeNumber.ToString().Contains(term) ||
                        i.UniqueNumber.ToString().Contains(term));
                }

                // Project only what's needed — stock summed in SQL
                var items = await itemQuery
                    .Select(i => new
                    {
                        i.Id,
                        i.Name,
                        CategoryName = i.Category != null ? i.Category.Name : null,
                        UnitName = i.Unit != null ? i.Unit.Name : null,
                        i.ReorderLevel,
                        i.MinStock,
                        i.MaxStock,
                        i.OpeningStock,
                        i.Price,
                        i.PuPrice,
                        CurrentStock = i.StockEntries.Any()
                            ? i.StockEntries.Sum(se => se.Quantity)
                            : i.OpeningStock
                    })
                    .ToListAsync();

                var shortages = new List<StockShortageAlertDto>();
                var overstocks = new List<OverstockAlertDto>();

                foreach (var item in items)
                {
                    decimal currentStock = item.CurrentStock;
                    decimal sellPrice = item.Price ?? 0;
                    decimal purchasePrice = item.PuPrice ?? 0;
                    decimal valuationPrice = purchasePrice > 0 ? purchasePrice : sellPrice;

                    // --- SHORTAGE ---
                    if (item.ReorderLevel > 0 && currentStock < item.ReorderLevel)
                    {
                        decimal needed = item.ReorderLevel - currentStock;
                        string severity = currentStock <= 0
                            ? "out_of_stock"
                            : currentStock <= item.MinStock
                                ? "critical"
                                : "warning";

                        shortages.Add(new StockShortageAlertDto
                        {
                            ItemId = item.Id,
                            ItemName = item.Name,
                            CategoryName = item.CategoryName,
                            UnitName = item.UnitName,
                            CurrentStock = currentStock,
                            ReorderLevel = item.ReorderLevel,
                            MinStock = item.MinStock,
                            NeededStock = needed,
                            Price = sellPrice,
                            PurchasePrice = purchasePrice,
                            ShortageValue = needed * valuationPrice,
                            Severity = severity,
                            AlertType = "shortage"
                        });
                    }

                    // --- OVERSTOCK ---
                    if (item.MaxStock > 0 && currentStock > item.MaxStock)
                    {
                        decimal excess = currentStock - item.MaxStock;
                        string severity = currentStock > item.MaxStock * 1.5m
                            ? "critical"
                            : "warning";

                        overstocks.Add(new OverstockAlertDto
                        {
                            ItemId = item.Id,
                            ItemName = item.Name,
                            CategoryName = item.CategoryName,
                            UnitName = item.UnitName,
                            CurrentStock = currentStock,
                            MaxStock = item.MaxStock,
                            ReorderLevel = item.ReorderLevel,
                            ExcessStock = excess,
                            Price = sellPrice,
                            PurchasePrice = purchasePrice,
                            ExcessValue = excess * valuationPrice,
                            Severity = severity,
                            AlertType = "overstock"
                        });
                    }
                }

                // 6. Expiry alerts — read stored ExpiryStatus / DaysUntilExpiry directly
                //    'safe' entries are excluded; only warning / danger / expired are alerts.
                var expiryQuery = _context.StockEntries
                    .Where(se => se.CompanyId == companyIdGuid
                                 && se.Quantity > 0
                                 && se.ExpiryStatus != "safe");

                if (query.StoreId.HasValue)
                    expiryQuery = expiryQuery.Where(se => se.StoreId == query.StoreId.Value);

                if (query.RackId.HasValue)
                    expiryQuery = expiryQuery.Where(se => se.RackId == query.RackId.Value);

                if (!string.IsNullOrWhiteSpace(query.ExpiryStatus) && query.ExpiryStatus != "all")
                {
                    var es = query.ExpiryStatus.ToLower();
                    expiryQuery = expiryQuery.Where(se => se.ExpiryStatus == es);
                }

                if (!string.IsNullOrWhiteSpace(query.Search))
                {
                    var term = query.Search.Trim().ToLower();
                    expiryQuery = expiryQuery.Where(se =>
                        se.Item.Name.ToLower().Contains(term) ||
                        (se.BatchNumber != null && se.BatchNumber.ToLower().Contains(term)));
                }

                if (!string.IsNullOrWhiteSpace(query.CategoryId) && Guid.TryParse(query.CategoryId, out Guid expiryCatId))
                {
                    expiryQuery = expiryQuery.Where(se => se.Item.CategoryId == expiryCatId);
                }

                var expiryAlerts = await expiryQuery
                    .OrderBy(se => se.DaysUntilExpiry)
                    .ThenBy(se => se.Item.Name)
                    .Select(se => new ExpiryAlertDto
                    {
                        StockEntryId = se.Id,
                        ItemId = se.ItemId,
                        ItemName = se.Item.Name,
                        BatchNumber = se.BatchNumber,
                        ExpiryDate = se.ExpiryDate,
                        DaysUntilExpiry = se.DaysUntilExpiry,
                        ExpiryStatus = se.ExpiryStatus,
                        Quantity = se.Quantity,
                        Price = se.Price,
                        PurchasePrice = se.PuPrice,
                        RiskValue = se.Quantity * (se.PuPrice > 0 ? se.PuPrice : se.Price),
                        StoreId = se.StoreId,
                        StoreName = se.Store != null ? se.Store.Name : null,
                        RackId = se.RackId,
                        RackName = se.Rack != null ? se.Rack.Name : null,
                        // Severity mirrors the stored ExpiryStatus ('expired' / 'danger' / 'warning')
                        Severity = se.ExpiryStatus
                    })
                    .ToListAsync();

                // 7. Filter by alertType
                if (!string.IsNullOrWhiteSpace(query.AlertType) && query.AlertType != "all")
                {
                    switch (query.AlertType.ToLower())
                    {
                        case "shortage":
                            overstocks.Clear();
                            expiryAlerts.Clear();
                            break;
                        case "overstock":
                            shortages.Clear();
                            expiryAlerts.Clear();
                            break;
                        case "expiry":
                        case "expired":
                            shortages.Clear();
                            overstocks.Clear();
                            break;
                    }
                }

                // 8. Filter by severity
                if (!string.IsNullOrWhiteSpace(query.Severity) && query.Severity != "all")
                {
                    var sev = query.Severity.ToLower();
                    shortages = shortages.Where(s => s.Severity == sev).ToList();
                    overstocks = overstocks.Where(o => o.Severity == sev).ToList();
                    expiryAlerts = expiryAlerts.Where(e => e.Severity == sev).ToList();
                }

                if (!query.IncludeZeroStock)
                {
                    shortages = shortages.Where(s => s.CurrentStock > 0).ToList();
                }

                // 9. Ordering (most severe first)
                shortages = shortages
                    .OrderBy(s => s.Severity == "out_of_stock" ? 0 : s.Severity == "critical" ? 1 : 2)
                    .ThenByDescending(s => s.NeededStock)
                    .ToList();

                overstocks = overstocks
                    .OrderBy(o => o.Severity == "critical" ? 0 : 1)
                    .ThenByDescending(o => o.ExcessStock)
                    .ToList();

                // expiryAlerts already ordered from DB (DaysUntilExpiry asc, then name)

                // 10. Summary
                var summary = new StockAlertSummaryDto
                {
                    TotalItems = items.Count,
                    ShortageCount = shortages.Count,
                    OverstockCount = overstocks.Count,
                    ExpiryCount = expiryAlerts.Count,
                    ExpiredCount = expiryAlerts.Count(e => e.ExpiryStatus == "expired"),
                    DangerExpiryCount = expiryAlerts.Count(e => e.ExpiryStatus == "danger"),
                    WarningExpiryCount = expiryAlerts.Count(e => e.ExpiryStatus == "warning"),
                    TotalShortageValue = shortages.Sum(s => s.ShortageValue),
                    TotalOverstockValue = overstocks.Sum(o => o.ExcessValue),
                    TotalExpiryRiskValue = expiryAlerts.Sum(e => e.RiskValue),
                    CriticalShortageCount = shortages.Count(s => s.Severity == "critical"),
                    OutOfStockCount = shortages.Count(s => s.Severity == "out_of_stock")
                };

                // 11. Pagination (per list)
                int page = query.Page < 1 ? 1 : query.Page;
                int limit = query.Limit < 1 ? 100 : Math.Min(query.Limit, 500);
                int skip = (page - 1) * limit;

                var pagedShortages = shortages.Skip(skip).Take(limit).ToList();
                var pagedOverstocks = overstocks.Skip(skip).Take(limit).ToList();
                var pagedExpiry = expiryAlerts.Skip(skip).Take(limit).ToList();

                // 12. Response
                var response = new StockAlertResponseDto
                {
                    Success = true,
                    Summary = summary,
                    StockShortages = pagedShortages,
                    Overstocks = pagedOverstocks,
                    ExpiryAlerts = pagedExpiry,
                    Metadata = new AlertMetadataDto
                    {
                        CompanyId = company.Id,
                        CompanyName = companyName ?? company.Name,
                        FiscalYearId = currentFiscalYear?.Id,
                        FiscalYearName = currentFiscalYear?.Name,
                        DateFormat = company.DateFormat?.ToString()?.ToLower() ?? "english",
                        VatEnabled = company.VatEnabled,
                        GeneratedAt = DateTime.UtcNow,
                        NepaliDate = DateTime.UtcNow.ToString("yyyy-MM-dd")
                    }
                };

                _logger.LogInformation(
                    "Stock alerts generated: {Shortages} shortages, {Overstocks} overstocks, {Expiry} expiry alerts",
                    shortages.Count, overstocks.Count, expiryAlerts.Count);

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating stock alerts");
                return StatusCode(500, new
                {
                    success = false,
                    error = "Failed to generate stock alerts",
                    details = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development"
                        ? ex.Message : null
                });
            }
        }

        /// <summary>
        /// GET: api/retailer/stock-alerts/summary
        /// Lightweight counts/totals for dashboard badges.
        /// </summary>
        [HttpGet("stock-alerts/summary")]
        public async Task<IActionResult> GetStockAlertSummary()
        {
            try
            {
                var userId = User.FindFirst("userId")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var companyId = User.FindFirst("currentCompany")?.Value;
                var tradeTypeClaim = User.FindFirst("tradeType")?.Value;

                if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out _))
                    return Unauthorized(new { success = false, error = "Invalid user token" });

                if (string.IsNullOrEmpty(companyId) || !Guid.TryParse(companyId, out Guid companyIdGuid))
                    return BadRequest(new { success = false, error = "No company selected" });

                if (string.IsNullOrEmpty(tradeTypeClaim) ||
                    !Enum.TryParse<TradeType>(tradeTypeClaim, out var tradeType) ||
                    tradeType != TradeType.Retailer)
                    return StatusCode(403, new { success = false, error = "Retailer-only feature" });

                // Shortage / overstock
                var items = await _context.Items
                    .Where(i => i.CompanyId == companyIdGuid && i.Status == "active")
                    .Select(i => new
                    {
                        i.ReorderLevel,
                        i.MinStock,
                        i.MaxStock,
                        i.OpeningStock,
                        CurrentStock = i.StockEntries.Any()
                            ? i.StockEntries.Sum(se => se.Quantity)
                            : i.OpeningStock
                    })
                    .ToListAsync();

                int shortageCount = 0, criticalCount = 0, outOfStockCount = 0, overstockCount = 0;
                foreach (var item in items)
                {
                    decimal stock = item.CurrentStock;

                    if (item.ReorderLevel > 0 && stock < item.ReorderLevel)
                    {
                        shortageCount++;
                        if (stock <= 0) outOfStockCount++;
                        else if (stock <= item.MinStock) criticalCount++;
                    }
                    if (item.MaxStock > 0 && stock > item.MaxStock) overstockCount++;
                }

                // Expiry — read stored ExpiryStatus directly (grouped in SQL)
                var expiryGroups = await _context.StockEntries
                    .Where(se => se.CompanyId == companyIdGuid
                                 && se.Quantity > 0
                                 && se.ExpiryStatus != "safe")
                    .GroupBy(se => se.ExpiryStatus)
                    .Select(g => new { Status = g.Key, Count = g.Count() })
                    .ToListAsync();

                int expired = expiryGroups.FirstOrDefault(g => g.Status == "expired")?.Count ?? 0;
                int danger = expiryGroups.FirstOrDefault(g => g.Status == "danger")?.Count ?? 0;
                int warning = expiryGroups.FirstOrDefault(g => g.Status == "warning")?.Count ?? 0;

                return Ok(new
                {
                    success = true,
                    data = new
                    {
                        shortageCount,
                        criticalShortageCount = criticalCount,
                        outOfStockCount,
                        overstockCount,
                        expiredCount = expired,
                        dangerExpiryCount = danger,
                        warningExpiryCount = warning,
                        totalExpiryAlerts = expired + danger + warning,
                        totalAlerts = shortageCount + overstockCount + expired + danger + warning
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting stock alert summary");
                return StatusCode(500, new { success = false, error = "Failed to get summary" });
            }
        }
    }
}