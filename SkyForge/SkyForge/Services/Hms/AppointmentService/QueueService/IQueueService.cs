using SkyForge.DTOs.Hms.AppointmentDto;
using SkyForge.Models.Hms.AppointmentModel;
using SkyForge.Models.Hms.SharedEnums;

namespace SkyForge.Services.Hms
{
    public interface IQueueService
    {
        Task<List<QueueTokenResponseDto>> GetQueueAsync(
            Guid companyId, DateTime date, int? doctorId, QueueStatus? status, CancellationToken ct = default);

        Task<QueueTokenResponseDto> CallAsync(Guid companyId, Guid userId, int tokenId, CancellationToken ct = default);
        Task<QueueTokenResponseDto> SkipAsync(Guid companyId, Guid userId, int tokenId, CancellationToken ct = default);
        Task<QueueTokenResponseDto> ChangePriorityAsync(Guid companyId, Guid userId, int tokenId, QueuePriorityChangeDto dto, CancellationToken ct = default);
    }
}