using SkyForge.DTOs.Hms.DoctorDto;
using SkyForge.Models.Hms.DoctorModel;


namespace SkyForge.Services.Hms
{
    public interface IDoctorService
    {
        // CRUD
        Task<DoctorResponseDto>  CreateAsync(Guid companyId, Guid userId, DoctorCreateDto dto, CancellationToken ct = default);
        Task<DoctorResponseDto>  UpdateAsync(Guid companyId, Guid userId, DoctorUpdateDto dto, CancellationToken ct = default);
        Task<DoctorResponseDto>  GetAsync(Guid companyId, int doctorId, CancellationToken ct = default);
        Task<DoctorSearchResult> SearchAsync(Guid companyId, DoctorSearchRequest req, CancellationToken ct = default);
        Task                     SetActiveAsync(Guid companyId, Guid userId, int doctorId, bool active, string? reason, CancellationToken ct = default);

        // Schedules
        Task<List<DoctorScheduleResponse>> ListSchedulesAsync(Guid companyId, int doctorId, CancellationToken ct = default);
        Task<DoctorScheduleResponse>       AddScheduleAsync(Guid companyId, int doctorId, DoctorScheduleCreateRequest req, CancellationToken ct = default);
        Task<DoctorScheduleResponse>       UpdateScheduleAsync(Guid companyId, int doctorId, int scheduleId, DoctorScheduleCreateRequest req, CancellationToken ct = default);
        Task                               DeleteScheduleAsync(Guid companyId, int doctorId, int scheduleId, CancellationToken ct = default);

        // Leaves
        Task<List<DoctorLeave>>  ListLeavesAsync(Guid companyId, int doctorId, CancellationToken ct = default);
        Task<DoctorLeave>        RequestLeaveAsync(Guid companyId, Guid userId, int doctorId, DoctorLeaveCreateRequest req, CancellationToken ct = default);
        Task<DoctorLeave>        DecideLeaveAsync(Guid companyId, Guid userId, int leaveId, DoctorLeaveDecisionRequest req, CancellationToken ct = default);

        // Documents
        Task<DoctorDocumentResponse> UploadDocumentAsync(Guid companyId, Guid userId, int doctorId, string documentType, Stream file, string fileName, string contentType, DateTime? expiryDate, CancellationToken ct = default);
        Task                         DeleteDocumentAsync(Guid companyId, int doctorId, int documentId, CancellationToken ct = default);

        // Commissions
        Task<List<DoctorCommissionRuleResponse>> ListCommissionRulesAsync(Guid companyId, int doctorId, CancellationToken ct = default);
        Task<DoctorCommissionRuleResponse>       AddCommissionRuleAsync(Guid companyId, int doctorId, DoctorCommissionRuleCreateRequest req, CancellationToken ct = default);
        Task                                     DeleteCommissionRuleAsync(Guid companyId, int doctorId, int ruleId, CancellationToken ct = default);
    }
}