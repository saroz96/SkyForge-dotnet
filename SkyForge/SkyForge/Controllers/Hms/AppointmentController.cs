using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkyForge.DTOs.Hms.AppointmentDto;
using SkyForge.Services.Hms;
using System.Security.Claims;
using SkyForge.Models.Hms.AppointmentModel;
using SkyForge.Models.Hms.SharedEnums;
using SkyForge.DTOs.Hms.PatientDto;
using SkyForge.DTOs.Hms.DoctorDto;

namespace SkyForge.Controllers.Hms
{
    [ApiController]
    [Route("api/hms/appointments")]
    [Authorize]
    public class AppointmentController : ControllerBase
    {
        private readonly IAppointmentService _svc;
        private readonly IAvailabilityService _availability;

        public AppointmentController(IAppointmentService svc, IAvailabilityService availability)
        {
            _svc = svc;
            _availability = availability;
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
            KeyNotFoundException         => NotFound(new { success = false, error = ex.Message }),
            InvalidOperationException    => BadRequest(new { success = false, error = ex.Message }),
            _                            => StatusCode(500, new { success = false, error = ex.Message })
        };

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AppointmentCreateDto dto, CancellationToken ct)
        {
            try { return Ok(await _svc.CreateAsync(CompanyId, UserId, dto, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpPost("walk-in")]
        public async Task<IActionResult> WalkIn([FromBody] WalkInCreateDto dto, CancellationToken ct)
        {
            try { return Ok(await _svc.CreateWalkInAsync(CompanyId, UserId, dto, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id, CancellationToken ct)
        {
            try { return Ok(await _svc.GetAsync(CompanyId, id, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpPost("search")]
        public async Task<IActionResult> Search([FromBody] AppointmentSearchRequest req, CancellationToken ct)
        {
            try { return Ok(await _svc.SearchAsync(CompanyId, req, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpPatch("{id:int}/confirm")]
        public async Task<IActionResult> Confirm(int id, CancellationToken ct)
        {
            try { return Ok(await _svc.ConfirmAsync(CompanyId, UserId, id, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpPatch("{id:int}/check-in")]
        public async Task<IActionResult> CheckIn(int id, CancellationToken ct)
        {
            try { return Ok(await _svc.CheckInAsync(CompanyId, UserId, id, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpPatch("{id:int}/start-consultation")]
        public async Task<IActionResult> StartConsultation(int id, CancellationToken ct)
        {
            try { return Ok(await _svc.StartConsultationAsync(CompanyId, UserId, id, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpPatch("{id:int}/complete")]
        public async Task<IActionResult> Complete(int id, CancellationToken ct)
        {
            try { return Ok(await _svc.CompleteAsync(CompanyId, UserId, id, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpPatch("{id:int}/cancel")]
        public async Task<IActionResult> Cancel(int id, [FromBody] AppointmentCancelDto dto, CancellationToken ct)
        {
            try { return Ok(await _svc.CancelAsync(CompanyId, UserId, id, dto, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpPatch("{id:int}/no-show")]
        public async Task<IActionResult> NoShow(int id, CancellationToken ct)
        {
            try { return Ok(await _svc.MarkNoShowAsync(CompanyId, UserId, id, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpPatch("{id:int}/reschedule")]
        public async Task<IActionResult> Reschedule(int id, [FromBody] AppointmentRescheduleDto dto, CancellationToken ct)
        {
            try { return Ok(await _svc.RescheduleAsync(CompanyId, UserId, id, dto, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        // ─── AVAILABILITY ───────────────────────────────────
        [HttpGet("availability/{doctorId:int}")]
        public async Task<IActionResult> GetAvailability(int doctorId, [FromQuery] DateTime date, CancellationToken ct)
        {
            try { return Ok(await _availability.GetAvailableSlotsAsync(CompanyId, doctorId, date, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }

        [HttpPost("availability/{doctorId:int}/check")]
        public async Task<IActionResult> CheckSlot(int doctorId, [FromBody] SlotCheckRequest req, CancellationToken ct)
        {
            try { return Ok(await _availability.CheckSlotAsync(CompanyId, doctorId, req.Date, req.SlotStart, ct)); }
            catch (Exception ex) { return Handle(ex); }
        }
    }
}