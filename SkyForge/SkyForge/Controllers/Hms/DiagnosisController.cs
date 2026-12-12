using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkyForge.DTOs.Hms.DiagnosisDto;
using SkyForge.Services.Hms;

namespace SkyForge.Controllers.Hms
{
    [ApiController]
    [Route("api/hms")]
    [Authorize]
    public class DiagnosisController : ControllerBase
    {
        private readonly IDiagnosisService _svc;
        private readonly ILogger<DiagnosisController> _logger;

        public DiagnosisController(IDiagnosisService svc, ILogger<DiagnosisController> logger)
        { _svc = svc; _logger = logger; }

        private Guid CompanyId => Guid.Parse(User.FindFirst("currentCompany")!.Value!);

        private IActionResult Handle(Exception ex)
        {
            _logger.LogWarning(ex, "Diagnosis request failed");
            return ex switch
            {
                UnauthorizedAccessException => Unauthorized(new { error = ex.Message }),
                KeyNotFoundException         => NotFound(new { error = ex.Message }),
                InvalidOperationException    => BadRequest(new { error = ex.Message }),
                _                            => StatusCode(500, new { error = "Internal server error", details = ex.Message })
            };
        }

        [HttpGet("diagnosis-codes")]
        public async Task<IActionResult> SearchCatalog([FromQuery] string? q, CancellationToken ct)
        {
            try { return Ok(await _svc.SearchCatalogAsync(q ?? "", ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpGet("encounters/{encounterId:int}/diagnoses")]
        public async Task<IActionResult> GetForEncounter(int encounterId, CancellationToken ct)
        {
            try { return Ok(await _svc.GetForEncounterAsync(CompanyId, encounterId, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpPost("encounters/{encounterId:int}/diagnoses")]
        public async Task<IActionResult> Add(int encounterId, [FromBody] EncounterDiagnosisCreateDto dto, CancellationToken ct)
        {
            try { return Ok(await _svc.AddAsync(CompanyId, encounterId, dto, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpDelete("encounters/{encounterId:int}/diagnoses/{id:int}")]
        public async Task<IActionResult> Delete(int encounterId, int id, CancellationToken ct)
        {
            try { await _svc.DeleteAsync(CompanyId, encounterId, id, ct); return NoContent(); }
            catch (Exception ex) { return Handle(ex); }
        }
    }
}