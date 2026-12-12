using SkyForge.DTOs.Hms.PatientDto;
using SkyForge.Models.Hms.SharedEnums;

namespace SkyForge.Services.Hms
{
    public interface IDuplicatePatientDetector
    {
        Task<List<DuplicateCandidateDto>> FindDuplicatesAsync(
            Guid companyId, DuplicateCheckRequest request, CancellationToken ct = default);
    }
}