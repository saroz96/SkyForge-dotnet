using Microsoft.EntityFrameworkCore;
using SkyForge.Data;
using SkyForge.DTOs.Hms.EncounterDto;
using SkyForge.Models.Hms.AppointmentModel;
using SkyForge.Models.Hms.EncounterModel;
using SkyForge.Models.Hms.SharedEnums;
using SkyForge.Services.Hms;

namespace SkyForge.Services.Hms
{
    public class EncounterService : IEncounterService
    {
        private readonly ApplicationDbContext _db;
        public EncounterService(ApplicationDbContext db) => _db = db;

        // public async Task<EncounterResponseDto> CreateFromAppointmentAsync(Guid companyId, int appointmentId, CancellationToken ct = default)
        // {
        //     var appt = await _db.Appointments
        //         .FirstOrDefaultAsync(a => a.Id == appointmentId && a.CompanyId == companyId, ct)
        //         ?? throw new KeyNotFoundException("Appointment not found.");

        //     if (appt.Status != AppointmentStatus.InConsultation)
        //         throw new InvalidOperationException("Appointment must be in InConsultation status to create an encounter.");

        //     var existing = await _db.Encounters
        //         .FirstOrDefaultAsync(e => e.AppointmentId == appointmentId, ct);
        //     if (existing != null) 
        //         return await GetAsync(companyId, existing.Id, ct);

        //     var encounter = new Encounter
        //     {
        //         CompanyId = companyId,
        //         PatientId = appt.PatientId,
        //         DoctorId = appt.DoctorId,
        //         AppointmentId = appt.Id,
        //         Type = EncounterType.OPD,
        //         Status = EncounterStatus.Draft
        //     };

        //     _db.Encounters.Add(encounter);
        //     await _db.SaveChangesAsync(ct);

        //     return await GetAsync(companyId, encounter.Id, ct);
        // }

