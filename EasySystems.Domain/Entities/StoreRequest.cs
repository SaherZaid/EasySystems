namespace EasySystems.Domain.Entities;

public class StoreRequest
{
    public int Id { get; set; }

    public int UserAccountId { get; set; }


    // =========================================================
    // BUSINESS INFORMATION
    // =========================================================

    public string StoreName { get; set; } = "";

    public string BusinessType { get; set; } = "";


    // =========================================================
    // SERVICE TYPE
    // =========================================================

    public string ServiceType { get; set; } = "Webshop";


    // =========================================================
    // PACKAGE
    // =========================================================

    public int? PricingPackageId { get; set; }

    public string PackageName { get; set; } = "";


    // =========================================================
    // PRICE SNAPSHOT
    // =========================================================

    public decimal PackagePrice { get; set; }

    public decimal? OriginalPackagePrice { get; set; }

    public int? DiscountPercentage { get; set; }

    public string PackageCurrency { get; set; } = "kr";


    // =========================================================
    // PAYMENT MODE
    // =========================================================

    public string PaymentMode { get; set; } = "OneTime";


    // =========================================================
    // FLEXIBLE PRICING SNAPSHOT
    // =========================================================

    public decimal SetupFee { get; set; } = 0;

    public decimal MonthlyPrice { get; set; } = 0;

    public decimal AnnualPrice { get; set; } = 0;


    // =========================================================
    // ORIGINAL PRICING SNAPSHOT
    // =========================================================

    public decimal? OriginalSetupFee { get; set; }

    public decimal? OriginalMonthlyPrice { get; set; }

    public decimal? OriginalAnnualPrice { get; set; }


    // =========================================================
    // PROMOTION SNAPSHOT
    // =========================================================

    public bool IsPromotionApplied { get; set; } = false;

    public DateTime? PromotionStartsAtUtc { get; set; }

    public DateTime? PromotionEndsAtUtc { get; set; }

    public decimal PackageDiscountAmount { get; set; } = 0;

    public decimal SetupDiscountAmount { get; set; } = 0;

    public int? SetupDiscountPercentage { get; set; }

    public decimal FirstPaymentDiscountAmount { get; set; } = 0;

    public decimal? OriginalFirstPaymentAmount { get; set; }

    public decimal? OriginalTotalCommitmentAmount { get; set; }

    public decimal? TotalCommitmentDiscountAmount { get; set; }


    // =========================================================
    // COMMITMENT AND FREE TRIAL
    // =========================================================

    public int CommitmentMonths { get; set; } = 0;

    public int FreeTrialDays { get; set; } = 0;


    // =========================================================
    // PAYMENT SUMMARY
    // =========================================================

    public decimal FirstPaymentAmount { get; set; } = 0;

    public decimal? TotalCommitmentAmount { get; set; }


    // =========================================================
    // REQUEST DETAILS
    // =========================================================

    public string Notes { get; set; } = "";

    public string Status { get; set; } = "Pending";


    // =========================================================
    // CRM
    // =========================================================

    public string Priority { get; set; } = "Medium";

    public string AssignedTo { get; set; } = "";

    public string InternalNote { get; set; } = "";


    // =========================================================
    // DATE
    // =========================================================

    public DateTime CreatedAtUtc { get; set; } =
        DateTime.UtcNow;


    // =========================================================
    // NAVIGATION
    // =========================================================

    public PricingPackage? PricingPackage { get; set; }
}