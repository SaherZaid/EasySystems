
using EasySystems.Domain.Entities;
using EasySystems.Domain.Services;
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
    // PUBLIC PACKAGES
    // =========================================================

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> GetPackages(
        [FromQuery] string lang = "en",
        [FromQuery] string? serviceType = null)
    {
        lang = NormalizeLanguage(lang);

        var query = _dbContext.PricingPackages
            .AsNoTracking()
            .Where(x => x.IsVisible);

        if (!string.IsNullOrWhiteSpace(serviceType))
        {
            serviceType = serviceType.Trim();

            query = query.Where(
                x => x.ServiceType == serviceType);
        }

        var now = DateTime.UtcNow;
        var entities = await query
            .Include(x => x.Features)
            .OrderBy(x => x.SortOrder)
            .ToListAsync();

        var packages = entities
            .Select(x => new
            {
                x.Id,
                x.ServiceType,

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


                // Standard pricing

                x.Price,
                x.OriginalPrice,
                x.Currency,


                // Flexible pricing

                x.SetupFee,
                x.MonthlyPrice,
                x.MonthlyPriceWithoutSetup,
                x.AnnualPrice,

                // Server-calculated quotes for each available payment mode.
                IsPromotionActive = PricingCalculator.IsPromotionActive(x, now),
                PaymentOptions = PricingCalculator.GetAvailablePaymentModes(x)
                    .Select(mode => PricingCalculator.Calculate(x, mode, now))
                    .ToList(),


                // Payment options

                x.AllowMonthlyPayment,
                x.AllowNoSetupFee,
                x.AllowAnnualPayment,

                x.CommitmentMonths,
                x.FreeTrialDays,


                // Visibility and offers

                x.IsFeatured,
                x.ShowOriginalPrice,
                x.ShowDiscount,


                // Badge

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


                // Button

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


                // Features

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
            .ToList();

        return Ok(packages);
    }


    // =========================================================
    // ADMIN PACKAGES
    // =========================================================

    [Authorize(Roles = "Admin,SuperAdmin")]
    [HttpGet("admin")]
    public async Task<IActionResult> GetAdminPackages()
    {
        var packages = await _dbContext.PricingPackages
            .AsNoTracking()
            .OrderBy(x => x.SortOrder)
            .Select(x => new
            {
                x.Id,
                x.ServiceType,


                // English

                x.Name,
                x.Description,


                // Swedish

                x.NameSv,
                x.DescriptionSv,


                // Arabic

                x.NameAr,
                x.DescriptionAr,


                // Standard pricing

                x.Price,
                x.OriginalPrice,
                x.Currency,


                // Flexible pricing

                x.SetupFee,
                x.MonthlyPrice,
                x.MonthlyPriceWithoutSetup,
                x.AnnualPrice,

                // Promotion settings (raw admin values)
                x.PromotionalPrice,
                x.PromotionalSetupFee,
                x.PromotionalMonthlyPrice,
                x.PromotionalMonthlyPriceWithoutSetup,
                x.PromotionalAnnualPrice,
                x.IsPromotionEnabled,
                x.PromotionStartsAtUtc,
                x.PromotionEndsAtUtc,


                // Payment options

                x.AllowMonthlyPayment,
                x.AllowNoSetupFee,
                x.AllowAnnualPayment,

                x.CommitmentMonths,
                x.FreeTrialDays,


                // Visibility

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


                // Features

                Features = x.Features
                    .OrderBy(f => f.SortOrder)
                    .Select(f => new
                    {
                        f.Id,

                        f.Text,
                        f.TextSv,
                        f.TextAr,

                        f.IsVisible,
                        f.SortOrder,

                        f.CompareLabel,
                        f.CompareValue,

                        f.CompareLabelSv,
                        f.CompareValueSv,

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


        var validationError = ValidatePackage(request);

        if (validationError is not null)
        {
            return BadRequest(new
            {
                message = validationError
            });
        }


        ApplyPackageValues(package, request);

        await _dbContext.SaveChangesAsync();

        return Ok(new
        {
            message = "Package updated successfully."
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
        var validationError = ValidatePackage(request);

        if (validationError is not null)
        {
            return BadRequest(new
            {
                message = validationError
            });
        }


        var package = new PricingPackage();

        ApplyPackageValues(package, request);

        _dbContext.PricingPackages.Add(package);

        await _dbContext.SaveChangesAsync();

        return Ok(new
        {
            message = "Package created successfully.",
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


        // Protect existing customer requests.

        var hasRequests = await _dbContext.StoreRequests
            .AnyAsync(x => x.PricingPackageId == id);

        if (hasRequests)
        {
            return Conflict(new
            {
                message =
                    "This package is linked to existing customer requests. Hide it instead of deleting it."
            });
        }


        _dbContext.PricingPackages.Remove(package);

        await _dbContext.SaveChangesAsync();

        return Ok(new
        {
            message = "Package deleted successfully."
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


        if (string.IsNullOrWhiteSpace(request.Text))
        {
            return BadRequest(new
            {
                message = "Feature text is required."
            });
        }


        var feature = new PricingPackageFeature
        {
            PricingPackageId = packageId,

            Text = request.Text,
            TextSv = request.TextSv,
            TextAr = request.TextAr,

            IsVisible = request.IsVisible,
            SortOrder = request.SortOrder,

            CompareLabel = request.CompareLabel,
            CompareValue = request.CompareValue,

            CompareLabelSv = request.CompareLabelSv,
            CompareValueSv = request.CompareValueSv,

            CompareLabelAr = request.CompareLabelAr,
            CompareValueAr = request.CompareValueAr,

            ShowInComparison = request.ShowInComparison
        };


        _dbContext.PricingPackageFeatures.Add(feature);

        await _dbContext.SaveChangesAsync();

        return Ok(new
        {
            message = "Feature added successfully.",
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


        if (string.IsNullOrWhiteSpace(request.Text))
        {
            return BadRequest(new
            {
                message = "Feature text is required."
            });
        }


        feature.Text = request.Text;
        feature.TextSv = request.TextSv;
        feature.TextAr = request.TextAr;

        feature.IsVisible = request.IsVisible;
        feature.SortOrder = request.SortOrder;

        feature.CompareLabel = request.CompareLabel;
        feature.CompareValue = request.CompareValue;

        feature.CompareLabelSv = request.CompareLabelSv;
        feature.CompareValueSv = request.CompareValueSv;

        feature.CompareLabelAr = request.CompareLabelAr;
        feature.CompareValueAr = request.CompareValueAr;

        feature.ShowInComparison = request.ShowInComparison;


        await _dbContext.SaveChangesAsync();

        return Ok(new
        {
            message = "Feature updated successfully."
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


        _dbContext.PricingPackageFeatures.Remove(feature);

        await _dbContext.SaveChangesAsync();

        return Ok(new
        {
            message = "Feature deleted successfully."
        });
    }


    // =========================================================
    // APPLY PACKAGE VALUES
    // =========================================================

    private static void ApplyPackageValues(
        PricingPackage package,
        PricingPackageRequest request)
    {
        // Service

        package.ServiceType = request.ServiceType.Trim();


        // English

        package.Name = request.Name.Trim();
        package.Description = request.Description;


        // Swedish

        package.NameSv = request.NameSv;
        package.DescriptionSv = request.DescriptionSv;


        // Arabic

        package.NameAr = request.NameAr;
        package.DescriptionAr = request.DescriptionAr;


        // Standard pricing

        package.Price = request.Price;
        package.OriginalPrice = request.OriginalPrice;
        package.Currency = request.Currency.Trim();


        // Flexible pricing

        package.SetupFee = request.SetupFee;
        package.MonthlyPrice = request.MonthlyPrice;

        package.MonthlyPriceWithoutSetup =
            request.MonthlyPriceWithoutSetup;

        package.AnnualPrice = request.AnnualPrice;

        // Promotion settings
        package.PromotionalPrice = request.PromotionalPrice;
        package.PromotionalSetupFee = request.PromotionalSetupFee;
        package.PromotionalMonthlyPrice = request.PromotionalMonthlyPrice;
        package.PromotionalMonthlyPriceWithoutSetup = request.PromotionalMonthlyPriceWithoutSetup;
        package.PromotionalAnnualPrice = request.PromotionalAnnualPrice;
        package.IsPromotionEnabled = request.IsPromotionEnabled;
        package.PromotionStartsAtUtc = request.PromotionStartsAtUtc;
        package.PromotionEndsAtUtc = request.PromotionEndsAtUtc;



        // Payment options

        package.AllowMonthlyPayment =
            request.AllowMonthlyPayment;

        package.AllowNoSetupFee =
            request.AllowNoSetupFee;

        package.AllowAnnualPayment =
            request.AllowAnnualPayment;


        // Commitment and trial

        package.CommitmentMonths =
            request.CommitmentMonths;

        package.FreeTrialDays =
            request.FreeTrialDays;


        // Visibility

        package.IsVisible = request.IsVisible;
        package.IsFeatured = request.IsFeatured;


        // Offers

        package.ShowOriginalPrice =
            request.ShowOriginalPrice;

        package.ShowDiscount =
            request.ShowDiscount;


        // Badge

        package.BadgeText = request.BadgeText;
        package.BadgeTextSv = request.BadgeTextSv;
        package.BadgeTextAr = request.BadgeTextAr;
        package.ShowBadge = request.ShowBadge;


        // Button

        package.ButtonText = request.ButtonText;
        package.ButtonTextSv = request.ButtonTextSv;
        package.ButtonTextAr = request.ButtonTextAr;


        // Sorting

        package.SortOrder = request.SortOrder;
    }


    // =========================================================
    // VALIDATION
    // =========================================================

    private static string? ValidatePackage(
        PricingPackageRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return "Package name is required.";


        if (string.IsNullOrWhiteSpace(request.ServiceType))
            return "Service type is required.";


        if (request.ServiceType.Trim().Length > 50)
            return "Service type is too long.";


        if (string.IsNullOrWhiteSpace(request.Currency))
            return "Currency is required.";


        if (request.Price < 0 ||
            request.OriginalPrice.GetValueOrDefault() < 0 ||
            request.SetupFee < 0 ||
            request.MonthlyPrice < 0 ||
            request.MonthlyPriceWithoutSetup < 0 ||
            request.AnnualPrice < 0)
        {
            return "Prices cannot be negative.";
        }


        if (request.CommitmentMonths < 0)
            return "Commitment months cannot be negative.";


        if (request.FreeTrialDays < 0)
            return "Free trial days cannot be negative.";


        if (request.AllowMonthlyPayment &&
            request.MonthlyPrice <= 0)
        {
            return "Enter a valid monthly price.";
        }


        if (request.AllowNoSetupFee &&
            request.MonthlyPriceWithoutSetup <= 0)
        {
            return "Enter a valid monthly price without setup fee.";
        }


        if (request.AllowAnnualPayment &&
            request.AnnualPrice <= 0)
        {
            return "Enter a valid annual price.";
        }


        if (request.AllowNoSetupFee &&
            request.AllowMonthlyPayment &&
            request.MonthlyPriceWithoutSetup <
            request.MonthlyPrice)
        {
            return "The monthly price without setup fee cannot be lower than the standard monthly price.";
        }


        if (request.AllowNoSetupFee && request.CommitmentMonths <= 0)
            return "Enter a positive commitment period for the no-setup option.";

        if (request.OriginalPrice.HasValue &&
            (request.Price <= 0 || request.OriginalPrice.Value <= request.Price))
            return "The original one-time price must be higher than the current one-time price.";

        // Zero is allowed for promotional setup fees only. Paid modes
        // remain positive for compatibility with request and invoice validation.
        var offers = new (string Name, decimal Standard, decimal? Offer, bool Enabled, bool AllowZero)[]
        {
            ("one-time", request.Price, request.PromotionalPrice, request.Price > 0, false),
            ("setup", request.SetupFee, request.PromotionalSetupFee, request.AllowMonthlyPayment || request.AllowAnnualPayment, true),
            ("monthly", request.MonthlyPrice, request.PromotionalMonthlyPrice, request.AllowMonthlyPayment, false),
            ("monthly without setup", request.MonthlyPriceWithoutSetup, request.PromotionalMonthlyPriceWithoutSetup, request.AllowNoSetupFee, false),
            ("annual", request.AnnualPrice, request.PromotionalAnnualPrice, request.AllowAnnualPayment, false)
        };

        foreach (var offer in offers)
        {
            if (!offer.Offer.HasValue)
                continue;

            var amount = offer.Offer.Value;
            if (!offer.Enabled || amount < 0 ||
                (!offer.AllowZero && amount == 0) || amount >= offer.Standard ||
                decimal.Round(amount, 2) != amount)
                return $"Invalid promotional {offer.Name} price.";
        }

        if (request.PromotionStartsAtUtc.HasValue &&
            request.PromotionStartsAtUtc.Value.Kind != DateTimeKind.Utc ||
            request.PromotionEndsAtUtc.HasValue &&
            request.PromotionEndsAtUtc.Value.Kind != DateTimeKind.Utc)
            return "Promotion dates must be supplied in UTC (ISO 8601 with Z).";

        if (request.PromotionStartsAtUtc.HasValue && request.PromotionEndsAtUtc.HasValue &&
            request.PromotionEndsAtUtc.Value <= request.PromotionStartsAtUtc.Value)
            return "The promotion end must be after its start.";

        if (request.IsPromotionEnabled && !offers.Any(x => x.Offer.HasValue))
            return "Enter at least one promotional price.";

        return null;
    }


    // =========================================================
    // LANGUAGE
    // =========================================================

    private static string NormalizeLanguage(
        string? language)
    {
        if (string.IsNullOrWhiteSpace(language))
            return "en";

        language = language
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
    // SHARED PACKAGE DTO
    // =========================================================

    public class PricingPackageRequest
    {
        // Service

        public string ServiceType { get; set; } =
            "Webshop";


        // English

        public string Name { get; set; } = "";

        public string Description { get; set; } = "";


        // Swedish

        public string NameSv { get; set; } = "";

        public string DescriptionSv { get; set; } = "";


        // Arabic

        public string NameAr { get; set; } = "";

        public string DescriptionAr { get; set; } = "";


        // Standard pricing

        public decimal Price { get; set; }

        public decimal? OriginalPrice { get; set; }

        public string Currency { get; set; } = "kr";


        // Flexible pricing

        public decimal SetupFee { get; set; }

        public decimal MonthlyPrice { get; set; }

        public decimal MonthlyPriceWithoutSetup { get; set; }

        public decimal AnnualPrice { get; set; }

        // Promotion settings
        public decimal? PromotionalPrice { get; set; }
        public decimal? PromotionalSetupFee { get; set; }
        public decimal? PromotionalMonthlyPrice { get; set; }
        public decimal? PromotionalMonthlyPriceWithoutSetup { get; set; }
        public decimal? PromotionalAnnualPrice { get; set; }
        public bool IsPromotionEnabled { get; set; }
        public DateTime? PromotionStartsAtUtc { get; set; }
        public DateTime? PromotionEndsAtUtc { get; set; }



        // Payment options

        public bool AllowMonthlyPayment { get; set; }

        public bool AllowNoSetupFee { get; set; }

        public bool AllowAnnualPayment { get; set; }


        // Commitment and trial

        public int CommitmentMonths { get; set; } = 12;

        public int FreeTrialDays { get; set; }


        // Visibility

        public bool IsVisible { get; set; } = true;

        public bool IsFeatured { get; set; }


        // Offers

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

        public string ButtonTextSv { get; set; } = "";

        public string ButtonTextAr { get; set; } = "";


        // Sorting

        public int SortOrder { get; set; }
    }


    // =========================================================
    // CREATE PACKAGE DTO
    // =========================================================

    public class CreatePricingPackageRequest
        : PricingPackageRequest
    {
    }


    // =========================================================
    // UPDATE PACKAGE DTO
    // =========================================================

    public class UpdatePricingPackageRequest
        : PricingPackageRequest
    {
        public UpdatePricingPackageRequest()
        {
            IsVisible = false;
            ButtonText = "";
        }
    }


    // =========================================================
    // CREATE FEATURE DTO
    // =========================================================

    public class CreatePricingFeatureRequest
    {
        public string Text { get; set; } = "";

        public string TextSv { get; set; } = "";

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


        public bool ShowInComparison { get; set; } = true;
    }


    // =========================================================
    // UPDATE FEATURE DTO
    // =========================================================

    public class UpdatePricingFeatureRequest
    {
        public string Text { get; set; } = "";

        public string TextSv { get; set; } = "";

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
