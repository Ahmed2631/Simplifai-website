using Microsoft.AspNetCore.Mvc;
using SimplifAiWeb.Models;
using SimplifAiWeb.Services;

namespace SimplifAiWeb.Controllers;

public sealed class HomeController : Controller
{
    private readonly ISiteContentService _contentService;
    private readonly ICareerStore _careerStore;
    private readonly IConfiguration _config;

    public HomeController(ISiteContentService contentService, ICareerStore careerStore, IConfiguration config)
    {
        _contentService = contentService;
        _careerStore = careerStore;
        _config = config;
    }

    private SiteContent LoadContent(string activeNav)
    {
        var lang = HttpContext.Items["Lang"]?.ToString() ?? "en";
        var content = _contentService.GetContent(lang);
        ViewData["SiteContent"] = content;
        ViewData["ActiveNav"] = activeNav;
        return content;
    }

    [HttpGet("/")]
    public IActionResult Index()
    {
        var content = LoadContent("home");
        ViewData["Title"] = content.HomeTitle;
        ViewData["MetaDescription"] = content.HomeMetaDesc;
        return View(content);
    }

    [HttpGet("/services")]
    public IActionResult Services()
    {
        var content = LoadContent("services");
        ViewData["Title"] = content.ServicesTitle;
        ViewData["MetaDescription"] = content.ServicesMetaDesc;
        return View(content);
    }

    [HttpGet("/solutions")]
    public IActionResult Solutions()
    {
        var content = LoadContent("solutions");
        ViewData["Title"] = content.SolutionsTitle;
        ViewData["MetaDescription"] = content.SolutionsMetaDesc;
        return View(content);
    }

    [HttpGet("/about")]
    public IActionResult About()
    {
        var content = LoadContent("about");
        ViewData["Title"] = content.AboutTitle;
        ViewData["MetaDescription"] = content.AboutMetaDesc;
        return View(content);
    }

    [HttpGet("/careers")]
    public async Task<IActionResult> Careers(string? job, CancellationToken ct)
    {
        var content = LoadContent("careers");
        var defaultTitle = content.IsRtl
            ? "الوظائف | SimplifAi IT Corporation"
            : "Careers | SimplifAi IT Corporation";
        var defaultDesc = content.IsRtl
            ? "انضم إلى فريق SimplifAi IT في مشاريع التحول الرقمي وأنظمة ERP والذكاء الاصطناعي في مصر."
            : "Join SimplifAi IT — enterprise ERP and AI-enabled digital transformation careers in Egypt.";

        var jobs = await _careerStore.GetJobsAsync(activeOnly: true, ct);
        var matchedJob = !string.IsNullOrWhiteSpace(job)
            ? jobs.FirstOrDefault(j => j.Id.Equals(job.Trim(), StringComparison.OrdinalIgnoreCase))
            : null;

        if (matchedJob is not null)
        {
            ViewData["Title"] = $"{matchedJob.Title} | Careers — SimplifAi IT Corporation";
            ViewData["MetaDescription"] = matchedJob.Summary;
            ViewData["OgTitle"] = $"{matchedJob.Title} — SimplifAi IT Corporation";
            ViewData["OgDescription"] = $"{matchedJob.Department} • {matchedJob.Location} • {matchedJob.EmploymentType}. {matchedJob.Summary}";
            ViewData["OgUrl"] = $"{Request.Scheme}://{Request.Host}/careers?job={Uri.EscapeDataString(matchedJob.Id)}";
            ViewData["SelectedJobId"] = matchedJob.Id;
        }
        else
        {
            ViewData["Title"] = defaultTitle;
            ViewData["MetaDescription"] = defaultDesc;
        }

        var webhookUrl = _config["Careers:DriveWebhookUrl"]
            ?? "https://script.google.com/macros/s/AKfycby9DLtJxl9gVipd7ssGoEgAQ0hUFDKzhhLZZLlFCpVsvmj6YfdbdxltqevR4l3xrFX7/exec";

        return View(new CareersPageViewModel
        {
            Site = content,
            Jobs = jobs,
            WebhookUrl = webhookUrl,
            FallbackEmail = content.Email,
            FallbackWhatsApp = content.PhoneDisplay
        });
    }

    [HttpGet("/Home/Error")]
    public IActionResult Error()
    {
        LoadContent("home");
        ViewData["Title"] = "SimplifAi IT Corporation";
        return Redirect("/");
    }
}
