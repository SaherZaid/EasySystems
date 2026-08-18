using EasySystems.Domain.Entities;
using EasySystems.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EasySystems.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PricingController : ControllerBase
{
    private readonly AppDbContext _dbContext;

    public PricingController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }


    // =========================================================
    // PUBLIC
    // Returns the package in the requested language:
    //
    // /api/Pricing?lang=en
    // /api/Pricing?lang=sv
    // /api/Pricing?lang=ar
    // =========================================================

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> GetPackages(
        [FromQuery] string lang = "en")
    {
        lang = NormalizeLanguage(lang);

        var packages = await _dbContext.PricingPackages
            .Where(x => x.IsVisible)
            .OrderBy(x => x.SortOrder)
            .Select(x => new
            {
                x.Id,

                // The frontend still receives "Name",
                // but its value changes depending on language.
                Name =
                    lang == "ar"
                        ? (!string.IsNullOrWhiteSpace(x.NameAr)
                            ? x.NameAr
                            : x.Name)
                        : lang == "sv"
                            ? (!string.IsNullOrWhiteSpace(x.NameSv)
                                ? x.NameSv
                                : x.Name)
                            : x.Name,

                Description =
                    lang == "ar"
                        ? (!string.IsNullOrWhiteSpace(x.DescriptionAr)
                            ? x.DescriptionAr
                            : x.Description)
                        : lang == "sv"
                            ? (!string.IsNullOrWhiteSpace(x.DescriptionSv)
                                ? x.DescriptionSv
                                : x.Description)
                            : x.Description,

                x.Price,
                x.OriginalPrice,
                x.Currency,

                x.IsFeatured,

                x.ShowOriginalPrice,
                x.ShowDiscount,

                BadgeText =
                    lang == "ar"
                        ? (!string.IsNullOrWhiteSpace(x.BadgeTextAr)
                            ? x.BadgeTextAr
                            : x.BadgeText)
                        : lang == "sv"
                            ? (!string.IsNullOrWhiteSpace(x.BadgeTextSv)
                                ? x.BadgeTextSv
                                : x.BadgeText)
                            : x.BadgeText,

                x.ShowBadge,

                ButtonText =
                    lang == "ar"
                        ? (!string.IsNullOrWhiteSpace(x.ButtonTextAr)
                            ? x.ButtonTextAr
                            : x.ButtonText)
                        : lang == "sv"
                            ? (!string.IsNullOrWhiteSpace(x.ButtonTextSv)
                                ? x.ButtonTextSv
                                : x.ButtonText)
                            : x.ButtonText,

                x.SortOrder,

                Features = x.Features
                    .Where(f => f.IsVisible)
                    .OrderBy(f => f.SortOrder)
                    .Select(f => new
                    {
                        f.Id,

                        Text =
                            lang == "ar"
                                ? (!string.IsNullOrWhiteSpace(f.TextAr)
                                    ? f.TextAr
                                    : f.Text)
                                : lang == "sv"
                                    ? (!string.IsNullOrWhiteSpace(f.TextSv)
                                        ? f.TextSv
                                        : f.Text)
                                    : f.Text,

                        f.IsVisible,
                        f.SortOrder,

                        CompareLabel =
                            lang == "ar"
                                ? (!string.IsNullOrWhiteSpace(f.CompareLabelAr)
                                    ? f.CompareLabelAr
                                    : f.CompareLabel)
                                : lang == "sv"
                                    ? (!string.IsNullOrWhiteSpace(f.CompareLabelSv)
                                        ? f.CompareLabelSv
                                        : f.CompareLabel)
                                    : f.CompareLabel,

                        CompareValue =
                            lang == "ar"
                                ? (!string.IsNullOrWhiteSpace(f.CompareValueAr)
                                    ? f.CompareValueAr
                                    : f.CompareValue)
                                : lang == "sv"
                                    ? (!string.IsNullOrWhiteSpace(f.CompareValueSv)
                                        ? f.CompareValueSv
                                        : f.CompareValue)
                                    : f.CompareValue,

                        f.ShowInComparison
                    })
                    .ToList()
            })
            .ToListAsync();

        return Ok(packages);
    }


    // =========================================================
    // ADMIN
    // Returns ALL language fields.
    // =========================================================

    [Authorize(Roles = "Admin,SuperAdmin")]
    [HttpGet("admin")]
    public async Task<IActionResult> GetAdminPackages()
    {
        var packages = await _dbContext.PricingPackages
            .OrderBy(x => x.SortOrder)
            .Select(x => new
            {
                x.Id,

                // English
                x.Name,
                x.Description,

                // Swedish
                x.NameSv,
                x.DescriptionSv,

                // Arabic
                x.NameAr,
                x.DescriptionAr,

                x.Price,
                x.OriginalPrice,
                x.Currency,

                x.IsVisible,
                x.IsFeatured,

                x.ShowOriginalPrice,
                x.ShowDiscount,

                // Badge
                x.BadgeText,
                x.BadgeTextSv,
                x.BadgeTextAr,

                x.ShowBadge,

                // Button
                x.ButtonText,
                x.ButtonTextSv,
                x.ButtonTextAr,

                x.SortOrder,

                Features = x.Features
                    .OrderBy(f => f.SortOrder)
                    .Select(f => new
                    {
                        f.Id,

                        // Feature text
                        f.Text,
                        f.TextSv,
                        f.TextAr,

                        f.IsVisible,
                        f.SortOrder,

                        // Comparison English
                        f.CompareLabel,
                        f.CompareValue,

                        // Comparison Swedish
                        f.CompareLabelSv,
                        f.CompareValueSv,

                        // Comparison Arabic
                        f.CompareLabelAr,
                        f.CompareValueAr,

                        f.ShowInComparison
                    })
                    .ToList()
            })
            .ToListAsync();

        return Ok(packages);
    }


    // =========================================================
    // UPDATE PACKAGE
    // =========================================================

    [Authorize(Roles = "Admin,SuperAdmin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdatePackage(
        int id,
        UpdatePricingPackageRequest request)
    {
        var package = await _dbContext.PricingPackages
            .FirstOrDefaultAsync(x => x.Id == id);

        if (package is null)
            return NotFound("Package not found.");


        // English
        package.Name = request.Name;
        package.Description = request.Description;


        // Swedish
        package.NameSv = request.NameSv;
        package.DescriptionSv = request.DescriptionSv;


        // Arabic
        package.NameAr = request.NameAr;
        package.DescriptionAr = request.DescriptionAr;


        // Price
        package.Price = request.Price;
        package.OriginalPrice = request.OriginalPrice;

        package.Currency = request.Currency;


        // Visibility
        package.IsVisible = request.IsVisible;
        package.IsFeatured = request.IsFeatured;


        // Offer
        package.ShowOriginalPrice =
            request.ShowOriginalPrice;

        package.ShowDiscount =
            request.ShowDiscount;


        // Badge - English
        package.BadgeText =
            request.BadgeText;

        // Badge - Swedish
        package.BadgeTextSv =
            request.BadgeTextSv;

        // Badge - Arabic
        package.BadgeTextAr =
            request.BadgeTextAr;

        package.ShowBadge =
            request.ShowBadge;


        // Button - English
        package.ButtonText =
            request.ButtonText;

        // Button - Swedish
        package.ButtonTextSv =
            request.ButtonTextSv;

        // Button - Arabic
        package.ButtonTextAr =
            request.ButtonTextAr;


        package.SortOrder =
            request.SortOrder;


        await _dbContext.SaveChangesAsync();


        return Ok(new
        {
            message =
                "Package updated successfully."
        });
    }


    // =========================================================
    // CREATE PACKAGE
    // =========================================================

    [Authorize(Roles = "Admin,SuperAdmin")]
    [HttpPost]
    public async Task<IActionResult> CreatePackage(
        CreatePricingPackageRequest request)
    {
        var package = new PricingPackage
        {
            // English
            Name = request.Name,
            Description = request.Description,

            // Swedish
            NameSv = request.NameSv,
            DescriptionSv = request.DescriptionSv,

            // Arabic
            NameAr = request.NameAr,
            DescriptionAr = request.DescriptionAr,


            Price = request.Price,
            OriginalPrice = request.OriginalPrice,

            Currency = request.Currency,


            IsVisible = request.IsVisible,
            IsFeatured = request.IsFeatured,


            ShowOriginalPrice =
                request.ShowOriginalPrice,

            ShowDiscount =
                request.ShowDiscount,


            // Badge
            BadgeText = request.BadgeText,
            BadgeTextSv = request.BadgeTextSv,
            BadgeTextAr = request.BadgeTextAr,

            ShowBadge = request.ShowBadge,


            // Button
            ButtonText = request.ButtonText,
            ButtonTextSv = request.ButtonTextSv,
            ButtonTextAr = request.ButtonTextAr,


            SortOrder = request.SortOrder
        };


        _dbContext.PricingPackages.Add(package);

        await _dbContext.SaveChangesAsync();


        return Ok(new
        {
            message =
                "Package created successfully.",

            package.Id
        });
    }


    // =========================================================
    // DELETE PACKAGE
    // =========================================================

    [Authorize(Roles = "SuperAdmin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeletePackage(
        int id)
    {
        var package = await _dbContext.PricingPackages
            .Include(x => x.Features)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (package is null)
            return NotFound("Package not found.");


        _dbContext.PricingPackages.Remove(package);

        await _dbContext.SaveChangesAsync();


        return Ok(new
        {
            message =
                "Package deleted successfully."
        });
    }


    // =========================================================
    // ADD FEATURE
    // =========================================================

    [Authorize(Roles = "Admin,SuperAdmin")]
    [HttpPost("{packageId:int}/features")]
    public async Task<IActionResult> AddFeature(
        int packageId,
        CreatePricingFeatureRequest request)
    {
        var packageExists =
            await _dbContext.PricingPackages
                .AnyAsync(x => x.Id == packageId);

        if (!packageExists)
            return NotFound("Package not found.");


        var feature =
            new PricingPackageFeature
            {
                PricingPackageId =
                    packageId,


                // Feature text
                Text = request.Text,
                TextSv = request.TextSv,
                TextAr = request.TextAr,


                IsVisible =
                    request.IsVisible,

                SortOrder =
                    request.SortOrder,


                // Comparison English
                CompareLabel =
                    request.CompareLabel,

                CompareValue =
                    request.CompareValue,


                // Comparison Swedish
                CompareLabelSv =
                    request.CompareLabelSv,

                CompareValueSv =
                    request.CompareValueSv,


                // Comparison Arabic
                CompareLabelAr =
                    request.CompareLabelAr,

                CompareValueAr =
                    request.CompareValueAr,


                ShowInComparison =
                    request.ShowInComparison
            };


        _dbContext.PricingPackageFeatures
            .Add(feature);


        await _dbContext.SaveChangesAsync();


        return Ok(new
        {
            message =
                "Feature added successfully.",

            feature.Id
        });
    }


    // =========================================================
    // UPDATE FEATURE
    // =========================================================

    [Authorize(Roles = "Admin,SuperAdmin")]
    [HttpPut("features/{featureId:int}")]
    public async Task<IActionResult> UpdateFeature(
        int featureId,
        UpdatePricingFeatureRequest request)
    {
        var feature =
            await _dbContext.PricingPackageFeatures
                .FirstOrDefaultAsync(
                    x => x.Id == featureId);

        if (feature is null)
            return NotFound("Feature not found.");


        // Text
        feature.Text =
            request.Text;

        feature.TextSv =
            request.TextSv;

        feature.TextAr =
            request.TextAr;


        feature.IsVisible =
            request.IsVisible;

        feature.SortOrder =
            request.SortOrder;


        // Comparison English
        feature.CompareLabel =
            request.CompareLabel;

        feature.CompareValue =
            request.CompareValue;


        // Comparison Swedish
        feature.CompareLabelSv =
            request.CompareLabelSv;

        feature.CompareValueSv =
            request.CompareValueSv;


        // Comparison Arabic
        feature.CompareLabelAr =
            request.CompareLabelAr;

        feature.CompareValueAr =
            request.CompareValueAr;


        feature.ShowInComparison =
            request.ShowInComparison;


        await _dbContext.SaveChangesAsync();


        return Ok(new
        {
            message =
                "Feature updated successfully."
        });
    }


    // =========================================================
    // DELETE FEATURE
    // =========================================================

    [Authorize(Roles = "Admin,SuperAdmin")]
    [HttpDelete("features/{featureId:int}")]
    public async Task<IActionResult> DeleteFeature(
        int featureId)
    {
        var feature =
            await _dbContext.PricingPackageFeatures
                .FirstOrDefaultAsync(
                    x => x.Id == featureId);

        if (feature is null)
            return NotFound("Feature not found.");


        _dbContext.PricingPackageFeatures
            .Remove(feature);


        await _dbContext.SaveChangesAsync();


        return Ok(new
        {
            message =
                "Feature deleted successfully."
        });
    }


    // =========================================================
    // LANGUAGE
    // =========================================================

    private static string NormalizeLanguage(
        string? language)
    {
        if (string.IsNullOrWhiteSpace(language))
            return "en";

        language =
            language
                .Trim()
                .ToLowerInvariant();

        return language switch
        {
            "sv" => "sv",
            "ar" => "ar",
            _ => "en"
        };
    }


    // =========================================================
    // PACKAGE DTOs
    // =========================================================

    public class UpdatePricingPackageRequest
    {
        // English
        public string Name { get; set; } = "";

        public string Description { get; set; } = "";


        // Swedish
        public string NameSv { get; set; } = "";

        public string DescriptionSv { get; set; } = "";


        // Arabic
        public string NameAr { get; set; } = "";

        public string DescriptionAr { get; set; } = "";


        public decimal Price { get; set; }

        public decimal? OriginalPrice { get; set; }

        public string Currency { get; set; } = "kr";


        public bool IsVisible { get; set; }

        public bool IsFeatured { get; set; }


        public bool ShowOriginalPrice { get; set; }

        public bool ShowDiscount { get; set; }


        // Badge
        public string BadgeText { get; set; } = "";

        public string BadgeTextSv { get; set; } = "";

        public string BadgeTextAr { get; set; } = "";

        public bool ShowBadge { get; set; }


        // Button
        public string ButtonText { get; set; } = "";

        public string ButtonTextSv { get; set; } = "";

        public string ButtonTextAr { get; set; } = "";


        public int SortOrder { get; set; }
    }


    public class CreatePricingPackageRequest
    {
        // English
        public string Name { get; set; } = "";

        public string Description { get; set; } = "";


        // Swedish
        public string NameSv { get; set; } = "";

        public string DescriptionSv { get; set; } = "";


        // Arabic
        public string NameAr { get; set; } = "";

        public string DescriptionAr { get; set; } = "";


        public decimal Price { get; set; }

        public decimal? OriginalPrice { get; set; }

        public string Currency { get; set; } = "kr";


        public bool IsVisible { get; set; } = true;

        public bool IsFeatured { get; set; }


        public bool ShowOriginalPrice { get; set; }

        public bool ShowDiscount { get; set; }


        // Badge
        public string BadgeText { get; set; } = "";

        public string BadgeTextSv { get; set; } = "";

        public string BadgeTextAr { get; set; } = "";

        public bool ShowBadge { get; set; }


        // Button
        public string ButtonText { get; set; } =
            "Choose Package";

        public string ButtonTextSv { get; set; } =
            "";

        public string ButtonTextAr { get; set; } =
            "";


        public int SortOrder { get; set; }
    }


    // =========================================================
    // FEATURE DTOs
    // =========================================================

    public class CreatePricingFeatureRequest
    {
        // English
        public string Text { get; set; } = "";


        // Swedish
        public string TextSv { get; set; } = "";


        // Arabic
        public string TextAr { get; set; } = "";


        public bool IsVisible { get; set; } = true;

        public int SortOrder { get; set; }


        // Comparison English
        public string CompareLabel { get; set; } = "";

        public string CompareValue { get; set; } = "";


        // Comparison Swedish
        public string CompareLabelSv { get; set; } = "";

        public string CompareValueSv { get; set; } = "";


        // Comparison Arabic
        public string CompareLabelAr { get; set; } = "";

        public string CompareValueAr { get; set; } = "";


        public bool ShowInComparison { get; set; } =
            true;
    }


    public class UpdatePricingFeatureRequest
    {
        // English
        public string Text { get; set; } = "";


        // Swedish
        public string TextSv { get; set; } = "";


        // Arabic
        public string TextAr { get; set; } = "";


        public bool IsVisible { get; set; }

        public int SortOrder { get; set; }


        // Comparison English
        public string CompareLabel { get; set; } = "";

        public string CompareValue { get; set; } = "";


        // Comparison Swedish
        public string CompareLabelSv { get; set; } = "";

        public string CompareValueSv { get; set; } = "";


        // Comparison Arabic
        public string CompareLabelAr { get; set; } = "";

        public string CompareValueAr { get; set; } = "";


        public bool ShowInComparison { get; set; }
    }
}