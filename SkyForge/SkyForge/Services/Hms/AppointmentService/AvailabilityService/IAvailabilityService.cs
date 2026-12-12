using SkyForge.DTOs.Hms.AppointmentDto;
using SkyForge.Models.Hms.AppointmentModel;
using SkyForge.Models.Hms.SharedEnums;

namespace SkyForge.Services.Hms
{
    public interface IAvailabilityService
    {
        Task<List<AvailableSlotDto>> GetAvailableSlotsAsync(
            Guid companyId, int doctorId, DateTime date, CancellationToken ct = default);

        Task<SlotCheckResult> CheckSlotAsync(
            Guid companyId, int doctorId, DateTime date, TimeSpan slotStart, CancellationToken ct = default);
    }
}