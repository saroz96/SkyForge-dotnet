using SkyForge.Models.Hms.PatientModel;
using SkyForge.Models.Hms.SharedEnums;

namespace SkyForge.DTOs.Hms.PatientDto
{
    public class PatientConsentCreateRequest
    {
        public ConsentType ConsentType { get; set; }
        public string? ConsentVersion { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public string? WitnessName { get; set; }
        public bool SignedByPatient { get; set; }
        public bool SignedByGuardian { get; set; }
        public string? Notes { get; set; }
    }

    public class PatientConsentWithdrawRequest
    {
        public string? Reason { get; set; }
    }
}