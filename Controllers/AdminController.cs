using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SimplifAiWeb.Models;
using SimplifAiWeb.Services;

namespace SimplifAiWeb.Controllers;

[Route("admin/admin")]
public sealed class AdminController : Controller
{
    private readonly ICareerStore _careerStore;
    private readonly IConfiguration _config;

    public AdminController(ICareerStore careerStore, IConfiguration config)
    {
        _careerStore = careerStore;
        _config = config;
    }

    [HttpGet("")]
    [AllowAnonymous]
    public IActionResult Index() => Redirect("/admin/admin/dashboard");

    [HttpGet("login")]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return Redirect("/admin/admin/dashboard");
        }

        return View(new AdminLoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(AdminLoginViewModel model)
    {
        var expectedUser = _config["AdminAuth:Username"] ?? "tarek.elguindy";
        var expectedPass = _config["AdminAuth:Password"] ?? "Password_1234";

        var userOk = FixedTimeEquals(model.Username?.Trim() ?? string.Empty, expectedUser);
        var passOk = FixedTimeEquals(model.Password ?? string.Empty, expectedPass);

        if (!userOk || !passOk)
        {
            model.Password = string.Empty;
            model.ErrorMessage = "Invalid username or password. Please try again.";
            return View(model);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, expectedUser),
            new(ClaimTypes.Role, "Admin")
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(12)
            });

        if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
        {
            return LocalRedirect(model.ReturnUrl);
        }

        return Redirect("/admin/admin/dashboard");
    }

    [HttpPost("logout")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Redirect("/admin/admin/login");
    }

    [HttpGet("dashboard")]
    [Authorize]
    public async Task<IActionResult> Dashboard(CancellationToken ct)
    {
        var jobs = await _careerStore.GetJobsAsync(activeOnly: false, ct);
        var apps = await _careerStore.GetApplicationsAsync(ct);

        ViewData["ActiveAdminNav"] = "jobs";
        ViewData["Title"] = "Jobs Dashboard | SimplifAi IT Admin";

        return View(new AdminDashboardViewModel
        {
            Username = User.Identity?.Name ?? "tarek.elguindy",
            Jobs = jobs,
            TotalJobs = jobs.Count,
            ActiveJobs = jobs.Count(j => j.IsActive),
            TotalApplications = apps.Count,
            NewApplications = apps.Count(a => a.Status.Equals("New", StringComparison.OrdinalIgnoreCase))
        });
    }

    [HttpGet("applications")]
    [Authorize]
    public async Task<IActionResult> Applications(string? status = null, CancellationToken ct = default)
    {
        var allApps = await _careerStore.GetApplicationsAsync(ct);
        var selected = string.IsNullOrWhiteSpace(status) ? "All" : status.Trim();

        var filtered = selected.Equals("All", StringComparison.OrdinalIgnoreCase)
            ? allApps
            : allApps.Where(a => a.Status.Equals(selected, StringComparison.OrdinalIgnoreCase)).ToList();

        ViewData["ActiveAdminNav"] = "applications";
        ViewData["Title"] = "Received Applications | SimplifAi IT Admin";

        return View(new AdminApplicationsViewModel
        {
            Username = User.Identity?.Name ?? "tarek.elguindy",
            Applications = filtered,
            TotalApplications = allApps.Count,
            NewApplications = allApps.Count(a => a.Status.Equals("New", StringComparison.OrdinalIgnoreCase)),
            ShortlistedCount = allApps.Count(a => a.Status.Equals("Shortlisted", StringComparison.OrdinalIgnoreCase)),
            DriveSyncedCount = allApps.Count(a => a.DriveSynced),
            SelectedStatus = selected
        });
    }

    [HttpGet("jobs/{id}")]
    [Authorize]
    public async Task<IActionResult> GetJob(string id, CancellationToken ct)
    {
        var job = await _careerStore.GetJobByIdAsync(id, ct);
        if (job is null) return NotFound(new { ok = false, message = "Job not found." });
        return Ok(new { ok = true, job });
    }

    [HttpPost("jobs/save")]
    [Authorize]
    public async Task<IActionResult> SaveJob([FromBody] JobUpsertRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { ok = false, message = "Please fill in all required job fields." });
        }

        var saved = await _careerStore.SaveJobAsync(request, ct);
        return Ok(new { ok = true, job = saved });
    }

    [HttpPost("jobs/{id}/toggle")]
    [Authorize]
    public async Task<IActionResult> ToggleJob(string id, CancellationToken ct)
    {
        var updated = await _careerStore.ToggleJobActiveAsync(id, ct);
        if (updated is null) return NotFound(new { ok = false, message = "Job not found." });
        return Ok(new { ok = true, job = updated });
    }

    [HttpPost("jobs/{id}/delete")]
    [Authorize]
    public async Task<IActionResult> DeleteJob(string id, CancellationToken ct)
    {
        var deleted = await _careerStore.DeleteJobAsync(id, ct);
        if (!deleted) return NotFound(new { ok = false, message = "Job not found." });
        return Ok(new { ok = true });
    }

    [HttpPost("applications/{id}/status")]
    [Authorize]
    public async Task<IActionResult> UpdateApplicationStatus(string id, [FromBody] ApplicationStatusUpdateRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { ok = false, message = "Invalid status." });
        }

        var updated = await _careerStore.UpdateApplicationStatusAsync(id, request.Status, ct);
        if (updated is null) return NotFound(new { ok = false, message = "Application not found or invalid status." });
        return Ok(new { ok = true, status = updated.Status });
    }

    [HttpGet("applications/{id}/cv")]
    [Authorize]
    public async Task<IActionResult> DownloadCv(string id, CancellationToken ct)
    {
        var app = await _careerStore.GetApplicationByIdAsync(id, ct);
        if (app is null) return NotFound();

        var path = _careerStore.GetCvFilePath(app);
        if (path is null) return NotFound("CV file not found on server.");

        var stream = System.IO.File.OpenRead(path);
        var downloadName = string.IsNullOrWhiteSpace(app.CvFileName) ? "applicant_cv.pdf" : app.CvFileName;
        var contentType = string.IsNullOrWhiteSpace(app.CvContentType) ? "application/octet-stream" : app.CvContentType;
        return File(stream, contentType, downloadName);
    }

    [HttpPost("applications/{id}/delete")]
    [Authorize]
    public async Task<IActionResult> DeleteApplication(string id, CancellationToken ct)
    {
        var deleted = await _careerStore.DeleteApplicationAsync(id, ct);
        if (!deleted) return NotFound(new { ok = false, message = "Application not found." });
        return Ok(new { ok = true });
    }

    private static bool FixedTimeEquals(string a, string b)
    {
        var ba = Encoding.UTF8.GetBytes(a);
        var bb = Encoding.UTF8.GetBytes(b);
        return ba.Length == bb.Length && CryptographicOperations.FixedTimeEquals(ba, bb);
    }
}
