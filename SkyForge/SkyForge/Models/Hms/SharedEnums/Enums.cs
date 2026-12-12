using System.Text.Json.Serialization;

namespace SkyForge.Models.Hms.SharedEnums
{
    //shared enums for patient and doctor modules

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum Gender { Unknown = 0, Male = 1, Female = 2, Other = 3 }

    // for patient module

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum MaritalStatus { Unknown = 0, Single = 1, Married = 2, Divorced = 3, Widowed = 4 }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum BloodGroup { Unknown = 0, APositive, ANegative, BPositive, BNegative, OPositive, ONegative, ABPositive, ABNegative }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum PatientStatus { Active = 0, Inactive = 1, Deceased = 2, Merged = 3 }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ContactType { Mobile = 1, Home = 2, Work = 3, Guardian = 4, Emergency = 5, Other = 6 }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum AddressType { Permanent = 1, Temporary = 2, Correspondence = 3, Other = 4 }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum RelationshipType { Self = 1, Spouse, Father, Mother, Son, Daughter, Brother, Sister, Guardian, Friend, Other }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum AllergySeverity { Mild = 1, Moderate = 2, Severe = 3, LifeThreatening = 4 }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum AllergyType { Drug = 1, Food = 2, Environmental = 3, Other = 4 }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ConsentType { GeneralTreatment = 1, DataSharing, Research, Photography, InsuranceDisclosure, Other }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ConsentStatus { Granted = 1, Withdrawn, Expired }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum DocumentType { IdProof = 1, InsuranceCard, ReferralLetter, LabReport, ImagingReport, Prescription, ConsentForm, DischargeSummary, Other }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum PatientIdentifierType { Uhid = 1, NationalId, Passport, InsurancePolicy, DrivingLicense, VoterId, Other }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum MergeStatus { Pending = 1, Approved, Rejected, Completed }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum AuditAction { Created = 1, Updated, Viewed, Deleted, Merged, ConsentGranted, ConsentWithdrawn, DocumentUploaded, SensitiveRecordAccessed }


    //for doctor module
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum DoctorType { FullTime = 1, PartTime, Visiting, Consultant, Resident }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum CommissionType { Percentage = 1, FixedPerVisit, FixedMonthly, PerService }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ScheduleStatus { Active = 1, Inactive }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum LeaveStatus { Pending = 1, Approved, Rejected, Cancelled }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum LeaveType { Casual = 1, Sick, Vacation, Conference, Emergency, Other }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum PayoutStatus { Draft = 1, Approved, Paid, Cancelled }

    //for appointments module
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum AppointmentType { Scheduled = 1, WalkIn, FollowUp, Emergency, Teleconsult }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum AppointmentStatus
    {
        Booked = 1,
        Confirmed,
        CheckedIn,
        InConsultation,
        Completed,
        Cancelled,
        NoShow,
        Rescheduled
    }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum QueueStatus
    {
        Waiting = 1,
        Called,
        InConsultation,
        Completed,
        Skipped,
        Cancelled
    }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum PriorityLevel { Normal = 1, Senior = 2, Urgent = 3, Emergency = 4 }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum EncounterType { OPD = 1, IPD = 2, Emergency = 3, Teleconsult = 4 }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum EncounterStatus { Draft = 1, Finalized = 2, Amended = 3 }
}