namespace EasySystems.Domain.Entities;

public class PricingPackage
{
    public int Id { get; set; }

    // SERVICE TYPE

    public string ServiceType { get; set; } = "Webshop";

    // PACKAGE NAME

    public string Name { get; set; } = "";

    public string NameSv { get; set; } = "";

    public string NameAr { get; set; } = "";

    // DESCRIPTION

    public string Description { get; set; } = "";

    public string DescriptionSv { get; set; } = "";

    public string DescriptionAr { get; set; } = "";

    // STANDARD PRICE

    public decimal Price { get; set; }

    public decimal? OriginalPrice { get; set; }

    public string Currency { get; set; } = "kr";

    // FLEXIBLE PRICING

    public decimal SetupFee { get; set; } = 0;

    public decimal MonthlyPrice { get; set; } = 0;

    public decimal MonthlyPriceWithoutSetup { get; set; } = 0;

    public decimal AnnualPrice { get; set; } = 0;

    // PROMOTIONAL PRICING

    public decimal? PromotionalPrice { get; set; }

    public decimal? PromotionalSetupFee { get; set; }

    public decimal? PromotionalMonthlyPrice { get; set; }

    public decimal? PromotionalMonthlyPriceWithoutSetup { get; set; }

    public decimal? PromotionalAnnualPrice { get; set; }

    // PROMOTION SETTINGS

    public bool IsPromotionEnabled { get; set; } = false;

    public DateTime? PromotionStartsAtUtc { get; set; }

    public DateTime? PromotionEndsAtUtc { get; set; }

    // PAYMENT OPTIONS

    public bool AllowMonthlyPayment { get; set; } = false;

    public bool AllowNoSetupFee { get; set; } = false;

    public bool AllowAnnualPayment { get; set; } = false;

    // COMMITMENT AND FREE TRIAL

    public int CommitmentMonths { get; set; } = 12;

    public int FreeTrialDays { get; set; } = 0;

    // VISIBILITY / DESIGN

    public bool IsVisible { get; set; } = true;

    public bool IsFeatured { get; set; }

    public bool ShowOriginalPrice { get; set; }

    public bool ShowDiscount { get; set; }

    // BADGE

    public string BadgeText { get; set; } = "";

    public string BadgeTextSv { get; set; } = "";

    public string BadgeTextAr { get; set; } = "";

    public bool ShowBadge { get; set; }

    // BUTTON

    public string ButtonText { get; set; } = "Choose Package";

    public string ButtonTextSv { get; set; } = "";

    public string ButtonTextAr { get; set; } = "";

    // SORTING

    public int SortOrder { get; set; }

    // FEATURES

    public List<PricingPackageFeature> Features { get; set; } = new();
}