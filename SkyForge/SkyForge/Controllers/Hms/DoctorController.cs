using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkyForge.DTOs.Hms.DoctorDto;
using SkyForge.Services.Hms;
using System.Security.Claims;

namespace SkyForge.Controllers.Hms
{
    [ApiController]
    [Route("api/hms/doctors")]
    [Authorize]
    public class DoctorController : ControllerBase
    {
        private readonly IDoctorService _svc;
        private readonly ILogger<DoctorController> _logger;

        public DoctorController(IDoctorService svc, ILogger<DoctorController> logger)
        {
            _svc = svc;
            _logger = logger;
        }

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
                var raw = User.FindFirst("userId")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(raw) || !Guid.TryParse(raw, out var id))
                    throw new UnauthorizedAccessException("Invalid user token.");
                return id;
            }
        }

        private IActionResult Handle(Exception ex) => ex switch
        {
            UnauthorizedAccessException => Unauthorized(new { success = false, error = ex.Message }),
            KeyNotFoundException => NotFound(new { success = false, error = ex.Message }),
            InvalidOperationException => BadRequest(new { success = false, error = ex.Message }),
            _ => StatusCode(500, new { success = false, error = ex.Message })
        };

        // ─── CRUD ─────────────────────────────────────────────
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DoctorCreateDto dto, CancellationToken ct)
        {
            try { return Ok(await _svc.CreateAsync(CompanyId, UserId, dto, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] DoctorUpdateDto dto, CancellationToken ct)
        {
            try { return Ok(await _svc.UpdateAsync(CompanyId, UserId, dto, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id, CancellationToken ct)
        {
            try { return Ok(await _svc.GetAsync(CompanyId, id, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpPost("search")]
        public async Task<IActionResult> Search([FromBody] DoctorSearchRequest req, CancellationToken ct)
        {
            try { return Ok(await _svc.SearchAsync(CompanyId, req, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        // [HttpPatch("{id:int}/active")]
        // public async Task<IActionResult> SetActive(int id, [FromBody] dynamic body, CancellationToken ct)
        // {
        //     try
        //     {
        //         bool active = (bool)body.active;
        //         string? reason = (string?)body.reason;
        //         await _svc.SetActiveAsync(CompanyId, UserId, id, active, reason, ct);
        //         return NoContent();
        //     }
        //     catch (Exception ex) { return Handle(ex); }
        // }

        [HttpPatch("{id:int}/active")]
        public async Task<IActionResult> SetActive(
            int id,
            [FromBody] SetDoctorActiveRequest body,
            CancellationToken ct)
        {
            try
            {
                await _svc.SetActiveAsync(CompanyId, UserId, id, body.Active, body.Reason, ct);
                return NoContent();
            }
            catch (Exception ex) { return Handle(ex); }
        }

        // ─── SCHEDULES ─────────────────────────────────────────────
        [HttpGet("{id:int}/schedules")]
        public async Task<IActionResult> ListSchedules(int id, CancellationToken ct)
        {
            try { return Ok(await _svc.ListSchedulesAsync(CompanyId, id, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpPost("{id:int}/schedules")]
        public async Task<IActionResult> AddSchedule(int id, [FromBody] DoctorScheduleCreateRequest req, CancellationToken ct)
        {
            try { return Ok(await _svc.AddScheduleAsync(CompanyId, id, req, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpPut("{id:int}/schedules/{scheduleId:int}")]
        public async Task<IActionResult> UpdateSchedule(int id, int scheduleId, [FromBody] DoctorScheduleCreateRequest req, CancellationToken ct)
        {
            try { return Ok(await _svc.UpdateScheduleAsync(CompanyId, id, scheduleId, req, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpDelete("{id:int}/schedules/{scheduleId:int}")]
        public async Task<IActionResult> DeleteSchedule(int id, int scheduleId, CancellationToken ct)
        {
            try { await _svc.DeleteScheduleAsync(CompanyId, id, scheduleId, ct); return NoContent(); }
            catch (Exception ex) { return Handle(ex); }
        }

        // ─── LEAVES ─────────────────────────────────────────────
        [HttpGet("{id:int}/leaves")]
        public async Task<IActionResult> ListLeaves(int id, CancellationToken ct)
        {
            try { return Ok(await _svc.ListLeavesAsync(CompanyId, id, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpPost("{id:int}/leaves")]
        public async Task<IActionResult> RequestLeave(int id, [FromBody] DoctorLeaveCreateRequest req, CancellationToken ct)
        {
            try { return Ok(await _svc.RequestLeaveAsync(CompanyId, UserId, id, req, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpPost("leaves/{leaveId:int}/decision")]
        public async Task<IActionResult> DecideLeave(int leaveId, [FromBody] DoctorLeaveDecisionRequest req, CancellationToken ct)
        {
            try { return Ok(await _svc.DecideLeaveAsync(CompanyId, UserId, leaveId, req, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        // ─── DOCUMENTS ─────────────────────────────────────────────
        [HttpPost("{id:int}/documents")]
        [RequestSizeLimit(50_000_000)]
        public async Task<IActionResult> UploadDocument(int id, [FromForm] string documentType, IFormFile file, [FromForm] DateTime? expiryDate, CancellationToken ct)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest(new { success = false, error = "File required." });
                await using var s = file.OpenReadStream();
                return Ok(await _svc.UploadDocumentAsync(CompanyId, UserId, id, documentType, s, file.FileName, file.ContentType, expiryDate, ct));
            }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpDelete("{id:int}/documents/{docId:int}")]
        public async Task<IActionResult> DeleteDocument(int id, int docId, CancellationToken ct)
        {
            try { await _svc.DeleteDocumentAsync(CompanyId, id, docId, ct); return NoContent(); }
            catch (Exception ex) { return Handle(ex); }
        }

        // ─── COMMISSIONS ─────────────────────────────────────────────
        [HttpGet("{id:int}/commission-rules")]
        public async Task<IActionResult> ListCommissionRules(int id, CancellationToken ct)
        {
            try { return Ok(await _svc.ListCommissionRulesAsync(CompanyId, id, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpPost("{id:int}/commission-rules")]
        public async Task<IActionResult> AddCommissionRule(int id, [FromBody] DoctorCommissionRuleCreateRequest req, CancellationToken ct)
        {
            try { return Ok(await _svc.AddCommissionRuleAsync(CompanyId, id, req, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpDelete("{id:int}/commission-rules/{ruleId:int}")]
        public async Task<IActionResult> DeleteCommissionRule(int id, int ruleId, CancellationToken ct)
        {
            try { await _svc.DeleteCommissionRuleAsync(CompanyId, id, ruleId, ct); return NoContent(); }
            catch (Exception ex) { return Handle(ex); }
        }
    }
}