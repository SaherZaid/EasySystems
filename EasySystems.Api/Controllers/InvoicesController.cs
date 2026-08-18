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

    public InvoicesController(AppDbContext dbContext)
    {
        _dbContext = dbContext;

        QuestPDF.Settings.License =
            LicenseType.Community;
    }


    // =========================================================
    // GENERATE INVOICE
    // =========================================================

    [HttpGet("request/{requestId:int}")]
    public async Task<IActionResult> GenerateInvoice(
        int requestId,
        [FromQuery] string culture = "en")
    {
        culture =
            NormalizeCulture(culture);


        var data =
            await (
                from storeRequest
                    in _dbContext.StoreRequests

                join user
                    in _dbContext.UserAccounts

                on storeRequest.UserAccountId
                    equals user.Id

                where storeRequest.Id ==
                      requestId

                select new
                {
                    storeRequest.Id,

                    storeRequest.PricingPackageId,

                    storeRequest.StoreName,

                    storeRequest.BusinessType,

                    storeRequest.PackageName,

                    storeRequest.PackagePrice,

                    storeRequest.OriginalPackagePrice,

                    storeRequest.DiscountPercentage,

                    storeRequest.PackageCurrency,

                    storeRequest.Status,

                    storeRequest.CreatedAtUtc,

                    CustomerName =
                        user.FirstName +
                        " " +
                        user.LastName,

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
        // PACKAGE TRANSLATION
        // =====================================================

        string packageName =
            data.PackageName;


        if (data.PricingPackageId.HasValue)
        {
            var packageTranslation =
                await _dbContext.PricingPackages

                    .Where(
                        x =>
                            x.Id ==
                            data.PricingPackageId.Value)

                    .Select(
                        x => new
                        {
                            x.Name,

                            x.NameSv,

                            x.NameAr
                        })

                    .FirstOrDefaultAsync();


            if (packageTranslation is not null)
            {
                packageName =
                    culture switch
                    {
                        "sv" =>
                            !string.IsNullOrWhiteSpace(
                                packageTranslation.NameSv)
                                ? packageTranslation.NameSv
                                : packageTranslation.Name,

                        "ar" =>
                            !string.IsNullOrWhiteSpace(
                                packageTranslation.NameAr)
                                ? packageTranslation.NameAr
                                : packageTranslation.Name,

                        _ =>
                            packageTranslation.Name
                    };
            }
        }


        // =====================================================
        // PRICE SNAPSHOT
        // =====================================================

        /*
         * أهم تعديل هنا:
         *
         * نستخدم السعر المحفوظ داخل الطلب نفسه.
         *
         * ما نستخدم سعر الباقة الحالي.
         */
        var price =
            data.PackagePrice;


        var currency =
            string.IsNullOrWhiteSpace(
                data.PackageCurrency)
                ? "kr"
                : data.PackageCurrency;


        // =====================================================
        // VAT
        // =====================================================

        var vatRate =
            0.25m;


        var vat =
            price * vatRate;


        var total =
            price + vat;


        // =====================================================
        // INVOICE NUMBER
        // =====================================================

        var invoiceNumber =
            $"INV-{DateTime.UtcNow:yyyyMMdd}-{data.Id:D4}";


        // =====================================================
        // TRANSLATIONS
        // =====================================================

        var text =
            GetInvoiceText(culture);


        // =====================================================
        // PDF
        // =====================================================

        var pdf =
            Document.Create(
                container =>
                {
                    container.Page(
                        page =>
                        {
                            page.Size(
                                PageSizes.A4);


                            page.Margin(
                                40);


                            page.DefaultTextStyle(
                                x =>
                                    x.FontSize(11));


                            // =================================
                            // HEADER
                            // =================================

                            page.Header()
                                .Column(
                                    col =>
                                    {
                                        col.Item()
                                            .Row(
                                                row =>
                                                {
                                                    row.RelativeItem()
                                                        .Column(
                                                            left =>
                                                            {
                                                                left.Item()
                                                                    .Text("EasySystems")
                                                                    .FontSize(28)
                                                                    .Bold()
                                                                    .FontColor(
                                                                        Colors.Blue.Medium);


                                                                left.Item()
                                                                    .Text(
                                                                        text.CompanySubtitle)
                                                                    .FontSize(10)
                                                                    .FontColor(
                                                                        Colors.Grey.Darken1);
                                                            });


                                                    row.ConstantItem(180)
                                                        .Column(
                                                            right =>
                                                            {
                                                                right.Item()
                                                                    .AlignRight()
                                                                    .Text(
                                                                        text.Invoice)
                                                                    .FontSize(26)
                                                                    .Bold();


                                                                right.Item()
                                                                    .AlignRight()
                                                                    .Text(
                                                                        invoiceNumber)
                                                                    .FontColor(
                                                                        Colors.Grey.Darken1);
                                                            });
                                                });


                                        col.Item()
                                            .PaddingTop(20)
                                            .LineHorizontal(1)
                                            .LineColor(
                                                Colors.Grey.Lighten2);
                                    });


                            // =================================
                            // CONTENT
                            // =================================

                            page.Content()
                                .PaddingVertical(25)
                                .Column(
                                    col =>
                                    {
                                        col.Spacing(
                                            20);


                                        // =====================
                                        // CUSTOMER / DETAILS
                                        // =====================

                                        col.Item()
                                            .Row(
                                                row =>
                                                {
                                                    row.RelativeItem()
                                                        .Column(
                                                            left =>
                                                            {
                                                                left.Item()
                                                                    .Text(
                                                                        text.BillTo)
                                                                    .Bold()
                                                                    .FontSize(14);


                                                                left.Item()
                                                                    .Text(
                                                                        data.CustomerName);


                                                                left.Item()
                                                                    .Text(
                                                                        data.CustomerEmail);


                                                                left.Item()
                                                                    .Text(
                                                                        data.CustomerPhone);
                                                            });


                                                    row.RelativeItem()
                                                        .Column(
                                                            right =>
                                                            {
                                                                right.Item()
                                                                    .Text(
                                                                        text.InvoiceDetails)
                                                                    .Bold()
                                                                    .FontSize(14);


                                                                right.Item()
                                                                    .Text(
                                                                        $"{text.Date}: {DateTime.UtcNow:yyyy-MM-dd}");


                                                                right.Item()
                                                                    .Text(
                                                                        $"{text.RequestId}: #{data.Id}");


                                                                right.Item()
                                                                    .Text(
                                                                        $"{text.Status}: {TranslateStatus(data.Status, culture)}");
                                                            });
                                                });


                                        // =====================
                                        // TABLE
                                        // =====================

                                        col.Item()
                                            .Table(
                                                table =>
                                                {
                                                    table.ColumnsDefinition(
                                                        columns =>
                                                        {
                                                            columns.RelativeColumn(3);

                                                            columns.RelativeColumn(2);

                                                            columns.RelativeColumn(1);

                                                            columns.RelativeColumn(1);
                                                        });


                                                    table.Header(
                                                        header =>
                                                        {
                                                            header.Cell()
                                                                .Element(
                                                                    HeaderCell)
                                                                .Text(
                                                                    text.Description);


                                                            header.Cell()
                                                                .Element(
                                                                    HeaderCell)
                                                                .Text(
                                                                    text.Package);


                                                            header.Cell()
                                                                .Element(
                                                                    HeaderCell)
                                                                .AlignRight()
                                                                .Text(
                                                                    text.Quantity);


                                                            header.Cell()
                                                                .Element(
                                                                    HeaderCell)
                                                                .AlignRight()
                                                                .Text(
                                                                    text.Price);
                                                        });


                                                    table.Cell()
                                                        .Element(Cell)
                                                        .Text(
                                                            $"{data.StoreName} - {data.BusinessType}");


                                                    table.Cell()
                                                        .Element(Cell)
                                                        .Text(
                                                            packageName);


                                                    table.Cell()
                                                        .Element(Cell)
                                                        .AlignRight()
                                                        .Text("1");


                                                    table.Cell()
                                                        .Element(Cell)
                                                        .AlignRight()
                                                        .Text(
                                                            $"{price:N0} {currency}");
                                                });


                                        // =====================
                                        // TOTALS
                                        // =====================

                                        col.Item()
                                            .AlignRight()
                                            .Width(250)
                                            .Column(
                                                totalCol =>
                                                {
                                                    totalCol.Item()
                                                        .Row(
                                                            row =>
                                                            {
                                                                row.RelativeItem()
                                                                    .Text(
                                                                        text.Subtotal);


                                                                row.ConstantItem(100)
                                                                    .AlignRight()
                                                                    .Text(
                                                                        $"{price:N0} {currency}");
                                                            });


                                                    totalCol.Item()
                                                        .Row(
                                                            row =>
                                                            {
                                                                row.RelativeItem()
                                                                    .Text(
                                                                        text.Vat);


                                                                row.ConstantItem(100)
                                                                    .AlignRight()
                                                                    .Text(
                                                                        $"{vat:N0} {currency}");
                                                            });


                                                    totalCol.Item()
                                                        .PaddingTop(8)
                                                        .LineHorizontal(1)
                                                        .LineColor(
                                                            Colors.Grey.Lighten2);


                                                    totalCol.Item()
                                                        .PaddingTop(8)
                                                        .Row(
                                                            row =>
                                                            {
                                                                row.RelativeItem()
                                                                    .Text(
                                                                        text.Total)
                                                                    .Bold()
                                                                    .FontSize(14);


                                                                row.ConstantItem(100)
                                                                    .AlignRight()
                                                                    .Text(
                                                                        $"{total:N0} {currency}")
                                                                    .Bold()
                                                                    .FontSize(14);
                                                            });
                                                });


                                        // =====================
                                        // DISCOUNT
                                        // =====================

                                        if (data.DiscountPercentage.HasValue &&
                                            data.DiscountPercentage.Value > 0)
                                        {
                                            col.Item()
                                                .Background(
                                                    Colors.Green.Lighten5)
                                                .Padding(12)
                                                .Column(
                                                    discountCol =>
                                                    {
                                                        discountCol.Item()
                                                            .Text(
                                                                $"{text.Discount}: {data.DiscountPercentage.Value}%")
                                                            .Bold();


                                                        if (data.OriginalPackagePrice.HasValue)
                                                        {
                                                            var saving =
                                                                data.OriginalPackagePrice.Value -
                                                                data.PackagePrice;


                                                            discountCol.Item()
                                                                .Text(
                                                                    $"{text.YouSaved}: {saving:N0} {currency}");
                                                        }
                                                    });
                                        }


                                        // =====================
                                        // PAYMENT INFORMATION
                                        // =====================

                                        col.Item()
                                            .PaddingTop(20)
                                            .Background(
                                                Colors.Blue.Lighten5)
                                            .Padding(16)
                                            .Column(
                                                note =>
                                                {
                                                    note.Item()
                                                        .Text(
                                                            text.PaymentInformation)
                                                        .Bold();


                                                    note.Item()
                                                        .Text(
                                                            text.PaymentInformationText);
                                                });
                                    });


                            // =================================
                            // FOOTER
                            // =================================

                            page.Footer()
                                .AlignCenter()
                                .Text(
                                    $"© EasySystems • {text.ThankYou}")
                                .FontSize(10)
                                .FontColor(
                                    Colors.Grey.Darken1);
                        });
                })
            .GeneratePdf();


        return File(
            pdf,
            "application/pdf",
            $"{invoiceNumber}.pdf");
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
                "Pending" =>
                    "Väntar",

                "In Review" =>
                    "Under granskning",

                "Approved" =>
                    "Godkänd",

                "In Progress" =>
                    "Pågår",

                "Completed" =>
                    "Slutförd",

                "Rejected" =>
                    "Avslagen",

                _ =>
                    status
            };
        }


        if (culture == "ar")
        {
            return status switch
            {
                "Pending" =>
                    "بانتظار المراجعة",

                "In Review" =>
                    "قيد المراجعة",

                "Approved" =>
                    "تمت الموافقة",

                "In Progress" =>
                    "قيد التنفيذ",

                "Completed" =>
                    "مكتمل",

                "Rejected" =>
                    "مرفوض",

                _ =>
                    status
            };
        }


        return status;
    }


    // =========================================================
    // CULTURE
    // =========================================================

    private static string NormalizeCulture(
        string culture)
    {
        culture =
            culture
                .Trim()
                .ToLowerInvariant();


        return culture switch
        {
            "sv" => "sv",

            "ar" => "ar",

            _ => "en"
        };
    }


    // =========================================================
    // INVOICE TEXT
    // =========================================================

    private static InvoiceText GetInvoiceText(
        string culture)
    {
        return culture switch
        {
            "sv" =>
                new InvoiceText
                {
                    CompanySubtitle =
                        "Professionella lösningar för webbutiker",

                    Invoice =
                        "FAKTURA",

                    BillTo =
                        "Faktureras till",

                    InvoiceDetails =
                        "Fakturauppgifter",

                    Date =
                        "Datum",

                    RequestId =
                        "Förfrågnings-ID",

                    Status =
                        "Status",

                    Description =
                        "Beskrivning",

                    Package =
                        "Paket",

                    Quantity =
                        "Antal",

                    Price =
                        "Pris",

                    Subtotal =
                        "Delsumma",

                    Vat =
                        "Moms 25%",

                    Total =
                        "Totalt",

                    Discount =
                        "Rabatt",

                    YouSaved =
                        "Du sparade",

                    PaymentInformation =
                        "Betalningsinformation",

                    PaymentInformationText =
                        "Betalningsuppgifter kan läggas till här senare, till exempel Bankgiro, Swish, Stripe eller manuell fakturabetalning.",

                    ThankYou =
                        "Tack för att du väljer oss"
                },


            "ar" =>
                new InvoiceText
                {
                    CompanySubtitle =
                        "حلول احترافية للمتاجر الإلكترونية",

                    Invoice =
                        "فاتورة",

                    BillTo =
                        "الفاتورة إلى",

                    InvoiceDetails =
                        "تفاصيل الفاتورة",

                    Date =
                        "التاريخ",

                    RequestId =
                        "رقم الطلب",

                    Status =
                        "الحالة",

                    Description =
                        "الوصف",

                    Package =
                        "الباقة",

                    Quantity =
                        "الكمية",

                    Price =
                        "السعر",

                    Subtotal =
                        "المجموع الفرعي",

                    Vat =
                        "ضريبة القيمة المضافة 25%",

                    Total =
                        "الإجمالي",

                    Discount =
                        "الخصم",

                    YouSaved =
                        "وفرت",

                    PaymentInformation =
                        "معلومات الدفع",

                    PaymentInformationText =
                        "يمكن إضافة معلومات الدفع هنا لاحقاً، مثل Bankgiro أو Swish أو Stripe أو الدفع اليدوي عبر الفاتورة.",

                    ThankYou =
                        "شكراً لاختيارك EasySystems"
                },


            _ =>
                new InvoiceText
                {
                    CompanySubtitle =
                        "Professional Online Store Solutions",

                    Invoice =
                        "INVOICE",

                    BillTo =
                        "Bill To",

                    InvoiceDetails =
                        "Invoice Details",

                    Date =
                        "Date",

                    RequestId =
                        "Request ID",

                    Status =
                        "Status",

                    Description =
                        "Description",

                    Package =
                        "Package",

                    Quantity =
                        "Qty",

                    Price =
                        "Price",

                    Subtotal =
                        "Subtotal",

                    Vat =
                        "VAT 25%",

                    Total =
                        "Total",

                    Discount =
                        "Discount",

                    YouSaved =
                        "You saved",

                    PaymentInformation =
                        "Payment Information",

                    PaymentInformationText =
                        "Payment details can be added here later, for example Bankgiro, Swish, Stripe, or manual invoice payment.",

                    ThankYou =
                        "Thank you for your business"
                }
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
                x =>
                    x
                        .FontColor(
                            Colors.White)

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
    // TRANSLATION MODEL
    // =========================================================

    private class InvoiceText
    {
        public string CompanySubtitle { get; set; } = "";

        public string Invoice { get; set; } = "";

        public string BillTo { get; set; } = "";

        public string InvoiceDetails { get; set; } = "";

        public string Date { get; set; } = "";

        public string RequestId { get; set; } = "";

        public string Status { get; set; } = "";

        public string Description { get; set; } = "";

        public string Package { get; set; } = "";

        public string Quantity { get; set; } = "";

        public string Price { get; set; } = "";

        public string Subtotal { get; set; } = "";

        public string Vat { get; set; } = "";

        public string Total { get; set; } = "";

        public string Discount { get; set; } = "";

        public string YouSaved { get; set; } = "";

        public string PaymentInformation { get; set; } = "";

        public string PaymentInformationText { get; set; } = "";

        public string ThankYou { get; set; } = "";
    }
}