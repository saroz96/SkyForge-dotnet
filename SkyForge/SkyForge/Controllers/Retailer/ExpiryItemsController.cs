// using Microsoft.AspNetCore.Authorization;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.EntityFrameworkCore;
// using NepDate;
// using SkyForge.Data;
// using SkyForge.Dto.RetailerDto.ExpiryItemDto;
// using SkyForge.Models.CompanyModel;
// using System.Security.Claims;

// namespace SkyForge.Controllers.Retailer
// {
//     [Route("api/retailer")]
//     [ApiController]
//     [Authorize]
//     public class ExpiryItemsController : ControllerBase
//     {
//         private readonly ApplicationDbContext _context;
//         private readonly ILogger<ExpiryItemsController> _logger;

//         public ExpiryItemsController(
//             ApplicationDbContext context,
//             ILogger<ExpiryItemsController> logger)
//         {
//             _context = context;
//             _logger = logger;
//         }

//         /// <summary>
//         /// GET: api/retailer/expiry-items/entry-data
//         /// Returns company + fiscal year context for the page header.
//         /// </summary>
//         [HttpGet("expiry-items/entry-data")]
//         public async Task<IActionResult> GetEntryData()
//         {
//             try
//             {
//                 var userId = User.FindFirst("userId")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
//                 var companyId = User.FindFirst("currentCompany")?.Value;
//                 var tradeTypeClaim = User.FindFirst("tradeType")?.Value;
//                 var fiscalYearIdClaim = User.FindFirst("currentFiscalYear")?.Value;

//                 if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out _))
//                     return Unauthorized(new { success = false, error = "Invalid user token" });

//                 if (string.IsNullOrEmpty(companyId) || !Guid.TryParse(companyId, out Guid companyIdGuid))
//                     return BadRequest(new { success = false, error = "No company selected" });

//                 if (string.IsNullOrEmpty(tradeTypeClaim) ||
//                     !Enum.TryParse<TradeType>(tradeTypeClaim, out var tradeType) ||
//                     tradeType != TradeType.Retailer)
//                     return StatusCode(403, new { success = false, error = "Retailer-only feature" });

//                 var company = await _context.Companies
//                     .Where(c => c.Id == companyIdGuid)
//                     .Select(c => new
//                     {
//                         c.Id,
//                         c.Name,
//                         c.Address,
//                         c.City,
//                         c.Pan,
//                         c.Phone,
//                         c.DateFormat,
//                         c.VatEnabled
//                     })
//                     .FirstOrDefaultAsync();

//                 if (company == null)
//                     return NotFound(new { success = false, error = "Company not found" });

//                 Models.FiscalYearModel.FiscalYear? currentFiscalYear = null;
//                 if (!string.IsNullOrEmpty(fiscalYearIdClaim) && Guid.TryParse(fiscalYearIdClaim, out Guid fyId))
//                 {
//                     currentFiscalYear = await _context.FiscalYears
//                         .FirstOrDefaultAsync(f => f.Id == fyId && f.CompanyId == companyIdGuid);
//                 }
//                 if (currentFiscalYear == null)
//                 {
//                     currentFiscalYear = await _context.FiscalYears
//                         .FirstOrDefaultAsync(f => f.CompanyId == companyIdGuid && f.IsActive);
//                 }
//                 if (currentFiscalYear == null)
//                 {
//                     currentFiscalYear = await _context.FiscalYears
//                         .Where(f => f.CompanyId == companyIdGuid)
//                         .OrderByDescending(f => f.StartDate)
//                         .FirstOrDefaultAsync();
//                 }

//                 var roleName = User.FindFirst(ClaimTypes.Role)?.Value;
//                 var isAdminClaim = User.FindFirst("isAdmin")?.Value;
//                 bool isAdmin = bool.TryParse(isAdminClaim, out bool a) && a;
//                 bool isAdminOrSupervisor = isAdmin || roleName == "Supervisor" || roleName == "Admin";

