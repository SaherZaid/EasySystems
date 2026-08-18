namespace EasySystems.Domain.Entities;

public class StoreRequest
{
    public int Id { get; set; }

    public int UserAccountId { get; set; }


    // =========================================================
    // STORE INFORMATION
    // =========================================================

    public string StoreName { get; set; } = "";

    public string BusinessType { get; set; } = "";


    // =========================================================
    // PACKAGE
    // =========================================================

    /*
     * هذا هو الربط الحقيقي مع الباقة.
     *
     * Nullable عشان الطلبات القديمة الموجودة
     * قبل إضافة PackageId ما تنكسر.
     */
    public int? PricingPackageId { get; set; }


    /*
     * Snapshot لاسم الباقة وقت إنشاء الطلب.
     *
     * نخليه بالإنجليزي من قاعدة البيانات.
     *
     * مثال:
     * Starter
     * Business
     * Premium
     *
     * ما نخزن الاسم العربي أو السويدي هنا.
     */
    public string PackageName { get; set; } = "";


    /*
     * Snapshot للسعر وقت إنشاء الطلب.
     *
     * مهم جدًا لأن سعر الباقة ممكن يتغير لاحقًا،
     * لكن الطلب القديم لازم يحتفظ بالسعر
     * الذي كان موجودًا وقت تقديم الطلب.
     */
    public decimal PackagePrice { get; set; }

    public decimal? OriginalPackagePrice { get; set; }

    public int? DiscountPercentage { get; set; }

    public string PackageCurrency { get; set; } = "kr";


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