        public async Task<EncounterResponseDto> CreateFromAppointmentAsync(Guid companyId, int appointmentId, CancellationToken ct = default)
        {
            var appt = await _db.Appointments
                .FirstOrDefaultAsync(a => a.Id == appointmentId && a.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Appointment not found.");

            // 1. Return existing encounter first (idempotent)
            var existing = await _db.Encounters
                .FirstOrDefaultAsync(e => e.AppointmentId == appointmentId, ct);
            if (existing != null)
                return await GetAsync(companyId, existing.Id, ct);

            // 2. Accept CheckedIn OR InConsultation
            if (appt.Status == AppointmentStatus.CheckedIn)
            {
                appt.Status = AppointmentStatus.InConsultation;
                // don't SaveChanges yet — we'll save it with the encounter in one transaction
            }
            else if (appt.Status != AppointmentStatus.InConsultation)
            {
                throw new InvalidOperationException(
                    $"Cannot start consultation from status '{appt.Status}'. Check the patient in first.");
            }

            // 3. Create encounter
            var encounter = new Encounter
            {
                CompanyId = companyId,
                PatientId = appt.PatientId,
                DoctorId = appt.DoctorId,
                AppointmentId = appt.Id,
                Type = EncounterType.OPD,
                Status = EncounterStatus.Draft
            };

            _db.Encounters.Add(encounter);
            await _db.SaveChangesAsync(ct);   // saves both appointment status + encounter

            return await GetAsync(companyId, encounter.Id, ct);
        }

        public async Task<EncounterResponseDto> GetAsync(Guid companyId, int encounterId, CancellationToken ct = default)
        {
            var e = await _db.Encounters.AsNoTracking()
                .Include(x => x.Patient)
                .Include(x => x.Doctor)
                .Include(x => x.Vitals)
                .FirstOrDefaultAsync(x => x.Id == encounterId && x.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Encounter not found.");

            return MapToResponse(e);
        }

        public async Task<EncounterResponseDto> UpdateAsync(Guid companyId, Guid userId, EncounterUpdateDto dto, CancellationToken ct = default)
        {
            var e = await _db.Encounters
                .FirstOrDefaultAsync(x => x.Id == dto.Id && x.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Encounter not found.");

            if (e.Status == EncounterStatus.Finalized)
                throw new InvalidOperationException("Cannot edit a finalized encounter.");

            e.ChiefComplaint = dto.ChiefComplaint;
            e.HistoryOfPresentIllness = dto.HistoryOfPresentIllness;
            e.PastMedicalHistory = dto.PastMedicalHistory;
            e.FamilyHistory = dto.FamilyHistory;
            e.SocialHistory = dto.SocialHistory;
            e.ExaminationFindings = dto.ExaminationFindings;
            e.Assessment = dto.Assessment;
            e.TreatmentPlan = dto.TreatmentPlan;
            e.FollowUpAdvice = dto.FollowUpAdvice;
            e.FollowUpDate = dto.FollowUpDate;

            e.UpdatedAt = DateTime.UtcNow;
            // e.UpdatedByUserId = userId; // Add this if your Encounter model has it

            await _db.SaveChangesAsync(ct);
            return await GetAsync(companyId, e.Id, ct);
        }

        public async Task<EncounterResponseDto> SaveVitalsAsync(Guid companyId, Guid userId, int encounterId, VitalSignsDto dto, CancellationToken ct = default)
        {
            var e = await _db.Encounters
                .Include(x => x.Vitals)
                .FirstOrDefaultAsync(x => x.Id == encounterId && x.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Encounter not found.");

            if (e.Status == EncounterStatus.Finalized)
                throw new InvalidOperationException("Cannot edit vitals of a finalized encounter.");

            if (e.Vitals == null)
            {
                e.Vitals = new VitalSigns { EncounterId = encounterId, RecordedByUserId = userId };
                _db.VitalSigns.Add(e.Vitals);
            }

            e.Vitals.SystolicBP = dto.SystolicBP;
            e.Vitals.DiastolicBP = dto.DiastolicBP;
            e.Vitals.Pulse = dto.Pulse;
            e.Vitals.Temperature = dto.Temperature;
            e.Vitals.RespiratoryRate = dto.RespiratoryRate;
            e.Vitals.SpO2 = dto.SpO2;
            e.Vitals.HeightCm = dto.HeightCm;
            e.Vitals.WeightKg = dto.WeightKg;

            // Auto-calculate BMI
            if (dto.HeightCm > 0 && dto.WeightKg > 0)
            {
                var heightM = (double)dto.HeightCm / 100.0;
                e.Vitals.Bmi = Math.Round((decimal)((double)dto.WeightKg / (heightM * heightM)), 1);
            }

            await _db.SaveChangesAsync(ct);
            return await GetAsync(companyId, e.Id, ct);
        }

        public async Task<EncounterResponseDto> FinalizeAsync(Guid companyId, Guid userId, int encounterId, CancellationToken ct = default)
        {
            var e = await _db.Encounters
                .FirstOrDefaultAsync(x => x.Id == encounterId && x.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Encounter not found.");

            if (e.Status == EncounterStatus.Finalized)
                throw new InvalidOperationException("Encounter is already finalized.");

            e.Status = EncounterStatus.Finalized;
            e.FinalizedAt = DateTime.UtcNow;
            e.FinalizedByUserId = userId;

            // NEXT SPRINT: Mark Appointment as Completed, Generate Invoice, etc.

            await _db.SaveChangesAsync(ct);
            return await GetAsync(companyId, e.Id, ct);
        }

        private static EncounterResponseDto MapToResponse(Encounter e) => new()
        {
            Id = e.Id,
            PatientId = e.PatientId,
            PatientName = $"{e.Patient?.FirstName} {e.Patient?.LastName}".Trim(),
            PatientUhid = e.Patient?.Uhid ?? "",
            DoctorId = e.DoctorId,
            DoctorName = $"Dr. {e.Doctor?.FirstName} {e.Doctor?.LastName}".Trim(),
            EncounterDate = e.EncounterDate,
            Type = e.Type,
            Status = e.Status,
            ChiefComplaint = e.ChiefComplaint,
            HistoryOfPresentIllness = e.HistoryOfPresentIllness,
            PastMedicalHistory = e.PastMedicalHistory,
            FamilyHistory = e.FamilyHistory,
            SocialHistory = e.SocialHistory,
            ExaminationFindings = e.ExaminationFindings,
            Assessment = e.Assessment,
            TreatmentPlan = e.TreatmentPlan,
            FollowUpAdvice = e.FollowUpAdvice,
            FollowUpDate = e.FollowUpDate,
            Vitals = e.Vitals == null ? null : new VitalSignsDto
            {
                SystolicBP = e.Vitals.SystolicBP,
                DiastolicBP = e.Vitals.DiastolicBP,
                Pulse = e.Vitals.Pulse,
                Temperature = e.Vitals.Temperature,
                RespiratoryRate = e.Vitals.RespiratoryRate,
                SpO2 = e.Vitals.SpO2,
                HeightCm = e.Vitals.HeightCm,
                WeightKg = e.Vitals.WeightKg
            }
        };
    }
}