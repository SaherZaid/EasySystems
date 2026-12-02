
using System.Globalization;
using EasySystems.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace EasySystems.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,SuperAdmin")]
public class InvoicesController : ControllerBase
{
    private readonly AppDbContext _dbContext;
    private readonly IConfiguration _configuration;


    public InvoicesController(
        AppDbContext dbContext,
        IConfiguration configuration)
    {
        _dbContext = dbContext;

        _configuration = configuration;

        QuestPDF.Settings.License =
            LicenseType.Community;
    }


    // =========================================================
    // GENERATE INVOICE DRAFT
    // =========================================================

    [HttpGet("request/{requestId:int}")]
    public async Task<IActionResult> GenerateInvoice(
        int requestId,
        [FromQuery] string culture = "en")
    {
        culture = NormalizeCulture(culture);


        // =====================================================
        // LOAD REQUEST SNAPSHOT
        // =====================================================

        var data = await
        (
            from storeRequest
                in _dbContext.StoreRequests.AsNoTracking()

            join user
                in _dbContext.UserAccounts.AsNoTracking()

            on storeRequest.UserAccountId
                equals user.Id

            where storeRequest.Id == requestId

            select new
            {
                storeRequest.Id,

                storeRequest.PricingPackageId,

                storeRequest.StoreName,

                storeRequest.BusinessType,

                storeRequest.ServiceType,

                storeRequest.PackageName,

                storeRequest.PackagePrice,

                storeRequest.OriginalPackagePrice,

                storeRequest.DiscountPercentage,

                storeRequest.PackageCurrency,

                storeRequest.PaymentMode,

                storeRequest.SetupFee,

                storeRequest.MonthlyPrice,

                storeRequest.AnnualPrice,

                storeRequest.CommitmentMonths,

                storeRequest.FreeTrialDays,

                storeRequest.FirstPaymentAmount,

                storeRequest.TotalCommitmentAmount,

                storeRequest.OriginalSetupFee,

                storeRequest.OriginalMonthlyPrice,

                storeRequest.OriginalAnnualPrice,

                storeRequest.IsPromotionApplied,

                storeRequest.PromotionStartsAtUtc,

                storeRequest.PromotionEndsAtUtc,

                storeRequest.PackageDiscountAmount,

                storeRequest.SetupDiscountAmount,

                storeRequest.SetupDiscountPercentage,

                storeRequest.FirstPaymentDiscountAmount,

                storeRequest.OriginalFirstPaymentAmount,

                storeRequest.OriginalTotalCommitmentAmount,

                storeRequest.TotalCommitmentDiscountAmount,

                storeRequest.Status,

                storeRequest.CreatedAtUtc,

                CustomerName =
                    user.FirstName + " " + user.LastName,

                CustomerEmail =
                    user.Email,

                CustomerPhone =
                    user.PhoneNumber
            }
        )
        .FirstOrDefaultAsync();


        if (data is null)
        {
            return NotFound(
                "Request not found.");
        }


        // =====================================================
        // VALIDATE PAYMENT MODE
        // =====================================================

        var paymentMode =
            string.IsNullOrWhiteSpace(data.PaymentMode)
                ? "OneTime"
                : data.PaymentMode;


        var allowedPaymentModes = new[]
        {
            "OneTime",
            "Monthly",
            "NoSetup",
            "Annual"
        };


        if (!allowedPaymentModes.Contains(paymentMode))
        {
            return BadRequest(
                "Invalid payment mode.");
        }


        // =====================================================
        // PACKAGE NAME TRANSLATION
        // =====================================================

        var packageName = data.PackageName;


        if (data.PricingPackageId.HasValue)
        {
            var packageTranslation =
                await _dbContext.PricingPackages
                    .AsNoTracking()
                    .Where(x =>
                        x.Id == data.PricingPackageId.Value)
                    .Select(x => new
                    {
                        x.Name,
                        x.NameSv,
                        x.NameAr
                    })
                    .FirstOrDefaultAsync();


            if (packageTranslation is not null &&
                string.Equals(
                    packageTranslation.Name,
                    data.PackageName,
                    StringComparison.Ordinal))
            {
                packageName = culture switch
                {
                    "sv" when
                        !string.IsNullOrWhiteSpace(
                            packageTranslation.NameSv)
                        => packageTranslation.NameSv,

                    "ar" when
                        !string.IsNullOrWhiteSpace(
                            packageTranslation.NameAr)
                        => packageTranslation.NameAr,

                    _ => data.PackageName
                };
            }
        }


        // =====================================================
        // LOCALIZATION
        // =====================================================

        string L(string en, string sv, string ar)
        {
            return culture switch
            {
                "sv" => sv,

                "ar" => ar,

                _ => en
            };
        }


        var currency =
            string.IsNullOrWhiteSpace(data.PackageCurrency)
                ? "kr"
                : data.PackageCurrency;


        string Money(decimal amount)
        {
            return
                $"{amount.ToString("N2", new CultureInfo("sv-SE"))} " +
                currency;
        }


        // =====================================================
        // COMPANY SETTINGS
        // =====================================================

        var companyName =
            _configuration["InvoiceSettings:CompanyName"]
            ?? "EasySystems";


        var companyEmail =
            _configuration["InvoiceSettings:CompanyEmail"]
            ?? "";


        var companyAddress =
            _configuration["InvoiceSettings:CompanyAddress"]
            ?? "";


        var organizationNumber =
            _configuration["InvoiceSettings:OrganizationNumber"]
            ?? "";


        var vatNumber =
            _configuration["InvoiceSettings:VatNumber"]
            ?? "";


        var approvedForFSkatt =
            _configuration.GetValue<bool>(
                "InvoiceSettings:ApprovedForFSkatt",
                false);


        var vatRegistered =
            _configuration.GetValue<bool>(
                "InvoiceSettings:VatRegistered",
                false);


        var vatRate =
            vatRegistered
                ? _configuration.GetValue<decimal>(
                    "InvoiceSettings:VatRate",
                    0.25m)
                : 0m;


        var pricesIncludeVat =
            _configuration.GetValue<bool>(
                "InvoiceSettings:PricesIncludeVat",
                false);


        if (vatRate < 0 || vatRate > 1)
        {
            return BadRequest(
                "Invalid VAT configuration.");
        }


        // =====================================================
        // PAYMENT SETTINGS
        // =====================================================

        var bankgiro =
            _configuration["InvoiceSettings:Bankgiro"]
            ?? "";


        var swish =
            _configuration["InvoiceSettings:Swish"]
            ?? "";


        var iban =
            _configuration["InvoiceSettings:IBAN"]
            ?? "";


        var bic =
            _configuration["InvoiceSettings:BIC"]
            ?? "";


        // =====================================================
        // BUILD INVOICE LINES
        // =====================================================

        var lines = new List<InvoiceLine>();


        void AddLine(
            string description,
            decimal amount)
        {
            lines.Add(new InvoiceLine
            {
                Description = description,

                PackageName = packageName,

                Quantity = 1,

                UnitPrice = amount
            });
        }


        switch (paymentMode)
        {
            // =============================================
            // ONE-TIME PAYMENT
            // =============================================

            case "OneTime":

                if (data.PackagePrice <= 0)
                {
                    return BadRequest(
                        "Invalid package price.");
                }


                AddLine(
                    L(
                        "One-time project payment",
                        "Engångsbetalning för projekt",
                        "دفعة واحدة للمشروع"),

                    data.PackagePrice);

                break;


            // =============================================
            // MONTHLY WITH SETUP FEE
            // =============================================

            case "Monthly":

                if (data.MonthlyPrice <= 0 ||
                    data.SetupFee < 0)
                {
                    return BadRequest(
                        "Invalid monthly pricing.");
                }


                if (data.SetupFee > 0 || data.OriginalSetupFee > 0)
                {
                    AddLine(
                        L(
                            "One-time setup fee",
                            "Startavgift",
                            "رسوم التأسيس"),

                        data.SetupFee);
                }


                AddLine(
                    L(
                        "First monthly subscription",
                        "Första månadsabonnemanget",
                        "الاشتراك الشهري الأول"),

                    data.MonthlyPrice);

                break;


            // =============================================
            // MONTHLY WITHOUT SETUP FEE
            // =============================================

            case "NoSetup":

                if (data.MonthlyPrice <= 0)
                {
                    return BadRequest(
                        "Invalid monthly pricing.");
                }


                AddLine(
                    L(
                        "First monthly subscription",
                        "Första månadsabonnemanget",
                        "الاشتراك الشهري الأول"),

                    data.MonthlyPrice);

                break;


            // =============================================
            // ANNUAL PAYMENT
            // =============================================

            case "Annual":

                if (data.AnnualPrice <= 0 ||
                    data.SetupFee < 0)
                {
                    return BadRequest(
                        "Invalid annual pricing.");
                }


                if (data.SetupFee > 0 || data.OriginalSetupFee > 0)
                {
                    AddLine(
                        L(
                            "One-time setup fee",
                            "Startavgift",
                            "رسوم التأسيس"),

                        data.SetupFee);
                }


                AddLine(
                    L(
                        "First annual subscription",
                        "Första årsabonnemanget",
                        "الاشتراك السنوي الأول"),

                    data.AnnualPrice);

                break;
        }


        // =====================================================
        // CALCULATE TOTALS
        // =====================================================

        var selectedAmount =
            lines.Sum(x => x.Total);


        decimal subtotal;

        decimal vat;

        decimal total;


        if (vatRegistered && pricesIncludeVat)
        {
            total = selectedAmount;

            subtotal = Math.Round(
                total / (1 + vatRate),
                2,
                MidpointRounding.AwayFromZero);


            vat = total - subtotal;
        }
        else
        {
            subtotal = selectedAmount;


            vat = Math.Round(
                subtotal * vatRate,
                2,
                MidpointRounding.AwayFromZero);


            total = subtotal + vat;
        }


        // =====================================================
        // DRAFT REFERENCE
        // =====================================================

        var draftNumber =
            $"DRAFT-{data.Id:D6}";


        var generatedDate =
            DateTime.UtcNow.ToString("yyyy-MM-dd");


        // =====================================================
        // PDF GENERATION
        // =====================================================

        var pdf = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);

