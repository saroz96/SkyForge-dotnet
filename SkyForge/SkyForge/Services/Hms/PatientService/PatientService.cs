using Microsoft.EntityFrameworkCore;
using SkyForge.Data;
using SkyForge.DTOs.Hms.PatientDto;
using SkyForge.Models.Hms.PatientModel;
using SkyForge.Services.Hms;
using SkyForge.Models.Hms.SharedEnums;

namespace SkyForge.Services.Hms
{
    public class PatientService : IPatientService
    {
        private readonly ApplicationDbContext _db;
        private readonly IUhidGenerator _uhid;
        private readonly IDuplicatePatientDetector _dupes;

        public PatientService(ApplicationDbContext db, IUhidGenerator uhid, IDuplicatePatientDetector dupes)
        {
            _db = db;
            _uhid = uhid;
            _dupes = dupes;
        }

        // ─────────────── CREATE ───────────────
        public async Task<PatientResponseDto> CreateAsync(
            Guid companyId, Guid userId, PatientCreateDto dto, CancellationToken ct = default)
        {
            // 1. Duplicate check
            var duplicates = await _dupes.FindDuplicatesAsync(companyId, new DuplicateCheckRequest
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                DateOfBirth = dto.DateOfBirth,
                Phone = dto.PrimaryPhone,
                Email = dto.PrimaryEmail
            }, ct);

            if (duplicates.Any(d => d.MatchScore >= 90))
                throw new InvalidOperationException(
                    $"Strong duplicate detected (UHID {duplicates[0].Uhid}). Merge or confirm override.");

            // 2. UHID
            var uhid = await _uhid.GenerateNextAsync(companyId, ct);

            // 3. Build entity
            var patient = new Patient
            {
                CompanyId = companyId,
                Uhid = uhid,
                FirstName = dto.FirstName.Trim(),
                MiddleName = dto.MiddleName?.Trim(),
                LastName = dto.LastName.Trim(),
                Gender = dto.Gender,
                DateOfBirth = dto.DateOfBirth,
                IsDobEstimated = dto.IsDobEstimated,
                AgeYears = dto.AgeYears ?? ComputeAge(dto.DateOfBirth),
                MaritalStatus = dto.MaritalStatus,
                BloodGroup = dto.BloodGroup,
                Nationality = dto.Nationality,
                Religion = dto.Religion,
                Occupation = dto.Occupation,
                PreferredLanguage = dto.PreferredLanguage,
                PrimaryPhone = dto.PrimaryPhone,
                PrimaryEmail = dto.PrimaryEmail,
                IsSensitiveRecord = dto.IsSensitiveRecord,
                Status = PatientStatus.Active,
                CreatedByUserId = userId,
                UpdatedByUserId = userId,
                Contacts = dto.Contacts.Select(c => new PatientContact
                {
                    Type = c.Type,
                    Value = c.Value.Trim(),
                    IsPrimary = c.IsPrimary
                }).ToList(),
                Addresses = dto.Addresses.Select(a => new PatientAddress
                {
                    Type = a.Type,
                    AddressLine1 = a.AddressLine1,
                    AddressLine2 = a.AddressLine2,
                    City = a.City,
                    District = a.District,
                    State = a.State,
                    PostalCode = a.PostalCode,
                    Country = a.Country,
                    IsPrimary = a.IsPrimary
                }).ToList(),
                EmergencyContacts = dto.EmergencyContacts.Select(e => new PatientEmergencyContact
                {
                    FullName = e.FullName,
                    Relationship = e.Relationship,
                    Phone = e.Phone,
                    Email = e.Email,
                    IsPrimary = e.IsPrimary
                }).ToList(),
                Allergies = dto.Allergies
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Select(x => new PatientAllergy
                    {
                        Type = AllergyType.Other,
                        AllergenName = x.Trim(),
                        Severity = AllergySeverity.Mild,
                        IsActive = true,
                        RecordedByUserId = userId
                    }).ToList(),
                ChronicConditions = dto.ChronicConditions
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Select(x => new PatientChronicCondition
                    {
                        ConditionName = x.Trim(),
                        IsActive = true,
                        RecordedByUserId = userId
                    }).ToList(),
                Identifiers = dto.Identifiers.Select(i => new PatientIdentifier
                {
                    Type = i.Type,
                    Value = i.Value.Trim(),
                    IsPrimary = i.IsPrimary
                }).ToList(),
                Consents = dto.Consents.Select(c => new PatientConsent
                {
                    ConsentType = c.ConsentType,
                    ConsentVersion = c.ConsentVersion,
                    ExpiresAt = c.ExpiresAt,
                    WitnessName = c.WitnessName,
                    SignedByPatient = c.SignedByPatient,
                    SignedByGuardian = c.SignedByGuardian,
                    Notes = c.Notes,
                    Status = ConsentStatus.Granted,
                    GrantedAt = DateTime.UtcNow,
                    RecordedByUserId = userId
                }).ToList()
            };

