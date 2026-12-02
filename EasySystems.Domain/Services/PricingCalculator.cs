using EasySystems.Domain.Entities;

namespace EasySystems.Domain.Services;

public static class PricingCalculator
{
    // =========================================================
    // PAYMENT MODES
    // =========================================================

    public const string OneTime = "OneTime";
    public const string Monthly = "Monthly";
    public const string NoSetup = "NoSetup";
    public const string Annual = "Annual";


    // =========================================================
    // PROMOTION STATUS
    // =========================================================

    public static bool IsPromotionActive(
        PricingPackage package,
        DateTime? utcNow = null)
    {
        var now = utcNow ?? DateTime.UtcNow;

        if (!package.IsPromotionEnabled)
            return false;

        if (package.PromotionStartsAtUtc.HasValue &&
            now < package.PromotionStartsAtUtc.Value)
            return false;

        if (package.PromotionEndsAtUtc.HasValue &&
            now >= package.PromotionEndsAtUtc.Value)
            return false;

        return true;
    }


    // =========================================================
    // PAYMENT MODE AVAILABILITY
    // =========================================================

    public static bool SupportsPaymentMode(
        PricingPackage package,
        string paymentMode)
    {
        return paymentMode switch
        {
            OneTime => package.Price > 0,

            Monthly => package.AllowMonthlyPayment &&
                       package.MonthlyPrice > 0,

            NoSetup => package.AllowNoSetupFee &&
                       package.MonthlyPriceWithoutSetup > 0 &&
                       package.CommitmentMonths > 0,

            Annual => package.AllowAnnualPayment &&
                      package.AnnualPrice > 0,

            _ => false
        };
    }


    // =========================================================
    // AVAILABLE PAYMENT MODES
    // =========================================================

    public static List<string> GetAvailablePaymentModes(
        PricingPackage package)
    {
        var modes = new List<string>();

        foreach (var mode in new[]
        {
            Monthly,
            NoSetup,
            Annual,
            OneTime
        })
        {
            if (SupportsPaymentMode(package, mode))
                modes.Add(mode);
        }

        return modes;
    }


    // =========================================================
    // STANDARD PRICE
    // =========================================================

    public static decimal GetStandardPrice(
        PricingPackage package,
        string paymentMode)
    {
        return paymentMode switch
        {
            OneTime => package.Price,

            Monthly => package.MonthlyPrice,

            NoSetup => package.MonthlyPriceWithoutSetup,

            Annual => package.AnnualPrice,

            _ => throw new ArgumentException(
                "Invalid payment mode.")
        };
    }


    // =========================================================
    // PROMOTIONAL PRICE
    // =========================================================

    private static decimal? GetPromotionalPrice(
        PricingPackage package,
        string paymentMode)
    {
        return paymentMode switch
        {
            OneTime => package.PromotionalPrice,

            Monthly => package.PromotionalMonthlyPrice,

            NoSetup => package.PromotionalMonthlyPriceWithoutSetup,

            Annual => package.PromotionalAnnualPrice,

            _ => null
        };
    }


    // =========================================================
    // DISCOUNT VALIDATION
    // =========================================================

    private static bool IsValidDiscount(
        decimal standardPrice,
        decimal? promotionalPrice)
    {
        return promotionalPrice.HasValue &&
               promotionalPrice.Value >= 0 &&
               promotionalPrice.Value < standardPrice;
    }


    // =========================================================
    // DISCOUNT PERCENTAGE
    // =========================================================

    public static int? CalculateDiscountPercentage(
        decimal originalPrice,
        decimal currentPrice)
    {
        if (originalPrice <= 0 ||
            currentPrice < 0 ||
            currentPrice >= originalPrice)
        {
            return null;
        }

        return (int)Math.Round(
            (originalPrice - currentPrice) /
            originalPrice * 100,
            MidpointRounding.AwayFromZero);
    }


    // =========================================================
    // COMPLETE PRICE CALCULATION
    // =========================================================

