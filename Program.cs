using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.HttpOverrides;
using SimplifAiWeb.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<ISiteContentService, SiteContentService>();
builder.Services.AddSingleton<ISubmissionStore, JsonSubmissionStore>();
builder.Services.AddSingleton<ICareerStore, JsonCareerStore>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "sf_admin_auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.IsEssential = true;
        options.LoginPath = "/admin/admin/login";
        options.AccessDeniedPath = "/admin/admin/login";
        options.ExpireTimeSpan = TimeSpan.FromHours(12);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// Language resolution middleware: defaults to English ("en"), supports Arabic ("ar") via cookie or ?lang= query
app.Use(async (context, next) =>
{
    var queryLang = context.Request.Query["lang"].ToString().ToLowerInvariant();
    string lang;

    if (queryLang == "ar" || queryLang == "en")
    {
        lang = queryLang;
        context.Response.Cookies.Append("sf_lang", lang, new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddYears(1),
            IsEssential = true,
            HttpOnly = false,
            SameSite = SameSiteMode.Lax,
            Path = "/"
        });
    }
    else
    {
        var cookieLang = context.Request.Cookies["sf_lang"]?.ToLowerInvariant();
        lang = cookieLang == "ar" ? "ar" : "en";
    }

    context.Items["Lang"] = lang;
    await next();
});

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
