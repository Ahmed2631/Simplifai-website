using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SimplifAiWeb.Models;

public sealed class JobSection
{
    public string Title { get; set; } = string.Empty;
    public List<string> Items { get; set; } = new();
}

public sealed class JobQuestion
{
    public string Name { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string Type { get; set; } = "text"; // text | textarea | select | checkbox
    public bool Required { get; set; }
    public string? Placeholder { get; set; }
    public List<string> Options { get; set; } = new();
}

public sealed class JobOffer
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Title { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Location { get; set; } = "Cairo, Egypt";
    public string EmploymentType { get; set; } = "Full-time / Part-time / Project-based";
    public string Summary { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public int DisplayOrder { get; set; } = 1;
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public List<JobSection> Sections { get; set; } = new();
    public List<JobQuestion> Questions { get; set; } = new();
}

public sealed class JobUpsertRequest
{
    public string? Id { get; set; }

    [Required]
    [StringLength(180)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(120)]
    public string Department { get; set; } = string.Empty;

    [Required]
    [StringLength(120)]
    public string Location { get; set; } = "Cairo, Egypt";

    [Required]
    [StringLength(140)]
    public string EmploymentType { get; set; } = "Full-time / Part-time / Project-based";

    [Required]
    [StringLength(1000)]
    public string Summary { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
    public int DisplayOrder { get; set; } = 1;
    public List<JobSection> Sections { get; set; } = new();
    public List<JobQuestion> Questions { get; set; } = new();
}

public sealed class JobApplicationAnswer
{
    [JsonPropertyName("field")]
    public string Field { get; set; } = string.Empty;

    [JsonPropertyName("question")]
    public string Question { get; set; } = string.Empty;

    [JsonPropertyName("answer")]
    public string Answer { get; set; } = string.Empty;
}

public sealed class JobApplicationCvPayload
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; set; } = "application/octet-stream";

    [JsonPropertyName("base64")]
    public string Base64 { get; set; } = string.Empty;
}

public sealed class CareerApplyRequest
{
    [JsonPropertyName("fields")]
    public Dictionary<string, string> Fields { get; set; } = new();

    [JsonPropertyName("answers")]
    public List<JobApplicationAnswer> Answers { get; set; } = new();

    [JsonPropertyName("summary")]
    public string Summary { get; set; } = string.Empty;

    [JsonPropertyName("consent")]
    public bool Consent { get; set; }

    [JsonPropertyName("submitted_at")]
    public string? SubmittedAt { get; set; }

    [JsonPropertyName("source_page")]
    public string? SourcePage { get; set; }

    [JsonPropertyName("drive_synced")]
    public bool DriveSynced { get; set; }

    [JsonPropertyName("cv")]
    public JobApplicationCvPayload? Cv { get; set; }
}

public sealed class JobApplication
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public DateTimeOffset SubmittedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string EmploymentTypes { get; set; } = string.Empty;
    public string WorkModes { get; set; } = string.Empty;
    public string ExpectedSalary { get; set; } = string.Empty;
    public string StartDate { get; set; } = string.Empty;
    public string ExperienceYears { get; set; } = string.Empty;
    public string CurrentRole { get; set; } = string.Empty;
    public string Projects { get; set; } = string.Empty;
    public string Links { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public List<JobApplicationAnswer> Answers { get; set; } = new();
    public string CvFileName { get; set; } = string.Empty;
    public string CvStoredFileName { get; set; } = string.Empty;
    public string CvContentType { get; set; } = "application/octet-stream";
    public long CvSizeBytes { get; set; }
    public bool DriveSynced { get; set; }
    public string Status { get; set; } = "New"; // New | In Review | Shortlisted | Rejected
}

public sealed class ApplicationStatusUpdateRequest
{
    [Required]
    public string Status { get; set; } = "New";
}

public sealed class CareersPageViewModel
{
    public SiteContent Site { get; init; } = new();
    public List<JobOffer> Jobs { get; init; } = new();
    public string WebhookUrl { get; init; } = string.Empty;
    public string FallbackEmail { get; init; } = "info@simplifaiit.com";
    public string FallbackWhatsApp { get; init; } = "+20 104 110 6646";
}

public sealed class AdminLoginViewModel
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
    public string? ErrorMessage { get; set; }
}

public sealed class AdminDashboardViewModel
{
    public string Username { get; init; } = string.Empty;
    public List<JobOffer> Jobs { get; init; } = new();
    public int TotalJobs { get; init; }
    public int ActiveJobs { get; init; }
    public int TotalApplications { get; init; }
    public int NewApplications { get; init; }
}

public sealed class AdminApplicationsViewModel
{
    public string Username { get; init; } = string.Empty;
    public List<JobApplication> Applications { get; init; } = new();
    public int TotalApplications { get; init; }
    public int NewApplications { get; init; }
    public int ShortlistedCount { get; init; }
    public int DriveSyncedCount { get; init; }
    public string SelectedStatus { get; init; } = "All";
}
