
namespace EasySystems.Application.Dtos;

public class CreateStoreRequestDto
{
    // =========================================================
    // BUSINESS INFORMATION
    // =========================================================

    public string StoreName { get; set; } =
        string.Empty;

    public string BusinessType { get; set; } =
        string.Empty;


    // =========================================================
    // SERVICE TYPE
    // =========================================================

    // Website
    // Restaurant
    // Booking
    // Webshop

    public string ServiceType { get; set; } =
        "Webshop";


    // =========================================================
    // PACKAGE INFORMATION
    // =========================================================

    public int? PackageId { get; set; }


    // Kept for backward compatibility.
    // The API uses PackageId to find the actual package.

    public string PackageName { get; set; } =
        string.Empty;


    // =========================================================
    // PAYMENT MODE
    // =========================================================

    // OneTime
    // Monthly
    // NoSetup
    // Annual

    public string PaymentMode { get; set; } =
        "OneTime";


    // =========================================================
    // REQUEST DETAILS
    // =========================================================

    public string Notes { get; set; } =
        string.Empty;


    // =========================================================
    // QUESTION ANSWERS
    // =========================================================

    public List<QuestionAnswerDto> Answers { get; set; } =
        new();
}
