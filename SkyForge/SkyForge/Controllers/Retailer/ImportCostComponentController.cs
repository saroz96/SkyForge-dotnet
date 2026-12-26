using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkyForge.Dto.RetailerDto.PurchaseBillDto;
using SkyForge.Services.Retailer.ImportCostComponentServices;
namespace SkyForge.Controllers.Retailer
{
    [ApiController]
    [Route("api/retailer/import-cost-components")]
    [Authorize]
    public class ImportCostComponentController : ControllerBase
    {
        private readonly IImportCostComponentService _service;

        public ImportCostComponentController(IImportCostComponentService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] bool includeInactive = false)
        {
            if (!TryGetCompanyId(out var companyId, out var error))
                return BadRequest(new { success = false, error });

            var components = await _service.GetAllAsync(companyId, includeInactive);
            return Ok(new { success = true, data = components });
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            if (!TryGetCompanyId(out var companyId, out var error))
                return BadRequest(new { success = false, error });

            var component = await _service.GetByIdAsync(companyId, id);
            if (component == null)
                return NotFound(new { success = false, error = "Component not found." });

            return Ok(new { success = true, data = component });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ImportCostComponentInputDto request)
        {
            if (!TryGetCompanyId(out var companyId, out var error))
                return BadRequest(new { success = false, error });

            try
            {
                var component = await _service.CreateAsync(companyId, request);
                return Ok(new { success = true, data = component });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { success = false, error = ex.Message });
            }
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] ImportCostComponentInputDto request)
        {
            if (!TryGetCompanyId(out var companyId, out var error))
                return BadRequest(new { success = false, error });

            try
            {
                var component = await _service.UpdateAsync(companyId, id, request);
                return Ok(new { success = true, data = component });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { success = false, error = ex.Message });
            }
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            if (!TryGetCompanyId(out var companyId, out var error))
                return BadRequest(new { success = false, error });

            try
            {
                var deleted = await _service.DeleteAsync(companyId, id);
                if (!deleted)
                    return NotFound(new { success = false, error = "Component not found." });

                return Ok(new { success = true });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { success = false, error = ex.Message });
            }
        }

        [HttpPost("seed-defaults")]
        public async Task<IActionResult> SeedDefaults()
        {
            if (!TryGetCompanyId(out var companyId, out var error))
                return BadRequest(new { success = false, error });

            var result = await _service.SeedDefaultsAsync(companyId);
            return Ok(new { success = true, data = result });
        }

        private bool TryGetCompanyId(out Guid companyId, out string? error)
        {
            companyId = Guid.Empty;
            var raw = User.FindFirst("currentCompany")?.Value;

            if (string.IsNullOrWhiteSpace(raw) || !Guid.TryParse(raw, out companyId))
            {
                error = "Company not selected or invalid company claim.";
                return false;
            }

            error = null;
            return true;
        }
    }
}