//                 var data = new
//                 {
//                     company = new
//                     {
//                         company.Id,
//                         company.Name,
//                         company.Address,
//                         company.City,
//                         company.Pan,
//                         company.Phone,
//                         dateFormat = company.DateFormat?.ToString()?.ToLower() ?? "english",
//                         company.VatEnabled,
//                         isVatExempt = false
//                     },
//                     currentFiscalYear = currentFiscalYear == null ? null : new
//                     {
//                         currentFiscalYear.Id,
//                         currentFiscalYear.Name,
//                         currentFiscalYear.StartDate,
//                         currentFiscalYear.EndDate,
//                         currentFiscalYear.StartDateNepali,
//                         currentFiscalYear.EndDateNepali,
//                         currentFiscalYear.IsActive
//                     },
//                     isAdminOrSupervisor
//                 };

//                 return Ok(new { success = true, data });
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Error getting expiry items entry data");
//                 return StatusCode(500, new { success = false, error = "Failed to load entry data" });
//             }
//         }

//         /// <summary>
//         /// GET: api/retailer/expiry-items
//         /// Returns only expiry-related stock entries (expired / danger / warning),
//         /// excluding 'safe' entries.
//         /// </summary>
//         [HttpGet("expiry-items")]
//         public async Task<IActionResult> GetExpiryItems([FromQuery] ExpiryItemQueryDto query)
//         {
//             try
//             {
//                 _logger.LogInformation("=== GetExpiryItems Started ===");

//                 var userId = User.FindFirst("userId")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
//                 var userName = User.FindFirst(ClaimTypes.Name)?.Value;
//                 var companyId = User.FindFirst("currentCompany")?.Value;
//                 var companyName = User.FindFirst("currentCompanyName")?.Value;
//                 var tradeTypeClaim = User.FindFirst("tradeType")?.Value;
//                 var fiscalYearIdClaim = User.FindFirst("currentFiscalYear")?.Value;

//                 if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out _))
//                     return Unauthorized(new { success = false, error = "Invalid user token" });

//                 if (string.IsNullOrEmpty(companyId) || !Guid.TryParse(companyId, out Guid companyIdGuid))
//                     return BadRequest(new { success = false, error = "No company selected" });

//                 if (string.IsNullOrEmpty(tradeTypeClaim) ||
//                     !Enum.TryParse<TradeType>(tradeTypeClaim, out var tradeType) ||
//                     tradeType != TradeType.Retailer)
//                     return StatusCode(403, new { success = false, error = "Retailer-only feature" });

//                 // Company
//                 var company = await _context.Companies
//                     .Where(c => c.Id == companyIdGuid)
//                     .Select(c => new
//                     {
//                         c.Id,
//                         c.Name,
//                         c.Address,
//                         c.City,
//                         c.Pan,
//                         c.Phone,
//                         c.DateFormat,
//                         c.VatEnabled
//                     })
//                     .FirstOrDefaultAsync();

//                 if (company == null)
//                     return NotFound(new { success = false, error = "Company not found" });

//                 // Fiscal year
//                 Models.FiscalYearModel.FiscalYear? currentFiscalYear = null;
//                 if (!string.IsNullOrEmpty(fiscalYearIdClaim) && Guid.TryParse(fiscalYearIdClaim, out Guid fyId))
//                 {
//                     currentFiscalYear = await _context.FiscalYears
//                         .FirstOrDefaultAsync(f => f.Id == fyId && f.CompanyId == companyIdGuid);
//                 }
//                 if (currentFiscalYear == null)
//                 {
//                     currentFiscalYear = await _context.FiscalYears
//                         .FirstOrDefaultAsync(f => f.CompanyId == companyIdGuid && f.IsActive);
//                 }
//                 if (currentFiscalYear == null)
//                 {
//                     currentFiscalYear = await _context.FiscalYears
//                         .Where(f => f.CompanyId == companyIdGuid)
//                         .OrderByDescending(f => f.StartDate)
//                         .FirstOrDefaultAsync();
//                 }

