using Microsoft.EntityFrameworkCore;
using SkyForge.Data;
using SkyForge.DTOs.Hms.DoctorDto;
using SkyForge.Models.Hms.DoctorModel;
using SkyForge.Services.Hms;
using SkyForge.Models.Hms.SharedEnums;


namespace SkyForge.Services.Hms
{
    public class DoctorService : IDoctorService
    {
        private readonly ApplicationDbContext _db;
        public DoctorService(ApplicationDbContext db) => _db = db;

        // ─── CREATE ─────────────────────────────────────────────
        public async Task<DoctorResponseDto> CreateAsync(Guid companyId, Guid userId, DoctorCreateDto dto, CancellationToken ct = default)
        {
            var code = await GenerateDoctorCodeAsync(companyId, ct);

            var doctor = new Doctor
            {
                CompanyId = companyId,
                BranchId = dto.BranchId,
                UserId = dto.UserId,
                DoctorCode = code,
                FirstName = dto.FirstName.Trim(),
                MiddleName = dto.MiddleName?.Trim(),
                LastName = dto.LastName.Trim(),
                Gender = dto.Gender,
                DateOfBirth = dto.DateOfBirth,
                Qualification = dto.Qualification,
                Specialization = dto.Specialization,
                RegistrationNumber = dto.RegistrationNumber,
                RegistrationCouncil = dto.RegistrationCouncil,
                RegistrationValidUntil = dto.RegistrationValidUntil,
                ExperienceYears = dto.ExperienceYears,
                Bio = dto.Bio,
                LanguagesSpoken = dto.LanguagesSpoken,
                PrimaryPhone = dto.PrimaryPhone,
                AlternatePhone = dto.AlternatePhone,
                Email = dto.Email,
                Address = dto.Address,
                City = dto.City,
                District = dto.District,
                State = dto.State,
                PostalCode = dto.PostalCode,
                Country = dto.Country,
                EmergencyContactName = dto.EmergencyContactName,
                EmergencyContactPhone = dto.EmergencyContactPhone,
                EmergencyContactRelation = dto.EmergencyContactRelation,
                DoctorType = dto.DoctorType,
                JoiningDate = dto.JoiningDate,
                EmploymentId = dto.EmploymentId,
                ConsultationFee = dto.ConsultationFee,
                FollowUpFee = dto.FollowUpFee,
                EmergencyFee = dto.EmergencyFee,
                TeleconsultFee = dto.TeleconsultFee,
                DefaultCommissionPercent = dto.DefaultCommissionPercent,
                BankName = dto.BankName,
                BankAccountNumber = dto.BankAccountNumber,
                BankAccountHolder = dto.BankAccountHolder,
                BankBranch = dto.BankBranch,
                BankSwift = dto.BankSwift,
                PhotoUrl = dto.PhotoUrl,
                SignatureUrl = dto.SignatureUrl,
                IsActive = dto.IsActive,
                IsAvailableForAppointments = dto.IsAvailableForAppointments,
                CreatedByUserId = userId,
                UpdatedByUserId = userId,
                Departments = dto.DepartmentIds.Select(did => new DoctorDepartment
                {
                    DepartmentId = did,
                    IsPrimary = dto.PrimaryDepartmentId == did
                }).ToList()
            };

            _db.Doctors.Add(doctor);
            await _db.SaveChangesAsync(ct);

            return await GetAsync(companyId, doctor.Id, ct);
        }

