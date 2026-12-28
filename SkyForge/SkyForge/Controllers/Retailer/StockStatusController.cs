using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkyForge.Data;
using SkyForge.Models.Shared;
using SkyForge.Services.Retailer.StockStatusServices;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using SkyForge.Models.CompanyModel;

namespace SkyForge.Controllers.Retailer
{
    [ApiController]
    [Route("api/retailer")]
    [Authorize]
    public class StockStatusController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IStockStatusService _stockStatusService;
        private readonly ILogger<StockStatusController> _logger;

        public StockStatusController(
            ApplicationDbContext context,
            IStockStatusService stockStatusService,
            ILogger<StockStatusController> logger)
        {
            _context = context;
            _stockStatusService = stockStatusService;
            _logger = logger;
        }

        [HttpGet("stock-status")]
        public async Task<IActionResult> GetStockStatus(
            [FromQuery] bool? showPurchaseValue = null,
            [FromQuery] bool? showSalesValue = null,
            [FromQuery] int page = 1,
            [FromQuery] int limit = 10,
            [FromQuery] bool all = false,
            [FromQuery] string search = "",
            [FromQuery] string? fromDate = null,
            [FromQuery] string? toDate = null,
             [FromQuery] string? vatFilter = null)
        {
            try
            {
                _logger.LogInformation("=== GetStockStatus Started ===");

                // Extract claims from JWT
                var userIdClaim = User.FindFirst("userId")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var companyIdClaim = User.FindFirst("currentCompany")?.Value;
                var fiscalYearIdClaim = User.FindFirst("fiscalYearId")?.Value;
                var tradeTypeClaim = User.FindFirst("tradeType")?.Value;

                // Validate user
                if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out Guid userId))
                {
                    return Unauthorized(new
                    {
                        success = false,
                        error = "Invalid user token. Please login again."
                    });
                }

