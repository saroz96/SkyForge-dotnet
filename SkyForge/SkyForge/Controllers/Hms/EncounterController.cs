using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkyForge.DTOs.Hms.EncounterDto;
using SkyForge.Services.Hms;
using System.Security.Claims;

namespace SkyForge.Controllers.Hms
{
    [ApiController]
    [Route("api/hms/encounters")]
    [Authorize]
    public class EncounterController : ControllerBase
    {
        private readonly IEncounterService _svc;
        private readonly ILogger<EncounterController> _logger;

        public EncounterController(IEncounterService svc, ILogger<EncounterController> logger)
        {
            _svc = svc;
            _logger = logger;
        }

        // ─────────────────────────────────────────────────────────────
        // Identity extraction — Safe & matches CategoriesController
        // ─────────────────────────────────────────────────────────────
        private Guid CompanyId
        {
            get
            {
                var raw = User.FindFirst("currentCompany")?.Value;
                if (string.IsNullOrEmpty(raw) || !Guid.TryParse(raw, out var id))
                    throw new UnauthorizedAccessException("No company selected.");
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
                    throw new UnauthorizedAccessException("Invalid user token.");
                return id;
            }
        }

        // ─────────────────────────────────────────────────────────────
        // Exception → HTTP mapping
        // ─────────────────────────────────────────────────────────────
        private IActionResult Handle(Exception ex)
        {
            _logger.LogWarning(ex, "HMS Encounter request failed");

            return ex switch
            {
                UnauthorizedAccessException => Unauthorized(new { error = ex.Message }),
                KeyNotFoundException         => NotFound(new { error = ex.Message }),
                InvalidOperationException    => BadRequest(new { error = ex.Message }),
                _                            => StatusCode(500, new { error = "Internal server error", details = ex.Message })
            };
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] EncounterCreateDto dto, CancellationToken ct)
        {
            try { return Ok(await _svc.CreateFromAppointmentAsync(CompanyId, dto.AppointmentId, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id, CancellationToken ct)
        {
            try { return Ok(await _svc.GetAsync(CompanyId, id, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] EncounterUpdateDto dto, CancellationToken ct)
        {
            // ✅ FIX: Pass actual UserId instead of (int)0
            try { return Ok(await _svc.UpdateAsync(CompanyId, UserId, dto, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpPost("{id:int}/vitals")]
        public async Task<IActionResult> SaveVitals(int id, [FromBody] VitalSignsDto dto, CancellationToken ct)
        {
            try { return Ok(await _svc.SaveVitalsAsync(CompanyId, UserId, id, dto, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpPost("{id:int}/finalize")]
        public async Task<IActionResult> Finalize(int id, CancellationToken ct)
        {
            try { return Ok(await _svc.FinalizeAsync(CompanyId, UserId, id, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }
    }
}