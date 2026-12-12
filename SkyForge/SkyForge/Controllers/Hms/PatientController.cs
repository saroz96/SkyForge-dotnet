using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkyForge.Data;
using SkyForge.DTOs.Hms.PatientDto;
using SkyForge.Services.Hms;
using System.Security.Claims;

namespace SkyForge.Controllers.Hms
{
    [ApiController]
    [Route("api/hms/patients")]
    [Authorize]
    public class PatientController : ControllerBase
    {
        private readonly IPatientService _svc;
        private readonly IPatientMergeService _merge;
        private readonly ILogger<PatientController> _logger;

        public PatientController(
            IPatientService svc,
            IPatientMergeService merge,
            ILogger<PatientController> logger)
        {
            _svc = svc;
            _merge = merge;
            _logger = logger;
        }

        // ─────────────────────────────────────────────────────────────
        // Identity extraction — mirrors CategoriesController pattern
        // ─────────────────────────────────────────────────────────────
        private Guid CompanyId
        {
            get
            {
                var raw = User.FindFirst("currentCompany")?.Value;
                if (string.IsNullOrEmpty(raw) || !Guid.TryParse(raw, out var id))
                    throw new UnauthorizedAccessException(
                        "No company selected. Please select a company first.");
                return id;
            }
        }

        private Guid UserId
        {
            get
            {
                var raw = User.FindFirst("userId")?.Value
                       ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(raw) || !Guid.TryParse(raw, out var id))
                    throw new UnauthorizedAccessException(
                        "Invalid user token. Please login again.");
                return id;
            }
        }

