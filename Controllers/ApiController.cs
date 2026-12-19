using Microsoft.AspNetCore.Mvc;
using SimplifAiWeb.Models;
using SimplifAiWeb.Services;

namespace SimplifAiWeb.Controllers;

[ApiController]
[Route("api")]
public sealed class ApiController : ControllerBase
{
    private readonly ISubmissionStore _store;
    private readonly ICareerStore _careerStore;

    public ApiController(ISubmissionStore store, ICareerStore careerStore)
    {
        _store = store;
        _careerStore = careerStore;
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

    [HttpPost("careers/apply")]
    [RequestSizeLimit(10 * 1024 * 1024)]
    public async Task<IActionResult> SubmitCareerApplication([FromBody] CareerApplyRequest request, CancellationToken ct)
    {
        if (request is null || request.Fields is null || !request.Consent)
        {
            return BadRequest(new { ok = false, message = "Invalid application payload." });
        }

        request.Fields.TryGetValue("name", out var name);
        request.Fields.TryGetValue("email", out var email);
        request.Fields.TryGetValue("position", out var position);

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(position))
        {
            return BadRequest(new { ok = false, message = "Name, email, and position are required." });
        }

        var saved = await _careerStore.SaveApplicationAsync(request, ct);
        return Ok(new { ok = true, id = saved.Id });
    }
}
