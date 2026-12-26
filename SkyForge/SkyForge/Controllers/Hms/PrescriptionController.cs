using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkyForge.DTOs.Hms.PrescriptionDto;
using SkyForge.Services.Hms;

namespace SkyForge.Controllers.Hms
{
    [ApiController]
    [Route("api/hms")]
    [Authorize]
    public class PrescriptionController : ControllerBase
    {
        private readonly IPrescriptionService _svc;
        private readonly ILogger<PrescriptionController> _logger;

        public PrescriptionController(IPrescriptionService svc, ILogger<PrescriptionController> logger)
        { _svc = svc; _logger = logger; }

        private Guid CompanyId => Guid.Parse(User.FindFirst("currentCompany")!.Value!);
        private Guid UserId => Guid.Parse(User.FindFirst("userId")!.Value!);

        private IActionResult Handle(Exception ex)
        {
            _logger.LogWarning(ex, "Prescription request failed");
            return ex switch
            {
                UnauthorizedAccessException => Unauthorized(new { error = ex.Message }),
                KeyNotFoundException => NotFound(new { error = ex.Message }),
                InvalidOperationException => BadRequest(new { error = ex.Message }),
                _ => StatusCode(500, new { error = "Internal server error", details = ex.Message })
            };
        }

        [HttpGet("medications")]
        public async Task<IActionResult> SearchMedications([FromQuery] string? q, CancellationToken ct)
        {
            try { return Ok(await _svc.SearchMedicationsAsync(q ?? "", ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpGet("encounters/{encounterId:int}/prescriptions")]
        public async Task<IActionResult> GetForEncounter(int encounterId, CancellationToken ct)
        {
            try { return Ok(await _svc.GetForEncounterAsync(CompanyId, encounterId, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpGet("prescriptions/{id:int}")]
        public async Task<IActionResult> Get(int id, CancellationToken ct)
        {
            try { return Ok(await _svc.GetAsync(CompanyId, id, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpPost("encounters/{encounterId:int}/prescriptions")]
        public async Task<IActionResult> Create(int encounterId, [FromBody] PrescriptionCreateDto dto, CancellationToken ct)
        {
            try { return Ok(await _svc.CreateAsync(CompanyId, UserId, encounterId, dto, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpPut("prescriptions/{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] PrescriptionCreateDto dto, CancellationToken ct)
        {
            try { return Ok(await _svc.UpdateAsync(CompanyId, UserId, id, dto, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpPost("encounters/{encounterId:int}/prescriptions/check-safety")]
        public async Task<IActionResult> CheckSafety(int encounterId, [FromBody] PrescriptionCreateDto dto, CancellationToken ct)
        {
            try { return Ok(await _svc.CheckSafetyAsync(CompanyId, encounterId, dto, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpPost("prescriptions/{id:int}/finalize")]
        public async Task<IActionResult> Finalize(int id, CancellationToken ct)
        {
            try { return Ok(await _svc.FinalizeAsync(CompanyId, UserId, id, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpPost("prescriptions/{id:int}/cancel")]
        public async Task<IActionResult> Cancel(int id, CancellationToken ct)
        {
            try { return Ok(await _svc.CancelAsync(CompanyId, UserId, id, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpGet("medications/pending-review")]
        public async Task<IActionResult> PendingReview(CancellationToken ct)
        {
            try { return Ok(await _svc.GetPendingReviewMedicationsAsync(CompanyId, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpPut("medications/{id:int}/review")]
        public async Task<IActionResult> Review(int id, [FromBody] MedicationReviewDto dto, CancellationToken ct)
        {
            try
            {
                await _svc.ReviewMedicationAsync(CompanyId, id, dto, ct);
                return Ok();
            }
            catch (Exception ex) { return Handle(ex); }
        }
    }
}