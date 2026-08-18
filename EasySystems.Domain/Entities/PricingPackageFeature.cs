namespace EasySystems.Domain.Entities;

public class PricingPackageFeature
{
    public int Id { get; set; }

    public int PricingPackageId { get; set; }


    // =========================================
    // FEATURE TEXT
    // =========================================

    // English
    public string Text { get; set; } = "";

    // Swedish
    public string TextSv { get; set; } = "";

    // Arabic
    public string TextAr { get; set; } = "";


    // =========================================
    // FEATURE SETTINGS
    // =========================================

    public bool IsVisible { get; set; } = true;

    public int SortOrder { get; set; }


    // =========================================
    // COMPARISON TABLE
    // =========================================

    // English
    public string CompareLabel { get; set; } = "";

    public string CompareValue { get; set; } = "";


    // Swedish
    public string CompareLabelSv { get; set; } = "";

    public string CompareValueSv { get; set; } = "";


    // Arabic
    public string CompareLabelAr { get; set; } = "";

    public string CompareValueAr { get; set; } = "";


    public bool ShowInComparison { get; set; } = true;


    public PricingPackage? PricingPackage { get; set; }
}