    public static PricingCalculationResult Calculate(
        PricingPackage package,
        string paymentMode,
        DateTime? utcNow = null)
    {
        if (!SupportsPaymentMode(package, paymentMode))
        {
            throw new InvalidOperationException(
                "The selected payment mode is not available.");
        }

        if (package.SetupFee < 0 ||
            package.FreeTrialDays < 0)
        {
            throw new InvalidOperationException(
                "Invalid package pricing settings.");
        }

        var now = utcNow ?? DateTime.UtcNow;

        var promotionActive =
            IsPromotionActive(package, now);

        var standardPrice =
            GetStandardPrice(package, paymentMode);

        var promotionalPrice =
            GetPromotionalPrice(package, paymentMode);

        var price = standardPrice;

        decimal? originalPrice = null;

        var packagePromotionApplied = false;


        // PACKAGE DISCOUNT

        if (promotionActive &&
            IsValidDiscount(
                standardPrice,
                promotionalPrice))
        {
            originalPrice = standardPrice;

            price = promotionalPrice!.Value;

            packagePromotionApplied = true;
        }

        // LEGACY ONE-TIME DISCOUNT

        else if (paymentMode == OneTime &&
                 package.OriginalPrice.HasValue &&
                 package.OriginalPrice.Value > standardPrice)
        {
            originalPrice = package.OriginalPrice.Value;
        }


        // SETUP FEE

        var hasSetupFee =
            paymentMode == Monthly ||
            paymentMode == Annual;

        var standardSetupFee = hasSetupFee
            ? package.SetupFee
            : 0m;

        var setupFee = standardSetupFee;

        decimal? originalSetupFee = null;

        var setupPromotionApplied = false;

        if (hasSetupFee &&
            promotionActive &&
            IsValidDiscount(
                standardSetupFee,
                package.PromotionalSetupFee))
        {
            originalSetupFee = standardSetupFee;

            setupFee = package.PromotionalSetupFee!.Value;

            setupPromotionApplied = true;
        }


        // DISCOUNT AMOUNTS

        var packageDiscountAmount =
            originalPrice.HasValue
                ? originalPrice.Value - price
                : 0m;

        var setupDiscountAmount =
            originalSetupFee.HasValue
                ? originalSetupFee.Value - setupFee
                : 0m;


        // COMMITMENT

        var commitmentMonths = paymentMode switch
        {
            NoSetup => package.CommitmentMonths,

            Annual => 12,

            _ => 0
        };


        // FIRST PAYMENT

        var firstPaymentAmount =
            price + setupFee;

        var firstPaymentDiscountAmount =
            packageDiscountAmount + setupDiscountAmount;

        decimal? originalFirstPaymentAmount =
            firstPaymentDiscountAmount > 0
                ? firstPaymentAmount +
                  firstPaymentDiscountAmount
                : null;


        // TOTAL COMMITMENT

        decimal? totalCommitmentAmount =
            paymentMode switch
            {
                NoSetup => price * commitmentMonths,

                Annual => price + setupFee,

                _ => null
            };

        decimal? originalTotalCommitmentAmount = null;

        decimal? totalCommitmentDiscountAmount = null;

        if (totalCommitmentAmount.HasValue)
        {
            var originalTotal = paymentMode switch
            {
                NoSetup =>
                    (originalPrice ?? price) *
                    commitmentMonths,

                Annual =>
                    (originalPrice ?? price) +
                    (originalSetupFee ?? setupFee),

                _ => totalCommitmentAmount.Value
            };

            if (originalTotal >
                totalCommitmentAmount.Value)
            {
                originalTotalCommitmentAmount =
                    originalTotal;

                totalCommitmentDiscountAmount =
                    originalTotal -
                    totalCommitmentAmount.Value;
            }
        }


        // PROMOTION SNAPSHOT

        var promotionApplied =
            packagePromotionApplied ||
            setupPromotionApplied;


        // RESULT

        return new PricingCalculationResult
        {
            PaymentMode = paymentMode,

            Currency = package.Currency,

            PackagePrice = price,

            OriginalPackagePrice = originalPrice,

            DiscountPercentage =
                originalPrice.HasValue
                    ? CalculateDiscountPercentage(
                        originalPrice.Value,
                        price)
                    : null,

            SetupFee = setupFee,

            OriginalSetupFee = originalSetupFee,

            SetupDiscountPercentage =
                originalSetupFee.HasValue
                    ? CalculateDiscountPercentage(
                        originalSetupFee.Value,
                        setupFee)
                    : null,

            MonthlyPrice =
                paymentMode == Monthly ||
                paymentMode == NoSetup
                    ? price
                    : 0m,

            OriginalMonthlyPrice =
                paymentMode == Monthly ||
                paymentMode == NoSetup
                    ? originalPrice
                    : null,

            AnnualPrice =
                paymentMode == Annual
                    ? price
                    : 0m,

            OriginalAnnualPrice =
                paymentMode == Annual
                    ? originalPrice
                    : null,

            CommitmentMonths = commitmentMonths,

            FreeTrialDays =
                paymentMode == OneTime
                    ? 0
                    : package.FreeTrialDays,

            IsPromotionApplied = promotionApplied,

            PromotionStartsAtUtc =
                promotionApplied
                    ? package.PromotionStartsAtUtc
                    : null,

            PromotionEndsAtUtc =
                promotionApplied
                    ? package.PromotionEndsAtUtc
                    : null,

            PackageDiscountAmount =
                packageDiscountAmount,

            SetupDiscountAmount =
                setupDiscountAmount,

            FirstPaymentAmount =
                firstPaymentAmount,

            OriginalFirstPaymentAmount =
                originalFirstPaymentAmount,

            FirstPaymentDiscountAmount =
                firstPaymentDiscountAmount,

            TotalCommitmentAmount =
                totalCommitmentAmount,

            OriginalTotalCommitmentAmount =
                originalTotalCommitmentAmount,

            TotalCommitmentDiscountAmount =
                totalCommitmentDiscountAmount
        };
    }
}


// =============================================================
// PRICING CALCULATION RESULT
// =============================================================

public sealed class PricingCalculationResult
{
    public string PaymentMode { get; set; } = "";

    public string Currency { get; set; } = "kr";

    public decimal PackagePrice { get; set; }

    public decimal? OriginalPackagePrice { get; set; }

    public int? DiscountPercentage { get; set; }

    public decimal SetupFee { get; set; }

    public decimal? OriginalSetupFee { get; set; }

    public int? SetupDiscountPercentage { get; set; }

    public decimal MonthlyPrice { get; set; }

    public decimal? OriginalMonthlyPrice { get; set; }

    public decimal AnnualPrice { get; set; }

    public decimal? OriginalAnnualPrice { get; set; }

    public int CommitmentMonths { get; set; }

    public int FreeTrialDays { get; set; }

    public bool IsPromotionApplied { get; set; }

    public DateTime? PromotionStartsAtUtc { get; set; }

    public DateTime? PromotionEndsAtUtc { get; set; }

    public decimal PackageDiscountAmount { get; set; }

    public decimal SetupDiscountAmount { get; set; }

    public decimal FirstPaymentAmount { get; set; }

    public decimal? OriginalFirstPaymentAmount { get; set; }

    public decimal FirstPaymentDiscountAmount { get; set; }

    public decimal? TotalCommitmentAmount { get; set; }

    public decimal? OriginalTotalCommitmentAmount { get; set; }

    public decimal? TotalCommitmentDiscountAmount { get; set; }
}