//                 // Query: ONLY expiry-related entries (exclude 'safe')
//                 var expiryQuery = _context.StockEntries
//                     .Where(se => se.CompanyId == companyIdGuid
//                                  && se.Quantity > 0
//                                  && se.ExpiryStatus != "safe");

//                 // Date range filter (AD dates) — filter by StockEntry.Date
//                 if (!string.IsNullOrWhiteSpace(query.FromDate) &&
//                     DateTime.TryParse(query.FromDate, out DateTime fromDate))
//                 {
//                     expiryQuery = expiryQuery.Where(se => se.Date >= fromDate);
//                 }
//                 if (!string.IsNullOrWhiteSpace(query.ToDate) &&
//                     DateTime.TryParse(query.ToDate, out DateTime toDate))
//                 {
//                     toDate = toDate.Date.AddDays(1).AddTicks(-1);
//                     expiryQuery = expiryQuery.Where(se => se.Date <= toDate);
//                 }

//                 // Expiry status filter
//                 if (!string.IsNullOrWhiteSpace(query.ExpiryStatus) && query.ExpiryStatus != "all")
//                 {
//                     var es = query.ExpiryStatus.ToLower();
//                     expiryQuery = expiryQuery.Where(se => se.ExpiryStatus == es);
//                 }

//                 // Category
//                 if (query.CategoryId.HasValue && query.CategoryId != Guid.Empty)
//                     expiryQuery = expiryQuery.Where(se => se.Item.CategoryId == query.CategoryId.Value);

//                 // Store / Rack
//                 if (query.StoreId.HasValue && query.StoreId != Guid.Empty)
//                     expiryQuery = expiryQuery.Where(se => se.StoreId == query.StoreId.Value);

//                 if (query.RackId.HasValue && query.RackId != Guid.Empty)
//                     expiryQuery = expiryQuery.Where(se => se.RackId == query.RackId.Value);

//                 // Search
//                 if (!string.IsNullOrWhiteSpace(query.Search))
//                 {
//                     var term = query.Search.Trim().ToLower();
//                     expiryQuery = expiryQuery.Where(se =>
//                         se.Item.Name.ToLower().Contains(term) ||
//                         (se.BatchNumber != null && se.BatchNumber.ToLower().Contains(term)));
//                 }

//                 // Count for pagination
//                 var totalCount = await expiryQuery.CountAsync();

//                 var page = query.Page < 1 ? 1 : query.Page;
//                 var limit = query.Limit < 1 ? 500 : Math.Min(query.Limit, 1000);
//                 var skip = (page - 1) * limit;

//                 // Fetch rows — read stored ExpiryStatus / DaysUntilExpiry directly
//                 var rows = await expiryQuery
//                     .OrderBy(se => se.DaysUntilExpiry)
//                     .ThenBy(se => se.Item.Name)
//                     .Skip(skip)
//                     .Take(limit)
//                     .Select(se => new
//                     {
//                         se.Id,
//                         se.ItemId,
//                         ItemName = se.Item.Name,
//                         CategoryName = se.Item.Category != null ? se.Item.Category.Name : null,
//                         UnitName = se.Item.Unit != null ? se.Item.Unit.Name : null,
//                         se.BatchNumber,
//                         se.NepaliDate,
//                         se.Date,
//                         se.ExpiryDate,
//                         se.DaysUntilExpiry,
//                         se.ExpiryStatus,
//                         se.Quantity,
//                         se.Price,
//                         se.PuPrice,
//                         se.Mrp,
//                         StoreId = se.StoreId,
//                         StoreName = se.Store != null ? se.Store.Name : null,
//                         RackId = se.RackId,
//                         RackName = se.Rack != null ? se.Rack.Name : null,
//                         se.CreatedAt
//                     })
//                     .ToListAsync();

