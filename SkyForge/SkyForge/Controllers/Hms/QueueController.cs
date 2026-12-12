using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkyForge.DTOs.Hms.AppointmentDto;
using SkyForge.Models.Hms.SharedEnums;
using SkyForge.Services.Hms;
using System.Security.Claims;

namespace SkyForge.Controllers.Hms
{
    [ApiController]
    [Route("api/hms/queue")]
    [Authorize]
    public class QueueController : ControllerBase
    {
        private readonly IQueueService _svc;
        private readonly ILogger<QueueController> _logger;

        public QueueController(IQueueService svc, ILogger<QueueController> logger)
        {
            _svc = svc;
            _logger = logger;
        }

        // ─────────────────────────────────────────────────────────────
        // Identity extraction — mirrors AppointmentController pattern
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
            _logger.LogWarning(ex, "HMS Queue request failed");

            return ex switch
            {
                UnauthorizedAccessException => Unauthorized(new { success = false, error = ex.Message }),
                KeyNotFoundException         => NotFound(new { success = false, error = ex.Message }),
                InvalidOperationException    => BadRequest(new { success = false, error = ex.Message }),
                _                            => StatusCode(500, new { success = false, error = ex.Message })
            };
        }

        // ─────────────────────────────────────────────────────────────
        // GET /api/hms/queue?date=YYYY-MM-DD&doctorId=&status=
        // ─────────────────────────────────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> Get(
            [FromQuery] DateTime? date,
            [FromQuery] int? doctorId,
            [FromQuery] QueueStatus? status,
            CancellationToken ct)
        {
            try
            {
                var day = (date ?? DateTime.UtcNow.Date).Date;
                var tokens = await _svc.GetQueueAsync(CompanyId, day, doctorId, status, ct);
                return Ok(tokens);
            }
            catch (Exception ex) { return Handle(ex); }
        }

        // ─────────────────────────────────────────────────────────────
        // PATCH /api/hms/queue/{id}/call
        // ─────────────────────────────────────────────────────────────
        [HttpPatch("{id:int}/call")]
        public async Task<IActionResult> Call(int id, CancellationToken ct)
        {
            try { return Ok(await _svc.CallAsync(CompanyId, UserId, id, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        // ─────────────────────────────────────────────────────────────
        // PATCH /api/hms/queue/{id}/skip
        // ─────────────────────────────────────────────────────────────
        [HttpPatch("{id:int}/skip")]
        public async Task<IActionResult> Skip(int id, CancellationToken ct)
        {
            try { return Ok(await _svc.SkipAsync(CompanyId, UserId, id, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        // ─────────────────────────────────────────────────────────────
        // PATCH /api/hms/queue/{id}/priority
        // Body: { "priority": "Urgent", "reason": "Chest pain" }
        // ─────────────────────────────────────────────────────────────
        [HttpPatch("{id:int}/priority")]
        public async Task<IActionResult> ChangePriority(
            int id,
            [FromBody] QueuePriorityChangeDto dto,
            CancellationToken ct)
        {
            try { return Ok(await _svc.ChangePriorityAsync(CompanyId, UserId, id, dto, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }
    }
}