namespace EasySystems.Domain.Entities;

public class PricingPackage
{
    public int Id { get; set; }


    // =========================================
    // PACKAGE NAME
    // =========================================

    // English
    public string Name { get; set; } = "";

    // Swedish
    public string NameSv { get; set; } = "";

    // Arabic
    public string NameAr { get; set; } = "";


    // =========================================
    // DESCRIPTION
    // =========================================

    // English
    public string Description { get; set; } = "";

    // Swedish
    public string DescriptionSv { get; set; } = "";

    // Arabic
    public string DescriptionAr { get; set; } = "";


    // =========================================
    // PRICE
    // =========================================

    public decimal Price { get; set; }

    public decimal? OriginalPrice { get; set; }

    public string Currency { get; set; } = "kr";


    // =========================================
    // VISIBILITY / DESIGN
    // =========================================

    public bool IsVisible { get; set; } = true;

    public bool IsFeatured { get; set; }

    public bool ShowOriginalPrice { get; set; }

    public bool ShowDiscount { get; set; }


    // =========================================
    // BADGE
    // =========================================

    // English
    public string BadgeText { get; set; } = "";

    // Swedish
    public string BadgeTextSv { get; set; } = "";

    // Arabic
    public string BadgeTextAr { get; set; } = "";

    public bool ShowBadge { get; set; }


    // =========================================
    // BUTTON
    // =========================================

    // English
    public string ButtonText { get; set; } = "Choose Package";

    // Swedish
    public string ButtonTextSv { get; set; } = "";

    // Arabic
    public string ButtonTextAr { get; set; } = "";


    // =========================================
    // SORTING
    // =========================================

    public int SortOrder { get; set; }


    // =========================================
    // FEATURES
    // =========================================

    public List<PricingPackageFeature> Features { get; set; } = new();
}