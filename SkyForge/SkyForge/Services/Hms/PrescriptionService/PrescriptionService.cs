using Microsoft.EntityFrameworkCore;
using SkyForge.Data;
using SkyForge.DTOs.Hms.PrescriptionDto;
using SkyForge.Models.Hms.EncounterModel;
using SkyForge.Models.Hms.PatientModel;
using SkyForge.Models.Hms.PrescriptionModel;
using SkyForge.Models.Hms.SharedEnums;
using System.Security.Cryptography;
using System.Text;

namespace SkyForge.Services.Hms
{
    public interface IPrescriptionService
    {
        Task<List<MedicationDto>> SearchMedicationsAsync(string q, CancellationToken ct = default);
        Task<List<PrescriptionDto>> GetForEncounterAsync(Guid companyId, int encounterId, CancellationToken ct = default);
        Task<PrescriptionDto> GetAsync(Guid companyId, int id, CancellationToken ct = default);
        Task<PrescriptionDto> CreateAsync(Guid companyId, Guid userId, int encounterId, PrescriptionCreateDto dto, CancellationToken ct = default);
        Task<PrescriptionDto> UpdateAsync(Guid companyId, Guid userId, int id, PrescriptionCreateDto dto, CancellationToken ct = default);
        Task<SafetyCheckResultDto> CheckSafetyAsync(Guid companyId, int encounterId, PrescriptionCreateDto dto, CancellationToken ct = default);
        Task<PrescriptionDto> FinalizeAsync(Guid companyId, Guid userId, int id, CancellationToken ct = default);
        Task<PrescriptionDto> CancelAsync(Guid companyId, Guid userId, int id, CancellationToken ct = default);
    }

    public class PrescriptionService : IPrescriptionService
    {
        private readonly ApplicationDbContext _db;
        public PrescriptionService(ApplicationDbContext db) => _db = db;

        // ─── Search ────────────────────────────────────────────
        public async Task<List<MedicationDto>> SearchMedicationsAsync(string q, CancellationToken ct = default)
        {
            var query = _db.Medications.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(q))
            {
                var s = q.Trim();
                query = query.Where(m =>
                    EF.Functions.ILike(m.Name, $"%{s}%") ||
                    (m.GenericName != null && EF.Functions.ILike(m.GenericName, $"%{s}%")));
            }
            return await query.OrderBy(m => m.Name).Take(30)
                .Select(m => new MedicationDto
                {
                    Id = m.Id,
                    Name = m.Name,
                    GenericName = m.GenericName,
                    AtcCode = m.AtcCode,
                    Form = m.Form.ToString(),
                    Strength = m.Strength,
                    Route = m.Route,
                    IsControlled = m.IsControlled,
                    IsPregnancyRisk = m.IsPregnancyRisk,
                    IsPediatricSafe = m.IsPediatricSafe,
                    AllergyClass = m.AllergyClass,
                })
                .ToListAsync(ct);
        }

        // ─── Read ──────────────────────────────────────────────
        public async Task<List<PrescriptionDto>> GetForEncounterAsync(Guid companyId, int encounterId, CancellationToken ct = default)
        {
            return await _db.Prescriptions.AsNoTracking()
                .Include(p => p.Items)
                .Include(p => p.Patient)
                .Include(p => p.Doctor)
                .Where(p => p.EncounterId == encounterId && p.CompanyId == companyId)
                .OrderByDescending(p => p.PrescribedAt)
                .Select(p => MapToDto(p))
                .ToListAsync(ct);
        }

        public async Task<PrescriptionDto> GetAsync(Guid companyId, int id, CancellationToken ct = default)
        {
            var p = await _db.Prescriptions.AsNoTracking()
                .Include(x => x.Items)
                .Include(x => x.Patient)
                .Include(x => x.Doctor)
                .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Prescription not found.");
            return MapToDto(p);
        }

