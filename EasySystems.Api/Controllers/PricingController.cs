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
    // =========================================================

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> GetPackages()
    {
        var packages = await _dbContext.PricingPackages
            .Where(x => x.IsVisible)
            .OrderBy(x => x.SortOrder)
            .Select(x => new
            {
                x.Id,
                x.Name,
                x.Description,
                x.Price,
                x.OriginalPrice,
                x.Currency,
                x.IsFeatured,
                x.ShowOriginalPrice,
                x.ShowDiscount,
                x.BadgeText,
                x.ShowBadge,
                x.ButtonText,
                x.SortOrder,

                Features = x.Features
                    .Where(f => f.IsVisible)
                    .OrderBy(f => f.SortOrder)
                    .Select(f => new
                    {
                        f.Id,
                        f.Text,
                        f.IsVisible,
                        f.SortOrder,

                        f.CompareLabel,
                        f.CompareValue,
                        f.ShowInComparison
                    })
                    .ToList()
            })
            .ToListAsync();

        return Ok(packages);
    }

    // =========================================================
    // ADMIN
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
                x.Name,
                x.Description,
                x.Price,
                x.OriginalPrice,
                x.Currency,
                x.IsVisible,
                x.IsFeatured,
                x.ShowOriginalPrice,
                x.ShowDiscount,
                x.BadgeText,
                x.ShowBadge,
                x.ButtonText,
                x.SortOrder,

                Features = x.Features
                    .OrderBy(f => f.SortOrder)
                    .Select(f => new
                    {
                        f.Id,
                        f.Text,
                        f.IsVisible,
                        f.SortOrder,

                        f.CompareLabel,
                        f.CompareValue,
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

        package.Name = request.Name;
        package.Description = request.Description;

        package.Price = request.Price;
        package.OriginalPrice = request.OriginalPrice;

        package.Currency = request.Currency;

        package.IsVisible = request.IsVisible;
        package.IsFeatured = request.IsFeatured;

        package.ShowOriginalPrice = request.ShowOriginalPrice;
        package.ShowDiscount = request.ShowDiscount;

        package.BadgeText = request.BadgeText;
        package.ShowBadge = request.ShowBadge;

        package.ButtonText = request.ButtonText;

        package.SortOrder = request.SortOrder;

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
        var package = new PricingPackage
        {
            Name = request.Name,
            Description = request.Description,

            Price = request.Price,
            OriginalPrice = request.OriginalPrice,

            Currency = request.Currency,

            IsVisible = request.IsVisible,
            IsFeatured = request.IsFeatured,

            ShowOriginalPrice = request.ShowOriginalPrice,
            ShowDiscount = request.ShowDiscount,

            BadgeText = request.BadgeText,
            ShowBadge = request.ShowBadge,

            ButtonText = request.ButtonText,

            SortOrder = request.SortOrder
        };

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
    public async Task<IActionResult> DeletePackage(int id)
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
            message = "Package deleted successfully."
        });
    }

    // =========================================================
    // FEATURES
    // =========================================================

    [Authorize(Roles = "Admin,SuperAdmin")]
    [HttpPost("{packageId:int}/features")]
    public async Task<IActionResult> AddFeature(
        int packageId,
        CreatePricingFeatureRequest request)
    {
        var packageExists = await _dbContext.PricingPackages
            .AnyAsync(x => x.Id == packageId);

        if (!packageExists)
            return NotFound("Package not found.");

        var feature = new PricingPackageFeature
        {
            PricingPackageId = packageId,

            Text = request.Text,

            IsVisible = request.IsVisible,

            SortOrder = request.SortOrder,

            CompareLabel = request.CompareLabel,

            CompareValue = request.CompareValue,

            ShowInComparison = request.ShowInComparison
        };

        _dbContext.PricingPackageFeatures.Add(feature);

        await _dbContext.SaveChangesAsync();

        return Ok(new
        {
            message = "Feature added successfully.",

            feature.Id,

            feature.Text,

            feature.CompareLabel,

            feature.CompareValue,

            feature.ShowInComparison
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
        var feature = await _dbContext.PricingPackageFeatures
            .FirstOrDefaultAsync(x => x.Id == featureId);

        if (feature is null)
            return NotFound("Feature not found.");

        feature.Text = request.Text;

        feature.IsVisible = request.IsVisible;

        feature.SortOrder = request.SortOrder;

        feature.CompareLabel = request.CompareLabel;

        feature.CompareValue = request.CompareValue;

        feature.ShowInComparison = request.ShowInComparison;

        await _dbContext.SaveChangesAsync();

        return Ok(new
        {
            message = "Feature updated successfully.",

            feature.Id,

            feature.Text,

            feature.CompareLabel,

            feature.CompareValue,

            feature.ShowInComparison
        });
    }

    // =========================================================
    // DELETE FEATURE
    // =========================================================

    [Authorize(Roles = "Admin,SuperAdmin")]
    [HttpDelete("features/{featureId:int}")]
    public async Task<IActionResult> DeleteFeature(int featureId)
    {
        var feature = await _dbContext.PricingPackageFeatures
            .FirstOrDefaultAsync(x => x.Id == featureId);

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
    // DTOs
    // =========================================================

    public class UpdatePricingPackageRequest
    {
        public string Name { get; set; } = "";

        public string Description { get; set; } = "";

        public decimal Price { get; set; }

        public decimal? OriginalPrice { get; set; }

        public string Currency { get; set; } = "kr";

        public bool IsVisible { get; set; }

        public bool IsFeatured { get; set; }

        public bool ShowOriginalPrice { get; set; }

        public bool ShowDiscount { get; set; }

        public string BadgeText { get; set; } = "";

        public bool ShowBadge { get; set; }

        public string ButtonText { get; set; } = "";

        public int SortOrder { get; set; }
    }

    public class CreatePricingPackageRequest
    {
        public string Name { get; set; } = "";

        public string Description { get; set; } = "";

        public decimal Price { get; set; }

        public decimal? OriginalPrice { get; set; }

        public string Currency { get; set; } = "kr";

        public bool IsVisible { get; set; } = true;

        public bool IsFeatured { get; set; }

        public bool ShowOriginalPrice { get; set; }

        public bool ShowDiscount { get; set; }

        public string BadgeText { get; set; } = "";

        public bool ShowBadge { get; set; }

        public string ButtonText { get; set; } =
            "Choose Package";

        public int SortOrder { get; set; }
    }

    public class CreatePricingFeatureRequest
    {
        public string Text { get; set; } = "";

        public bool IsVisible { get; set; } = true;

        public int SortOrder { get; set; }

        public string CompareLabel { get; set; } = "";

        public string CompareValue { get; set; } = "";

        public bool ShowInComparison { get; set; } = true;
    }

    public class UpdatePricingFeatureRequest
    {
        public string Text { get; set; } = "";

        public bool IsVisible { get; set; }

        public int SortOrder { get; set; }

        public string CompareLabel { get; set; } = "";

        public string CompareValue { get; set; } = "";

        public bool ShowInComparison { get; set; }
    }
}