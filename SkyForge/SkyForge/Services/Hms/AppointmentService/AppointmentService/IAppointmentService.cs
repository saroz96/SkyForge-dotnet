using SkyForge.DTOs.Hms.AppointmentDto;

namespace SkyForge.Services.Hms
{
    public interface IAppointmentService
    {
        Task<AppointmentResponseDto> CreateAsync(Guid companyId, Guid userId, AppointmentCreateDto dto, CancellationToken ct = default);
        Task<AppointmentResponseDto> CreateWalkInAsync(Guid companyId, Guid userId, WalkInCreateDto dto, CancellationToken ct = default);
        Task<AppointmentResponseDto> GetAsync(Guid companyId, int appointmentId, CancellationToken ct = default);
        Task<AppointmentSearchResult> SearchAsync(Guid companyId, AppointmentSearchRequest req, CancellationToken ct = default);

        Task<AppointmentResponseDto> ConfirmAsync(Guid companyId, Guid userId, int appointmentId, CancellationToken ct = default);
        Task<AppointmentResponseDto> CheckInAsync(Guid companyId, Guid userId, int appointmentId, CancellationToken ct = default);
        Task<AppointmentResponseDto> StartConsultationAsync(Guid companyId, Guid userId, int appointmentId, CancellationToken ct = default);
        Task<AppointmentResponseDto> CompleteAsync(Guid companyId, Guid userId, int appointmentId, CancellationToken ct = default);
        Task<AppointmentResponseDto> CancelAsync(Guid companyId, Guid userId, int appointmentId, AppointmentCancelDto dto, CancellationToken ct = default);
        Task<AppointmentResponseDto> MarkNoShowAsync(Guid companyId, Guid userId, int appointmentId, CancellationToken ct = default);
        Task<AppointmentResponseDto> RescheduleAsync(Guid companyId, Guid userId, int appointmentId, AppointmentRescheduleDto dto, CancellationToken ct = default);
    }
}