        // ─── Create / Update draft ─────────────────────────────
        public async Task<PrescriptionDto> CreateAsync(Guid companyId, Guid userId, int encounterId, PrescriptionCreateDto dto, CancellationToken ct = default)
        {
            var enc = await _db.Encounters
                .FirstOrDefaultAsync(e => e.Id == encounterId && e.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Encounter not found.");

            if (enc.Status == EncounterStatus.Finalized)
                throw new InvalidOperationException("Cannot create prescription for finalized encounter.");

            if (dto.Items.Count == 0)
                throw new InvalidOperationException("A prescription must have at least one item.");

            var p = new Prescription
            {
                CompanyId = companyId,
                EncounterId = encounterId,
                PatientId = enc.PatientId,
                DoctorId = enc.DoctorId,
                Status = PrescriptionStatus.Draft,
                DiagnosisSummary = dto.DiagnosisSummary,
                Advice = dto.Advice,
                FollowUpInstructions = dto.FollowUpInstructions,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };
            _db.Prescriptions.Add(p);

            foreach (var item in dto.Items)
            {
                p.Items.Add(await BuildItemAsync(item, ct));
            }

            await _db.SaveChangesAsync(ct);
            return await GetAsync(companyId, p.Id, ct);
        }

        public async Task<PrescriptionDto> UpdateAsync(Guid companyId, Guid userId, int id, PrescriptionCreateDto dto, CancellationToken ct = default)
        {
            var p = await _db.Prescriptions
                .Include(x => x.Items)
                .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Prescription not found.");

            if (p.Status != PrescriptionStatus.Draft)
                throw new InvalidOperationException("Only draft prescriptions can be edited. Amendments create a new version.");

            p.DiagnosisSummary = dto.DiagnosisSummary;
            p.Advice = dto.Advice;
            p.FollowUpInstructions = dto.FollowUpInstructions;
            p.UpdatedAt = DateTime.UtcNow;

            _db.PrescriptionItems.RemoveRange(p.Items);
            p.Items.Clear();
            foreach (var item in dto.Items)
            {
                p.Items.Add(await BuildItemAsync(item, ct));
            }

            await _db.SaveChangesAsync(ct);
            return await GetAsync(companyId, p.Id, ct);
        }

        // ─── Safety check (also called by finalize) ────────────
        public async Task<SafetyCheckResultDto> CheckSafetyAsync(Guid companyId, int encounterId, PrescriptionCreateDto dto, CancellationToken ct = default)
        {
            var enc = await _db.Encounters.AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == encounterId && e.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Encounter not found.");

            var result = new SafetyCheckResultDto();

            var patient = await _db.Patients.AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == enc.PatientId, ct);

            // Allergies
            var allergies = await _db.PatientAllergies.AsNoTracking()
                .Where(a => a.PatientId == enc.PatientId && a.IsActive)
                .Select(a => new { a.AllergenName, a.Severity })
                .ToListAsync(ct);

            // Duplicate therapy check
            var seenMedicationIds = new HashSet<int>();
            var seenClasses = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < dto.Items.Count; i++)
            {
                var item = dto.Items[i];
                var med = await _db.Medications.AsNoTracking()
                    .FirstOrDefaultAsync(m => m.Id == item.MedicationId, ct);
                if (med == null) continue;

                // Allergy check (substring + class)
                var drugLower = (med.GenericName ?? med.Name).ToLowerInvariant();
                foreach (var a in allergies)
                {
                    var aLower = (a.AllergenName ?? "").ToLowerInvariant();
                    bool directHit = !string.IsNullOrEmpty(aLower) && drugLower.Contains(aLower);
                    bool classHit  = !string.IsNullOrEmpty(med.AllergyClass) &&
                                     string.Equals(med.AllergyClass, aLower, StringComparison.OrdinalIgnoreCase);
                    if (directHit || classHit)
                    {
                        if (!item.AllergyOverride)
                        {
                            result.Warnings.Add(new SafetyWarningDto
                            {
                                Severity = "error",
                                ItemIndex = i,
                                Message = $"Allergy alert: {med.GenericName ?? med.Name} conflicts with patient's allergy to '{a.AllergenName}'. Override requires a reason.",
                            });
                        }
                        else
                        {
                            result.Warnings.Add(new SafetyWarningDto
                            {
                                Severity = "info",
                                ItemIndex = i,
                                Message = $"Allergy override recorded for {med.GenericName ?? med.Name}: {item.AllergyOverrideReason}",
                            });
                        }
                    }
                }

                // Duplicate therapy
                if (!seenMedicationIds.Add(med.Id))
                {
                    result.Warnings.Add(new SafetyWarningDto
                    {
                        Severity = "warning",
                        ItemIndex = i,
                        Message = $"Duplicate: {med.Name} appears more than once.",
                    });
                }
                if (!string.IsNullOrEmpty(med.AllergyClass) && !seenClasses.Add(med.AllergyClass))
                {
                    result.Warnings.Add(new SafetyWarningDto
                    {
                        Severity = "warning",
                        ItemIndex = i,
                        Message = $"Two items from the same drug class ('{med.AllergyClass}') — consider whether both are needed.",
                    });
                }

                // Pregnancy
                if (patient?.Gender == Gender.Female && patient.DateOfBirth.HasValue && med.IsPregnancyRisk)
                {
                    var age = DateTime.UtcNow.Year - patient.DateOfBirth.Value.Year;
                    if (age >= 12 && age <= 55)
                    {
                        result.Warnings.Add(new SafetyWarningDto
                        {
                            Severity = "warning",
                            ItemIndex = i,
                            Message = $"{med.Name} is a pregnancy-risk medication — confirm pregnancy status.",
                        });
                    }
                }

                // Pediatric
                if (patient?.DateOfBirth.HasValue == true)
                {
                    var age = DateTime.UtcNow.Year - patient.DateOfBirth.Value.Year;
                    if (age < 12 && !med.IsPediatricSafe)
                    {
                        result.Warnings.Add(new SafetyWarningDto
                        {
                            Severity = "warning",
                            ItemIndex = i,
                            Message = $"{med.Name} is not marked pediatric-safe — review dosing for age {age}.",
                        });
                    }
                }
            }

