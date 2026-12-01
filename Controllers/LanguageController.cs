using Microsoft.AspNetCore.Mvc;

namespace SimplifAiWeb.Controllers;

public sealed class LanguageController : Controller
{
    [HttpGet("/language/set")]
    public IActionResult Set(string? lang, string? returnUrl)
    {
        var normalized = string.Equals(lang, "ar", StringComparison.OrdinalIgnoreCase) ? "ar" : "en";

        Response.Cookies.Append("sf_lang", normalized, new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddYears(1),
            IsEssential = true,
            HttpOnly = false,
            SameSite = SameSiteMode.Lax,
            Path = "/"
        });

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return Redirect("/");
    }
}
