namespace EasySystems.Domain.Entities;

public class PricingPackage
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public string Description { get; set; } = "";

    public decimal Price { get; set; }

    public decimal? OriginalPrice { get; set; }

    public string Currency { get; set; } = "kr";

    public bool IsVisible { get; set; } = true;

    public bool IsFeatured { get; set; } = false;

    public bool ShowOriginalPrice { get; set; } = false;

    public bool ShowDiscount { get; set; } = false;

    public string BadgeText { get; set; } = "";

    public bool ShowBadge { get; set; } = false;

    public string ButtonText { get; set; } = "Choose Package";

    public int SortOrder { get; set; }
    public List<PricingPackageFeature> Features { get; set; } = new();
}