using Microsoft.EntityFrameworkCore;
using SkyForge.Data;
using SkyForge.DTOs.Hms.PrescriptionDto;
using SkyForge.Models.Hms.EncounterModel;
using SkyForge.Models.Hms.PatientModel;
using SkyForge.Models.Hms.PrescriptionModel;
using SkyForge.Models.Hms.SharedEnums;
using System.Security.Cryptography;
using System.Text;
using SkyForge.Models.Hms.DiagnosisModel;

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
        // In IPrescriptionService interface:
        Task<List<MedicationDto>> GetPendingReviewMedicationsAsync(Guid companyId, CancellationToken ct = default);
        Task ReviewMedicationAsync(Guid companyId, int id, MedicationReviewDto dto, CancellationToken ct = default);
    }

    public class PrescriptionService : IPrescriptionService
    {
        private readonly ApplicationDbContext _db;
        public PrescriptionService(ApplicationDbContext db) => _db = db;

        // ─── Search ────────────────────────────────────────────
        // public async Task<List<MedicationDto>> SearchMedicationsAsync(string q, CancellationToken ct = default)
        // {
        //     var query = _db.Medications.AsNoTracking();
        //     if (!string.IsNullOrWhiteSpace(q))
        //     {
        //         var s = q.Trim();
        //         query = query.Where(m =>
        //             EF.Functions.ILike(m.Name, $"%{s}%") ||
        //             (m.GenericName != null && EF.Functions.ILike(m.GenericName, $"%{s}%")));
        //     }
        //     return await query.OrderBy(m => m.Name).Take(30)
        //         .Select(m => new MedicationDto
        //         {
        //             Id = m.Id,
        //             Name = m.Name,
        //             GenericName = m.GenericName,
        //             AtcCode = m.AtcCode,
        //             Form = m.Form.ToString(),
        //             Strength = m.Strength,
        //             Route = m.Route,
        //             IsControlled = m.IsControlled,
        //             IsPregnancyRisk = m.IsPregnancyRisk,
        //             IsPediatricSafe = m.IsPediatricSafe,
        //             AllergyClass = m.AllergyClass,
        //         })
        //         .ToListAsync(ct);
        // }

        public async Task<List<MedicationDto>> SearchMedicationsAsync(string q, CancellationToken ct = default)
        {
            var s = (q ?? "").Trim();
            var results = new List<MedicationDto>();

            // 1) HMS Medications (existing curated + auto-created)
            var hmsQuery = _db.Medications.AsNoTracking();
            if (s.Length > 0)
                hmsQuery = hmsQuery.Where(m =>
                    EF.Functions.ILike(m.Name, $"%{s}%") ||
                    (m.GenericName != null && EF.Functions.ILike(m.GenericName, $"%{s}%")));

            results.AddRange(await hmsQuery.OrderBy(m => m.Name).Take(30)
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
                    Source = "hms",
                    CompositionId = m.CompositionId,
                    ItemId = m.ItemId,
                    NeedsReview = m.NeedsReview,
                }).ToListAsync(ct));

            if (s.Length == 0) return results.OrderBy(r => r.Name).Take(50).ToList();

            // 2) Compositions not yet linked to a Medication
            var linkedCompIds = await _db.Medications
                .Where(m => m.CompositionId != null)
                .Select(m => m.CompositionId!.Value)
                .ToListAsync(ct);

            var comps = await _db.Compositions.AsNoTracking()
                .Where(c => EF.Functions.ILike(c.Name, $"%{s}%") && !linkedCompIds.Contains(c.Id))
                .OrderBy(c => c.Name).Take(20)
                .Select(c => new MedicationDto
                {
                    Id = 0,
                    Name = c.Name,
                    GenericName = c.Name,
                    Source = "composition",
                    CompositionId = c.Id,
                    NeedsReview = true,
                }).ToListAsync(ct);
            results.AddRange(comps);

            // 3) Items not yet linked to a Medication
            var linkedItemIds = await _db.Medications
                .Where(m => m.ItemId != null)
                .Select(m => m.ItemId!.Value)
                .ToListAsync(ct);

            var items = await _db.Items.AsNoTracking()
                .Include(i => i.ItemCompany)
                .Where(i => i.Status == "active" &&
                            !linkedItemIds.Contains(i.Id) &&
                            (EF.Functions.ILike(i.Name, $"%{s}%") ||
                             i.ItemCompositions.Any(ic => EF.Functions.ILike(ic.Composition.Name, $"%{s}%"))))
                .OrderBy(i => i.Name).Take(30)
                .Select(i => new MedicationDto
                {
                    Id = 0,
                    Name = i.Name,
                    GenericName = i.ItemCompositions
                        .Select(ic => ic.Composition.Name).FirstOrDefault(),
                    Source = "item",
                    ItemId = i.Id,
                    BrandName = i.Name,
                    Manufacturer = i.ItemCompany.Name,
                    NeedsReview = true,
                }).ToListAsync(ct);
            results.AddRange(items);

            // Generic first, then HMS, then brand
            return results
                .OrderBy(r => r.Source == "composition" ? 0 : r.Source == "hms" ? 1 : 2)
                .ThenBy(r => r.Name)
                .Take(50)
                .ToList();
        }


        // ─── Read ──────────────────────────────────────────────
        public async Task<List<PrescriptionDto>> GetForEncounterAsync(Guid companyId, int encounterId, CancellationToken ct = default)
        {
            // return await _db.Prescriptions.AsNoTracking()
            //     .Include(p => p.Items)
            //     .Include(p => p.Patient)
            //         .ThenInclude(pt => pt.Addresses)
            //     .Include(p => p.Doctor)
            //     .Include(p => p.Encounter)
            //     .Where(p => p.EncounterId == encounterId && p.CompanyId == companyId)
            //     .OrderByDescending(p => p.PrescribedAt)
            //     .Select(p => MapToDto(p))
            //     .ToListAsync(ct);

            var list = await _db.Prescriptions.AsNoTracking()
    .Include(p => p.Items)
    .Include(p => p.Patient).ThenInclude(pt => pt.Addresses)
    .Include(p => p.Doctor)
    .Include(p => p.Encounter)
    .Include(p => p.Company)
    .Where(p => p.EncounterId == encounterId && p.CompanyId == companyId)
    .OrderByDescending(p => p.PrescribedAt)
    .ToListAsync(ct);

            var diagnoses = await _db.EncounterDiagnoses.AsNoTracking()
                .Where(d => d.EncounterId == encounterId)
                .ToListAsync(ct);

            return list.Select(p => MapToDto(p, diagnoses)).ToList();
        }

        public async Task<PrescriptionDto> GetAsync(Guid companyId, int id, CancellationToken ct = default)
        {
            var p = await _db.Prescriptions.AsNoTracking()
                .Include(x => x.Items)
                .Include(x => x.Patient)
                    .ThenInclude(pt => pt.Addresses)
                .Include(x => x.Doctor)
                .Include(x => x.Encounter)
                .Include(x => x.Company)
                .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Prescription not found.");

            var diagnoses = await _db.EncounterDiagnoses.AsNoTracking()
.Where(d => d.EncounterId == p.EncounterId)
.ToListAsync(ct);

            return MapToDto(p, diagnoses);
        }

        // ─── Create / Update draft ─────────────────────────────
        public async Task<PrescriptionDto> CreateAsync(Guid companyId, Guid userId, int encounterId, PrescriptionCreateDto dto, CancellationToken ct = default)
        {
            var enc = await _db.Encounters
                .FirstOrDefaultAsync(e => e.Id == encounterId && e.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Encounter not found.");

            if (enc.Status == EncounterStatus.Finalized)
                throw new InvalidOperationException("Cannot create prescription for finalized encounter.");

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
        // public async Task<SafetyCheckResultDto> CheckSafetyAsync(Guid companyId, int encounterId, PrescriptionCreateDto dto, CancellationToken ct = default)
        // {
        //     var enc = await _db.Encounters.AsNoTracking()
        //         .FirstOrDefaultAsync(e => e.Id == encounterId && e.CompanyId == companyId, ct)
        //         ?? throw new KeyNotFoundException("Encounter not found.");

        //     var result = new SafetyCheckResultDto();

        //     var patient = await _db.Patients.AsNoTracking()
        //         .FirstOrDefaultAsync(p => p.Id == enc.PatientId, ct);

        //     // Allergies
        //     var allergies = await _db.PatientAllergies.AsNoTracking()
        //         .Where(a => a.PatientId == enc.PatientId && a.IsActive)
        //         .Select(a => new { a.AllergenName, a.Severity })
        //         .ToListAsync(ct);

        //     // Duplicate therapy check
        //     var seenMedicationIds = new HashSet<int>();
        //     var seenClasses = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        //     for (int i = 0; i < dto.Items.Count; i++)
        //     {
        //         var item = dto.Items[i];
        //         var med = await _db.Medications.AsNoTracking()
        //             .FirstOrDefaultAsync(m => m.Id == item.MedicationId, ct);
        //         if (med == null) continue;

        //         // Allergy check (substring + class)
        //         var drugLower = (med.GenericName ?? med.Name).ToLowerInvariant();
        //         foreach (var a in allergies)
        //         {
        //             var aLower = (a.AllergenName ?? "").ToLowerInvariant();
        //             bool directHit = !string.IsNullOrEmpty(aLower) && drugLower.Contains(aLower);
        //             bool classHit = !string.IsNullOrEmpty(med.AllergyClass) &&
        //                              string.Equals(med.AllergyClass, aLower, StringComparison.OrdinalIgnoreCase);
        //             if (directHit || classHit)
        //             {
        //                 if (!item.AllergyOverride)
        //                 {
        //                     result.Warnings.Add(new SafetyWarningDto
        //                     {
        //                         Severity = "error",
        //                         ItemIndex = i,
        //                         Message = $"Allergy alert: {med.GenericName ?? med.Name} conflicts with patient's allergy to '{a.AllergenName}'. Override requires a reason.",
        //                     });
        //                 }
        //                 else
        //                 {
        //                     result.Warnings.Add(new SafetyWarningDto
        //                     {
        //                         Severity = "info",
        //                         ItemIndex = i,
        //                         Message = $"Allergy override recorded for {med.GenericName ?? med.Name}: {item.AllergyOverrideReason}",
        //                     });
        //                 }
        //             }
        //         }

        //         // Duplicate therapy
        //         if (!seenMedicationIds.Add(med.Id))
        //         {
        //             result.Warnings.Add(new SafetyWarningDto
        //             {
        //                 Severity = "warning",
        //                 ItemIndex = i,
        //                 Message = $"Duplicate: {med.Name} appears more than once.",
        //             });
        //         }
        //         if (!string.IsNullOrEmpty(med.AllergyClass) && !seenClasses.Add(med.AllergyClass))
        //         {
        //             result.Warnings.Add(new SafetyWarningDto
        //             {
        //                 Severity = "warning",
        //                 ItemIndex = i,
        //                 Message = $"Two items from the same drug class ('{med.AllergyClass}') — consider whether both are needed.",
        //             });
        //         }

        //         // Pregnancy
        //         if (patient?.Gender == Gender.Female && patient.DateOfBirth.HasValue && med.IsPregnancyRisk)
        //         {
        //             var age = DateTime.UtcNow.Year - patient.DateOfBirth.Value.Year;
        //             if (age >= 12 && age <= 55)
        //             {
        //                 result.Warnings.Add(new SafetyWarningDto
        //                 {
        //                     Severity = "warning",
        //                     ItemIndex = i,
        //                     Message = $"{med.Name} is a pregnancy-risk medication — confirm pregnancy status.",
        //                 });
        //             }
        //         }

        //         // Pediatric
        //         if (patient?.DateOfBirth.HasValue == true)
        //         {
        //             var age = DateTime.UtcNow.Year - patient.DateOfBirth.Value.Year;
        //             if (age < 12 && !med.IsPediatricSafe)
        //             {
        //                 result.Warnings.Add(new SafetyWarningDto
        //                 {
        //                     Severity = "warning",
        //                     ItemIndex = i,
        //                     Message = $"{med.Name} is not marked pediatric-safe — review dosing for age {age}.",
        //                 });
        //             }
        //         }
        //     }

        //     result.HasBlockingError = result.Warnings.Any(w => w.Severity == "error");
        //     return result;
        // }

        public async Task<SafetyCheckResultDto> CheckSafetyAsync(
            Guid companyId, int encounterId, PrescriptionCreateDto dto, CancellationToken ct = default)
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

                // ── Resolve the Medication row by any of the three keys ──
                Medication? med = null;
                if (item.MedicationId.HasValue)
                {
                    med = await _db.Medications.AsNoTracking()
                        .FirstOrDefaultAsync(m => m.Id == item.MedicationId.Value, ct);
                }
                else if (item.CompositionId.HasValue)
                {
                    med = await _db.Medications.AsNoTracking()
                        .FirstOrDefaultAsync(m => m.CompositionId == item.CompositionId.Value, ct);
                }
                else if (item.ItemId.HasValue)
                {
                    med = await _db.Medications.AsNoTracking()
                        .FirstOrDefaultAsync(m => m.ItemId == item.ItemId.Value, ct);
                }

                // ── Unresolved: warn but do not silently skip ──
                if (med == null)
                {
                    result.Warnings.Add(new SafetyWarningDto
                    {
                        Severity = "info",
                        ItemIndex = i,
                        Message = "Safety metadata could not be resolved for this item — allergy / pregnancy / pediatric checks were skipped.",
                    });
                    continue;
                }

                // ── Unreviewed metadata: soft warning, do not block ──
                if (med.NeedsReview)
                {
                    result.Warnings.Add(new SafetyWarningDto
                    {
                        Severity = "info",
                        ItemIndex = i,
                        Message = $"Safety metadata for '{med.Name}' is pending pharmacist review — checks may be incomplete.",
                    });
                }

                // ── Allergy check (substring + class) ──
                var drugLower = (med.GenericName ?? med.Name).ToLowerInvariant();
                foreach (var a in allergies)
                {
                    var aLower = (a.AllergenName ?? "").ToLowerInvariant();
                    bool directHit = !string.IsNullOrEmpty(aLower) && drugLower.Contains(aLower);
                    bool classHit = !string.IsNullOrEmpty(med.AllergyClass) &&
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

                // ── Duplicate therapy ──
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

                // ── Pregnancy ──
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

                // ── Pediatric ──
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
                .Include(x => x.Company)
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
        // private async Task<PrescriptionItem> BuildItemAsync(PrescriptionItemInputDto item, CancellationToken ct)
        // {
        //     var med = await _db.Medications.FirstOrDefaultAsync(m => m.Id == item.MedicationId, ct)
        //         ?? throw new KeyNotFoundException($"Medication {item.MedicationId} not found.");

        //     return new PrescriptionItem
        //     {
        //         MedicationId = med.Id,
        //         DrugName = med.Name,
        //         GenericName = med.GenericName,
        //         Strength = med.Strength,
        //         Form = med.Form.ToString(),
        //         Dose = item.Dose,
        //         DoseUnit = item.DoseUnit,
        //         Route = item.Route,
        //         Frequency = item.Frequency,
        //         FrequencyPerDay = item.FrequencyPerDay,
        //         Timing = item.Timing,
        //         DurationDays = item.DurationDays,
        //         QuantityToDispense = item.QuantityToDispense ??
        //             (item.FrequencyPerDay.HasValue ? item.FrequencyPerDay.Value * item.DurationDays : null),
        //         Instructions = item.Instructions,
        //         IsPrn = item.IsPrn,
        //         PrnReason = item.PrnReason,
        //         AllergyOverride = item.AllergyOverride,
        //         AllergyOverrideReason = item.AllergyOverrideReason,
        //         SortOrder = item.SortOrder,
        //     };
        // }

        private async Task<PrescriptionItem> BuildItemAsync(PrescriptionItemInputDto item, CancellationToken ct)
        {
            var med = await EnsureMedicationAsync(item.MedicationId, item.CompositionId, item.ItemId, ct);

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

        // private static PrescriptionDto MapToDto(Prescription p) => new()
        // {
        //     Id = p.Id,
        //     EncounterId = p.EncounterId,
        //     PatientId = p.PatientId,
        //     PatientName = $"{p.Patient?.FirstName} {p.Patient?.LastName}".Trim(),
        //     PatientUhid = p.Patient?.Uhid ?? "",
        //     DoctorId = p.DoctorId,
        //     DoctorName = $"Dr. {p.Doctor?.FirstName} {p.Doctor?.LastName}".Trim(),
        //     PrescriptionNumber = p.PrescriptionNumber,
        //     PrescribedAt = p.PrescribedAt,
        //     Status = p.Status.ToString(),
        //     DiagnosisSummary = p.DiagnosisSummary,
        //     Advice = p.Advice,
        //     FollowUpInstructions = p.FollowUpInstructions,
        //     FinalizedAt = p.FinalizedAt,
        //     IsPrinted = p.IsPrinted,
        //     Items = p.Items.OrderBy(i => i.SortOrder).Select(i => new PrescriptionItemDto
        //     {
        //         Id = i.Id,
        //         MedicationId = i.MedicationId,
        //         DrugName = i.DrugName,
        //         GenericName = i.GenericName,
        //         Strength = i.Strength,
        //         Form = i.Form,
        //         Dose = i.Dose,
        //         DoseUnit = i.DoseUnit,
        //         Route = i.Route,
        //         Frequency = i.Frequency,
        //         FrequencyPerDay = i.FrequencyPerDay,
        //         Timing = i.Timing,
        //         DurationDays = i.DurationDays,
        //         QuantityToDispense = i.QuantityToDispense,
        //         Instructions = i.Instructions,
        //         IsPrn = i.IsPrn,
        //         PrnReason = i.PrnReason,
        //         AllergyOverride = i.AllergyOverride,
        //         AllergyOverrideReason = i.AllergyOverrideReason,
        //         SortOrder = i.SortOrder,
        //     }).ToList(),
        // };

        // private static PrescriptionDto MapToDto(Prescription p)
        // {
        //     // Build the patient address string from the primary address (or first available)
        //     var addr = p.Patient?.Addresses?
        //         .OrderByDescending(a => a.IsPrimary)
        //         .FirstOrDefault();

        //     var addressParts = new List<string>();
        //     if (addr != null)
        //     {
        //         if (!string.IsNullOrWhiteSpace(addr.AddressLine1)) addressParts.Add(addr.AddressLine1);
        //         if (!string.IsNullOrWhiteSpace(addr.AddressLine2)) addressParts.Add(addr.AddressLine2);
        //         if (!string.IsNullOrWhiteSpace(addr.City)) addressParts.Add(addr.City);
        //         if (!string.IsNullOrWhiteSpace(addr.District)) addressParts.Add(addr.District);
        //         if (!string.IsNullOrWhiteSpace(addr.State)) addressParts.Add(addr.State);
        //         if (!string.IsNullOrWhiteSpace(addr.PostalCode)) addressParts.Add(addr.PostalCode);
        //     }
        //     var addressText = string.Join(", ", addressParts);

        //     // Age: use AgeYears if present, else derive from DateOfBirth
        //     int? age = p.Patient?.AgeYears;
        //     if (!age.HasValue && p.Patient?.DateOfBirth.HasValue == true)
        //     {
        //         var dob = p.Patient.DateOfBirth.Value;
        //         var now = DateTime.UtcNow;
        //         age = now.Year - dob.Year - (now.Date < dob.AddYears(now.Year - dob.Year).Date ? 1 : 0);
        //     }

        //     return new PrescriptionDto
        //     {
        //         Id = p.Id,
        //         EncounterId = p.EncounterId,
        //         PatientId = p.PatientId,
        //         PatientName = $"{p.Patient?.FirstName} {p.Patient?.LastName}".Trim(),
        //         PatientUhid = p.Patient?.Uhid ?? "",
        //         PatientAgeYears = age,
        //         PatientGender = p.Patient?.Gender.ToString(),      // enum -> "Male"/"Female"/...
        //         PatientAddress = addressText,
        //         PatientPhone = p.Patient?.PrimaryPhone,

        //         DoctorId = p.DoctorId,
        //         DoctorName = $"Dr. {p.Doctor?.FirstName} {p.Doctor?.LastName}".Trim(),
        //         DoctorRegistration = p.Doctor?.RegistrationNumber,
        //         DoctorQualification = p.Doctor?.Qualification,
        //         DoctorSpecialization = p.Doctor?.Specialization,

        //         PrescriptionNumber = p.PrescriptionNumber,
        //         PrescribedAt = p.PrescribedAt,
        //         Status = p.Status.ToString(),
        //         DiagnosisSummary = p.DiagnosisSummary,
        //         Advice = p.Advice,
        //         FollowUpInstructions = p.FollowUpInstructions,
        //         FinalizedAt = p.FinalizedAt,
        //         IsPrinted = p.IsPrinted,
        //         Items = p.Items.OrderBy(i => i.SortOrder).Select(i => new PrescriptionItemDto
        //         {
        //             Id = i.Id,
        //             MedicationId = i.MedicationId,
        //             DrugName = i.DrugName,
        //             GenericName = i.GenericName,
        //             Strength = i.Strength,
        //             Form = i.Form,
        //             Dose = i.Dose,
        //             DoseUnit = i.DoseUnit,
        //             Route = i.Route,
        //             Frequency = i.Frequency,
        //             FrequencyPerDay = i.FrequencyPerDay,
        //             Timing = i.Timing,
        //             DurationDays = i.DurationDays,
        //             QuantityToDispense = i.QuantityToDispense,
        //             Instructions = i.Instructions,
        //             IsPrn = i.IsPrn,
        //             PrnReason = i.PrnReason,
        //             AllergyOverride = i.AllergyOverride,
        //             AllergyOverrideReason = i.AllergyOverrideReason,
        //             SortOrder = i.SortOrder,
        //         }).ToList(),
        //     };
        // }


        private static PrescriptionDto MapToDto(
            Prescription p,
            List<EncounterDiagnosis>? encounterDiagnoses = null)
        {
            encounterDiagnoses ??= new List<EncounterDiagnosis>();

            // Address: pick primary or first
            var addr = p.Patient?.Addresses?
                .OrderByDescending(a => a.IsPrimary)
                .FirstOrDefault();
            var addressParts = new List<string>();
            if (addr != null)
            {
                if (!string.IsNullOrWhiteSpace(addr.AddressLine1)) addressParts.Add(addr.AddressLine1);
                if (!string.IsNullOrWhiteSpace(addr.AddressLine2)) addressParts.Add(addr.AddressLine2);
                if (!string.IsNullOrWhiteSpace(addr.City)) addressParts.Add(addr.City);
                if (!string.IsNullOrWhiteSpace(addr.District)) addressParts.Add(addr.District);
                if (!string.IsNullOrWhiteSpace(addr.State)) addressParts.Add(addr.State);
                if (!string.IsNullOrWhiteSpace(addr.PostalCode)) addressParts.Add(addr.PostalCode);
            }

            // Age: AgeYears first, else derive from DateOfBirth
            int? age = p.Patient?.AgeYears;
            if (!age.HasValue && p.Patient?.DateOfBirth.HasValue == true)
            {
                var dob = p.Patient.DateOfBirth.Value;
                var now = DateTime.UtcNow;
                age = now.Year - dob.Year - (now.Date < dob.AddYears(now.Year - dob.Year).Date ? 1 : 0);
            }

            // Diagnosis: use DiagnosisSummary if present, else encounter diagnoses
            var diagnosisText = p.DiagnosisSummary;
            if (string.IsNullOrWhiteSpace(diagnosisText) && encounterDiagnoses.Count > 0)
            {
                diagnosisText = string.Join("; ", encounterDiagnoses
                    .OrderBy(d => d.Type)  // Primary first
                    .Select(d => $"{(d.Code != null ? d.Code + " " : "")}{d.Description}"));
            }

            return new PrescriptionDto
            {
                Id = p.Id,
                EncounterId = p.EncounterId,
                PatientId = p.PatientId,
                ClinicName = p.Company?.Name ?? "",
                ClinicAddress = string.Join(", ", new[]
    {
        p.Company?.Address,
        p.Company?.City,
        p.Company?.State,
        p.Company?.Country
    }.Where(s => !string.IsNullOrWhiteSpace(s))),
                ClinicPhone = p.Company?.Phone,
                ClinicPan = p.Company?.Pan,
                PatientName = $"{p.Patient?.FirstName} {p.Patient?.LastName}".Trim(),
                PatientUhid = p.Patient?.Uhid ?? "",
                PatientAgeYears = age,
                PatientGender = p.Patient?.Gender.ToString(),
                PatientAddress = string.Join(", ", addressParts),
                PatientPhone = p.Patient?.PrimaryPhone,

                DoctorId = p.DoctorId,
                DoctorName = $"{p.Doctor?.FirstName} {p.Doctor?.LastName}".Trim(),
                DoctorRegistration = p.Doctor?.RegistrationNumber,
                DoctorQualification = p.Doctor?.Qualification,
                DoctorSpecialization = p.Doctor?.Specialization,

                PrescriptionNumber = p.PrescriptionNumber,
                PrescribedAt = p.PrescribedAt,
                Status = p.Status.ToString(),
                DiagnosisSummary = diagnosisText,
                Advice = p.Advice,
                FollowUpInstructions = p.FollowUpInstructions,
                FollowUpDate = p.Encounter?.FollowUpDate,

                ChiefComplaint = p.Encounter?.ChiefComplaint,
                ExaminationFindings = p.Encounter?.ExaminationFindings,
                Assessment = p.Encounter?.Assessment,
                TreatmentPlan = p.Encounter?.TreatmentPlan,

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

        private async Task<Medication> EnsureMedicationAsync(
        int? medicationId, Guid? compositionId, Guid? itemId, CancellationToken ct)
        {
            // Case A — explicit HMS Medication id
            if (medicationId.HasValue)
            {
                var med = await _db.Medications.FirstOrDefaultAsync(m => m.Id == medicationId.Value, ct);
                if (med == null) throw new KeyNotFoundException($"Medication {medicationId} not found.");
                return med;
            }

            // Case B — composition: look for existing link, else auto-create
            if (compositionId.HasValue)
            {
                var existing = await _db.Medications
                    .FirstOrDefaultAsync(m => m.CompositionId == compositionId.Value && m.ItemId == null, ct);
                if (existing != null) return existing;

                var comp = await _db.Compositions.AsNoTracking()
                    .FirstOrDefaultAsync(c => c.Id == compositionId.Value, ct)
                    ?? throw new KeyNotFoundException("Composition not found.");

                var med = new Medication
                {
                    Name = comp.Name,
                    GenericName = comp.Name,
                    Form = MedicationForm.Other,
                    Strength = "",
                    CompositionId = comp.Id,
                    IsActive = true,
                    IsAvailableLocally = true,
                    NeedsReview = true,           // ✅ pharmacist must review flags
                };
                _db.Medications.Add(med);
                await _db.SaveChangesAsync(ct);
                return med;
            }

            // Case C — item (branded SKU)
            if (itemId.HasValue)
            {
                var existing = await _db.Medications
                    .FirstOrDefaultAsync(m => m.ItemId == itemId.Value, ct);
                if (existing != null) return existing;

                var item = await _db.Items.AsNoTracking()
                    .Include(i => i.ItemCompositions).ThenInclude(ic => ic.Composition)
                    .Include(i => i.ItemCompany)
                    .FirstOrDefaultAsync(i => i.Id == itemId.Value, ct)
                    ?? throw new KeyNotFoundException("Item not found.");

                // If any composition is already linked to a Medication, reuse it
                var compId = item.ItemCompositions.FirstOrDefault()?.CompositionId;
                if (compId.HasValue)
                {
                    var byComp = await _db.Medications
                        .FirstOrDefaultAsync(m => m.CompositionId == compId.Value, ct);
                    if (byComp != null)
                    {
                        // link this item to that existing medication if not already
                        byComp.ItemId ??= item.Id;
                        await _db.SaveChangesAsync(ct);
                        return byComp;
                    }
                }

                var med = new Medication
                {
                    Name = item.Name,
                    GenericName = item.ItemCompositions.FirstOrDefault()?.Composition?.Name,
                    Form = MedicationForm.Other,
                    Strength = "",
                    ItemId = item.Id,
                    CompositionId = compId,
                    IsActive = true,
                    IsAvailableLocally = true,
                    NeedsReview = true,
                };
                _db.Medications.Add(med);
                await _db.SaveChangesAsync(ct);
                return med;
            }

            throw new InvalidOperationException("Item must reference a medication, composition, or item.");
        }

        // In PrescriptionService class:
        public async Task<List<MedicationDto>> GetPendingReviewMedicationsAsync(Guid companyId, CancellationToken ct = default)
        {
            return await _db.Medications.AsNoTracking()
                .Where(m => m.NeedsReview && m.IsActive)
                .OrderBy(m => m.Name)
                .Select(m => new MedicationDto
                {
                    Id = m.Id,
                    Name = m.Name,
                    GenericName = m.GenericName,
                    Form = m.Form.ToString(),
                    Strength = m.Strength,
                    Route = m.Route,
                    AllergyClass = m.AllergyClass,
                    IsPregnancyRisk = m.IsPregnancyRisk,
                    IsPediatricSafe = m.IsPediatricSafe,
                    IsControlled = m.IsControlled,
                    Source = "hms",
                    CompositionId = m.CompositionId,
                    ItemId = m.ItemId,
                    NeedsReview = true,
                })
                .ToListAsync(ct);
        }

        public async Task ReviewMedicationAsync(Guid companyId, int id, MedicationReviewDto dto, CancellationToken ct = default)
        {
            var med = await _db.Medications.FirstOrDefaultAsync(m => m.Id == id, ct)
                ?? throw new KeyNotFoundException("Medication not found.");

            med.AllergyClass = dto.AllergyClass;
            med.IsPregnancyRisk = dto.IsPregnancyRisk;
            med.IsPediatricSafe = dto.IsPediatricSafe;
            med.IsControlled = dto.IsControlled;
            med.AtcCode = dto.AtcCode;
            med.NeedsReview = false;
            await _db.SaveChangesAsync(ct);
        }

    }
}