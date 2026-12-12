// using Microsoft.EntityFrameworkCore;
// using SkyForge.Data;
// using SkyForge.DTOs.Hms.AppointmentDto;
// using SkyForge.Models.Hms.AppointmentModel;
// using SkyForge.Services.Hms;
// using SkyForge.Models.Hms.SharedEnums;

// namespace SkyForge.Services.Hms
// {
//     public class QueueService : IQueueService
//     {
//         private readonly ApplicationDbContext _db;
//         public QueueService(ApplicationDbContext db) => _db = db;

//         public async Task<List<QueueTokenResponseDto>> GetQueueAsync(
//             Guid companyId, DateTime date, int? doctorId, QueueStatus? status, CancellationToken ct = default)
//         {
//             var day = date.Date;
//             var q = _db.QueueTokens.AsNoTracking()
//                 .Include(t => t.Appointment)
//                 .Where(t => t.CompanyId == companyId && t.QueueDate.Date == day);

//             if (doctorId.HasValue) q = q.Where(t => t.DoctorId == doctorId.Value);
//             if (status.HasValue) q = q.Where(t => t.Status == status.Value);

//             var list = await q
//                 .OrderBy(t => t.Status == QueueStatus.Waiting ? 0
//                             : t.Status == QueueStatus.Called ? 1
//                             : t.Status == QueueStatus.InConsultation ? 2
//                             : 3)
//                 .ThenByDescending(t => (int)t.Priority)
//                 .ThenBy(t => t.EnqueuedAt)
//                 .ToListAsync(ct);

//             var doctorIds = list.Select(t => t.DoctorId).Distinct().ToList();
//             var doctors = await _db.Doctors.AsNoTracking()
//                 .Where(d => doctorIds.Contains(d.Id))
//                 .ToDictionaryAsync(d => d.Id, d => d, ct);

//             return list.Select(t => MapToResponse(t, doctors)).ToList();
//         }

//         public async Task<QueueTokenResponseDto> CallAsync(Guid companyId, Guid userId, int tokenId, CancellationToken ct = default)
//         {
//             var token = await LoadTokenAsync(companyId, tokenId, ct);
//             if (token.Status != QueueStatus.Waiting)
//                 throw new InvalidOperationException("Only waiting tokens can be called.");

//             token.Status = QueueStatus.Called;
//             token.CalledAt = DateTime.UtcNow;
//             token.CalledByUserId = userId;
//             token.UpdatedAt = DateTime.UtcNow;
//             await _db.SaveChangesAsync(ct);

//             await _db.AppointmentAuditLogs.AddAsync(new AppointmentAuditLog
//             {
//                 AppointmentId = token.AppointmentId,
//                 Action = "Called",
//                 Details = $"Token {token.TokenDisplay} called",
//                 UserId = userId,
//                 CreatedAt = DateTime.UtcNow
//             }, ct);
//             await _db.SaveChangesAsync(ct);

//             return await GetSingleResponse(companyId, tokenId, ct);
//         }

//         public async Task<QueueTokenResponseDto> SkipAsync(Guid companyId, Guid userId, int tokenId, CancellationToken ct = default)
//         {
//             var token = await LoadTokenAsync(companyId, tokenId, ct);
//             if (token.Status != QueueStatus.Waiting && token.Status != QueueStatus.Called)
//                 throw new InvalidOperationException("Only waiting or called tokens can be skipped.");

//             token.Status = QueueStatus.Skipped;
//             token.UpdatedAt = DateTime.UtcNow;
//             await _db.SaveChangesAsync(ct);

//             await _db.AppointmentAuditLogs.AddAsync(new AppointmentAuditLog
//             {
//                 AppointmentId = token.AppointmentId,
//                 Action = "Skipped",
//                 Details = $"Token {token.TokenDisplay} skipped",
//                 UserId = userId,
//                 CreatedAt = DateTime.UtcNow
//             }, ct);
//             await _db.SaveChangesAsync(ct);

//             return await GetSingleResponse(companyId, tokenId, ct);
//         }

//         public async Task<QueueTokenResponseDto> ChangePriorityAsync(
//             Guid companyId, Guid userId, int tokenId, QueuePriorityChangeDto dto, CancellationToken ct = default)
//         {
//             var token = await LoadTokenAsync(companyId, tokenId, ct);
//             if (token.Status == QueueStatus.Completed || token.Status == QueueStatus.Cancelled)
//                 throw new InvalidOperationException("Cannot change priority of a completed or cancelled token.");

//             var oldPriority = token.Priority;
//             token.Priority = dto.Priority;
//             token.PriorityReason = dto.Reason;
//             token.UpdatedAt = DateTime.UtcNow;
//             await _db.SaveChangesAsync(ct);