//                 // Map to DTO with BS date conversion
//                 var items = new List<ExpiryItemRowDto>(rows.Count);
//                 foreach (var r in rows)
//                 {
//                     string expiryDateBs = string.Empty;
//                     try
//                     {
//                         var expiryAdDate = new DateTime(r.ExpiryDate.Year, r.ExpiryDate.Month, r.ExpiryDate.Day);
//                         var nepali = new NepDate.NepaliDate(expiryAdDate);
//                         expiryDateBs = nepali.ToString("yyyy-MM-dd");
//                     }
//                     catch (Exception ex)
//                     {
//                         _logger.LogWarning(ex, "BS conversion failed for expiry date {Date}", r.ExpiryDate);
//                     }

//                     items.Add(new ExpiryItemRowDto
//                     {
//                         StockEntryId = r.Id,
//                         ItemId = r.ItemId,
//                         ItemName = r.ItemName,
//                         CategoryName = r.CategoryName,
//                         UnitName = r.UnitName,
//                         BatchNumber = r.BatchNumber ?? string.Empty,
//                         NepaliDate = r.NepaliDate,
//                         Date = r.Date,
//                         ExpiryDate = r.ExpiryDate,
//                         ExpiryDateAd = r.ExpiryDate.ToString("yyyy-MM-dd"),
//                         ExpiryDateBs = expiryDateBs,
//                         DaysUntilExpiry = r.DaysUntilExpiry,
//                         ExpiryStatus = r.ExpiryStatus,
//                         Quantity = r.Quantity,
//                         Price = r.Price,
//                         PuPrice = r.PuPrice,
//                         Mrp = r.Mrp,
//                         RiskValue = r.Quantity * (r.PuPrice > 0 ? r.PuPrice : r.Price),
//                         StoreId = r.StoreId,
//                         StoreName = r.StoreName,
//                         RackId = r.RackId,
//                         RackName = r.RackName,
//                         UserName = userName,
//                         CreatedAt = r.CreatedAt
//                     });
//                 }

//                 // Totals + summary
//                 var totals = new ExpiryItemTotalsDto
//                 {
//                     TotalItems = items.Count,
//                     TotalQuantity = items.Sum(i => i.Quantity),
//                     TotalRiskValue = items.Sum(i => i.RiskValue),
//                     TotalMrpValue = items.Sum(i => i.Quantity * i.Mrp),
//                     TotalPurchaseValue = items.Sum(i => i.Quantity * (i.PuPrice > 0 ? i.PuPrice : i.Price))
//                 };

//                 var summary = new ExpiryItemSummaryDto
//                 {
//                     ExpiredCount = items.Count(i => i.ExpiryStatus == "expired"),
//                     DangerCount = items.Count(i => i.ExpiryStatus == "danger"),
//                     WarningCount = items.Count(i => i.ExpiryStatus == "warning"),
//                     TotalCount = items.Count
//                 };

//                 var roleName = User.FindFirst(ClaimTypes.Role)?.Value;
//                 var isAdminClaim = User.FindFirst("isAdmin")?.Value;
//                 bool isAdmin = bool.TryParse(isAdminClaim, out bool a) && a;
//                 bool isAdminOrSupervisor = isAdmin || roleName == "Supervisor" || roleName == "Admin";

//                 var response = new ExpiryItemResponseDto
//                 {
//                     Success = true,
//                     Data = new ExpiryItemDataDto
//                     {
//                         Items = items,
//                         Totals = totals,
//                         Summary = summary,
//                         Company = new CompanyInfoDto
//                         {
//                             Id = company.Id,
//                             Name = company.Name,
//                             Address = company.Address,
//                             City = company.City,
//                             Pan = company.Pan,
//                             Phone = company.Phone,
//                             DateFormat = company.DateFormat?.ToString()?.ToLower() ?? "english",
//                             VatEnabled = company.VatEnabled,
//                             IsVatExempt = false
//                         },
//                         CurrentFiscalYear = currentFiscalYear == null ? null : new FiscalYearInfoDto
//                         {
//                             Id = currentFiscalYear.Id,
//                             Name = currentFiscalYear.Name,
//                             StartDate = currentFiscalYear.StartDate,
//                             EndDate = currentFiscalYear.EndDate,
//                             StartDateNepali = currentFiscalYear.StartDateNepali,
//                             EndDateNepali = currentFiscalYear.EndDateNepali,
//                             IsActive = currentFiscalYear.IsActive
//                         },
//                         CurrentCompanyName = companyName ?? company.Name,
//                         CompanyDateFormat = company.DateFormat?.ToString()?.ToLower() ?? "english",
//                         VatEnabled = company.VatEnabled,
//                         IsVatExempt = false,
//                         IsAdminOrSupervisor = isAdminOrSupervisor
//                     }
//                 };

