using System.ComponentModel.DataAnnotations;
using SkyForge.Models.Hms.SharedEnums;

namespace SkyForge.Models.Hms.PatientModel
{
    public class PatientMergeLog
    {
        public int Id { get; set; }
        public int SourcePatientId { get; set; }
        public Patient SourcePatient { get; set; } = null!;
        public int TargetPatientId { get; set; }
        public Patient TargetPatient { get; set; } = null!;

        public MergeStatus Status { get; set; } = MergeStatus.Pending;
        [MaxLength(2000)] public string? Reason { get; set; }

        public Guid RequestedByUserId { get; set; }
        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
        public Guid? ApprovedByUserId { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public Guid? CompletedByUserId { get; set; }
        public DateTime? CompletedAt { get; set; }

        public string? SnapshotJson { get; set; }   // JSON snapshot for rollback
    }
}