//             await _db.AppointmentAuditLogs.AddAsync(new AppointmentAuditLog
//             {
//                 AppointmentId = token.AppointmentId,
//                 Action = "PriorityChanged",
//                 Details = $"{oldPriority} → {dto.Priority}. Reason: {dto.Reason}",
//                 UserId = userId,
//                 CreatedAt = DateTime.UtcNow
//             }, ct);
//             await _db.SaveChangesAsync(ct);

//             return await GetSingleResponse(companyId, tokenId, ct);
//         }

//         // ─── HELPERS ─────────────────────────────────────────────
//         private async Task<QueueToken> LoadTokenAsync(Guid companyId, int tokenId, CancellationToken ct)
//             => await _db.QueueTokens
//                 .FirstOrDefaultAsync(t => t.Id == tokenId && t.CompanyId == companyId, ct)
//                 ?? throw new KeyNotFoundException("Queue token not found.");

//         private async Task<QueueTokenResponseDto> GetSingleResponse(Guid companyId, int tokenId, CancellationToken ct)
//         {
//             var t = await _db.QueueTokens.AsNoTracking()
//                 .Include(x => x.Appointment)
//                 .FirstAsync(x => x.Id == tokenId && x.CompanyId == companyId, ct);

//             var doctor = await _db.Doctors.AsNoTracking().FirstOrDefaultAsync(d => d.Id == t.DoctorId, ct);
//             return MapToResponse(t, new Dictionary<int, SkyForge.Models.Hms.DoctorModel.Doctor> { { t.DoctorId, doctor! } });
//         }

//         private static QueueTokenResponseDto MapToResponse(
//             QueueToken t, Dictionary<int, SkyForge.Models.Hms.DoctorModel.Doctor> doctors)
//         {
//             return new QueueTokenResponseDto
//             {
//                 Id = t.Id,
//                 AppointmentId = t.AppointmentId,
//                 DoctorId = t.DoctorId,
//                 PatientId = t.PatientId,
//                 PatientName = t.Appointment?.Patient != null
//                     ? (t.Appointment.Patient.FirstName + " " + t.Appointment.Patient.LastName).Trim()
//                     : "",
//                 PatientUhid = t.Appointment?.Patient?.Uhid ?? "",
//                 QueueDate = t.QueueDate,
//                 TokenNumber = t.TokenNumber,
//                 TokenDisplay = t.TokenDisplay,
//                 Status = t.Status,
//                 Priority = t.Priority,
//                 PriorityReason = t.PriorityReason,
//                 EnqueuedAt = t.EnqueuedAt,
//                 CalledAt = t.CalledAt,
//                 InConsultationAt = t.InConsultationAt,
//                 CompletedAt = t.CompletedAt,
//                 SlotStart = t.Appointment?.SlotStart ?? TimeSpan.Zero,
//                 SlotEnd = t.Appointment?.SlotEnd ?? TimeSpan.Zero
//             };
//         }
//     }
// }

//-----------------------------------------------------------------------end1

using Microsoft.EntityFrameworkCore;
using SkyForge.Data;
using SkyForge.DTOs.Hms.AppointmentDto;
using SkyForge.Models.Hms.AppointmentModel;
using SkyForge.Services.Hms;
using SkyForge.Models.Hms.SharedEnums;

namespace SkyForge.Services.Hms
{
    public class QueueService : IQueueService
    {
        private readonly ApplicationDbContext _db;
        public QueueService(ApplicationDbContext db) => _db = db;

        public async Task<List<QueueTokenResponseDto>> GetQueueAsync(
            Guid companyId, DateTime date, int? doctorId, QueueStatus? status, CancellationToken ct = default)
        {
            var day = date.Date;
            var q = _db.QueueTokens.AsNoTracking()
                .Include(t => t.Appointment)
                    .ThenInclude(a => a.Patient)      // ← loads patient for names
                .Where(t => t.CompanyId == companyId && t.QueueDate.Date == day);

            if (doctorId.HasValue) q = q.Where(t => t.DoctorId == doctorId.Value);
            if (status.HasValue) q = q.Where(t => t.Status == status.Value);

            // ✅ NO (int) cast — sort by enum names using CASE WHEN
            var list = await q
                .OrderBy(t => t.Status == QueueStatus.Waiting ? 0
                            : t.Status == QueueStatus.Called ? 1
                            : t.Status == QueueStatus.InConsultation ? 2
                            : 3)
                .ThenByDescending(t => t.Priority == PriorityLevel.Emergency ? 4
                                     : t.Priority == PriorityLevel.Urgent    ? 3
                                     : t.Priority == PriorityLevel.Senior    ? 2
                                     : 1)
                .ThenBy(t => t.EnqueuedAt)
                .ToListAsync(ct);

            var doctorIds = list.Select(t => t.DoctorId).Distinct().ToList();
            var doctors = await _db.Doctors.AsNoTracking()
                .Where(d => doctorIds.Contains(d.Id))
                .ToDictionaryAsync(d => d.Id, d => d, ct);

            return list.Select(t => MapToResponse(t, doctors)).ToList();
        }

