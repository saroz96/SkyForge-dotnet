using SkyForge.DTOs.Hms.PatientDto;

namespace SkyForge.Services.Hms
{
    public interface IPatientService
    {
        Task<PatientResponseDto> CreateAsync(Guid companyId, Guid userId, PatientCreateDto dto, CancellationToken ct = default);
        Task<PatientResponseDto> UpdateAsync(Guid companyId, Guid userId, PatientUpdateDto dto, CancellationToken ct = default);
        Task<PatientResponseDto> GetAsync(Guid companyId, Guid userId, int patientId, CancellationToken ct = default);
        Task<PatientSearchResult> SearchAsync(Guid companyId, Guid userId, PatientSearchRequest req, CancellationToken ct = default);
        Task<List<DuplicateCandidateDto>> CheckDuplicatesAsync(Guid companyId, DuplicateCheckRequest req, CancellationToken ct = default);
        Task SoftDeleteAsync(Guid companyId, Guid userId, int patientId, CancellationToken ct = default);

        // Sub-resources
        Task<PatientConsentResponse> AddConsentAsync(Guid companyId, Guid userId, int patientId, PatientConsentCreateRequest req, CancellationToken ct = default);
        Task<PatientConsentResponse> WithdrawConsentAsync(Guid companyId, Guid userId, int patientId, int consentId, PatientConsentWithdrawRequest req, CancellationToken ct = default);

        Task<PatientDocumentResponse> UploadDocumentAsync(Guid companyId, Guid userId, int patientId, PatientDocumentUploadRequest meta, Stream fileStream, string fileName, string contentType, CancellationToken ct = default);
        Task DeleteDocumentAsync(Guid companyId, Guid userId, int patientId, int documentId, CancellationToken ct = default);
    }
}