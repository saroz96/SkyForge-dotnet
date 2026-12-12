namespace SkyForge.Services.Hms
{
    public interface IUhidGenerator
    {
        /// <summary>Generates a UHID like "HMS-2025-000001" safely under concurrency.</summary>
        Task<string> GenerateNextAsync(Guid companyId, CancellationToken ct = default);
    }
}