        public async Task<QueueTokenResponseDto> CallAsync(Guid companyId, Guid userId, int tokenId, CancellationToken ct = default)
        {
            var token = await LoadTokenAsync(companyId, tokenId, ct);
            if (token.Status != QueueStatus.Waiting)
                throw new InvalidOperationException("Only waiting tokens can be called.");

            token.Status = QueueStatus.Called;
            token.CalledAt = DateTime.UtcNow;
            token.CalledByUserId = userId;
            token.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);

            await _db.AppointmentAuditLogs.AddAsync(new AppointmentAuditLog
            {
                AppointmentId = token.AppointmentId,
                Action = "Called",
                Details = $"Token {token.TokenDisplay} called",
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            }, ct);
            await _db.SaveChangesAsync(ct);

            return await GetSingleResponse(companyId, tokenId, ct);
        }

        public async Task<QueueTokenResponseDto> SkipAsync(Guid companyId, Guid userId, int tokenId, CancellationToken ct = default)
        {
            var token = await LoadTokenAsync(companyId, tokenId, ct);
            if (token.Status != QueueStatus.Waiting && token.Status != QueueStatus.Called)
                throw new InvalidOperationException("Only waiting or called tokens can be skipped.");

            token.Status = QueueStatus.Skipped;
            token.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);

            await _db.AppointmentAuditLogs.AddAsync(new AppointmentAuditLog
            {
                AppointmentId = token.AppointmentId,
                Action = "Skipped",
                Details = $"Token {token.TokenDisplay} skipped",
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            }, ct);
            await _db.SaveChangesAsync(ct);

            return await GetSingleResponse(companyId, tokenId, ct);
        }

        public async Task<QueueTokenResponseDto> ChangePriorityAsync(
            Guid companyId, Guid userId, int tokenId, QueuePriorityChangeDto dto, CancellationToken ct = default)
        {
            var token = await LoadTokenAsync(companyId, tokenId, ct);
            if (token.Status == QueueStatus.Completed || token.Status == QueueStatus.Cancelled)
                throw new InvalidOperationException("Cannot change priority of a completed or cancelled token.");

            var oldPriority = token.Priority;
            token.Priority = dto.Priority;
            token.PriorityReason = dto.Reason;
            token.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);

            await _db.AppointmentAuditLogs.AddAsync(new AppointmentAuditLog
            {
                AppointmentId = token.AppointmentId,
                Action = "PriorityChanged",
                Details = $"{oldPriority} → {dto.Priority}. Reason: {dto.Reason}",
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            }, ct);
            await _db.SaveChangesAsync(ct);

            return await GetSingleResponse(companyId, tokenId, ct);
        }

        // ─── HELPERS ─────────────────────────────────────────────
        private async Task<QueueToken> LoadTokenAsync(Guid companyId, int tokenId, CancellationToken ct)
            => await _db.QueueTokens
                .FirstOrDefaultAsync(t => t.Id == tokenId && t.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Queue token not found.");

        private async Task<QueueTokenResponseDto> GetSingleResponse(Guid companyId, int tokenId, CancellationToken ct)
        {
            var t = await _db.QueueTokens.AsNoTracking()
                .Include(x => x.Appointment)
                    .ThenInclude(a => a.Patient)    // ← also needed here
                .FirstAsync(x => x.Id == tokenId && x.CompanyId == companyId, ct);

            var doctor = await _db.Doctors.AsNoTracking().FirstOrDefaultAsync(d => d.Id == t.DoctorId, ct);
            return MapToResponse(t, new Dictionary<int, SkyForge.Models.Hms.DoctorModel.Doctor> { { t.DoctorId, doctor! } });
        }

        private static QueueTokenResponseDto MapToResponse(
            QueueToken t, Dictionary<int, SkyForge.Models.Hms.DoctorModel.Doctor> doctors)
        {
            return new QueueTokenResponseDto
            {
                Id = t.Id,
                AppointmentId = t.AppointmentId,
                DoctorId = t.DoctorId,
                PatientId = t.PatientId,
                PatientName = t.Appointment?.Patient != null
                    ? (t.Appointment.Patient.FirstName + " " + t.Appointment.Patient.LastName).Trim()
                    : "",
                PatientUhid = t.Appointment?.Patient?.Uhid ?? "",
                QueueDate = t.QueueDate,
                TokenNumber = t.TokenNumber,
                TokenDisplay = t.TokenDisplay,
                Status = t.Status,
                Priority = t.Priority,
                PriorityReason = t.PriorityReason,
                EnqueuedAt = t.EnqueuedAt,
                CalledAt = t.CalledAt,
                InConsultationAt = t.InConsultationAt,
                CompletedAt = t.CompletedAt,
                SlotStart = t.Appointment?.SlotStart ?? TimeSpan.Zero,
                SlotEnd = t.Appointment?.SlotEnd ?? TimeSpan.Zero
            };
        }
    }
}