//                 _logger.LogInformation(
//                     "Expiry items fetched: {Count} rows (total {Total})",
//                     items.Count, totalCount);

//                 return Ok(response);
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Error fetching expiry items");
//                 return StatusCode(500, new
//                 {
//                     success = false,
//                     error = "Failed to fetch expiry items",
//                     details = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development"
//                         ? ex.Message : null
//                 });
//             }
//         }
//     }
// }

//------------------------------------------------------------------end1

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NepDate;
using SkyForge.Data;
using SkyForge.Dto.RetailerDto.ExpiryItemDto;
using SkyForge.Models.CompanyModel;
using System.Security.Claims;

namespace SkyForge.Controllers.Retailer
{
    [Route("api/retailer")]
    [ApiController]
    [Authorize]
    public class ExpiryItemsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ExpiryItemsController> _logger;

        public ExpiryItemsController(
            ApplicationDbContext context,
            ILogger<ExpiryItemsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // =============================================================
        // GET: api/retailer/expiry-items/entry-data
        // =============================================================
        [HttpGet("expiry-items/entry-data")]
        public async Task<IActionResult> GetEntryData()
        {
            try
            {
                _logger.LogInformation("=== GetEntryData Started ===");

                var userId = User.FindFirst("userId")?.Value
                          ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var companyId = User.FindFirst("currentCompany")?.Value;
                var tradeTypeClaim = User.FindFirst("tradeType")?.Value;

                // ★ EXACT SalesBillController pattern: fiscalYearId (not currentFiscalYear)
                var fiscalYearIdClaim = User.FindFirst("fiscalYearId")?.Value;

                // ★ Same validation order as SalesBillController
                if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out Guid userIdGuid))
                    return Unauthorized(new { success = false, error = "Invalid user token" });

                if (string.IsNullOrEmpty(companyId) || !Guid.TryParse(companyId, out Guid companyIdGuid))
                    return BadRequest(new { success = false, error = "No company selected" });

                if (string.IsNullOrEmpty(tradeTypeClaim) ||
                    !Enum.TryParse<TradeType>(tradeTypeClaim, out var tradeType) ||
                    tradeType != TradeType.Retailer)
                    return StatusCode(403, new { success = false, error = "Retailer-only feature" });

                // ★ Company lookup — same projection shape as SalesBillController
                var company = await _context.Companies
                    .Where(c => c.Id == companyIdGuid)
                    .Select(c => new
                    {
                        c.Id,
                        c.Name,
                        c.Address,
                        c.City,
                        c.Pan,
                        c.Phone,
                        c.DateFormat,
                        c.VatEnabled
                    })
                    .FirstOrDefaultAsync();

                if (company == null)
                    return NotFound(new { success = false, error = "Company not found" });

                // ★ Fiscal year — EXACT same 3-level fallback as SalesBillController
                Guid fiscalYearIdGuid;
                if (string.IsNullOrEmpty(fiscalYearIdClaim) || !Guid.TryParse(fiscalYearIdClaim, out fiscalYearIdGuid))
                {
                    var activeFiscalYear = await _context.FiscalYears
                        .FirstOrDefaultAsync(f => f.CompanyId == companyIdGuid && f.IsActive);

                    if (activeFiscalYear == null)
                    {
                        // Try any fiscal year as fallback (SalesBillController only does active → any)
                        activeFiscalYear = await _context.FiscalYears
                            .Where(f => f.CompanyId == companyIdGuid)
                            .OrderByDescending(f => f.StartDate)
                            .FirstOrDefaultAsync();

                        if (activeFiscalYear == null)
                            return BadRequest(new { success = false, error = "No fiscal year found for this company." });
                    }
                    fiscalYearIdGuid = activeFiscalYear.Id;
                }

                var currentFiscalYear = await _context.FiscalYears
                    .FirstOrDefaultAsync(f => f.Id == fiscalYearIdGuid && f.CompanyId == companyIdGuid);

                var roleName = User.FindFirst(ClaimTypes.Role)?.Value;
                var isAdminClaim = User.FindFirst("isAdmin")?.Value;
                bool isAdmin = bool.TryParse(isAdminClaim, out bool a) && a;
                bool isAdminOrSupervisor = isAdmin || roleName == "Supervisor" || roleName == "Admin";

                // ★ Response wrapped in { success, data } — matches SalesBillController
                return Ok(new
                {
                    success = true,
                    data = new
                    {
                        company = new
                        {
                            company.Id,
                            company.Name,
                            company.Address,
                            company.City,
                            company.Pan,
                            company.Phone,
                            dateFormat = company.DateFormat?.ToString()?.ToLower() ?? "english",
                            company.VatEnabled,
                            isVatExempt = false
                        },
                        currentFiscalYear = currentFiscalYear == null ? null : new
                        {
                            currentFiscalYear.Id,
                            currentFiscalYear.Name,
                            currentFiscalYear.StartDate,
                            currentFiscalYear.EndDate,
                            currentFiscalYear.StartDateNepali,
                            currentFiscalYear.EndDateNepali,
                            currentFiscalYear.IsActive
                        },
                        isAdminOrSupervisor
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting expiry items entry data");
                return StatusCode(500, new { success = false, error = "Internal server error" });
            }
        }

        // =============================================================
        // GET: api/retailer/expiry-items
        // =============================================================
        [HttpGet("expiry-items")]
        public async Task<IActionResult> GetExpiryItems([FromQuery] ExpiryItemQueryDto query)
        {
            try
            {
                _logger.LogInformation("=== GetExpiryItems Started ===");

                // ★ Same claim extraction order as SalesBillController
                var userId = User.FindFirst("userId")?.Value
                          ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var userName = User.FindFirst(ClaimTypes.Name)?.Value;
                var companyId = User.FindFirst("currentCompany")?.Value;
                var companyName = User.FindFirst("currentCompanyName")?.Value;
                var tradeTypeClaim = User.FindFirst("tradeType")?.Value;
                var fiscalYearIdClaim = User.FindFirst("fiscalYearId")?.Value; // ★ fiscalYearId, not currentFiscalYear

                // ★ Same validation order & messages as SalesBillController
                if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out Guid userIdGuid))
                    return Unauthorized(new { success = false, error = "Invalid user token. Please login again." });

                if (string.IsNullOrEmpty(companyId) || !Guid.TryParse(companyId, out Guid companyIdGuid))
                    return BadRequest(new { success = false, error = "No company selected. Please select a company first." });

                if (string.IsNullOrEmpty(tradeTypeClaim) ||
                    !Enum.TryParse<TradeType>(tradeTypeClaim, out var tradeType) ||
                    tradeType != TradeType.Retailer)
                    return StatusCode(403, new { success = false, error = "Access forbidden for this trade type" });

                // ★ Company
                var company = await _context.Companies
                    .Where(c => c.Id == companyIdGuid)
                    .Select(c => new
                    {
                        c.Id,
                        c.Name,
                        c.Address,
                        c.City,
                        c.Pan,
                        c.Phone,
                        c.DateFormat,
                        c.VatEnabled
                    })
                    .FirstOrDefaultAsync();

                if (company == null)
                    return NotFound(new { success = false, error = "Company not found" });

                // ★ Fiscal year — EXACT 3-level fallback as SalesBillController
                Guid fiscalYearIdGuid;
                if (string.IsNullOrEmpty(fiscalYearIdClaim) || !Guid.TryParse(fiscalYearIdClaim, out fiscalYearIdGuid))
                {
                    var activeFiscalYear = await _context.FiscalYears
                        .FirstOrDefaultAsync(f => f.CompanyId == companyIdGuid && f.IsActive);

                    if (activeFiscalYear == null)
                    {
                        activeFiscalYear = await _context.FiscalYears
                            .Where(f => f.CompanyId == companyIdGuid)
                            .OrderByDescending(f => f.StartDate)
                            .FirstOrDefaultAsync();

                        if (activeFiscalYear == null)
                            return BadRequest(new { success = false, error = "No active fiscal year found for this company." });
                    }
                    fiscalYearIdGuid = activeFiscalYear.Id;
                }

                var currentFiscalYear = await _context.FiscalYears
                    .FirstOrDefaultAsync(f => f.Id == fiscalYearIdGuid && f.CompanyId == companyIdGuid);

                // ★ Base query — ONLY expiry-related (exclude 'safe')
                var expiryQuery = _context.StockEntries
                    .Where(se => se.CompanyId == companyIdGuid
                                 && se.Quantity > 0
                                 && se.ExpiryStatus != "safe");

                // Filters
                if (!string.IsNullOrWhiteSpace(query.ExpiryStatus) && query.ExpiryStatus != "all")
                {
                    var es = query.ExpiryStatus.ToLower();
                    expiryQuery = expiryQuery.Where(se => se.ExpiryStatus == es);
                }

                if (query.CategoryId.HasValue && query.CategoryId != Guid.Empty)
                    expiryQuery = expiryQuery.Where(se => se.Item.CategoryId == query.CategoryId.Value);

                if (query.StoreId.HasValue && query.StoreId != Guid.Empty)
                    expiryQuery = expiryQuery.Where(se => se.StoreId == query.StoreId.Value);

                if (query.RackId.HasValue && query.RackId != Guid.Empty)
                    expiryQuery = expiryQuery.Where(se => se.RackId == query.RackId.Value);

                if (!string.IsNullOrWhiteSpace(query.Search))
                {
                    var term = query.Search.Trim().ToLower();
                    expiryQuery = expiryQuery.Where(se =>
                        se.Item.Name.ToLower().Contains(term) ||
                        (se.BatchNumber != null && se.BatchNumber.ToLower().Contains(term)));
                }

                var totalCount = await expiryQuery.CountAsync();

                var page = query.Page < 1 ? 1 : query.Page;
                var limit = query.Limit < 1 ? 500 : Math.Min(query.Limit, 1000);
                var skip = (page - 1) * limit;

                // ★ Direct projection to anonymous object — no extra DTO mapping step
                //   Same shape as SalesBillController's projections.
                var rows = await expiryQuery
                    .OrderBy(se => se.DaysUntilExpiry)
                    .ThenBy(se => se.Item.Name)
                    .Skip(skip)
                    .Take(limit)
                    .Select(se => new
                    {
                        se.Id,
                        se.ItemId,
                        ItemName = se.Item.Name,
                        CategoryName = se.Item.Category != null ? se.Item.Category.Name : null,
                        UnitName = se.Item.Unit != null ? se.Item.Unit.Name : null,
                        se.BatchNumber,
                        se.NepaliDate,
                        se.Date,
                        se.ExpiryDate,
                        se.DaysUntilExpiry,
                        se.ExpiryStatus,
                        se.Quantity,
                        se.Price,
                        se.PuPrice,
                        se.Mrp,
                        StoreId = se.StoreId,
                        StoreName = se.Store != null ? se.Store.Name : null,
                        RackId = se.RackId,
                        RackName = se.Rack != null ? se.Rack.Name : null,
                        se.CreatedAt
                    })
                    .ToListAsync();

                // ★ BS conversion — keep doing this, but operate on the anonymous row
                var items = rows.Select(r =>
                {
                    string expiryDateBs = string.Empty;
                    try
                    {
                        var expiryAdDate = new DateTime(r.ExpiryDate.Year, r.ExpiryDate.Month, r.ExpiryDate.Day);
                        var nepali = new NepDate.NepaliDate(expiryAdDate);
                        expiryDateBs = nepali.ToString("yyyy-MM-dd");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "BS conversion failed for expiry date {Date}", r.ExpiryDate);
                    }

                    return new
                    {
                        stockEntryId = r.Id,
                        itemId = r.ItemId,
                        itemName = r.ItemName,
                        categoryName = r.CategoryName,
                        unitName = r.UnitName,
                        batchNumber = r.BatchNumber ?? string.Empty,
                        nepaliDate = r.NepaliDate,
                        date = r.Date,
                        expiryDate = r.ExpiryDate,
                        expiryDateAd = r.ExpiryDate.ToString("yyyy-MM-dd"),
                        expiryDateBs = expiryDateBs,
                        daysUntilExpiry = r.DaysUntilExpiry,
                        expiryStatus = r.ExpiryStatus,
                        quantity = r.Quantity,
                        price = r.Price,
                        puPrice = r.PuPrice,
                        mrp = r.Mrp,
                        riskValue = r.Quantity * (r.PuPrice > 0 ? r.PuPrice : r.Price),
                        storeId = r.StoreId,
                        storeName = r.StoreName,
                        rackId = r.RackId,
                        rackName = r.RackName,
                        userName = userName,
                        createdAt = r.CreatedAt
                    };
                }).ToList();

                // ★ Totals
                var totalItems = items.Count;
                var totalQuantity = items.Sum(i => i.quantity);
                var totalRiskValue = items.Sum(i => i.riskValue);
                var totalMrpValue = items.Sum(i => i.quantity * i.mrp);
                var totalPurchaseValue = items.Sum(i => i.quantity * (i.puPrice > 0 ? i.puPrice : i.price));

                var expiredCount = items.Count(i => i.expiryStatus == "expired");
                var dangerCount = items.Count(i => i.expiryStatus == "danger");
                var warningCount = items.Count(i => i.expiryStatus == "warning");

                var roleName = User.FindFirst(ClaimTypes.Role)?.Value;
                var isAdminClaim = User.FindFirst("isAdmin")?.Value;
                bool isAdmin = bool.TryParse(isAdminClaim, out bool a) && a;
                bool isAdminOrSupervisor = isAdmin || roleName == "Supervisor" || roleName == "Admin";

                // ★ Response — same shape as SalesBillController: { success, data }
                return Ok(new
                {
                    success = true,
                    data = new
                    {
                        items = items,
                        totals = new
                        {
                            totalItems,
                            totalQuantity,
                            totalRiskValue,
                            totalMrpValue,
                            totalPurchaseValue
                        },
                        summary = new
                        {
                            expiredCount,
                            dangerCount,
                            warningCount,
                            totalCount = totalItems
                        },
                        company = new
                        {
                            company.Id,
                            company.Name,
                            company.Address,
                            company.City,
                            company.Pan,
                            company.Phone,
                            dateFormat = company.DateFormat?.ToString()?.ToLower() ?? "english",
                            company.VatEnabled,
                            isVatExempt = false
                        },
                        currentFiscalYear = currentFiscalYear == null ? null : new
                        {
                            currentFiscalYear.Id,
                            currentFiscalYear.Name,
                            currentFiscalYear.StartDate,
                            currentFiscalYear.EndDate,
                            currentFiscalYear.StartDateNepali,
                            currentFiscalYear.EndDateNepali,
                            currentFiscalYear.IsActive
                        },
                        currentCompanyName = companyName ?? company.Name,
                        companyDateFormat = company.DateFormat?.ToString()?.ToLower() ?? "english",
                        vatEnabled = company.VatEnabled,
                        isVatExempt = false,
                        isAdminOrSupervisor = isAdminOrSupervisor,
                        totalCount
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetExpiryItems");
                return StatusCode(500, new
                {
                    success = false,
                    error = "Internal server error while fetching expiry items",
                    details = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development" ? ex.Message : null
                });
            }
        }
    }
}