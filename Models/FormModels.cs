using System.ComponentModel.DataAnnotations;

namespace SimplifAiWeb.Models;

public sealed class ContactSubmissionRequest
{
    [Required]
    [StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(160)]
    public string Email { get; set; } = string.Empty;

    [StringLength(160)]
    public string? Company { get; set; }

    [StringLength(160)]
    public string? Topic { get; set; }

    [Required]
    [StringLength(4000)]
    public string Message { get; set; } = string.Empty;

    [StringLength(60)]
    public string? Source { get; set; }
}

public sealed class NewsletterSubscriptionRequest
{
    [Required]
    [EmailAddress]
    [StringLength(160)]
    public string Email { get; set; } = string.Empty;
}

public sealed class StoredContactSubmission
{
    public string Id { get; init; } = Guid.NewGuid().ToString("N");
    public DateTimeOffset SubmittedAtUtc { get; init; } = DateTimeOffset.UtcNow;
    public string Name { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Company { get; init; } = string.Empty;
    public string Topic { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public string Source { get; init; } = string.Empty;
}

public sealed class StoredNewsletterSubscriber
{
    public string Id { get; init; } = Guid.NewGuid().ToString("N");
    public DateTimeOffset SubscribedAtUtc { get; init; } = DateTimeOffset.UtcNow;
    public string Email { get; init; } = string.Empty;
}

public sealed class CareersPageViewModel
{
    public string CareersSectionHtml { get; init; } = string.Empty;
}
