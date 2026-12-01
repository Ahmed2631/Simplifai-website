using Microsoft.AspNetCore.Mvc;
using SimplifAiWeb.Models;
using SimplifAiWeb.Services;

namespace SimplifAiWeb.Controllers;

[ApiController]
[Route("api")]
public sealed class ApiController : ControllerBase
{
    private readonly ISubmissionStore _store;

    public ApiController(ISubmissionStore store)
    {
        _store = store;
    }

    [HttpPost("contact")]
    public async Task<IActionResult> SubmitContact([FromBody] ContactSubmissionRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { ok = false, message = "Invalid contact form data." });
        }

        var record = new StoredContactSubmission
        {
            Name = request.Name.Trim(),
            Email = request.Email.Trim(),
            Company = request.Company?.Trim() ?? string.Empty,
            Topic = request.Topic?.Trim() ?? string.Empty,
            Message = request.Message.Trim(),
            Source = request.Source?.Trim() ?? "website"
        };

        await _store.SaveContactAsync(record, ct);
        return Ok(new { ok = true, id = record.Id });
    }

    [HttpPost("newsletter")]
    public async Task<IActionResult> SubscribeNewsletter([FromBody] NewsletterSubscriptionRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { ok = false, message = "Please provide a valid email address." });
        }

        var record = new StoredNewsletterSubscriber
        {
            Email = request.Email.Trim().ToLowerInvariant()
        };

        await _store.SaveNewsletterAsync(record, ct);
        return Ok(new { ok = true, id = record.Id });
    }
}