                page.Margin(40);

                page.DefaultTextStyle(
                    x => x.FontSize(11));


                if (culture == "ar")
                {
                    page.ContentFromRightToLeft();
                }


                // =============================================
                // HEADER
                // =============================================

                page.Header().Column(col =>
                {
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Column(left =>
                        {
                            left.Item()
                                .Text(companyName)
                                .FontSize(28)
                                .Bold()
                                .FontColor(
                                    Colors.Blue.Medium);


                            left.Item()
                                .Text(
                                    L(
                                        "Professional digital solutions",
                                        "Professionella digitala lösningar",
                                        "حلول رقمية احترافية"))
                                .FontSize(10)
                                .FontColor(
                                    Colors.Grey.Darken1);


                            if (!string.IsNullOrWhiteSpace(
                                    companyAddress))
                            {
                                left.Item()
                                    .Text(companyAddress)
                                    .FontSize(10);
                            }


                            if (!string.IsNullOrWhiteSpace(
                                    companyEmail))
                            {
                                left.Item()
                                    .Text(companyEmail)
                                    .FontSize(10);
                            }


                            if (!string.IsNullOrWhiteSpace(
                                    organizationNumber))
                            {
                                left.Item()
                                    .Text(
                                        $"{L("Organization number", "Organisationsnummer", "رقم المنشأة")}: " +
                                        organizationNumber)
                                    .FontSize(10);
                            }


                            if (vatRegistered &&
                                !string.IsNullOrWhiteSpace(
                                    vatNumber))
                            {
                                left.Item()
                                    .Text($"VAT: {vatNumber}")
                                    .FontSize(10);
                            }


                            if (approvedForFSkatt)
                            {
                                left.Item()
                                    .Text(
                                        "Godkänd för F-skatt")
                                    .FontSize(10);
                            }
                        });


                        row.ConstantItem(185).Column(right =>
                        {
                            right.Item()
                                .AlignRight()
                                .Text(
                                    L(
                                        "INVOICE DRAFT",
                                        "FAKTURAUTKAST",
                                        "مسودة فاتورة"))
                                .FontSize(21)
                                .Bold();


                            right.Item()
                                .AlignRight()
                                .Text(draftNumber)
                                .FontColor(
                                    Colors.Grey.Darken1);


                            right.Item()
                                .AlignRight()
                                .Text(
                                    L(
                                        "Not payable",
                                        "Ej för betalning",
                                        "غير مستحقة للدفع"))
                                .FontSize(10)
                                .FontColor(
                                    Colors.Red.Medium);
                        });
                    });