            if (dto.Guardian != null)
            {
                patient.Guardians.Add(new PatientGuardian
                {
                    FullName = dto.Guardian.FullName,
                    Relationship = dto.Guardian.Relationship,
                    Phone = dto.Guardian.Phone,
                    Email = dto.Guardian.Email,
                    Address = dto.Guardian.Address,
                    IsLegalGuardian = dto.Guardian.IsLegalGuardian
                });
            }

            _db.Patients.Add(patient);
            await _db.SaveChangesAsync(ct);

            await WriteAuditAsync(patient.Id, userId, AuditAction.Created,
                "Patient", patient.Id, $"Patient {uhid} created", ct);

            return await GetAsync(companyId, userId, patient.Id, ct);
        }

        // ─────────────── UPDATE ───────────────
        public async Task<PatientResponseDto> UpdateAsync(
            Guid companyId, Guid userId, PatientUpdateDto dto, CancellationToken ct = default)
        {
            var p = await _db.Patients
                .Include(x => x.Contacts)
                .Include(x => x.Addresses)
                .Include(x => x.EmergencyContacts)
                .Include(x => x.Guardians)
                .Include(x => x.Identifiers)
                .FirstOrDefaultAsync(x => x.Id == dto.Id && x.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Patient not found.");

            // Demographics
            p.FirstName = dto.FirstName.Trim();
            p.MiddleName = dto.MiddleName?.Trim();
            p.LastName = dto.LastName.Trim();
            p.Gender = dto.Gender;
            p.DateOfBirth = dto.DateOfBirth;
            p.IsDobEstimated = dto.IsDobEstimated;
            p.AgeYears = dto.AgeYears ?? ComputeAge(dto.DateOfBirth);
            p.MaritalStatus = dto.MaritalStatus;
            p.BloodGroup = dto.BloodGroup;
            p.Nationality = dto.Nationality;
            p.Religion = dto.Religion;
            p.Occupation = dto.Occupation;
            p.PreferredLanguage = dto.PreferredLanguage;
            p.PrimaryPhone = dto.PrimaryPhone;
            p.PrimaryEmail = dto.PrimaryEmail;
            p.IsSensitiveRecord = dto.IsSensitiveRecord;
            p.IsDeceased = dto.IsDeceased;
            p.DateOfDeath = dto.DateOfDeath;
            p.PhotoUrl = dto.PhotoUrl;
            p.UpdatedAt = DateTime.UtcNow;
            p.UpdatedByUserId = userId;

            // Replace children
            _db.PatientContacts.RemoveRange(p.Contacts);
            _db.PatientAddresses.RemoveRange(p.Addresses);
            _db.PatientEmergencyContacts.RemoveRange(p.EmergencyContacts);
            _db.PatientGuardians.RemoveRange(p.Guardians);
            _db.PatientIdentifiers.RemoveRange(p.Identifiers);

            p.Contacts = dto.Contacts.Select(c => new PatientContact
            {
                Type = c.Type,
                Value = c.Value.Trim(),
                IsPrimary = c.IsPrimary
            }).ToList();

            p.Addresses = dto.Addresses.Select(a => new PatientAddress
            {
                Type = a.Type,
                AddressLine1 = a.AddressLine1,
                AddressLine2 = a.AddressLine2,
                City = a.City,
                District = a.District,
                State = a.State,
                PostalCode = a.PostalCode,
                Country = a.Country,
                IsPrimary = a.IsPrimary
            }).ToList();

            p.EmergencyContacts = dto.EmergencyContacts.Select(e => new PatientEmergencyContact
            {
                FullName = e.FullName,
                Relationship = e.Relationship,
                Phone = e.Phone,
                Email = e.Email,
                IsPrimary = e.IsPrimary
            }).ToList();

            p.Identifiers = dto.Identifiers.Select(i => new PatientIdentifier
            {
                Type = i.Type,
                Value = i.Value.Trim(),
                IsPrimary = i.IsPrimary
            }).ToList();

            if (dto.Guardian != null)
            {
                p.Guardians.Add(new PatientGuardian
                {
                    FullName = dto.Guardian.FullName,
                    Relationship = dto.Guardian.Relationship,
                    Phone = dto.Guardian.Phone,
                    Email = dto.Guardian.Email,
                    Address = dto.Guardian.Address,
                    IsLegalGuardian = dto.Guardian.IsLegalGuardian
                });
            }

            await _db.SaveChangesAsync(ct);
            await WriteAuditAsync(p.Id, userId, AuditAction.Updated,
                "Patient", p.Id, "Patient updated", ct);

            return await GetAsync(companyId, userId, p.Id, ct);
        }

        // ─────────────── GET ───────────────
        public async Task<PatientResponseDto> GetAsync(
            Guid companyId, Guid userId, int patientId, CancellationToken ct = default)
        {
            var p = await _db.Patients
                .AsNoTracking()
                .Include(x => x.Contacts)
                .Include(x => x.Addresses)
                .Include(x => x.EmergencyContacts)
                .Include(x => x.Guardians)
                .Include(x => x.Allergies)
                .Include(x => x.ChronicConditions)
                .Include(x => x.Medications)
                .Include(x => x.Diagnoses)
                .Include(x => x.Consents)
                .Include(x => x.Identifiers)
                .Include(x => x.Documents)
                .FirstOrDefaultAsync(x => x.Id == patientId && x.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Patient not found.");

            if (p.IsSensitiveRecord)
                await WriteAuditAsync(p.Id, userId, AuditAction.SensitiveRecordAccessed,
                    "Patient", p.Id, "Sensitive patient record accessed", ct);

            return MapToResponse(p);
        }

        // ─────────────── SEARCH ───────────────
        public async Task<PatientSearchResult> SearchAsync(
            Guid companyId, Guid userId, PatientSearchRequest req, CancellationToken ct = default)
        {
            var q = _db.Patients.AsNoTracking()
                .Where(p => p.CompanyId == companyId && !p.IsDeleted);

            if (!string.IsNullOrWhiteSpace(req.Uhid))
                q = q.Where(p => p.Uhid == req.Uhid);

            if (!string.IsNullOrWhiteSpace(req.Phone))
                q = q.Where(p => p.PrimaryPhone == req.Phone ||
                                 p.Contacts.Any(c => c.Value == req.Phone));

            if (!string.IsNullOrWhiteSpace(req.Email))
                q = q.Where(p => p.PrimaryEmail == req.Email);

            if (!string.IsNullOrWhiteSpace(req.FirstName))
            {
                var f = $"%{req.FirstName.Trim()}%";
                q = q.Where(p => EF.Functions.ILike(p.FirstName, f));
            }

            if (!string.IsNullOrWhiteSpace(req.LastName))
            {
                var l = $"%{req.LastName.Trim()}%";
                q = q.Where(p => EF.Functions.ILike(p.LastName, l));
            }

            if (req.DobFrom.HasValue) q = q.Where(p => p.DateOfBirth >= req.DobFrom);
            if (req.DobTo.HasValue)   q = q.Where(p => p.DateOfBirth <= req.DobTo);
            if (req.Gender.HasValue)  q = q.Where(p => p.Gender == req.Gender);
            if (req.Status.HasValue)  q = q.Where(p => p.Status == req.Status);

            if (!string.IsNullOrWhiteSpace(req.Query))
            {
                var qq = $"%{req.Query.Trim()}%";
                q = q.Where(p =>
                    EF.Functions.ILike(p.Uhid, qq) ||
                    EF.Functions.ILike(p.FirstName, qq) ||
                    EF.Functions.ILike(p.LastName, qq) ||
                    (p.PrimaryPhone != null && EF.Functions.ILike(p.PrimaryPhone, qq)) ||
                    (p.PrimaryEmail != null && EF.Functions.ILike(p.PrimaryEmail, qq)));
            }

            var total = await q.CountAsync(ct);
            var items = await q
                .OrderBy(p => p.FirstName).ThenBy(p => p.LastName)
                .Skip((req.Page - 1) * req.PageSize)
                .Take(req.PageSize)
                .Select(p => new PatientListItemDto
                {
                    Id = p.Id,
                    Uhid = p.Uhid,
                    FullName = (p.FirstName + " " + (p.MiddleName ?? "") + " " + p.LastName).Trim(),
                    PrimaryPhone = p.PrimaryPhone,
                    Gender = p.Gender,
                    AgeYears = p.AgeYears,
                    Status = p.Status,
                    CreatedAt = p.CreatedAt
                }).ToListAsync(ct);

            return new PatientSearchResult
            {
                Items = items,
                Total = total,
                Page = req.Page,
                PageSize = req.PageSize
            };
        }

        // ─────────────── DUPES ───────────────
        public Task<List<DuplicateCandidateDto>> CheckDuplicatesAsync(
            Guid companyId, DuplicateCheckRequest req, CancellationToken ct = default)
            => _dupes.FindDuplicatesAsync(companyId, req, ct);

        // ─────────────── SOFT DELETE ───────────────
        public async Task SoftDeleteAsync(
            Guid companyId, Guid userId, int patientId, CancellationToken ct = default)
        {
            var p = await _db.Patients
                .FirstOrDefaultAsync(x => x.Id == patientId && x.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Patient not found.");

            p.IsDeleted = true;
            p.DeletedAt = DateTime.UtcNow;
            p.UpdatedAt = DateTime.UtcNow;
            p.UpdatedByUserId = userId;

            await _db.SaveChangesAsync(ct);
            await WriteAuditAsync(p.Id, userId, AuditAction.Deleted,
                "Patient", p.Id, "Soft-deleted", ct);
        }

        // ─────────────── CONSENT ───────────────
        public async Task<PatientConsentResponse> AddConsentAsync(
            Guid companyId, Guid userId, int patientId,
            PatientConsentCreateRequest req, CancellationToken ct = default)
        {
            var patient = await _db.Patients
                .FirstOrDefaultAsync(x => x.Id == patientId && x.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Patient not found.");

            var consent = new PatientConsent
            {
                PatientId = patient.Id,
                ConsentType = req.ConsentType,
                ConsentVersion = req.ConsentVersion,
                ExpiresAt = req.ExpiresAt,
                WitnessName = req.WitnessName,
                SignedByPatient = req.SignedByPatient,
                SignedByGuardian = req.SignedByGuardian,
                Notes = req.Notes,
                Status = ConsentStatus.Granted,
                GrantedAt = DateTime.UtcNow,
                RecordedByUserId = userId
            };

            _db.PatientConsents.Add(consent);
            await _db.SaveChangesAsync(ct);

            await WriteAuditAsync(patient.Id, userId, AuditAction.ConsentGranted,
                "PatientConsent", consent.Id, $"{consent.ConsentType} consent granted", ct);

            return new PatientConsentResponse
            {
                Id = consent.Id,
                ConsentType = consent.ConsentType,
                Status = consent.Status,
                ConsentVersion = consent.ConsentVersion,
                GrantedAt = consent.GrantedAt,
                ExpiresAt = consent.ExpiresAt,
                WithdrawnAt = consent.WithdrawnAt,
                SignedByPatient = consent.SignedByPatient,
                SignedByGuardian = consent.SignedByGuardian
            };
        }

        public async Task<PatientConsentResponse> WithdrawConsentAsync(
            Guid companyId, Guid userId, int patientId, int consentId,
            PatientConsentWithdrawRequest req, CancellationToken ct = default)
        {
            var consent = await _db.PatientConsents
                .FirstOrDefaultAsync(c => c.Id == consentId
                                       && c.PatientId == patientId
                                       && c.Patient.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Consent not found.");

            consent.Status = ConsentStatus.Withdrawn;
            consent.WithdrawnAt = DateTime.UtcNow;
            if (!string.IsNullOrWhiteSpace(req.Reason))
                consent.Notes = (consent.Notes ?? "") + $" | Withdrawn: {req.Reason}";

            await _db.SaveChangesAsync(ct);

            await WriteAuditAsync(patientId, userId, AuditAction.ConsentWithdrawn,
                "PatientConsent", consent.Id, req.Reason ?? "Consent withdrawn", ct);

            return new PatientConsentResponse
            {
                Id = consent.Id,
                ConsentType = consent.ConsentType,
                Status = consent.Status,
                ConsentVersion = consent.ConsentVersion,
                GrantedAt = consent.GrantedAt,
                ExpiresAt = consent.ExpiresAt,
                WithdrawnAt = consent.WithdrawnAt,
                SignedByPatient = consent.SignedByPatient,
                SignedByGuardian = consent.SignedByGuardian
            };
        }

        // ─────────────── DOCUMENTS ───────────────
        public async Task<PatientDocumentResponse> UploadDocumentAsync(
            Guid companyId, Guid userId, int patientId,
            PatientDocumentUploadRequest meta, Stream fileStream,
            string fileName, string contentType, CancellationToken ct = default)
        {
            var patient = await _db.Patients
                .FirstOrDefaultAsync(x => x.Id == patientId && x.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Patient not found.");

            // TODO: replace with your storage service (local disk / S3 / Azure Blob)
            var storageKey = $"hms/patients/{companyId}/{patientId}/{Guid.NewGuid()}_{fileName}";
            long size;
            using (var mem = new MemoryStream())
            {
                await fileStream.CopyToAsync(mem, ct);
                size = mem.Length;
                // await _storage.SaveAsync(storageKey, mem, contentType, ct);
            }

            var doc = new PatientDocument
            {
                PatientId = patient.Id,
                DocumentType = meta.DocumentType,
                FileName = fileName,
                FileUrl = storageKey,
                ContentType = contentType,
                FileSizeBytes = size,
                Description = meta.Description,
                IsSensitive = meta.IsSensitive,
                UploadedByUserId = userId
            };

            _db.PatientDocuments.Add(doc);
            await _db.SaveChangesAsync(ct);

            await WriteAuditAsync(patient.Id, userId, AuditAction.DocumentUploaded,
                "PatientDocument", doc.Id, $"Uploaded {doc.DocumentType} ({fileName})", ct);

            return new PatientDocumentResponse
            {
                Id = doc.Id,
                DocumentType = doc.DocumentType,
                FileName = doc.FileName,
                FileUrl = doc.FileUrl,
                ContentType = doc.ContentType,
                FileSizeBytes = doc.FileSizeBytes,
                Description = doc.Description,
                IsSensitive = doc.IsSensitive,
                CreatedAt = doc.CreatedAt
            };
        }

        public async Task DeleteDocumentAsync(
            Guid companyId, Guid userId, int patientId, int documentId,
            CancellationToken ct = default)
        {
            var doc = await _db.PatientDocuments
                .FirstOrDefaultAsync(d => d.Id == documentId
                                       && d.PatientId == patientId
                                       && d.Patient.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Document not found.");

            _db.PatientDocuments.Remove(doc);
            await _db.SaveChangesAsync(ct);
        }

        // ─────────────── HELPERS ───────────────
        private static int? ComputeAge(DateTime? dob)
        {
            if (!dob.HasValue) return null;
            var today = DateTime.UtcNow.Date;
            var age = today.Year - dob.Value.Year;
            if (dob.Value.Date > today.AddYears(-age)) age--;
            return age;
        }

        private async Task WriteAuditAsync(
            int? patientId, Guid userId, AuditAction action,
            string? entityName, int? entityId, string? notes,
            CancellationToken ct)
        {
            if (!patientId.HasValue) return;

            _db.PatientAuditLogs.Add(new PatientAuditLog
            {
                PatientId = patientId.Value,
                Action = action,
                EntityName = entityName,
                EntityId = entityId,
                UserId = userId,
                Notes = notes,
                CreatedAt = DateTime.UtcNow
            });
            await _db.SaveChangesAsync(ct);
        }

        private static PatientResponseDto MapToResponse(Patient p) => new()
        {
            Id = p.Id,
            CompanyId = p.CompanyId,
            Uhid = p.Uhid,
            FirstName = p.FirstName,
            MiddleName = p.MiddleName,
            LastName = p.LastName,
            FullName = (p.FirstName + " " + (p.MiddleName ?? "") + " " + p.LastName)
                        .Replace("  ", " ").Trim(),
            Gender = p.Gender,
            DateOfBirth = p.DateOfBirth,
            AgeYears = p.AgeYears,
            MaritalStatus = p.MaritalStatus,
            BloodGroup = p.BloodGroup,
            PrimaryPhone = p.PrimaryPhone,
            PrimaryEmail = p.PrimaryEmail,
            IsSensitiveRecord = p.IsSensitiveRecord,
            IsDeceased = p.IsDeceased,
            Status = p.Status,
            PhotoUrl = p.PhotoUrl,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt,
            Contacts = p.Contacts.Select(c => new PatientContactResponse
            {
                Id = c.Id, Type = c.Type, Value = c.Value, IsPrimary = c.IsPrimary
            }).ToList(),
            Addresses = p.Addresses.Select(a => new PatientAddressResponse
            {
                Id = a.Id, Type = a.Type, AddressLine1 = a.AddressLine1, AddressLine2 = a.AddressLine2,
                City = a.City, District = a.District, State = a.State,
                PostalCode = a.PostalCode, Country = a.Country, IsPrimary = a.IsPrimary
            }).ToList(),
            EmergencyContacts = p.EmergencyContacts.Select(e => new PatientEmergencyContactResponse
            {
                Id = e.Id, FullName = e.FullName, Relationship = e.Relationship,
                Phone = e.Phone, Email = e.Email, IsPrimary = e.IsPrimary
            }).ToList(),
            Guardians = p.Guardians.Select(g => new PatientGuardianResponse
            {
                Id = g.Id, FullName = g.FullName, Relationship = g.Relationship,
                Phone = g.Phone, Email = g.Email, Address = g.Address,
                IsLegalGuardian = g.IsLegalGuardian
            }).ToList(),
            Allergies = p.Allergies.Select(a => new PatientAllergyResponse
            {
                Id = a.Id, Type = a.Type, AllergenName = a.AllergenName,
                Severity = a.Severity, Reaction = a.Reaction, IsActive = a.IsActive
            }).ToList(),
            ChronicConditions = p.ChronicConditions.Select(c => new PatientChronicConditionResponse
            {
                Id = c.Id, ConditionName = c.ConditionName,
                DiagnosedDate = c.DiagnosedDate, Notes = c.Notes, IsActive = c.IsActive
            }).ToList(),
            Medications = p.Medications.Select(m => new PatientMedicationResponse
            {
                Id = m.Id, MedicationName = m.MedicationName, Dose = m.Dose,
                Frequency = m.Frequency, Route = m.Route,
                StartDate = m.StartDate, EndDate = m.EndDate, IsOngoing = m.IsOngoing
            }).ToList(),
            Diagnoses = p.Diagnoses.Select(d => new PatientDiagnosisResponse
            {
                Id = d.Id, DiagnosisName = d.DiagnosisName, Icd10Code = d.Icd10Code,
                DiagnosisDate = d.DiagnosisDate, IsPrimary = d.IsPrimary
            }).ToList(),
            Consents = p.Consents.Select(c => new PatientConsentResponse
            {
                Id = c.Id, ConsentType = c.ConsentType, Status = c.Status,
                ConsentVersion = c.ConsentVersion, GrantedAt = c.GrantedAt,
                ExpiresAt = c.ExpiresAt, WithdrawnAt = c.WithdrawnAt,
                SignedByPatient = c.SignedByPatient, SignedByGuardian = c.SignedByGuardian
            }).ToList(),
            Identifiers = p.Identifiers.Select(i => new PatientIdentifierResponse
            {
                Id = i.Id, Type = i.Type, Value = i.Value, IsPrimary = i.IsPrimary
            }).ToList(),
            Documents = p.Documents.Select(d => new PatientDocumentResponse
            {
                Id = d.Id, DocumentType = d.DocumentType, FileName = d.FileName,
                FileUrl = d.FileUrl, ContentType = d.ContentType,
                FileSizeBytes = d.FileSizeBytes, Description = d.Description,
                IsSensitive = d.IsSensitive, CreatedAt = d.CreatedAt
            }).ToList()
        };
    }
}