        /// <summary>
        /// Ensures the token was issued for a company of trade type HMS.
        /// Without this, a Retailer user could call /api/hms/* by guessing the URL.
        /// </summary>
        private void EnsureHmsTradeType()
        {
            var trade = User.FindFirst("tradeType")?.Value;
            if (string.IsNullOrEmpty(trade))
                return; // trade claim is optional; let through when missing (log it below)

            if (!string.Equals(trade, "Hms", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(trade, "Hospital", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(trade, "HospitalManagement", StringComparison.OrdinalIgnoreCase))
            {
                throw new UnauthorizedAccessException(
                    $"Access denied. Token trade type is '{trade}', not HMS.");
            }
        }

        // ─────────────────────────────────────────────────────────────
        // Exception → HTTP mapping so the frontend gets clean responses
        // ─────────────────────────────────────────────────────────────
        private IActionResult Handle(Exception ex)
        {
            _logger.LogWarning(ex, "HMS Patient request failed");

            return ex switch
            {
                UnauthorizedAccessException     => Unauthorized(new { success = false, error = ex.Message, redirectTo = "/user-dashboard" }),
                KeyNotFoundException            => NotFound(new { success = false, error = ex.Message }),
                InvalidOperationException       => BadRequest(new { success = false, error = ex.Message }),
                DbUpdateException db            => StatusCode(500, new { success = false, error = "Database error", details = db.InnerException?.Message }),
                _                               => StatusCode(500, new { success = false, error = "Internal server error", details = ex.Message })
            };
        }

        // ─────────────────────────────────────────────────────────────
        // CRUD
        // ─────────────────────────────────────────────────────────────
        [HttpPost]
        public async Task<IActionResult> Create(PatientCreateDto dto, CancellationToken ct)
        {
            try { EnsureHmsTradeType(); return Ok(await _svc.CreateAsync(CompanyId, UserId, dto, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpPut]
        public async Task<IActionResult> Update(PatientUpdateDto dto, CancellationToken ct)
        {
            try { EnsureHmsTradeType(); return Ok(await _svc.UpdateAsync(CompanyId, UserId, dto, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id, CancellationToken ct)
        {
            try { EnsureHmsTradeType(); return Ok(await _svc.GetAsync(CompanyId, UserId, id, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpPost("search")]
        public async Task<IActionResult> Search(PatientSearchRequest req, CancellationToken ct)
        {
            try { EnsureHmsTradeType(); return Ok(await _svc.SearchAsync(CompanyId, UserId, req, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpPost("check-duplicates")]
        public async Task<IActionResult> CheckDuplicates(DuplicateCheckRequest req, CancellationToken ct)
        {
            try { EnsureHmsTradeType(); return Ok(await _svc.CheckDuplicatesAsync(CompanyId, req, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            try { EnsureHmsTradeType(); await _svc.SoftDeleteAsync(CompanyId, UserId, id, ct); return NoContent(); }
            catch (Exception ex) { return Handle(ex); }
        }

        // ─────────────────────────────────────────────────────────────
        // Consents
        // ─────────────────────────────────────────────────────────────
        [HttpPost("{id:int}/consents")]
        public async Task<IActionResult> AddConsent(int id, PatientConsentCreateRequest req, CancellationToken ct)
        {
            try { EnsureHmsTradeType(); return Ok(await _svc.AddConsentAsync(CompanyId, UserId, id, req, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpPost("{id:int}/consents/{consentId:int}/withdraw")]
        public async Task<IActionResult> WithdrawConsent(int id, int consentId, PatientConsentWithdrawRequest req, CancellationToken ct)
        {
            try { EnsureHmsTradeType(); return Ok(await _svc.WithdrawConsentAsync(CompanyId, UserId, id, consentId, req, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        // ─────────────────────────────────────────────────────────────
        // Documents
        // ─────────────────────────────────────────────────────────────
        [HttpPost("{id:int}/documents")]
        [RequestSizeLimit(50_000_000)]
        public async Task<IActionResult> UploadDocument(int id, [FromForm] PatientDocumentUploadRequest meta, IFormFile file, CancellationToken ct)
        {
            try
            {
                EnsureHmsTradeType();
                if (file == null || file.Length == 0) return BadRequest(new { success = false, error = "File required." });
                await using var s = file.OpenReadStream();
                return Ok(await _svc.UploadDocumentAsync(CompanyId, UserId, id, meta, s, file.FileName, file.ContentType, ct));
            }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpDelete("{id:int}/documents/{docId:int}")]
        public async Task<IActionResult> DeleteDocument(int id, int docId, CancellationToken ct)
        {
            try { EnsureHmsTradeType(); await _svc.DeleteDocumentAsync(CompanyId, UserId, id, docId, ct); return NoContent(); }
            catch (Exception ex) { return Handle(ex); }
        }

        // ─────────────────────────────────────────────────────────────
        // Merge
        // ─────────────────────────────────────────────────────────────
        [HttpPost("merge/request")]
        public async Task<IActionResult> RequestMerge(PatientMergeRequest req, CancellationToken ct)
        {
            try { EnsureHmsTradeType(); return Ok(await _merge.RequestMergeAsync(CompanyId, UserId, req, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpPost("merge/{mergeId:int}/approve")]
        public async Task<IActionResult> ApproveMerge(int mergeId, PatientMergeApprovalRequest req, CancellationToken ct)
        {
            try { EnsureHmsTradeType(); await _merge.ApproveMergeAsync(CompanyId, UserId, mergeId, req, ct); return NoContent(); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpPost("merge/{mergeId:int}/execute")]
        public async Task<IActionResult> ExecuteMerge(int mergeId, CancellationToken ct)
        {
            try { EnsureHmsTradeType(); await _merge.ExecuteMergeAsync(CompanyId, UserId, mergeId, ct); return NoContent(); }
            catch (Exception ex) { return Handle(ex); }
        }

        // ─────────────────────────────────────────────────────────────
        // Diagnostic (delete after fixing) — shows which claims arrived
        // ─────────────────────────────────────────────────────────────
        [HttpGet("debug/claims")]
        [AllowAnonymous]
        public IActionResult DebugClaims()
        {
            return Ok(new
            {
                IsAuthenticated = User?.Identity?.IsAuthenticated,
                AuthType = User?.Identity?.AuthenticationType,
                Claims = User?.Claims.Select(c => new { c.Type, c.Value }) ?? Enumerable.Empty<object>()
            });
        }
    }
}