                // Validate company
                if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid companyId))
                {
                    return BadRequest(new
                    {
                        success = false,
                        error = "No company selected. Please select a company first."
                    });
                }

                // Validate trade type
                if (string.IsNullOrEmpty(tradeTypeClaim) || !Enum.TryParse<TradeType>(tradeTypeClaim, out var tradeType) || tradeType != TradeType.Retailer)
                {
                    return StatusCode(403, new
                    {
                        success = false,
                        error = "Access restricted to retailer accounts"
                    });
                }

                // Get user info
                var user = await _context.Users
                    .Include(u => u.UserRoles)
                        .ThenInclude(ur => ur.Role)
                    .FirstOrDefaultAsync(u => u.Id == userId);

                if (user == null)
                {
                    return Unauthorized(new
                    {
                        success = false,
                        error = "User not found"
                    });
                }

                // Handle fiscal year - get from claims first
                Guid fiscalYearId;
                if (string.IsNullOrEmpty(fiscalYearIdClaim) || !Guid.TryParse(fiscalYearIdClaim, out fiscalYearId))
                {
                    // If not in claims, get active fiscal year for the company
                    var activeFiscalYear = await _context.FiscalYears
                        .FirstOrDefaultAsync(f => f.CompanyId == companyId && f.IsActive);

                    if (activeFiscalYear == null)
                    {
                        activeFiscalYear = await _context.FiscalYears
                            .Where(f => f.CompanyId == companyId)
                            .OrderByDescending(f => f.StartDate)
                            .FirstOrDefaultAsync();

                        if (activeFiscalYear == null)
                        {
                            return BadRequest(new
                            {
                                success = false,
                                error = "No fiscal year found for this company. Please select a fiscal year first."
                            });
                        }
                    }
                    fiscalYearId = activeFiscalYear.Id;
                    _logger.LogInformation($"Using active fiscal year: {fiscalYearId}");
                }

                // Get company date format
                var company = await _context.Companies
                    .FirstOrDefaultAsync(c => c.Id == companyId);

                if (company == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        error = "Company not found"
                    });
                }

                string dateFormat = company.DateFormat?.ToString().ToLower() ?? "english";
                var isNepaliFormat = dateFormat == "nepali";

                // Parse the fromDate and toDate parameters
                DateTime fromDateTime;
                DateTime toDateTime;

                if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
                {
                    if (DateTime.TryParse(fromDate, out fromDateTime) && DateTime.TryParse(toDate, out toDateTime))
                    {
                        _logger.LogInformation("Using provided fromDate: {FromDate}, toDate: {ToDate}", fromDate, toDate);
                    }
                    else
                    {
                        fromDateTime = DateTime.UtcNow.Date;
                        toDateTime = DateTime.UtcNow.Date;
                        _logger.LogWarning("Invalid date format, using current date");
                    }
                }
                else
                {
                    // Default to current fiscal year dates
                    var currentFiscalYear = await _context.FiscalYears
                        .FirstOrDefaultAsync(f => f.Id == fiscalYearId && f.CompanyId == companyId);

                    if (currentFiscalYear != null)
                    {
                        if (isNepaliFormat)
                        {
                            // For Nepali format, parse the string date or use current date
                            if (!string.IsNullOrEmpty(currentFiscalYear.StartDateNepali) && DateTime.TryParse(currentFiscalYear.StartDateNepali, out fromDateTime))
                            {
                                // Successfully parsed
                            }
                            else
                            {
                                fromDateTime = DateTime.UtcNow.Date.AddMonths(-1);
                            }
                            toDateTime = DateTime.UtcNow.Date;
                        }
                        else
                        {
                            // For English format, use the DateTime property
                            fromDateTime = currentFiscalYear.StartDate ?? DateTime.UtcNow.Date.AddMonths(-1);
                            toDateTime = DateTime.UtcNow.Date;
                        }
                    }
                    else
                    {
                        fromDateTime = DateTime.UtcNow.Date.AddMonths(-1);
                        toDateTime = DateTime.UtcNow.Date;
                    }
                    _logger.LogInformation("Using default date range: {FromDate} to {ToDate}", fromDateTime, toDateTime);
                }

                int limitValue = limit;
                int pageValue = Math.Max(page, 1);

                // Get the stock status data
                var result = await _stockStatusService.GetStockStatusAsync(
                    companyId,
                    fiscalYearId,
                    company,
                    dateFormat,
                    limitValue,
                    pageValue,
                    search,
                    showPurchaseValue ?? false,
                    showSalesValue ?? false,
                    user,
                    fromDateTime,
                    toDateTime,
                    vatFilter,
                    all);

                return Ok(new { success = true, data = result });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid parameters for stock status");
                return BadRequest(new
                {
                    success = false,
                    error = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetStockStatus");
                return StatusCode(500, new
                {
                    success = false,
                    error = "Internal server error while fetching stock status",
                    message = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development" ? ex.Message : null
                });
            }
        }


        [HttpGet("stock-status/by-company")]
        public async Task<IActionResult> GetStockStatusByCompany(
    [FromQuery] Guid companyId,
    [FromQuery] Guid fiscalYearId,
    [FromQuery] bool? showPurchaseValue = null,
    [FromQuery] bool? showSalesValue = null,
    [FromQuery] int page = 1,
    [FromQuery] int limit = 10,
    [FromQuery] bool all = false,
    [FromQuery] string search = "",
    [FromQuery] string? fromDate = null,
    [FromQuery] string? toDate = null,
    [FromQuery] string? vatFilter = null)
        {
            try
            {
                if (companyId == Guid.Empty || fiscalYearId == Guid.Empty)
                    return BadRequest(new { success = false, error = "companyId and fiscalYearId are required" });

                // Verify fiscal year belongs to the company
                var fiscalYear = await _context.FiscalYears
                    .FirstOrDefaultAsync(f => f.Id == fiscalYearId && f.CompanyId == companyId);
                if (fiscalYear == null)
                    return BadRequest(new { success = false, error = "Fiscal year not found for this company" });

                var company = await _context.Companies.FirstOrDefaultAsync(c => c.Id == companyId);
                if (company == null)
                    return NotFound(new { success = false, error = "Company not found" });

                // We need a User object for the service signature; fetch the current caller.
                var userIdClaim = User.FindFirst("userId")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
                    return Unauthorized(new { success = false, error = "Invalid user token" });

                var user = await _context.Users
                    .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
                    .FirstOrDefaultAsync(u => u.Id == userId);
                if (user == null)
                    return Unauthorized(new { success = false, error = "User not found" });

                string dateFormat = company.DateFormat?.ToString().ToLower() ?? "english";
                bool isNepaliFormat = dateFormat == "nepali";

                // Date handling (same rules as the main endpoint)
                DateTime fromDateTime, toDateTime;
                if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate)
                    && DateTime.TryParse(fromDate, out fromDateTime)
                    && DateTime.TryParse(toDate, out toDateTime))
                {
                    // use provided dates
                }
                else
                {
                    fromDateTime = fiscalYear.StartDate ?? DateTime.UtcNow.Date.AddMonths(-1);
                    toDateTime = DateTime.UtcNow.Date;
                }

                var result = await _stockStatusService.GetStockStatusAsync(
                    companyId,
                    fiscalYearId,
                    company,
                    dateFormat,
                    limit,
                    Math.Max(page, 1),
                    search,
                    showPurchaseValue ?? false,
                    showSalesValue ?? false,
                    user,
                    fromDateTime,
                    toDateTime,
                    vatFilter,
                    all);

                return Ok(new { success = true, data = result });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { success = false, error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetStockStatusByCompany for Company={CompanyId}", companyId);
                return StatusCode(500, new
                {
                    success = false,
                    error = "Internal server error while fetching stock status",
                    detail = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development"
                             ? ex.Message : null
                });
            }
        }

    }
}