                    col.Item()
                        .PaddingTop(20)
                        .LineHorizontal(1)
                        .LineColor(
                            Colors.Grey.Lighten2);
                });


                // =============================================
                // CONTENT
                // =============================================

                page.Content()
                    .PaddingVertical(22)
                    .Column(col =>
                    {
                        col.Spacing(16);


                        // =====================================
                        // CUSTOMER AND REQUEST
                        // =====================================

                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Column(left =>
                            {
                                left.Spacing(3);


                                left.Item()
                                    .Text(
                                        L(
                                            "Customer",
                                            "Kund",
                                            "العميل"))
                                    .Bold()
                                    .FontSize(14);


                                left.Item()
                                    .Text(data.CustomerName);


                                left.Item()
                                    .Text(data.CustomerEmail);


                                left.Item()
                                    .Text(
                                        data.CustomerPhone
                                        ?? "");
                            });


                            row.RelativeItem().Column(right =>
                            {
                                right.Spacing(3);


                                right.Item()
                                    .Text(
                                        L(
                                            "Request details",
                                            "Förfrågningsuppgifter",
                                            "تفاصيل الطلب"))
                                    .Bold()
                                    .FontSize(14);


                                right.Item()
                                    .Text(
                                        $"{L("Date", "Datum", "التاريخ")}: " +
                                        generatedDate);


                                right.Item()
                                    .Text(
                                        $"{L("Request ID", "Förfrågnings-ID", "رقم الطلب")}: " +
                                        $"#{data.Id}");


                                right.Item()
                                    .Text(
                                        $"{L("Status", "Status", "الحالة")}: " +
                                        TranslateStatus(
                                            data.Status,
                                            culture));
                            });
                        });


                        // =====================================
                        // SERVICE DETAILS
                        // =====================================

                        col.Item()
                            .Background(
                                Colors.Grey.Lighten4)
                            .Padding(12)
                            .Column(details =>
                            {
                                details.Spacing(5);


                                details.Item()
                                    .Text(
                                        $"{L("Project", "Projekt", "المشروع")}: " +
                                        data.StoreName)
                                    .Bold();


                                details.Item()
                                    .Text(
                                        $"{L("Business", "Verksamhet", "النشاط")}: " +
                                        data.BusinessType);


                                details.Item()
                                    .Text(
                                        $"{L("Service", "Tjänst", "الخدمة")}: " +
                                        TranslateService(
                                            data.ServiceType,
                                            culture));


                                details.Item()
                                    .Text(
                                        $"{L("Package", "Paket", "الباقة")}: " +
                                        packageName);


                                details.Item()
                                    .Text(
                                        $"{L("Payment option", "Betalningsalternativ", "طريقة الدفع")}: " +
                                        TranslatePaymentMode(
                                            paymentMode,
                                            culture));
                            });


                        // =====================================
                        // INVOICE TABLE
                        // =====================================

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(3);

                                columns.RelativeColumn(2);

                                columns.RelativeColumn(1);

                                columns.RelativeColumn(2);
                            });


                            table.Header(header =>
                            {
                                header.Cell()
                                    .Element(HeaderCell)
                                    .Text(
                                        L(
                                            "Description",
                                            "Beskrivning",
                                            "الوصف"));


                                header.Cell()
                                    .Element(HeaderCell)
                                    .Text(
                                        L(
                                            "Package",
                                            "Paket",
                                            "الباقة"));


                                header.Cell()
                                    .Element(HeaderCell)
                                    .AlignRight()
                                    .Text(
                                        L(
                                            "Qty",
                                            "Antal",
                                            "الكمية"));


                                header.Cell()
                                    .Element(HeaderCell)
                                    .AlignRight()
                                    .Text(
                                        L(
                                            "Amount",
                                            "Belopp",
                                            "المبلغ"));
                            });


                            foreach (var line in lines)
                            {
                                table.Cell()
                                    .Element(Cell)
                                    .Text(line.Description);


                                table.Cell()
                                    .Element(Cell)
                                    .Text(line.PackageName);


                                table.Cell()
                                    .Element(Cell)
                                    .AlignRight()
                                    .Text(
                                        line.Quantity.ToString());


                                table.Cell()
                                    .Element(Cell)
                                    .AlignRight()
                                    .Text(
                                        Money(line.Total));
                            }
                        });


                        if (vatRegistered && pricesIncludeVat)
                        {
                            col.Item().Text(L(
                                "Table amounts include VAT; subtotal below excludes VAT.",
                                "Tabellbeloppen inkluderar moms; delsumman nedan är exklusive moms.",
                                "مبالغ الجدول تشمل الضريبة، والمجموع الفرعي أدناه لا يشملها.")).FontSize(9);
                        }

                        // =====================================
                        // TOTALS
                        // =====================================

                        col.Item()
                            .AlignRight()
                            .Width(280)
                            .Column(totalCol =>
                            {
                                totalCol.Spacing(7);


                                totalCol.Item().Row(row =>
                                {
                                    row.RelativeItem()
                                        .Text(
                                            L(
                                                "Subtotal",
                                                "Delsumma",
                                                "المجموع الفرعي"));


                                    row.ConstantItem(130)
                                        .AlignRight()
                                        .Text(
                                            Money(subtotal));
                                });


                                if (vatRegistered)
                                {
                                    totalCol.Item().Row(row =>
                                    {
                                        row.RelativeItem()
                                            .Text(
                                                $"{L("VAT", "Moms", "الضريبة")} " +
                                                $"{vatRate * 100:0.##}%");


                                        row.ConstantItem(130)
                                            .AlignRight()
                                            .Text(
                                                Money(vat));
                                    });
                                }


                                totalCol.Item()
                                    .PaddingTop(5)
                                    .LineHorizontal(1)
                                    .LineColor(
                                        Colors.Grey.Lighten2);


                                totalCol.Item().Row(row =>
                                {
                                    row.RelativeItem()
                                        .Text(
                                            L(
                                                "Estimated total",
                                                "Beräknat totalbelopp",
                                                "الإجمالي المتوقع"))
                                        .Bold()
                                        .FontSize(13);


                                    row.ConstantItem(130)
                                        .AlignRight()
                                        .Text(
                                            Money(total))
                                        .Bold()
                                        .FontSize(15);
                                });
                            });


                        // =====================================
                        // VAT INFORMATION
                        // =====================================

                        if (!vatRegistered)
                        {
                            col.Item()
                                .Text(
                                    L(
                                        "No VAT has been charged.",
                                        "Ingen moms har debiterats.",
                                        "لم تتم إضافة ضريبة القيمة المضافة."))
                                .FontSize(10)
                                .FontColor(
                                    Colors.Grey.Darken1);
                        }


                        // =====================================
                        // SAVED PROMOTION AND DISCOUNT DETAILS
                        // =====================================

                        if (data.IsPromotionApplied ||
                            data.OriginalPackagePrice > data.PackagePrice ||
                            data.OriginalSetupFee > data.SetupFee)
                        {
                            col.Item()
                                .Background(Colors.Green.Lighten5)
                                .Padding(12)
                                .Column(discountCol =>
                                {
                                    discountCol.Spacing(5);
                                    discountCol.Item().Text(L(
                                        "Discount details", "Rabattuppgifter", "تفاصيل الخصم")).Bold();

                                    void ShowSaving(string label, decimal? original, decimal current, int? percentage = null)
                                    {
                                        if (!original.HasValue || original.Value <= current)
                                            return;

                                        var percentText = percentage.HasValue && percentage.Value > 0
                                            ? $" ({percentage.Value}%)" : "";
                                        discountCol.Item().Text($"{label}: {Money(original.Value)} → {Money(current)}");
                                        discountCol.Item().Text(
                                            $"{L("Savings", "Besparing", "التوفير")}: {Money(original.Value - current)}{percentText}");
                                    }

                                    var packageLabel = paymentMode switch
                                    {
                                        "Monthly" or "NoSetup" => L("Monthly subscription", "Månadsabonnemang", "الاشتراك الشهري"),
                                        "Annual" => L("Annual subscription", "Årsabonnemang", "الاشتراك السنوي"),
                                        _ => L("Package price", "Paketpris", "سعر الباقة")
                                    };
                                    ShowSaving(packageLabel, data.OriginalPackagePrice, data.PackagePrice, data.DiscountPercentage);
                                    ShowSaving(L("Setup fee", "Startavgift", "رسوم التأسيس"),
                                        data.OriginalSetupFee, data.SetupFee, data.SetupDiscountPercentage);
                                    ShowSaving(L("First payment", "Första betalningen", "الدفعة الأولى"),
                                        data.OriginalFirstPaymentAmount, selectedAmount);
                                    if (data.TotalCommitmentAmount.HasValue)
                                        ShowSaving(L("Total commitment value", "Totalt avtalsvärde", "إجمالي قيمة الالتزام"),
                                            data.OriginalTotalCommitmentAmount, data.TotalCommitmentAmount.Value);

                                    if (data.IsPromotionApplied && data.PromotionStartsAtUtc.HasValue)
                                        discountCol.Item().Text($"{L("Offer start (UTC)", "Erbjudandets start (UTC)", "بداية العرض (UTC)")}: {data.PromotionStartsAtUtc.Value:yyyy-MM-dd HH:mm}");
                                    if (data.IsPromotionApplied && data.PromotionEndsAtUtc.HasValue)
                                        discountCol.Item().Text($"{L("Offer end (UTC)", "Erbjudandets slut (UTC)", "نهاية العرض (UTC)")}: {data.PromotionEndsAtUtc.Value:yyyy-MM-dd HH:mm}");

                                    discountCol.Item().Text(vatRegistered && !pricesIncludeVat
                                        ? L("Discount amounts exclude VAT.", "Rabattbeloppen är exklusive moms.", "مبالغ الخصم لا تشمل الضريبة.")
                                        : vatRegistered
                                            ? L("Discount amounts include VAT.", "Rabattbeloppen är inklusive moms.", "مبالغ الخصم تشمل الضريبة.")
                                            : L("No VAT charged on these amounts.", "Ingen moms debiteras på dessa belopp.", "لا تضاف ضريبة إلى هذه المبالغ.")).FontSize(9);
                                });
                        }


                        // =====================================
                        // SUBSCRIPTION TERMS
                        // =====================================

                        if (paymentMode != "OneTime")
                        {
                            col.Item()
                                .Background(
                                    Colors.Blue.Lighten5)
                                .Padding(14)
                                .Column(terms =>
                                {
                                    terms.Spacing(6);


                                    terms.Item()
                                        .Text(
                                            L(
                                                "Subscription terms",
                                                "Abonnemangsvillkor",
                                                "شروط الاشتراك"))
                                        .Bold()
                                        .FontSize(13);


                                    if (paymentMode == "Monthly" ||
                                        paymentMode == "NoSetup")
                                    {
                                        terms.Item()
                                            .Text(
                                                $"{L("Monthly subscription", "Månadsabonnemang", "الاشتراك الشهري")}: " +
                                                Money(data.MonthlyPrice));
                                    }


                                    if (paymentMode == "Annual")
                                    {
                                        terms.Item()
                                            .Text(
                                                $"{L("Annual subscription", "Årsabonnemang", "الاشتراك السنوي")}: " +
                                                Money(data.AnnualPrice));
                                    }


                                    terms.Item()
                                        .Text(
                                            $"{L("Setup fee", "Startavgift", "رسوم التأسيس")}: " +
                                            Money(data.SetupFee));


                                    var commitmentText =
                                        data.CommitmentMonths > 0
                                            ? $"{data.CommitmentMonths} " +
                                              L(
                                                  "months",
                                                  "månader",
                                                  "شهر")
                                            : L(
                                                "No fixed commitment",
                                                "Ingen bindningstid",
                                                "بدون مدة التزام");


                                    terms.Item()
                                        .Text(
                                            $"{L("Commitment", "Bindningstid", "مدة الالتزام")}: " +
                                            commitmentText);


                                    if (data.TotalCommitmentAmount.HasValue)
                                    {
                                        terms.Item()
                                            .Text(
                                                $"{L("Total commitment value", "Totalt avtalsvärde", "إجمالي قيمة الالتزام")}: " +
                                                Money(
                                                    data.TotalCommitmentAmount.Value))
                                            .Bold();


                                        terms.Item()
                                            .Text(
                                                L(
                                                    "The total commitment value is not an additional amount payable on this draft.",
                                                    "Det totala avtalsvärdet är inte ett extra belopp att betala enligt detta utkast.",
                                                    "إجمالي قيمة الالتزام ليس مبلغًا إضافيًا مستحقًا في هذه المسودة."))
                                            .FontSize(9);
                                    }


                                    if (data.FreeTrialDays > 0)
                                    {
                                        terms.Item()
                                            .Text(
                                                $"{L("Free trial", "Gratis provperiod", "التجربة المجانية")}: " +
                                                $"{data.FreeTrialDays} " +
                                                L(
                                                    "days",
                                                    "dagar",
                                                    "يوم"));


                                        terms.Item()
                                            .Text(
                                                L(
                                                    "Amounts are shown before any free trial adjustment. The billing start date has not been determined.",
                                                    "Beloppen visas före eventuell justering för provperioden. Faktureringens startdatum är inte fastställt.",
                                                    "المبالغ معروضة قبل احتساب التجربة المجانية، ولم يتم تحديد تاريخ بدء الفوترة."))
                                            .FontSize(9);
                                    }
                                });
                        }


                        // =====================================
                        // PAYMENT INFORMATION
                        // =====================================

                        col.Item()
                            .Border(1)
                            .BorderColor(
                                Colors.Grey.Lighten2)
                            .Padding(14)
                            .Column(payment =>
                            {
                                payment.Spacing(5);


                                payment.Item()
                                    .Text(
                                        L(
                                            "Payment information",
                                            "Betalningsinformation",
                                            "معلومات الدفع"))
                                    .Bold();


                                payment.Item()
                                    .Text(
                                        L(
                                            "This document is a draft. Do not make a payment until an official invoice has been issued.",
                                            "Detta dokument är ett utkast. Betala inte förrän en slutlig faktura har utfärdats.",
                                            "هذا المستند مسودة. لا تقم بالدفع حتى يتم إصدار فاتورة نهائية."))
                                    .FontSize(10);


                                if (!string.IsNullOrWhiteSpace(
                                        bankgiro))
                                {
                                    payment.Item()
                                        .Text(
                                            $"Bankgiro: {bankgiro}");
                                }


                                if (!string.IsNullOrWhiteSpace(
                                        swish))
                                {
                                    payment.Item()
                                        .Text(
                                            $"Swish: {swish}");
                                }


                                if (!string.IsNullOrWhiteSpace(
                                        iban))
                                {
                                    payment.Item()
                                        .Text(
                                            $"IBAN: {iban}");
                                }


                                if (!string.IsNullOrWhiteSpace(
                                        bic))
                                {
                                    payment.Item()
                                        .Text(
                                            $"BIC: {bic}");
                                }
                            });
                    });


                // =============================================
                // FOOTER
                // =============================================

                page.Footer()
                    .Column(footer =>
                    {
                        footer.Item()
                            .AlignCenter()
                            .Text(
                                $"© {companyName} • " +
                                L(
                                    "Thank you for choosing us",
                                    "Tack för att du väljer oss",
                                    "شكرًا لاختيارك خدماتنا"))
                            .FontSize(10)
                            .FontColor(
                                Colors.Grey.Darken1);


                        footer.Item()
                            .AlignCenter()
                            .Text(text =>
                            {
                                text.Span(
                                    L(
                                        "Page ",
                                        "Sida ",
                                        "صفحة "));

                                text.CurrentPageNumber();

                                text.Span(" / ");

                                text.TotalPages();
                            });
                    });
            });
        })
        .GeneratePdf();


        return File(
            pdf,
            "application/pdf",
            $"{draftNumber}-{culture}.pdf");
    }


    // =========================================================
    // SERVICE TRANSLATION
    // =========================================================

    private static string TranslateService(
        string serviceType,
        string culture)
    {
        return culture switch
        {
            "sv" => serviceType switch
            {
                "Website" => "Hemsida",

                "Restaurant" => "Restaurangsystem",

                "Booking" => "Bokningssystem",

                "Webshop" => "Webbutik",

                _ => serviceType
            },

            "ar" => serviceType switch
            {
                "Website" => "موقع إلكتروني",

                "Restaurant" => "نظام المطاعم",

                "Booking" => "نظام الحجوزات",

                "Webshop" => "متجر إلكتروني",

                _ => serviceType
            },

            _ => serviceType switch
            {
                "Website" => "Website",

                "Restaurant" => "Restaurant system",

                "Booking" => "Booking system",

                "Webshop" => "Online store",

                _ => serviceType
            }
        };
    }


    // =========================================================
    // PAYMENT MODE TRANSLATION
    // =========================================================

    private static string TranslatePaymentMode(
        string paymentMode,
        string culture)
    {
        return culture switch
        {
            "sv" => paymentMode switch
            {
                "OneTime" => "Engångsbetalning",

                "Monthly" =>
                    "Månadsbetalning med startavgift",

                "NoSetup" =>
                    "Månadsbetalning utan startavgift",

                "Annual" => "Årsabonnemang",

                _ => paymentMode
            },

            "ar" => paymentMode switch
            {
                "OneTime" => "دفعة واحدة",

                "Monthly" =>
                    "اشتراك شهري مع رسوم تأسيس",

                "NoSetup" =>
                    "اشتراك شهري بدون رسوم تأسيس",

                "Annual" => "اشتراك سنوي",

                _ => paymentMode
            },

            _ => paymentMode switch
            {
                "OneTime" => "One-time payment",

                "Monthly" =>
                    "Monthly with setup fee",

                "NoSetup" =>
                    "Monthly without setup fee",

                "Annual" => "Annual subscription",

                _ => paymentMode
            }
        };
    }


    // =========================================================
    // STATUS TRANSLATION
    // =========================================================

    private static string TranslateStatus(
        string status,
        string culture)
    {
        if (culture == "sv")
        {
            return status switch
            {
                "Pending" => "Väntar",

                "In Review" => "Under granskning",

                "Approved" => "Godkänd",

                "In Progress" => "Pågår",

                "Completed" => "Slutförd",

                "Rejected" => "Avslagen",

                _ => status
            };
        }


        if (culture == "ar")
        {
            return status switch
            {
                "Pending" => "بانتظار المراجعة",

                "In Review" => "قيد المراجعة",

                "Approved" => "تمت الموافقة",

                "In Progress" => "قيد التنفيذ",

                "Completed" => "مكتمل",

                "Rejected" => "مرفوض",

                _ => status
            };
        }


        return status;
    }


    // =========================================================
    // CULTURE
    // =========================================================

    private static string NormalizeCulture(
        string? culture)
    {
        return culture?
            .Trim()
            .ToLowerInvariant() switch
        {
            "sv" => "sv",

            "ar" => "ar",

            _ => "en"
        };
    }


    // =========================================================
    // PDF CELLS
    // =========================================================

    private static IContainer HeaderCell(
        IContainer container)
    {
        return container
            .Background(
                Colors.Blue.Medium)

            .DefaultTextStyle(
                x => x
                    .FontColor(Colors.White)
                    .Bold())

            .Padding(8);
    }


    private static IContainer Cell(
        IContainer container)
    {
        return container
            .BorderBottom(1)

            .BorderColor(
                Colors.Grey.Lighten2)

            .Padding(8);
    }


    // =========================================================
    // INVOICE LINE MODEL
    // =========================================================

    private class InvoiceLine
    {
        public string Description { get; set; } = "";

        public string PackageName { get; set; } = "";

        public int Quantity { get; set; } = 1;

        public decimal UnitPrice { get; set; }

        public decimal Total =>
            Quantity * UnitPrice;
    }
}