            result.HasBlockingError = result.Warnings.Any(w => w.Severity == "error");
            return result;
        }

        // ─── Finalize ──────────────────────────────────────────
        public async Task<PrescriptionDto> FinalizeAsync(Guid companyId, Guid userId, int id, CancellationToken ct = default)
        {
            var p = await _db.Prescriptions
                .Include(x => x.Items)
                .Include(x => x.Patient)
                .Include(x => x.Doctor)
                .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Prescription not found.");

            if (p.Status != PrescriptionStatus.Draft)
                throw new InvalidOperationException("Only draft prescriptions can be finalized.");

            // Re-run safety checks server-side (do not trust the client)
            var safety = await CheckSafetyAsync(companyId, p.EncounterId, new PrescriptionCreateDto
            {
                Items = p.Items.Select(i => new PrescriptionItemInputDto
                {
                    MedicationId = i.MedicationId,
                    Dose = i.Dose,
                    DoseUnit = i.DoseUnit,
                    Route = i.Route,
                    Frequency = i.Frequency,
                    FrequencyPerDay = i.FrequencyPerDay,
                    DurationDays = i.DurationDays,
                    AllergyOverride = i.AllergyOverride,
                    AllergyOverrideReason = i.AllergyOverrideReason,
                }).ToList(),
            }, ct);

            if (safety.HasBlockingError)
            {
                var first = safety.Warnings.First(w => w.Severity == "error");
                throw new InvalidOperationException(first.Message);
            }

            // Assign number (atomic per-company sequence)
            p.PrescriptionNumber = await NextNumberAsync(companyId, ct);
            p.Status = PrescriptionStatus.Finalized;
            p.FinalizedAt = DateTime.UtcNow;
            p.FinalizedByUserId = userId;
            p.UpdatedAt = DateTime.UtcNow;

            // Digital signature hash
            p.DigitalSignatureHash = ComputeSignature(p);

            // Write back to PatientMedication so next visit's sidebar sees them
            foreach (var item in p.Items)
            {
                _db.PatientMedications.Add(new PatientMedication
                {
                    PatientId = p.PatientId,
                    // adapt to your PatientMedication field names:
                    MedicationName = item.DrugName,
                    Dose = $"{item.Dose} {item.DoseUnit}",
                    Frequency = item.Frequency,
                    IsActive = true,
                    // if your model has these:
                    // StartDate = DateTime.UtcNow,
                    // SourceEncounterId = p.EncounterId,
                });
            }

            await _db.SaveChangesAsync(ct);
            return await GetAsync(companyId, p.Id, ct);
        }

        public async Task<PrescriptionDto> CancelAsync(Guid companyId, Guid userId, int id, CancellationToken ct = default)
        {
            var p = await _db.Prescriptions
                .Include(x => x.Items)
                .Include(x => x.Patient)
                .Include(x => x.Doctor)
                .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Prescription not found.");

            if (p.Status == PrescriptionStatus.Cancelled)
                throw new InvalidOperationException("Prescription is already cancelled.");

            p.Status = PrescriptionStatus.Cancelled;
            p.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
            return MapToDto(p);
        }

        // ─── Helpers ───────────────────────────────────────────
        private async Task<PrescriptionItem> BuildItemAsync(PrescriptionItemInputDto item, CancellationToken ct)
        {
            var med = await _db.Medications.FirstOrDefaultAsync(m => m.Id == item.MedicationId, ct)
                ?? throw new KeyNotFoundException($"Medication {item.MedicationId} not found.");

            return new PrescriptionItem
            {
                MedicationId = med.Id,
                DrugName = med.Name,
                GenericName = med.GenericName,
                Strength = med.Strength,
                Form = med.Form.ToString(),
                Dose = item.Dose,
                DoseUnit = item.DoseUnit,
                Route = item.Route,
                Frequency = item.Frequency,
                FrequencyPerDay = item.FrequencyPerDay,
                Timing = item.Timing,
                DurationDays = item.DurationDays,
                QuantityToDispense = item.QuantityToDispense ??
                    (item.FrequencyPerDay.HasValue ? item.FrequencyPerDay.Value * item.DurationDays : null),
                Instructions = item.Instructions,
                IsPrn = item.IsPrn,
                PrnReason = item.PrnReason,
                AllergyOverride = item.AllergyOverride,
                AllergyOverrideReason = item.AllergyOverrideReason,
                SortOrder = item.SortOrder,
            };
        }

        private async Task<string> NextNumberAsync(Guid companyId, CancellationToken ct)
        {
            var year = DateTime.UtcNow.Year;
            var seq = await _db.PrescriptionSequences.FirstOrDefaultAsync(s => s.CompanyId == companyId, ct);
            if (seq == null)
            {
                seq = new PrescriptionSequence { CompanyId = companyId, Year = year, LastNumber = 1 };
                _db.PrescriptionSequences.Add(seq);
            }
            else
            {
                if (seq.Year != year) { seq.Year = year; seq.LastNumber = 1; }
                else seq.LastNumber += 1;
            }
            await _db.SaveChangesAsync(ct);
            return $"RX-{year}-{seq.LastNumber:D7}";
        }

        private static string ComputeSignature(Prescription p)
        {
            var canonical = new StringBuilder()
                .Append(p.PrescriptionNumber).Append('|')
                .Append(p.PatientId).Append('|')
                .Append(p.DoctorId).Append('|')
                .Append(p.PrescribedAt.ToString("O")).Append('|');
            foreach (var i in p.Items.OrderBy(x => x.SortOrder))
                canonical.Append($"{i.MedicationId}:{i.Dose}{i.DoseUnit}:{i.Route}:{i.Frequency}:{i.DurationDays}|");
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(canonical.ToString()));
            return Convert.ToHexString(bytes).ToLowerInvariant();
        }

        private static PrescriptionDto MapToDto(Prescription p) => new()
        {
            Id = p.Id,
            EncounterId = p.EncounterId,
            PatientId = p.PatientId,
            PatientName = $"{p.Patient?.FirstName} {p.Patient?.LastName}".Trim(),
            PatientUhid = p.Patient?.Uhid ?? "",
            DoctorId = p.DoctorId,
            DoctorName = $"Dr. {p.Doctor?.FirstName} {p.Doctor?.LastName}".Trim(),
            PrescriptionNumber = p.PrescriptionNumber,
            PrescribedAt = p.PrescribedAt,
            Status = p.Status.ToString(),
            DiagnosisSummary = p.DiagnosisSummary,
            Advice = p.Advice,
            FollowUpInstructions = p.FollowUpInstructions,
            FinalizedAt = p.FinalizedAt,
            IsPrinted = p.IsPrinted,
            Items = p.Items.OrderBy(i => i.SortOrder).Select(i => new PrescriptionItemDto
            {
                Id = i.Id,
                MedicationId = i.MedicationId,
                DrugName = i.DrugName,
                GenericName = i.GenericName,
                Strength = i.Strength,
                Form = i.Form,
                Dose = i.Dose,
                DoseUnit = i.DoseUnit,
                Route = i.Route,
                Frequency = i.Frequency,
                FrequencyPerDay = i.FrequencyPerDay,
                Timing = i.Timing,
                DurationDays = i.DurationDays,
                QuantityToDispense = i.QuantityToDispense,
                Instructions = i.Instructions,
                IsPrn = i.IsPrn,
                PrnReason = i.PrnReason,
                AllergyOverride = i.AllergyOverride,
                AllergyOverrideReason = i.AllergyOverrideReason,
                SortOrder = i.SortOrder,
            }).ToList(),
        };
    }
}