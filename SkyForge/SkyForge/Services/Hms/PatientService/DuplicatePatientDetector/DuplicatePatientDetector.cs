using Microsoft.EntityFrameworkCore;
using SkyForge.Data;
using SkyForge.DTOs.Hms.PatientDto;
using SkyForge.Services.Hms;
using SkyForge.Models.Hms.SharedEnums;

namespace SkyForge.Services.Hms
{
    public class DuplicatePatientDetector : IDuplicatePatientDetector
    {
        private readonly ApplicationDbContext _db;
        public DuplicatePatientDetector(ApplicationDbContext db) => _db = db;

        public async Task<List<DuplicateCandidateDto>> FindDuplicatesAsync(
            Guid companyId, DuplicateCheckRequest r, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(r.FirstName) || string.IsNullOrWhiteSpace(r.LastName))
                return new List<DuplicateCandidateDto>();

            var fn = r.FirstName.Trim().ToLower();
            var ln = r.LastName.Trim().ToLower();

            // Pull a wide candidate set then score in memory (small set per company)
            var candidates = await _db.Patients
                // .Where(p => p.CompanyId == companyId && p.Status != Models.Hms.PatientModel.PatientStatus.Merged)
.Where(p => p.CompanyId == companyId && p.Status != PatientStatus.Merged)
                .Where(p =>
                    p.FirstName.ToLower() == fn ||
                    p.LastName.ToLower() == ln ||
                    (r.Phone != null && p.PrimaryPhone == r.Phone) ||
                    (r.Email != null && p.PrimaryEmail == r.Email) ||
                    (r.DateOfBirth != null && p.DateOfBirth == r.DateOfBirth))
                .Take(200)
                .ToListAsync(ct);

            var results = new List<DuplicateCandidateDto>();
            foreach (var c in candidates)
            {
                int score = 0;
                var reasons = new List<string>();

                if (c.FirstName.ToLower() == fn) { score += 30; reasons.Add("First name matches"); }
                if (c.LastName.ToLower() == ln)  { score += 30; reasons.Add("Last name matches"); }
                if (r.DateOfBirth != null && c.DateOfBirth == r.DateOfBirth) { score += 25; reasons.Add("DOB matches"); }
                if (!string.IsNullOrEmpty(r.Phone) && c.PrimaryPhone == r.Phone) { score += 30; reasons.Add("Phone matches"); }
                if (!string.IsNullOrEmpty(r.Email) && c.PrimaryEmail == r.Email) { score += 20; reasons.Add("Email matches"); }

                if (score >= 50)
                {
                    results.Add(new DuplicateCandidateDto
                    {
                        Id = c.Id,
                        Uhid = c.Uhid,
                        FullName = $"{c.FirstName} {c.LastName}".Trim(),
                        DateOfBirth = c.DateOfBirth,
                        PrimaryPhone = c.PrimaryPhone,
                        MatchScore = Math.Min(score, 100),
                        MatchReasons = reasons
                    });
                }
            }
            return results.OrderByDescending(x => x.MatchScore).ToList();
        }
    }
}