        // ─── UPDATE ─────────────────────────────────────────────
        public async Task<DoctorResponseDto> UpdateAsync(Guid companyId, Guid userId, DoctorUpdateDto dto, CancellationToken ct = default)
        {
            var doctor = await _db.Doctors
                .Include(d => d.Departments)
                .FirstOrDefaultAsync(d => d.Id == dto.Id && d.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Doctor not found.");

            // Demographics
            doctor.FirstName = dto.FirstName.Trim();
            doctor.MiddleName = dto.MiddleName?.Trim();
            doctor.LastName = dto.LastName.Trim();
            doctor.Gender = dto.Gender;
            doctor.DateOfBirth = dto.DateOfBirth;

            // Professional
            doctor.Qualification = dto.Qualification;
            doctor.Specialization = dto.Specialization;
            doctor.RegistrationNumber = dto.RegistrationNumber;
            doctor.RegistrationCouncil = dto.RegistrationCouncil;
            doctor.RegistrationValidUntil = dto.RegistrationValidUntil;
            doctor.ExperienceYears = dto.ExperienceYears;
            doctor.Bio = dto.Bio;
            doctor.LanguagesSpoken = dto.LanguagesSpoken;

            // Contact
            doctor.PrimaryPhone = dto.PrimaryPhone;
            doctor.AlternatePhone = dto.AlternatePhone;
            doctor.Email = dto.Email;
            doctor.Address = dto.Address;
            doctor.City = dto.City;
            doctor.District = dto.District;
            doctor.State = dto.State;
            doctor.PostalCode = dto.PostalCode;
            doctor.Country = dto.Country;

            // Emergency
            doctor.EmergencyContactName = dto.EmergencyContactName;
            doctor.EmergencyContactPhone = dto.EmergencyContactPhone;
            doctor.EmergencyContactRelation = dto.EmergencyContactRelation;

            // Employment
            doctor.DoctorType = dto.DoctorType;
            doctor.JoiningDate = dto.JoiningDate;
            doctor.EmploymentId = dto.EmploymentId;

            // Fees
            doctor.ConsultationFee = dto.ConsultationFee;
            doctor.FollowUpFee = dto.FollowUpFee;
            doctor.EmergencyFee = dto.EmergencyFee;
            doctor.TeleconsultFee = dto.TeleconsultFee;
            doctor.DefaultCommissionPercent = dto.DefaultCommissionPercent;

            // Bank
            doctor.BankName = dto.BankName;
            doctor.BankAccountNumber = dto.BankAccountNumber;
            doctor.BankAccountHolder = dto.BankAccountHolder;
            doctor.BankBranch = dto.BankBranch;
            doctor.BankSwift = dto.BankSwift;

            // Media
            doctor.PhotoUrl = dto.PhotoUrl;
            doctor.SignatureUrl = dto.SignatureUrl;

            // Status
            doctor.IsActive = dto.IsActive;
            doctor.IsAvailableForAppointments = dto.IsAvailableForAppointments;

            doctor.UpdatedAt = DateTime.UtcNow;
            doctor.UpdatedByUserId = userId;

            // Replace department associations
            _db.DoctorDepartments.RemoveRange(doctor.Departments);
            doctor.Departments = dto.DepartmentIds.Select(did => new DoctorDepartment
            {
                DoctorId = doctor.Id,
                DepartmentId = did,
                IsPrimary = dto.PrimaryDepartmentId == did
            }).ToList();

            await _db.SaveChangesAsync(ct);
            return await GetAsync(companyId, doctor.Id, ct);
        }

        // ─── GET ─────────────────────────────────────────────
        public async Task<DoctorResponseDto> GetAsync(Guid companyId, int doctorId, CancellationToken ct = default)
        {
            var doctor = await _db.Doctors
                .AsNoTracking()
                .Include(d => d.Departments).ThenInclude(dd => dd.Department)
                .Include(d => d.Schedules)
                .Include(d => d.Documents)
                .FirstOrDefaultAsync(d => d.Id == doctorId && d.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Doctor not found.");

            return MapToResponse(doctor);
        }

        // ─── SEARCH ─────────────────────────────────────────────
        public async Task<DoctorSearchResult> SearchAsync(Guid companyId, DoctorSearchRequest req, CancellationToken ct = default)
        {
            var q = _db.Doctors.AsNoTracking().Where(d => d.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(req.Query))
            {
                var term = $"%{req.Query.Trim()}%";
                q = q.Where(d =>
                    EF.Functions.ILike(d.FirstName, term) ||
                    EF.Functions.ILike(d.LastName, term) ||
                    EF.Functions.ILike(d.DoctorCode, term) ||
                    (d.PrimaryPhone != null && EF.Functions.ILike(d.PrimaryPhone, term)) ||
                    (d.Email != null && EF.Functions.ILike(d.Email, term)));
            }

            if (req.DepartmentId.HasValue)
                q = q.Where(d => d.Departments.Any(x => x.DepartmentId == req.DepartmentId.Value));

            if (req.DoctorType.HasValue)
                q = q.Where(d => d.DoctorType == req.DoctorType.Value);

            if (req.IsActive.HasValue)
                q = q.Where(d => d.IsActive == req.IsActive.Value);

            if (req.Gender.HasValue)
                q = q.Where(d => d.Gender == req.Gender.Value);

            var total = await q.CountAsync(ct);
            var items = await q
                .OrderBy(d => d.LastName).ThenBy(d => d.FirstName)
                .Skip((req.Page - 1) * req.PageSize)
                .Take(req.PageSize)
                .Select(d => new DoctorListItemDto
                {
                    Id = d.Id,
                    DoctorCode = d.DoctorCode,
                    FullName = (d.FirstName + " " + (d.MiddleName ?? "") + " " + d.LastName).Trim(),
                    Specialization = d.Specialization,
                    PrimaryPhone = d.PrimaryPhone,
                    Email = d.Email,
                    PhotoUrl = d.PhotoUrl,
                    IsActive = d.IsActive,
                    IsAvailableForAppointments = d.IsAvailableForAppointments,
                    ConsultationFee = d.ConsultationFee,
                    PrimaryDepartmentName = d.Departments
                        .Where(x => x.IsPrimary)
                        .Select(x => x.Department.Name)
                        .FirstOrDefault()
                })
                .ToListAsync(ct);

            return new DoctorSearchResult { Items = items, Total = total, Page = req.Page, PageSize = req.PageSize };
        }

        // ─── SET ACTIVE ─────────────────────────────────────────────
        public async Task SetActiveAsync(Guid companyId, Guid userId, int doctorId, bool active, string? reason, CancellationToken ct = default)
        {
            var doctor = await _db.Doctors.FirstOrDefaultAsync(d => d.Id == doctorId && d.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Doctor not found.");

            doctor.IsActive = active;
            doctor.InactiveReason = active ? null : reason;
            doctor.UpdatedAt = DateTime.UtcNow;
            doctor.UpdatedByUserId = userId;
            await _db.SaveChangesAsync(ct);
        }

        // ─── SCHEDULES ─────────────────────────────────────────────
        public async Task<List<DoctorScheduleResponse>> ListSchedulesAsync(Guid companyId, int doctorId, CancellationToken ct = default)
        {
            return await _db.DoctorSchedules
                .AsNoTracking()
                .Where(s => s.DoctorId == doctorId && s.Doctor.CompanyId == companyId)
                .OrderBy(s => s.DayOfWeek).ThenBy(s => s.StartTime)
                .Select(s => new DoctorScheduleResponse
                {
                    Id = s.Id,
                    DayOfWeek = s.DayOfWeek,
                    StartTime = s.StartTime,
                    EndTime = s.EndTime,
                    SlotDurationMinutes = s.SlotDurationMinutes,
                    MaxPatients = s.MaxPatients,
                    RoomNumber = s.RoomNumber,
                    Status = s.Status
                })
                .ToListAsync(ct);
        }

        public async Task<DoctorScheduleResponse> AddScheduleAsync(Guid companyId, int doctorId, DoctorScheduleCreateRequest req, CancellationToken ct = default)
        {
            if (req.EndTime <= req.StartTime)
                throw new InvalidOperationException("End time must be after start time.");

            var exists = await _db.Doctors.AnyAsync(d => d.Id == doctorId && d.CompanyId == companyId, ct);
            if (!exists) throw new KeyNotFoundException("Doctor not found.");

            // Detect overlap with existing active schedules on the same day
            var overlapping = await _db.DoctorSchedules
                .AnyAsync(s => s.DoctorId == doctorId
                            && s.DayOfWeek == req.DayOfWeek
                            && s.Status == ScheduleStatus.Active
                            && s.StartTime < req.EndTime
                            && s.EndTime > req.StartTime, ct);

            if (overlapping)
                throw new InvalidOperationException("This schedule overlaps with an existing one on the same day.");

            var schedule = new DoctorSchedule
            {
                DoctorId = doctorId,
                CompanyId = companyId,
                DayOfWeek = req.DayOfWeek,
                StartTime = req.StartTime,
                EndTime = req.EndTime,
                SlotDurationMinutes = req.SlotDurationMinutes,
                MaxPatients = req.MaxPatients,
                RoomNumber = req.RoomNumber,
                Location = req.Location,
                ValidFrom = req.ValidFrom,
                ValidTo = req.ValidTo,
                Status = ScheduleStatus.Active
            };

            _db.DoctorSchedules.Add(schedule);
            await _db.SaveChangesAsync(ct);

            return new DoctorScheduleResponse
            {
                Id = schedule.Id,
                DayOfWeek = schedule.DayOfWeek,
                StartTime = schedule.StartTime,
                EndTime = schedule.EndTime,
                SlotDurationMinutes = schedule.SlotDurationMinutes,
                MaxPatients = schedule.MaxPatients,
                RoomNumber = schedule.RoomNumber,
                Status = schedule.Status
            };
        }

        public async Task<DoctorScheduleResponse> UpdateScheduleAsync(Guid companyId, int doctorId, int scheduleId, DoctorScheduleCreateRequest req, CancellationToken ct = default)
        {
            var schedule = await _db.DoctorSchedules
                .FirstOrDefaultAsync(s => s.Id == scheduleId && s.DoctorId == doctorId && s.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Schedule not found.");

            if (req.EndTime <= req.StartTime)
                throw new InvalidOperationException("End time must be after start time.");

            schedule.DayOfWeek = req.DayOfWeek;
            schedule.StartTime = req.StartTime;
            schedule.EndTime = req.EndTime;
            schedule.SlotDurationMinutes = req.SlotDurationMinutes;
            schedule.MaxPatients = req.MaxPatients;
            schedule.RoomNumber = req.RoomNumber;
            schedule.Location = req.Location;
            schedule.ValidFrom = req.ValidFrom;
            schedule.ValidTo = req.ValidTo;
            schedule.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync(ct);
            return new DoctorScheduleResponse { /* ... */ };
        }

        public async Task DeleteScheduleAsync(Guid companyId, int doctorId, int scheduleId, CancellationToken ct = default)
        {
            var s = await _db.DoctorSchedules
                .FirstOrDefaultAsync(x => x.Id == scheduleId && x.DoctorId == doctorId && x.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Schedule not found.");
            _db.DoctorSchedules.Remove(s);
            await _db.SaveChangesAsync(ct);
        }

        // ─── LEAVES ─────────────────────────────────────────────
        public async Task<List<DoctorLeave>> ListLeavesAsync(Guid companyId, int doctorId, CancellationToken ct = default)
            => await _db.DoctorLeaves
                .AsNoTracking()
                .Where(l => l.DoctorId == doctorId && l.CompanyId == companyId)
                .OrderByDescending(l => l.StartDate)
                .ToListAsync(ct);

        public async Task<DoctorLeave> RequestLeaveAsync(Guid companyId, Guid userId, int doctorId, DoctorLeaveCreateRequest req, CancellationToken ct = default)
        {
            if (req.EndDate < req.StartDate)
                throw new InvalidOperationException("End date must be on or after start date.");

            var leave = new DoctorLeave
            {
                DoctorId = doctorId,
                CompanyId = companyId,
                StartDate = req.StartDate.Date,
                EndDate = req.EndDate.Date,
                IsHalfDay = req.IsHalfDay,
                HalfDayStart = req.HalfDayStart,
                HalfDayEnd = req.HalfDayEnd,
                LeaveType = req.LeaveType,
                Reason = req.Reason,
                Status = LeaveStatus.Pending,
                RequestedByUserId = userId
            };

            _db.DoctorLeaves.Add(leave);
            await _db.SaveChangesAsync(ct);
            return leave;
        }

        public async Task<DoctorLeave> DecideLeaveAsync(Guid companyId, Guid userId, int leaveId, DoctorLeaveDecisionRequest req, CancellationToken ct = default)
        {
            var leave = await _db.DoctorLeaves
                .FirstOrDefaultAsync(l => l.Id == leaveId && l.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Leave request not found.");

            if (leave.Status != LeaveStatus.Pending)
                throw new InvalidOperationException("Only pending leave requests can be decided.");

            leave.Status = req.Approve ? LeaveStatus.Approved : LeaveStatus.Rejected;
            leave.RejectionReason = req.Approve ? null : req.RejectionReason;
            leave.ApprovedByUserId = userId;
            leave.ApprovedAt = DateTime.UtcNow;
            leave.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync(ct);
            return leave;
        }

        // ─── DOCUMENTS ─────────────────────────────────────────────
        public async Task<DoctorDocumentResponse> UploadDocumentAsync(Guid companyId, Guid userId, int doctorId,
            string documentType, Stream file, string fileName, string contentType, DateTime? expiryDate, CancellationToken ct = default)
        {
            var exists = await _db.Doctors.AnyAsync(d => d.Id == doctorId && d.CompanyId == companyId, ct);
            if (!exists) throw new KeyNotFoundException("Doctor not found.");

            // TODO: replace with real storage
            var storageKey = $"hms/doctors/{companyId}/{doctorId}/{Guid.NewGuid()}_{fileName}";
            long size;
            using (var mem = new MemoryStream())
            {
                await file.CopyToAsync(mem, ct);
                size = mem.Length;
            }

            var doc = new DoctorDocument
            {
                DoctorId = doctorId,
                DocumentType = documentType,
                FileName = fileName,
                FileUrl = storageKey,
                ContentType = contentType,
                FileSizeBytes = size,
                ExpiryDate = expiryDate,
                UploadedByUserId = userId
            };

            _db.DoctorDocuments.Add(doc);
            await _db.SaveChangesAsync(ct);

            return new DoctorDocumentResponse
            {
                Id = doc.Id,
                DocumentType = doc.DocumentType,
                FileName = doc.FileName,
                FileUrl = doc.FileUrl,
                FileSizeBytes = doc.FileSizeBytes,
                ExpiryDate = doc.ExpiryDate,
                CreatedAt = doc.CreatedAt
            };
        }

        public async Task DeleteDocumentAsync(Guid companyId, int doctorId, int documentId, CancellationToken ct = default)
        {
            var doc = await _db.DoctorDocuments
                .FirstOrDefaultAsync(d => d.Id == documentId && d.DoctorId == doctorId
                                       && d.Doctor.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Document not found.");
            _db.DoctorDocuments.Remove(doc);
            await _db.SaveChangesAsync(ct);
        }

        // ─── COMMISSIONS ─────────────────────────────────────────────
        public async Task<List<DoctorCommissionRuleResponse>> ListCommissionRulesAsync(Guid companyId, int doctorId, CancellationToken ct = default)
        {
            return await _db.DoctorCommissionRules
                .AsNoTracking()
                .Where(r => r.DoctorId == doctorId && r.CompanyId == companyId)
                .OrderByDescending(r => r.IsActive).ThenBy(r => r.CreatedAt)
                .Select(r => new DoctorCommissionRuleResponse
                {
                    Id = r.Id,
                    Type = r.Type,
                    Value = r.Value,
                    DepartmentId = r.DepartmentId,
                    ServiceId = r.ServiceId,
                    EffectiveFrom = r.EffectiveFrom,
                    EffectiveTo = r.EffectiveTo,
                    IsActive = r.IsActive
                })
                .ToListAsync(ct);
        }

        public async Task<DoctorCommissionRuleResponse> AddCommissionRuleAsync(Guid companyId, int doctorId, DoctorCommissionRuleCreateRequest req, CancellationToken ct = default)
        {
            var exists = await _db.Doctors.AnyAsync(d => d.Id == doctorId && d.CompanyId == companyId, ct);
            if (!exists) throw new KeyNotFoundException("Doctor not found.");

            var rule = new DoctorCommissionRule
            {
                DoctorId = doctorId,
                CompanyId = companyId,
                Type = req.Type,
                Value = req.Value,
                DepartmentId = req.DepartmentId,
                ServiceId = req.ServiceId,
                EffectiveFrom = req.EffectiveFrom,
                EffectiveTo = req.EffectiveTo,
                IsActive = true
            };

            _db.DoctorCommissionRules.Add(rule);
            await _db.SaveChangesAsync(ct);

            return new DoctorCommissionRuleResponse
            {
                Id = rule.Id,
                Type = rule.Type,
                Value = rule.Value,
                DepartmentId = rule.DepartmentId,
                ServiceId = rule.ServiceId,
                EffectiveFrom = rule.EffectiveFrom,
                EffectiveTo = rule.EffectiveTo,
                IsActive = rule.IsActive
            };
        }

        public async Task DeleteCommissionRuleAsync(Guid companyId, int doctorId, int ruleId, CancellationToken ct = default)
        {
            var r = await _db.DoctorCommissionRules
                .FirstOrDefaultAsync(x => x.Id == ruleId && x.DoctorId == doctorId && x.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Rule not found.");
            _db.DoctorCommissionRules.Remove(r);
            await _db.SaveChangesAsync(ct);
        }

        // ─── HELPERS ─────────────────────────────────────────────
        private async Task<string> GenerateDoctorCodeAsync(Guid companyId, CancellationToken ct)
        {
            var count = await _db.Doctors.CountAsync(d => d.CompanyId == companyId, ct);
            return $"DOC-{(count + 1):D5}";
        }

        private static DoctorResponseDto MapToResponse(Doctor d) => new()
        {
            Id = d.Id,
            CompanyId = d.CompanyId,
            BranchId = d.BranchId,
            DoctorCode = d.DoctorCode,
            FirstName = d.FirstName,
            MiddleName = d.MiddleName,
            LastName = d.LastName,
            FullName = (d.FirstName + " " + (d.MiddleName ?? "") + " " + d.LastName).Trim(),
            Gender = d.Gender,
            DateOfBirth = d.DateOfBirth,
            Qualification = d.Qualification,
            Specialization = d.Specialization,
            RegistrationNumber = d.RegistrationNumber,
            RegistrationValidUntil = d.RegistrationValidUntil,
            ExperienceYears = d.ExperienceYears,
            PrimaryPhone = d.PrimaryPhone,
            Email = d.Email,
            City = d.City,
            District = d.District,
            Address = d.Address,
            DoctorType = d.DoctorType,
            JoiningDate = d.JoiningDate,
            ConsultationFee = d.ConsultationFee,
            FollowUpFee = d.FollowUpFee,
            EmergencyFee = d.EmergencyFee,
            TeleconsultFee = d.TeleconsultFee,
            DefaultCommissionPercent = d.DefaultCommissionPercent,
            BankName = d.BankName,
            BankAccountNumber = d.BankAccountNumber,
            PhotoUrl = d.PhotoUrl,
            SignatureUrl = d.SignatureUrl,
            IsActive = d.IsActive,
            IsAvailableForAppointments = d.IsAvailableForAppointments,
            CreatedAt = d.CreatedAt,
            UpdatedAt = d.UpdatedAt,
            Departments = d.Departments.Select(x => new DoctorDepartmentResponse
            {
                DepartmentId = x.DepartmentId,
                DepartmentName = x.Department?.Name ?? "",
                DepartmentCode = x.Department?.Code ?? "",
                IsPrimary = x.IsPrimary
            }).ToList(),
            Schedules = d.Schedules.Select(s => new DoctorScheduleResponse
            {
                Id = s.Id, DayOfWeek = s.DayOfWeek, StartTime = s.StartTime, EndTime = s.EndTime,
                SlotDurationMinutes = s.SlotDurationMinutes, MaxPatients = s.MaxPatients,
                RoomNumber = s.RoomNumber, Status = s.Status
            }).ToList(),
            Documents = d.Documents.Select(doc => new DoctorDocumentResponse
            {
                Id = doc.Id, DocumentType = doc.DocumentType, FileName = doc.FileName,
                FileUrl = doc.FileUrl, FileSizeBytes = doc.FileSizeBytes,
                ExpiryDate = doc.ExpiryDate, CreatedAt = doc.CreatedAt
            }).ToList()
        };
    }
}