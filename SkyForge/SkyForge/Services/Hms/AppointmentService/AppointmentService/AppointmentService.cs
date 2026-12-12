using Microsoft.EntityFrameworkCore;
using SkyForge.Data;
using SkyForge.DTOs.Hms.AppointmentDto;
using SkyForge.Models.Hms.AppointmentModel;
using SkyForge.Models.Hms.DoctorModel;
using SkyForge.Services.Hms;
using SkyForge.Models.Hms.SharedEnums;

namespace SkyForge.Services.Hms
{
    public class AppointmentService : IAppointmentService
    {
        private readonly ApplicationDbContext _db;
        private readonly IAvailabilityService _availability;

        public AppointmentService(ApplicationDbContext db, IAvailabilityService availability)
        {
            _db = db;
            _availability = availability;
        }

        // ─── CREATE ──────────────────────────────────────────────
        public async Task<AppointmentResponseDto> CreateAsync(
            Guid companyId, Guid userId, AppointmentCreateDto dto, CancellationToken ct = default)
        {
            var patient = await _db.Patients
                .FirstOrDefaultAsync(p => p.Id == dto.PatientId && p.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Patient not found.");

            var doctor = await _db.Doctors
                .FirstOrDefaultAsync(d => d.Id == dto.DoctorId && d.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Doctor not found.");

            if (!doctor.IsActive)
                throw new InvalidOperationException("Doctor is inactive.");

            if (!doctor.IsAvailableForAppointments)
                throw new InvalidOperationException("Doctor is not available for appointments.");

            // Validate the slot
            var check = await _availability.CheckSlotAsync(
                companyId, dto.DoctorId, dto.AppointmentDate, dto.SlotStart, ct);
            if (!check.IsFree)
                throw new InvalidOperationException(check.Reason ?? "Slot not available.");

            var appointment = new Appointment
            {
                CompanyId = companyId,
                PatientId = dto.PatientId,
                DoctorId = dto.DoctorId,
                DepartmentId = dto.DepartmentId,
                AppointmentDate = dto.AppointmentDate.Date,
                SlotStart = dto.SlotStart,
                SlotEnd = dto.SlotEnd,
                Type = dto.Type,
                Status = AppointmentStatus.Booked,
                ChiefComplaint = dto.ChiefComplaint,
                Notes = dto.Notes,
                ConsultationFee = doctor.ConsultationFee,
                ParentAppointmentId = dto.ParentAppointmentId,
                BookedByUserId = userId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                UpdatedByUserId = userId
            };

            _db.Appointments.Add(appointment);
            await _db.SaveChangesAsync(ct);

            await WriteAuditAsync(appointment.Id, userId, "Created", $"Booked for {dto.AppointmentDate:yyyy-MM-dd} {dto.SlotStart}", ct);

            return await GetAsync(companyId, appointment.Id, ct);
        }

        // ─── WALK-IN ─────────────────────────────────────────────
        public async Task<AppointmentResponseDto> CreateWalkInAsync(
            Guid companyId, Guid userId, WalkInCreateDto dto, CancellationToken ct = default)
        {
            var patient = await _db.Patients
                .FirstOrDefaultAsync(p => p.Id == dto.PatientId && p.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Patient not found.");

            var doctor = await _db.Doctors
                .FirstOrDefaultAsync(d => d.Id == dto.DoctorId && d.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Doctor not found.");

            if (!doctor.IsActive)
                throw new InvalidOperationException("Doctor is inactive.");

            var now = DateTime.UtcNow;
            var today = now.Date;

            // Create appointment immediately CheckedIn
            var appointment = new Appointment
            {
                CompanyId = companyId,
                PatientId = dto.PatientId,
                DoctorId = dto.DoctorId,
                DepartmentId = dto.DepartmentId,
                AppointmentDate = today,
                SlotStart = now.TimeOfDay,
                SlotEnd = now.TimeOfDay,
                Type = AppointmentType.WalkIn,
                Status = AppointmentStatus.CheckedIn,
                ChiefComplaint = dto.ChiefComplaint,
                Notes = dto.Notes,
                ConsultationFee = doctor.ConsultationFee,
                CheckedInAt = now,
                BookedByUserId = userId,
                CreatedAt = now,
                UpdatedAt = now,
                UpdatedByUserId = userId
            };

            _db.Appointments.Add(appointment);
            await _db.SaveChangesAsync(ct);

            // Generate token in same transaction
            var token = await CreateTokenAsync(appointment, dto.Priority, dto.PriorityReason, ct);

            await WriteAuditAsync(appointment.Id, userId, "WalkInCreated",
                $"Walk-in token {token.TokenDisplay} for {doctor.FirstName} {doctor.LastName}", ct);

            return await GetAsync(companyId, appointment.Id, ct);
        }

        // ─── GET ─────────────────────────────────────────────────
        public async Task<AppointmentResponseDto> GetAsync(Guid companyId, int appointmentId, CancellationToken ct = default)
        {
            var a = await _db.Appointments
                .AsNoTracking()
                .Include(x => x.Patient)
                .Include(x => x.Doctor)
                .Include(x => x.Department)
                .Include(x => x.QueueToken)
                .FirstOrDefaultAsync(x => x.Id == appointmentId && x.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Appointment not found.");

            return MapToResponse(a);
        }

        // ─── SEARCH ──────────────────────────────────────────────
        public async Task<AppointmentSearchResult> SearchAsync(
            Guid companyId, AppointmentSearchRequest req, CancellationToken ct = default)
        {
            var q = _db.Appointments.AsNoTracking().Where(a => a.CompanyId == companyId);

            if (req.Date.HasValue) q = q.Where(a => a.AppointmentDate.Date == req.Date.Value.Date);
            if (req.From.HasValue) q = q.Where(a => a.AppointmentDate >= req.From.Value.Date);
            if (req.To.HasValue)   q = q.Where(a => a.AppointmentDate <= req.To.Value.Date);
            if (req.DoctorId.HasValue) q = q.Where(a => a.DoctorId == req.DoctorId.Value);
            if (req.PatientId.HasValue) q = q.Where(a => a.PatientId == req.PatientId.Value);
            if (req.DepartmentId.HasValue) q = q.Where(a => a.DepartmentId == req.DepartmentId.Value);
            if (req.Status.HasValue) q = q.Where(a => a.Status == req.Status.Value);
            if (req.Type.HasValue) q = q.Where(a => a.Type == req.Type.Value);

            if (!string.IsNullOrWhiteSpace(req.Query))
            {
                var term = $"%{req.Query.Trim()}%";
                q = q.Where(a =>
                    EF.Functions.ILike(a.Patient.FirstName, term) ||
                    EF.Functions.ILike(a.Patient.LastName, term) ||
                    EF.Functions.ILike(a.Patient.Uhid, term) ||
                    (a.Patient.PrimaryPhone != null && EF.Functions.ILike(a.Patient.PrimaryPhone, term)));
            }

            var total = await q.CountAsync(ct);
            var items = await q
                .OrderBy(a => a.AppointmentDate)
                .ThenBy(a => a.SlotStart)
                .Skip((req.Page - 1) * req.PageSize)
                .Take(req.PageSize)
                .Select(a => new AppointmentListItemDto
                {
                    Id = a.Id,
                    PatientId = a.PatientId,
                    PatientName = (a.Patient.FirstName + " " + a.Patient.LastName).Trim(),
                    PatientUhid = a.Patient.Uhid,
                    DoctorId = a.DoctorId,
                    DoctorName = (a.Doctor.FirstName + " " + a.Doctor.LastName).Trim(),
                    AppointmentDate = a.AppointmentDate,
                    SlotStart = a.SlotStart,
                    SlotEnd = a.SlotEnd,
                    Type = a.Type,
                    Status = a.Status,
                    QueueTokenDisplay = a.QueueToken != null ? a.QueueToken.TokenDisplay : null,
                    QueueStatus = a.QueueToken != null ? a.QueueToken.Status : null
                })
                .ToListAsync(ct);

            return new AppointmentSearchResult { Items = items, Total = total, Page = req.Page, PageSize = req.PageSize };
        }

        // ─── STATE TRANSITIONS ───────────────────────────────────
        public async Task<AppointmentResponseDto> ConfirmAsync(Guid companyId, Guid userId, int appointmentId, CancellationToken ct = default)
        {
            var a = await LoadAsync(companyId, appointmentId, ct);
            RequireStatus(a.Status, AppointmentStatus.Booked, "Only booked appointments can be confirmed.");
            a.Status = AppointmentStatus.Confirmed;
            a.UpdatedAt = DateTime.UtcNow;
            a.UpdatedByUserId = userId;
            await _db.SaveChangesAsync(ct);
            await WriteAuditAsync(a.Id, userId, "Confirmed", null, ct);
            return await GetAsync(companyId, a.Id, ct);
        }

        public async Task<AppointmentResponseDto> CheckInAsync(Guid companyId, Guid userId, int appointmentId, CancellationToken ct = default)
        {
            var a = await LoadAsync(companyId, appointmentId, ct);
            if (a.Status != AppointmentStatus.Booked && a.Status != AppointmentStatus.Confirmed)
                throw new InvalidOperationException("Only booked or confirmed appointments can be checked in.");

            a.Status = AppointmentStatus.CheckedIn;
            a.CheckedInAt = DateTime.UtcNow;
            a.UpdatedAt = DateTime.UtcNow;
            a.UpdatedByUserId = userId;
            await _db.SaveChangesAsync(ct);

            // Create queue token
            var token = await CreateTokenAsync(a, PriorityLevel.Normal, null, ct);

            await WriteAuditAsync(a.Id, userId, "CheckedIn", $"Token {token.TokenDisplay}", ct);
            return await GetAsync(companyId, a.Id, ct);
        }

        public async Task<AppointmentResponseDto> StartConsultationAsync(Guid companyId, Guid userId, int appointmentId, CancellationToken ct = default)
        {
            var a = await LoadAsync(companyId, appointmentId, ct);
            RequireStatus(a.Status, AppointmentStatus.CheckedIn, "Only checked-in appointments can start consultation.");

            a.Status = AppointmentStatus.InConsultation;
            a.StartedAt = DateTime.UtcNow;
            a.UpdatedAt = DateTime.UtcNow;
            a.UpdatedByUserId = userId;

            var token = await _db.QueueTokens.FirstOrDefaultAsync(t => t.AppointmentId == a.Id, ct);
            if (token != null)
            {
                token.Status = QueueStatus.InConsultation;
                token.InConsultationAt = DateTime.UtcNow;
                token.UpdatedAt = DateTime.UtcNow;
            }

            await _db.SaveChangesAsync(ct);
            await WriteAuditAsync(a.Id, userId, "StartedConsultation", null, ct);
            return await GetAsync(companyId, a.Id, ct);
        }

        public async Task<AppointmentResponseDto> CompleteAsync(Guid companyId, Guid userId, int appointmentId, CancellationToken ct = default)
        {
            var a = await LoadAsync(companyId, appointmentId, ct);
            RequireStatus(a.Status, AppointmentStatus.InConsultation, "Only in-consultation appointments can be completed.");

            a.Status = AppointmentStatus.Completed;
            a.CompletedAt = DateTime.UtcNow;
            a.UpdatedAt = DateTime.UtcNow;
            a.UpdatedByUserId = userId;

            var token = await _db.QueueTokens.FirstOrDefaultAsync(t => t.AppointmentId == a.Id, ct);
            if (token != null)
            {
                token.Status = QueueStatus.Completed;
                token.CompletedAt = DateTime.UtcNow;
                token.UpdatedAt = DateTime.UtcNow;
            }

            await _db.SaveChangesAsync(ct);
            await WriteAuditAsync(a.Id, userId, "Completed", null, ct);
            return await GetAsync(companyId, a.Id, ct);
        }

        public async Task<AppointmentResponseDto> CancelAsync(
            Guid companyId, Guid userId, int appointmentId, AppointmentCancelDto dto, CancellationToken ct = default)
        {
            var a = await LoadAsync(companyId, appointmentId, ct);
            if (a.Status == AppointmentStatus.Completed || a.Status == AppointmentStatus.Cancelled)
                throw new InvalidOperationException("Cannot cancel a completed or already-cancelled appointment.");

            a.Status = AppointmentStatus.Cancelled;
            a.CancelledAt = DateTime.UtcNow;
            a.CancellationReason = dto.Reason;
            a.UpdatedAt = DateTime.UtcNow;
            a.UpdatedByUserId = userId;

            var token = await _db.QueueTokens.FirstOrDefaultAsync(t => t.AppointmentId == a.Id, ct);
            if (token != null && token.Status != QueueStatus.Completed)
            {
                token.Status = QueueStatus.Cancelled;
                token.UpdatedAt = DateTime.UtcNow;
            }

            await _db.SaveChangesAsync(ct);
            await WriteAuditAsync(a.Id, userId, "Cancelled", dto.Reason, ct);
            return await GetAsync(companyId, a.Id, ct);
        }

        public async Task<AppointmentResponseDto> MarkNoShowAsync(Guid companyId, Guid userId, int appointmentId, CancellationToken ct = default)
        {
            var a = await LoadAsync(companyId, appointmentId, ct);
            if (a.Status != AppointmentStatus.Booked && a.Status != AppointmentStatus.Confirmed)
                throw new InvalidOperationException("Only booked or confirmed appointments can be marked as no-show.");

            a.Status = AppointmentStatus.NoShow;
            a.NoShowAt = DateTime.UtcNow;
            a.UpdatedAt = DateTime.UtcNow;
            a.UpdatedByUserId = userId;
            await _db.SaveChangesAsync(ct);
            await WriteAuditAsync(a.Id, userId, "NoShow", null, ct);
            return await GetAsync(companyId, a.Id, ct);
        }

        public async Task<AppointmentResponseDto> RescheduleAsync(
            Guid companyId, Guid userId, int appointmentId, AppointmentRescheduleDto dto, CancellationToken ct = default)
        {
            var a = await LoadAsync(companyId, appointmentId, ct);
            if (a.Status == AppointmentStatus.Completed || a.Status == AppointmentStatus.Cancelled)
                throw new InvalidOperationException("Cannot reschedule a completed or cancelled appointment.");

            var check = await _availability.CheckSlotAsync(companyId, a.DoctorId, dto.NewDate, dto.NewSlotStart, ct);
            if (!check.IsFree)
                throw new InvalidOperationException(check.Reason ?? "New slot not available.");

            // Mark old as Rescheduled
            a.Status = AppointmentStatus.Rescheduled;
            a.RescheduleReason = dto.Reason;
            a.UpdatedAt = DateTime.UtcNow;
            a.UpdatedByUserId = userId;

            // Create new appointment
            var newAppt = new Appointment
            {
                CompanyId = companyId,
                PatientId = a.PatientId,
                DoctorId = a.DoctorId,
                DepartmentId = a.DepartmentId,
                AppointmentDate = dto.NewDate.Date,
                SlotStart = dto.NewSlotStart,
                SlotEnd = dto.NewSlotEnd,
                Type = a.Type,
                Status = AppointmentStatus.Booked,
                ChiefComplaint = a.ChiefComplaint,
                Notes = a.Notes,
                ConsultationFee = a.ConsultationFee,
                ParentAppointmentId = a.Id,
                BookedByUserId = userId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                UpdatedByUserId = userId
            };
            _db.Appointments.Add(newAppt);

            await _db.SaveChangesAsync(ct);
            await WriteAuditAsync(a.Id, userId, "Rescheduled",
                $"New appointment id={newAppt.Id} on {dto.NewDate:yyyy-MM-dd} {dto.NewSlotStart}. Reason: {dto.Reason}", ct);

            return await GetAsync(companyId, newAppt.Id, ct);
        }

        // ─── HELPERS ─────────────────────────────────────────────
        private async Task<Appointment> LoadAsync(Guid companyId, int appointmentId, CancellationToken ct)
            => await _db.Appointments
                .FirstOrDefaultAsync(a => a.Id == appointmentId && a.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Appointment not found.");

        private static void RequireStatus(AppointmentStatus current, AppointmentStatus required, string message)
        {
            if (current != required) throw new InvalidOperationException(message);
        }

        private async Task<QueueToken> CreateTokenAsync(
            Appointment appointment, PriorityLevel priority, string? priorityReason, CancellationToken ct)
        {
            var day = appointment.AppointmentDate.Date;

            // Next token number for this doctor on this day
            var lastToken = await _db.QueueTokens
                .Where(t => t.CompanyId == appointment.CompanyId
                         && t.DoctorId == appointment.DoctorId
                         && t.QueueDate.Date == day)
                .OrderByDescending(t => t.TokenNumber)
                .Select(t => (int?)t.TokenNumber)
                .FirstOrDefaultAsync(ct) ?? 0;

            var nextNumber = lastToken + 1;

            // Doctor prefix from doctor code (first letter after "DOC-")
            var doctor = await _db.Doctors.FindAsync(new object[] { appointment.DoctorId }, ct);
            var prefix = "A";
            if (doctor != null && !string.IsNullOrWhiteSpace(doctor.DoctorCode))
            {
                var idx = doctor.DoctorCode.IndexOf('-');
                if (idx >= 0 && idx + 1 < doctor.DoctorCode.Length)
                    prefix = doctor.DoctorCode[idx + 1].ToString().ToUpperInvariant();
            }

            var token = new QueueToken
            {
                CompanyId = appointment.CompanyId,
                AppointmentId = appointment.Id,
                DoctorId = appointment.DoctorId,
                PatientId = appointment.PatientId,
                QueueDate = day,
                TokenNumber = nextNumber,
                TokenDisplay = $"{prefix}-{nextNumber:D2}",
                Status = QueueStatus.Waiting,
                Priority = priority,
                PriorityReason = priorityReason,
                EnqueuedAt = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _db.QueueTokens.Add(token);
            await _db.SaveChangesAsync(ct);
            return token;
        }

        private async Task WriteAuditAsync(
            int appointmentId, Guid userId, string action, string? details, CancellationToken ct)
        {
            _db.AppointmentAuditLogs.Add(new AppointmentAuditLog
            {
                AppointmentId = appointmentId,
                Action = action,
                Details = details,
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            });
            await _db.SaveChangesAsync(ct);
        }

        private static AppointmentResponseDto MapToResponse(Appointment a) => new()
        {
            Id = a.Id,
            CompanyId = a.CompanyId,
            BranchId = a.BranchId,
            PatientId = a.PatientId,
            PatientName = a.Patient != null ? (a.Patient.FirstName + " " + a.Patient.LastName).Trim() : "",
            PatientUhid = a.Patient?.Uhid ?? "",
            PatientPhone = a.Patient?.PrimaryPhone,
            DoctorId = a.DoctorId,
            DoctorName = a.Doctor != null ? (a.Doctor.FirstName + " " + a.Doctor.LastName).Trim() : "",
            DoctorCode = a.Doctor?.DoctorCode ?? "",
            DoctorSpecialization = a.Doctor?.Specialization,
            DepartmentId = a.DepartmentId,
            DepartmentName = a.Department?.Name,
            AppointmentDate = a.AppointmentDate,
            SlotStart = a.SlotStart,
            SlotEnd = a.SlotEnd,
            Type = a.Type,
            Status = a.Status,
            ChiefComplaint = a.ChiefComplaint,
            Notes = a.Notes,
            ConsultationFee = a.ConsultationFee,
            CheckedInAt = a.CheckedInAt,
            StartedAt = a.StartedAt,
            CompletedAt = a.CompletedAt,
            CancelledAt = a.CancelledAt,
            CancellationReason = a.CancellationReason,
            ParentAppointmentId = a.ParentAppointmentId,
            QueueToken = a.QueueToken != null ? new QueueTokenResponseDto
            {
                Id = a.QueueToken.Id,
                AppointmentId = a.QueueToken.AppointmentId,
                DoctorId = a.QueueToken.DoctorId,
                PatientId = a.QueueToken.PatientId,
                PatientName = a.Patient != null ? (a.Patient.FirstName + " " + a.Patient.LastName).Trim() : "",
                PatientUhid = a.Patient?.Uhid ?? "",
                QueueDate = a.QueueToken.QueueDate,
                TokenNumber = a.QueueToken.TokenNumber,
                TokenDisplay = a.QueueToken.TokenDisplay,
                Status = a.QueueToken.Status,
                Priority = a.QueueToken.Priority,
                PriorityReason = a.QueueToken.PriorityReason,
                EnqueuedAt = a.QueueToken.EnqueuedAt,
                CalledAt = a.QueueToken.CalledAt,
                InConsultationAt = a.QueueToken.InConsultationAt,
                CompletedAt = a.QueueToken.CompletedAt,
                SlotStart = a.SlotStart,
                SlotEnd = a.SlotEnd
            } : null,
            CreatedAt = a.CreatedAt,
            UpdatedAt = a.UpdatedAt
        };
    }
}