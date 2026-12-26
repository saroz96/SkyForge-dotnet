using SkyForge.Dto.RetailerDto.PurchaseBillDto;

namespace SkyForge.Services.Retailer.ImportCostComponentServices
{
    public interface IImportCostComponentService
    {
        Task<List<ImportCostComponentDto>> GetAllAsync(Guid companyId, bool includeInactive = false);

        Task<ImportCostComponentDto?> GetByIdAsync(Guid companyId, Guid id);

        Task<ImportCostComponentDto> CreateAsync(
            Guid companyId,
            ImportCostComponentInputDto input);

        Task<ImportCostComponentDto> UpdateAsync(
            Guid companyId,
            Guid id,
            ImportCostComponentInputDto input);

        Task<bool> DeleteAsync(Guid companyId, Guid id);

        Task<ImportComponentSeedResultDto> SeedDefaultsAsync(Guid companyId);
    }
}
