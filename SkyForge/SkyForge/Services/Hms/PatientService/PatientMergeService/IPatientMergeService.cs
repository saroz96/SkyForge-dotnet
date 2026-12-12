using SkyForge.DTOs.Hms.PatientDto;

namespace SkyForge.Services.Hms
{
    public interface IPatientMergeService
    {
        Task<int> RequestMergeAsync(Guid companyId, Guid userId, PatientMergeRequest req, CancellationToken ct = default);
        Task ApproveMergeAsync(Guid companyId, Guid userId, int mergeLogId, PatientMergeApprovalRequest req, CancellationToken ct = default);
        Task ExecuteMergeAsync(Guid companyId, Guid userId, int mergeLogId, CancellationToken ct = default);
    }
}