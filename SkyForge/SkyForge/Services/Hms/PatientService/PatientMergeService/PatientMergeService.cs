using Microsoft.EntityFrameworkCore;
using SkyForge.Data;
using SkyForge.DTOs.Hms.PatientDto;
using SkyForge.Models.Hms.PatientModel;
using SkyForge.Services.Hms;
using System.Text.Json;
using SkyForge.Models.Hms.SharedEnums;


namespace SkyForge.Services.Hms
{
    public class PatientMergeService : IPatientMergeService
    {
        private readonly ApplicationDbContext _db;

        public PatientMergeService(ApplicationDbContext db) => _db = db;

        // ─────────────────────────────────────────────────────────────
        // REQUEST MERGE
        // ─────────────────────────────────────────────────────────────
        public async Task<int> RequestMergeAsync(
            Guid companyId, Guid userId, PatientMergeRequest req, CancellationToken ct = default)
        {
            if (req.SourcePatientId == req.TargetPatientId)
                throw new InvalidOperationException("Source and target patients must differ.");

            var src = await _db.Patients
                .FirstOrDefaultAsync(p => p.Id == req.SourcePatientId
                                       && p.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Source patient not found.");

            var tgt = await _db.Patients
                .FirstOrDefaultAsync(p => p.Id == req.TargetPatientId
                                       && p.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Target patient not found.");

            if (src.Status == PatientStatus.Merged)
                throw new InvalidOperationException("Source patient is already merged.");

            if (tgt.Status == PatientStatus.Merged)
                throw new InvalidOperationException("Target patient is itself merged into another patient.");

            var log = new PatientMergeLog
            {
                SourcePatientId = src.Id,
                TargetPatientId = tgt.Id,
                Status = MergeStatus.Pending,
                Reason = req.Reason,
                RequestedByUserId = userId,
                RequestedAt = DateTime.UtcNow
            };

            _db.PatientMergeLogs.Add(log);
            await _db.SaveChangesAsync(ct);

            return log.Id;
        }

        // ─────────────────────────────────────────────────────────────
        // APPROVE / REJECT
        // ─────────────────────────────────────────────────────────────
        public async Task ApproveMergeAsync(
            Guid companyId, Guid userId, int mergeLogId,
            PatientMergeApprovalRequest req, CancellationToken ct = default)
        {
            var log = await LoadMergeLogInTenantAsync(companyId, mergeLogId, ct);

            if (log.Status != MergeStatus.Pending)
                throw new InvalidOperationException("Only pending merges can be approved/rejected.");

            log.Status = req.Approve ? MergeStatus.Approved : MergeStatus.Rejected;
            log.ApprovedByUserId = userId;
            log.ApprovedAt = DateTime.UtcNow;
            if (!string.IsNullOrWhiteSpace(req.Notes))
                log.Reason = (log.Reason ?? "") + $" | {req.Notes}";

            await _db.SaveChangesAsync(ct);
        }

        // ─────────────────────────────────────────────────────────────
        // EXECUTE MERGE
        // ─────────────────────────────────────────────────────────────
        public async Task ExecuteMergeAsync(
            Guid companyId, Guid userId, int mergeLogId, CancellationToken ct = default)
        {
            var log = await LoadMergeLogInTenantAsync(companyId, mergeLogId, ct);

            if (log.Status != MergeStatus.Approved)
                throw new InvalidOperationException("Merge must be approved first.");

            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            var src = await _db.Patients
                .Include(p => p.Contacts)
                .Include(p => p.Addresses)
                .Include(p => p.EmergencyContacts)
                .Include(p => p.Guardians)
                .Include(p => p.Allergies)
                .Include(p => p.ChronicConditions)
                .Include(p => p.Medications)
                .Include(p => p.Diagnoses)
                .Include(p => p.Documents)
                .Include(p => p.Consents)
                .Include(p => p.Identifiers)
                .FirstOrDefaultAsync(p => p.Id == log.SourcePatientId
                                       && p.CompanyId == companyId, ct)
                ?? throw new KeyNotFoundException("Source patient not found.");

            if (src.Status == PatientStatus.Merged)
                throw new InvalidOperationException("Source patient has already been merged.");

            var targetExists = await _db.Patients
                .AnyAsync(p => p.Id == log.TargetPatientId && p.CompanyId == companyId, ct);
            if (!targetExists)
                throw new KeyNotFoundException("Target patient not found.");

            log.SnapshotJson = JsonSerializer.Serialize(new
            {
                src.Id,
                src.Uhid,
                MovedAt = DateTime.UtcNow,
                Counts = new
                {
                    Contacts          = src.Contacts.Count,
                    Addresses         = src.Addresses.Count,
                    EmergencyContacts = src.EmergencyContacts.Count,
                    Guardians         = src.Guardians.Count,
                    Allergies         = src.Allergies.Count,
                    ChronicConditions = src.ChronicConditions.Count,
                    Medications       = src.Medications.Count,
                    Diagnoses         = src.Diagnoses.Count,
                    Documents         = src.Documents.Count,
                    Consents          = src.Consents.Count,
                    Identifiers       = src.Identifiers.Count
                }
            });

            foreach (var c   in src.Contacts)          c.PatientId   = log.TargetPatientId;
            foreach (var a   in src.Addresses)         a.PatientId   = log.TargetPatientId;
            foreach (var e   in src.EmergencyContacts) e.PatientId   = log.TargetPatientId;
            foreach (var g   in src.Guardians)         g.PatientId   = log.TargetPatientId;
            foreach (var al  in src.Allergies)         al.PatientId  = log.TargetPatientId;
            foreach (var cc  in src.ChronicConditions) cc.PatientId  = log.TargetPatientId;
            foreach (var m   in src.Medications)       m.PatientId   = log.TargetPatientId;
            foreach (var d   in src.Diagnoses)         d.PatientId   = log.TargetPatientId;
            foreach (var doc in src.Documents)         doc.PatientId = log.TargetPatientId;
            foreach (var con in src.Consents)          con.PatientId = log.TargetPatientId;
            foreach (var id  in src.Identifiers)       id.PatientId  = log.TargetPatientId;

            src.Status              = PatientStatus.Merged;
            src.MergedIntoPatientId = log.TargetPatientId;
            src.IsDeleted           = true;
            src.DeletedAt           = DateTime.UtcNow;
            src.UpdatedAt           = DateTime.UtcNow;
            src.UpdatedByUserId     = userId;

            log.Status            = MergeStatus.Completed;
            log.CompletedByUserId = userId;
            log.CompletedAt       = DateTime.UtcNow;

            _db.PatientAuditLogs.Add(new PatientAuditLog
            {
                PatientId  = log.TargetPatientId,
                Action     = AuditAction.Merged,
                EntityName = "PatientMerge",
                EntityId   = log.Id,
                UserId     = userId,
                Notes      = $"Merged patient {src.Uhid} (Id={src.Id}) into target {log.TargetPatientId}",
                CreatedAt  = DateTime.UtcNow
            });

            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
        }

        // ─────────────────────────────────────────────────────────────
        // HELPERS
        // ─────────────────────────────────────────────────────────────
        private async Task<PatientMergeLog> LoadMergeLogInTenantAsync(
            Guid companyId, int mergeLogId, CancellationToken ct)
        {
            var log = await _db.PatientMergeLogs
                .FirstOrDefaultAsync(m => m.Id == mergeLogId, ct)
                ?? throw new KeyNotFoundException("Merge request not found.");

            var sourceInTenant = await _db.Patients
                .AnyAsync(p => p.Id == log.SourcePatientId && p.CompanyId == companyId, ct);
            var targetInTenant = await _db.Patients
                .AnyAsync(p => p.Id == log.TargetPatientId && p.CompanyId == companyId, ct);

            if (!sourceInTenant || !targetInTenant)
                throw new KeyNotFoundException("Merge request not found.");

            return log;
        }
    }
}