using Microsoft.EntityFrameworkCore;
using SkyForge.Data;
using SkyForge.DTOs.Hms.DiagnosisDto;
using SkyForge.Models.Hms.DiagnosisModel;
using SkyForge.Models.Hms.SharedEnums;

namespace SkyForge.Services.Hms
{
    public interface IDiagnosisService
    {
        Task<List<DiagnosisCodeDto>> SearchCatalogAsync(string q, CancellationToken ct = default);
        Task<List<EncounterDiagnosisDto>> GetForEncounterAsync(Guid companyId, int encounterId, CancellationToken ct = default);
        Task<EncounterDiagnosisDto> AddAsync(Guid companyId, int encounterId, EncounterDiagnosisCreateDto dto, CancellationToken ct = default);
        Task DeleteAsync(Guid companyId, int encounterId, int id, CancellationToken ct = default);
    }

    public class DiagnosisService : IDiagnosisService
    {
        private readonly ApplicationDbContext _db;
        public DiagnosisService(ApplicationDbContext db) => _db = db;

        public async Task<List<DiagnosisCodeDto>> SearchCatalogAsync(string q, CancellationToken ct = default)
        {
            var query = _db.DiagnosisCodes.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(q))
            {
                var s = q.Trim();
                query = query.Where(c => EF.Functions.ILike(c.Display, $"%{s}%") || c.Code.StartsWith(s));
            }
            return await query.OrderBy(c => c.Code)
                .Take(30)
                .Select(c => new DiagnosisCodeDto { Id = c.Id, System = c.System, Code = c.Code, Display = c.Display })
                .ToListAsync(ct);
        }

        public async Task<List<EncounterDiagnosisDto>> GetForEncounterAsync(Guid companyId, int encounterId, CancellationToken ct = default)
        {
            return await _db.EncounterDiagnoses.AsNoTracking()
                .Where(d => d.EncounterId == encounterId && d.Encounter.CompanyId == companyId)
                .OrderBy(d => d.Type).ThenBy(d => d.CreatedAt)
                .Select(d => new EncounterDiagnosisDto
                {
                    Id = d.Id,
                    DiagnosisCodeId = d.DiagnosisCodeId,
                    Code = d.Code,
                    System = d.System,
                    Description = d.Description,
                    Type = d.Type,
                    Certainty = d.Certainty,
                    OnsetDate = d.OnsetDate,
                    Notes = d.Notes,
                })
                .ToListAsync(ct);
        }

        public async Task<EncounterDiagnosisDto> AddAsync(Guid companyId, int encounterId, EncounterDiagnosisCreateDto dto, CancellationToken ct = default)
        {
            var enc = await _db.Encounters.FirstOrDefaultAsync(e => e.Id == encounterId && e.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Encounter not found.");

            if (enc.Status == EncounterStatus.Finalized)
                throw new InvalidOperationException("Cannot edit diagnoses of a finalized encounter.");

            DiagnosisCode? code = null;
            if (dto.DiagnosisCodeId.HasValue)
            {
                code = await _db.DiagnosisCodes.FirstOrDefaultAsync(c => c.Id == dto.DiagnosisCodeId.Value, ct);
            }

            var entity = new EncounterDiagnosis
            {
                EncounterId = encounterId,
                DiagnosisCodeId = code?.Id,
                Code = code?.Code,
                System = code?.System,
                Description = string.IsNullOrWhiteSpace(dto.Description) ? (code?.Display ?? "") : dto.Description,
                Type = dto.Type,
                Certainty = dto.Certainty,
                OnsetDate = dto.OnsetDate,
                Notes = dto.Notes,
            };
            _db.EncounterDiagnoses.Add(entity);
            await _db.SaveChangesAsync(ct);

            return new EncounterDiagnosisDto
            {
                Id = entity.Id,
                DiagnosisCodeId = entity.DiagnosisCodeId,
                Code = entity.Code,
                System = entity.System,
                Description = entity.Description,
                Type = entity.Type,
                Certainty = entity.Certainty,
                OnsetDate = entity.OnsetDate,
                Notes = entity.Notes,
            };
        }

        public async Task DeleteAsync(Guid companyId, int encounterId, int id, CancellationToken ct = default)
        {
            var d = await _db.EncounterDiagnoses
                .Include(x => x.Encounter)
                .FirstOrDefaultAsync(x => x.Id == id && x.EncounterId == encounterId && x.Encounter.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Diagnosis not found.");

            if (d.Encounter.Status == EncounterStatus.Finalized)
                throw new InvalidOperationException("Cannot edit diagnoses of a finalized encounter.");

            _db.EncounterDiagnoses.Remove(d);
            await _db.SaveChangesAsync(ct);
        }
    }
}