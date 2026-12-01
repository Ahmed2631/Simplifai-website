using Microsoft.AspNetCore.Mvc;
using SimplifAiWeb.Models;
using SimplifAiWeb.Services;

namespace SimplifAiWeb.Controllers;

public sealed class HomeController : Controller
{
    private readonly ISiteContentService _contentService;
    private readonly IWebHostEnvironment _env;

    public HomeController(ISiteContentService contentService, IWebHostEnvironment env)
    {
        _contentService = contentService;
        _env = env;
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
    public IActionResult Careers()
    {
        LoadContent("careers");
        ViewData["Title"] = "Careers | SimplifAi IT";
        ViewData["MetaDescription"] = "Join SimplifAi IT — enterprise ERP and AI-enabled digital transformation careers in Egypt.";
        ViewData["IsCareersPage"] = true;

        var careersHtmlPath = Path.Combine(_env.WebRootPath, "careers", "careers-section.html");
        var html = System.IO.File.Exists(careersHtmlPath)
            ? System.IO.File.ReadAllText(careersHtmlPath)
            : "<section class=\"sf-careers\"><div class=\"sf-wrap\"><h2>Careers</h2></div></section>";

        return View(new CareersPageViewModel { CareersSectionHtml = html });
    }

    [HttpGet("/Home/Error")]
    public IActionResult Error()
    {
        LoadContent("home");
        ViewData["Title"] = "SimplifAi IT Corporation";
        return Redirect("/");
    }
}
