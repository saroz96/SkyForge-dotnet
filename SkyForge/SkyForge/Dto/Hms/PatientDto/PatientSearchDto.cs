using SkyForge.Models.Hms.PatientModel;
using SkyForge.Models.Hms.SharedEnums;


namespace SkyForge.DTOs.Hms.PatientDto
{
    public class PatientSearchRequest
    {
        public string? Query { get; set; }              // free-text (name/UHID/phone)
        public string? Uhid { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public DateTime? DobFrom { get; set; }
        public DateTime? DobTo { get; set; }
        public Gender? Gender { get; set; }
        public PatientStatus? Status { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    public class PatientSearchResult
    {
        public List<PatientListItemDto> Items { get; set; } = new();
        public int Total { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }

    public class DuplicateCheckRequest
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public DateTime? DateOfBirth { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? NationalId { get; set; }
    }

    public class DuplicateCandidateDto
    {
        public int Id { get; set; }
        public string Uhid { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public DateTime? DateOfBirth { get; set; }
        public string? PrimaryPhone { get; set; }
        public int MatchScore { get; set; }              // 0–100
        public List<string> MatchReasons { get; set; } = new();
    }
}