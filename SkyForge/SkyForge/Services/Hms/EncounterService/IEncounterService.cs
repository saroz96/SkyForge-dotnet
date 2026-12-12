using SkyForge.DTOs.Hms.EncounterDto;

namespace SkyForge.Services.Hms
{
    public interface IEncounterService
    {
        Task<EncounterResponseDto> CreateFromAppointmentAsync(Guid companyId, int appointmentId, CancellationToken ct = default);
        Task<EncounterResponseDto> GetAsync(Guid companyId, int encounterId, CancellationToken ct = default);
        
        // ✅ FIX: changed userId from `int` to `Guid` to match EncounterService implementation
        Task<EncounterResponseDto> UpdateAsync(Guid companyId, Guid userId, EncounterUpdateDto dto, CancellationToken ct = default);
        
        Task<EncounterResponseDto> SaveVitalsAsync(Guid companyId, Guid userId, int encounterId, VitalSignsDto dto, CancellationToken ct = default);
        Task<EncounterResponseDto> FinalizeAsync(Guid companyId, Guid userId, int encounterId, CancellationToken ct = default);
    }
}