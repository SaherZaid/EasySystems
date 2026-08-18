using EasySystems.Web.Components;
using EasySystems.Web.Services;
using Microsoft.AspNetCore.Localization;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddHttpClient();

builder.Services.AddScoped<AuthStateService>();

builder.Services.AddSingleton<TranslationService>();

builder.Services.AddLocalization();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler(
        "/Error",
        createScopeForErrors: true);

    app.UseHsts();
}

app.UseHttpsRedirection();

var supportedCultures = new[]
{
    new CultureInfo("en"),
    new CultureInfo("sv"),
    new CultureInfo("ar")
};

var localizationOptions =
    new RequestLocalizationOptions
    {
        DefaultRequestCulture =
            new RequestCulture("en"),

        SupportedCultures =
            supportedCultures,

        SupportedUICultures =
            supportedCultures
    };

// نخلي QueryString أول اختيار
localizationOptions.RequestCultureProviders.Clear();

localizationOptions.RequestCultureProviders.Add(
    new QueryStringRequestCultureProvider());

localizationOptions.RequestCultureProviders.Add(
    new CookieRequestCultureProvider());

app.UseRequestLocalization(
    localizationOptions);

app.UseAntiforgery();

app.MapStaticAssets();

app.MapGet(
    "/set-language",
    (
        HttpContext httpContext,
        string culture,
        string? returnUrl) =>
    {
        var allowedCultures =
            new[]
            {
                "en",
                "sv",
                "ar"
            };

        if (!allowedCultures.Contains(culture))
        {
            culture = "en";
        }

        httpContext.Response.Cookies.Append(
            CookieRequestCultureProvider
                .DefaultCookieName,

            CookieRequestCultureProvider
                .MakeCookieValue(
                    new RequestCulture(culture)),

            new CookieOptions
            {
                Expires =
                    DateTimeOffset.UtcNow.AddYears(1),

                IsEssential = true,

                SameSite =
                    SameSiteMode.Lax
            });

        var safeReturnUrl =
            !string.IsNullOrWhiteSpace(returnUrl) &&
            returnUrl.StartsWith("/")
                ? returnUrl
                : "/";

        var separator =
            safeReturnUrl.Contains('?')
                ? "&"
                : "?";

        var url =
            $"{safeReturnUrl}{separator}" +
            $"culture={culture}&ui-culture={culture}";

        return Results.LocalRedirect(url);
    });

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();