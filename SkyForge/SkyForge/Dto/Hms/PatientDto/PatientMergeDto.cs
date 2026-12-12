using SkyForge.Models.Hms.SharedEnums;

namespace SkyForge.DTOs.Hms.PatientDto
{
    public class PatientMergeRequest
    {
        public int SourcePatientId { get; set; }
        public int TargetPatientId { get; set; }
        public string? Reason { get; set; }
    }

    public class PatientMergeApprovalRequest
    {
        public bool Approve { get; set; }
        public string? Notes { get; set; }
    }
}