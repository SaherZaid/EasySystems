namespace EasySystems.Domain.Entities;

public class PricingPackageFeature
{
    public int Id { get; set; }

    public int PricingPackageId { get; set; }

    public string Text { get; set; } = "";

    public bool IsVisible { get; set; } = true;

    public int SortOrder { get; set; }
    public string CompareLabel { get; set; } = "";

    public string CompareValue { get; set; } = "";

    public bool ShowInComparison { get; set; } = true;

    public PricingPackage? PricingPackage { get; set; }
}