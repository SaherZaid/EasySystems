
using System.Security.Claims;
using System.Globalization;
using EasySystems.Api.Services;
using EasySystems.Application.Dtos;
using EasySystems.Domain.Entities;
using EasySystems.Domain.Services;
using EasySystems.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EasySystems.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class StoreRequestsController : ControllerBase
{
    private readonly AppDbContext _dbContext;
    private readonly EmailService _emailService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<StoreRequestsController> _logger;


    public StoreRequestsController(
        AppDbContext dbContext,
        EmailService emailService,
        IConfiguration configuration,
        ILogger<StoreRequestsController> logger)
    {
        _dbContext = dbContext;

        _emailService = emailService;

        _configuration = configuration;

        _logger = logger;
    }


    // =========================================================
    // CREATE STORE REQUEST
    // =========================================================

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateStoreRequestDto request)
    {
        var userIdValue =
            User.FindFirstValue(
                ClaimTypes.NameIdentifier);


        if (!int.TryParse(userIdValue, out var userId))
        {
            return Unauthorized();
        }


        var user = await _dbContext.UserAccounts
            .FirstOrDefaultAsync(x => x.Id == userId);


        if (user is null)
        {
            return Unauthorized();
        }


        // =====================================================
        // VALIDATE REQUEST
        // =====================================================

        if (string.IsNullOrWhiteSpace(request.StoreName))
        {
            return BadRequest(
                "Business name is required.");
        }


        if (string.IsNullOrWhiteSpace(request.BusinessType))
        {
            return BadRequest(
                "Business type is required.");
        }


        var serviceType =
            NormalizeServiceType(request.ServiceType);


        if (serviceType is null)
        {
            return BadRequest(
                "Invalid service type.");
        }


        var paymentMode =
            NormalizePaymentMode(request.PaymentMode);


        if (paymentMode is null)
        {
            return BadRequest(
                "Invalid payment mode.");
        }


        // =====================================================
        // FIND PACKAGE
        // =====================================================

        PricingPackage? package = null;


        if (request.PackageId.HasValue)
        {
            if (request.PackageId.Value <= 0)
            {
                return BadRequest(
                    "Invalid package ID.");
            }


            package = await _dbContext.PricingPackages
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.Id == request.PackageId.Value &&
                    x.IsVisible);
        }
        else if (!string.IsNullOrWhiteSpace(
                     request.PackageName))
        {
            // Support old links and old clients.

            var matchingPackages =
                await _dbContext.PricingPackages
                    .AsNoTracking()
                    .Where(x =>
                        x.Name == request.PackageName &&
                        x.ServiceType == serviceType &&
                        x.IsVisible)
                    .Take(2)
                    .ToListAsync();


            if (matchingPackages.Count == 1)
            {
                package = matchingPackages[0];
            }
        }


        if (package is null)
        {
            return BadRequest(
                "The selected package is no longer available.");
        }


        if (package.ServiceType != serviceType)
        {
            return BadRequest(
                "The selected package does not belong to this service.");
        }


        // =====================================================
        // CALCULATE PRICING ON THE SERVER
        // =====================================================

        var pricing =
            CalculatePricing(package, paymentMode);


        if (pricing is null)
        {
            return BadRequest(
                "The selected payment option is not available for this package.");
        }


        // =====================================================
        // CREATE REQUEST
        // =====================================================

        var storeRequest = new StoreRequest
        {
            UserAccountId = userId,

            StoreName = request.StoreName.Trim(),

            BusinessType = request.BusinessType.Trim(),


            // Service

            ServiceType = package.ServiceType,


            // Package snapshot

            PricingPackageId = package.Id,

            PackageName = package.Name,

            PackagePrice = pricing.PackagePrice,

            OriginalPackagePrice =
                pricing.OriginalPackagePrice,

            DiscountPercentage =
                pricing.DiscountPercentage,

            PackageCurrency = package.Currency,


            // Payment mode

            PaymentMode = paymentMode,


            // Flexible pricing snapshot

            SetupFee = pricing.SetupFee,

            MonthlyPrice = pricing.MonthlyPrice,

            AnnualPrice = pricing.AnnualPrice,

            // Promotion snapshot

            OriginalSetupFee = pricing.OriginalSetupFee,

            OriginalMonthlyPrice = pricing.OriginalMonthlyPrice,

            OriginalAnnualPrice = pricing.OriginalAnnualPrice,

            IsPromotionApplied = pricing.IsPromotionApplied,

            PromotionStartsAtUtc = pricing.PromotionStartsAtUtc,

            PromotionEndsAtUtc = pricing.PromotionEndsAtUtc,

            PackageDiscountAmount = pricing.PackageDiscountAmount,

            SetupDiscountAmount = pricing.SetupDiscountAmount,

            SetupDiscountPercentage = pricing.SetupDiscountPercentage,

            FirstPaymentDiscountAmount = pricing.FirstPaymentDiscountAmount,

            OriginalFirstPaymentAmount = pricing.OriginalFirstPaymentAmount,

            OriginalTotalCommitmentAmount = pricing.OriginalTotalCommitmentAmount,

            TotalCommitmentDiscountAmount = pricing.TotalCommitmentDiscountAmount,


            // Commitment and free trial

            CommitmentMonths =
                pricing.CommitmentMonths,

            FreeTrialDays =
                pricing.FreeTrialDays,


            // Payment summary

            FirstPaymentAmount =
                pricing.FirstPaymentAmount,

            TotalCommitmentAmount =
                pricing.TotalCommitmentAmount,


            // Request details

            Notes = request.Notes ?? "",

            Status = "Pending",


            // CRM

            Priority = package.Name.Equals(
                "Premium",
                StringComparison.OrdinalIgnoreCase)
                    ? "Hot Lead"
                    : "Medium"
        };


        // =====================================================
        // SAVE REQUEST AND ANSWERS
        // =====================================================

        await using var transaction =
            await _dbContext.Database.BeginTransactionAsync();


        try
        {
            _dbContext.StoreRequests.Add(storeRequest);

            await _dbContext.SaveChangesAsync();


            var answers =
                BuildTrustedAnswers(
                    request,
                    storeRequest);


            _dbContext.StoreQuestionAnswers
                .AddRange(answers);


            await _dbContext.SaveChangesAsync();

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();

            throw;
        }


        // =====================================================
        // CLIENT NAME
        // =====================================================

        var clientName =
            $"{user.FirstName} {user.LastName}".Trim();


        // =====================================================
        // EMAIL TO CLIENT
        // =====================================================

        try
        {
            await _emailService
                .SendProjectRequestConfirmationToClient(
                    toEmail: user.Email,

                    clientName: clientName,

                    storeName: storeRequest.StoreName,

                    packageName: storeRequest.PackageName,

                    status: storeRequest.Status);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to send confirmation email for request {RequestId}.",
                storeRequest.Id);
        }


        // =====================================================
        // EMAIL TO ADMIN
        // =====================================================

        try
        {
            var adminEmail =
                _configuration["EmailSettings:AdminEmail"];


            if (string.IsNullOrWhiteSpace(adminEmail))
            {
                adminEmail = "rentconnectab@gmail.com";
            }


            await _emailService
                .SendNewProjectRequestToAdmin(
                    adminEmail: adminEmail,

                    clientName: clientName,

                    clientEmail: user.Email,

                    clientPhone: user.PhoneNumber,

                    storeName: storeRequest.StoreName,

                    businessType: storeRequest.BusinessType,

                    packageName: storeRequest.PackageName,

                    notes: storeRequest.Notes);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to send admin notification for request {RequestId}.",
                storeRequest.Id);
        }


        // =====================================================
        // RESPONSE
        // =====================================================

        return Ok(new
        {
            message =
                "Store request created successfully.",

            storeRequestId = storeRequest.Id,

            packageId = storeRequest.PricingPackageId,

            package = storeRequest.PackageName,

            serviceType = storeRequest.ServiceType,

            paymentMode = storeRequest.PaymentMode,

            price = storeRequest.PackagePrice,

            originalPrice =
                storeRequest.OriginalPackagePrice,

            discountPercentage =
                storeRequest.DiscountPercentage,

            currency = storeRequest.PackageCurrency,

            setupFee = storeRequest.SetupFee,

            monthlyPrice = storeRequest.MonthlyPrice,

            annualPrice = storeRequest.AnnualPrice,

            originalSetupFee = storeRequest.OriginalSetupFee,

            originalMonthlyPrice = storeRequest.OriginalMonthlyPrice,

            originalAnnualPrice = storeRequest.OriginalAnnualPrice,

            isPromotionApplied = storeRequest.IsPromotionApplied,

            promotionStartsAtUtc = storeRequest.PromotionStartsAtUtc,

            promotionEndsAtUtc = storeRequest.PromotionEndsAtUtc,

            packageDiscountAmount = storeRequest.PackageDiscountAmount,

            setupDiscountAmount = storeRequest.SetupDiscountAmount,

            setupDiscountPercentage = storeRequest.SetupDiscountPercentage,

            firstPaymentDiscountAmount = storeRequest.FirstPaymentDiscountAmount,

            originalFirstPaymentAmount = storeRequest.OriginalFirstPaymentAmount,

            originalTotalCommitmentAmount = storeRequest.OriginalTotalCommitmentAmount,

            totalCommitmentDiscountAmount = storeRequest.TotalCommitmentDiscountAmount,

            commitmentMonths =
                storeRequest.CommitmentMonths,

            freeTrialDays =
                storeRequest.FreeTrialDays,

            firstPaymentAmount =
                storeRequest.FirstPaymentAmount,

            totalCommitmentAmount =
                storeRequest.TotalCommitmentAmount
        });
    }


    // =========================================================
    // GET ALL REQUESTS - ADMIN
    // =========================================================

    [Authorize(Roles = "Admin,SuperAdmin")]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var requests = await
        (
            from storeRequest
                in _dbContext.StoreRequests.AsNoTracking()

            join user
                in _dbContext.UserAccounts

            on storeRequest.UserAccountId
                equals user.Id

            orderby storeRequest.CreatedAtUtc descending

            select new
            {
                storeRequest.Id,

                storeRequest.UserAccountId,


                // Customer

                CustomerFullName =
                    user.FirstName + " " + user.LastName,

                CustomerEmail =
                    user.Email,

                CustomerPhoneNumber =
                    user.PhoneNumber,


                // Business

                storeRequest.StoreName,

                storeRequest.BusinessType,

                storeRequest.ServiceType,


                // Package

                storeRequest.PricingPackageId,

                storeRequest.PackageName,

                PackageNameSv =
                    storeRequest.PricingPackageId.HasValue
                        ? _dbContext.PricingPackages
                            .Where(p =>
                                p.Id ==
                                storeRequest.PricingPackageId.Value)
                            .Select(p => p.NameSv)
                            .FirstOrDefault()
                        : "",

                PackageNameAr =
                    storeRequest.PricingPackageId.HasValue
                        ? _dbContext.PricingPackages
                            .Where(p =>
                                p.Id ==
                                storeRequest.PricingPackageId.Value)
                            .Select(p => p.NameAr)
                            .FirstOrDefault()
                        : "",


                // Pricing

                storeRequest.PackagePrice,

                storeRequest.OriginalPackagePrice,

                storeRequest.DiscountPercentage,

                storeRequest.PackageCurrency,


                // Flexible pricing

                storeRequest.PaymentMode,

                storeRequest.SetupFee,

                storeRequest.MonthlyPrice,

                storeRequest.AnnualPrice,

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

                storeRequest.CommitmentMonths,

                storeRequest.FreeTrialDays,

                storeRequest.FirstPaymentAmount,

                storeRequest.TotalCommitmentAmount,


                // CRM

                storeRequest.Priority,

                storeRequest.AssignedTo,

                storeRequest.InternalNote,


                // Request details

                storeRequest.Notes,

                storeRequest.Status,

                storeRequest.CreatedAtUtc,


                // Answers

                Answers =
                    _dbContext.StoreQuestionAnswers
                        .Where(a =>
                            a.StoreRequestId == storeRequest.Id)
                        .Select(a => new
                        {
                            a.Question,
                            a.Answer
                        })
                        .ToList()
            }
        )
        .ToListAsync();


        return Ok(requests);
    }


    // =========================================================
    // UPDATE STATUS
    // =========================================================

    [Authorize(Roles = "Admin,SuperAdmin")]
    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(
        int id,
        UpdateStoreRequestStatusDto request)
    {
        var allowedStatuses = new[]
        {
            "Pending",
            "In Review",
            "Approved",
            "In Progress",
            "Completed",
            "Rejected"
        };


        if (!allowedStatuses.Contains(request.Status))
        {
            return BadRequest(
                "Invalid status.");
        }


        var storeRequest =
            await _dbContext.StoreRequests
                .FirstOrDefaultAsync(x => x.Id == id);


        if (storeRequest is null)
        {
            return NotFound(
                "Store request not found.");
        }


        var user =
            await _dbContext.UserAccounts
                .FirstOrDefaultAsync(x =>
                    x.Id == storeRequest.UserAccountId);


        if (user is null)
        {
            return NotFound(
                "User not found.");
        }


        if (storeRequest.Status == request.Status)
        {
            return Ok(new
            {
                message = "Status is already up to date.",

                storeRequest.Id,

                storeRequest.Status
            });
        }


        storeRequest.Status = request.Status;


        await _dbContext.SaveChangesAsync();


        var clientName =
            $"{user.FirstName} {user.LastName}".Trim();


        try
        {
            await _emailService
                .SendProjectStatusUpdateToClient(
                    toEmail: user.Email,

                    clientName: clientName,

                    storeName: storeRequest.StoreName,

                    status: storeRequest.Status);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to send status update email for request {RequestId}.",
                storeRequest.Id);
        }


        return Ok(new
        {
            message = "Status updated successfully.",

            storeRequest.Id,

            storeRequest.Status
        });
    }


    // =========================================================
    // GET CURRENT USER REQUESTS
    // =========================================================

    [HttpGet("my")]
    public async Task<IActionResult> GetMyRequests()
    {
        var userIdValue =
            User.FindFirstValue(
                ClaimTypes.NameIdentifier);


        if (!int.TryParse(userIdValue, out var userId))
        {
            return Unauthorized();
        }


        var requests =
            await _dbContext.StoreRequests
                .AsNoTracking()
                .Where(x => x.UserAccountId == userId)
                .OrderByDescending(x => x.CreatedAtUtc)
                .Select(x => new
                {
                    x.Id,


                    // Business

                    x.StoreName,

                    x.BusinessType,

                    x.ServiceType,


                    // Package

                    x.PricingPackageId,

                    x.PackageName,

                    PackageNameSv =
                        x.PricingPackageId.HasValue
                            ? _dbContext.PricingPackages
                                .Where(p =>
                                    p.Id ==
                                    x.PricingPackageId.Value)
                                .Select(p => p.NameSv)
                                .FirstOrDefault()
                            : "",

                    PackageNameAr =
                        x.PricingPackageId.HasValue
                            ? _dbContext.PricingPackages
                                .Where(p =>
                                    p.Id ==
                                    x.PricingPackageId.Value)
                                .Select(p => p.NameAr)
                                .FirstOrDefault()
                            : "",


                    // Pricing

                    x.PackagePrice,

                    x.OriginalPackagePrice,

                    x.DiscountPercentage,

                    x.PackageCurrency,


                    // Flexible pricing

                    x.PaymentMode,

                    x.SetupFee,

                    x.MonthlyPrice,

                    x.AnnualPrice,

                    x.OriginalSetupFee,

                    x.OriginalMonthlyPrice,

                    x.OriginalAnnualPrice,

                    x.IsPromotionApplied,

                    x.PromotionStartsAtUtc,

                    x.PromotionEndsAtUtc,

                    x.PackageDiscountAmount,

                    x.SetupDiscountAmount,

                    x.SetupDiscountPercentage,

                    x.FirstPaymentDiscountAmount,

                    x.OriginalFirstPaymentAmount,

                    x.OriginalTotalCommitmentAmount,

                    x.TotalCommitmentDiscountAmount,

                    x.CommitmentMonths,

                    x.FreeTrialDays,

                    x.FirstPaymentAmount,

                    x.TotalCommitmentAmount,


                    // Request details

                    x.Status,

                    x.CreatedAtUtc
                })
                .ToListAsync();


        return Ok(requests);
    }


    // =========================================================
    // UPDATE CRM
    // =========================================================

    [Authorize(Roles = "Admin,SuperAdmin")]
    [HttpPut("{id:int}/crm")]
    public async Task<IActionResult> UpdateCrm(
        int id,
        UpdateCrmDto dto)
    {
        var request =
            await _dbContext.StoreRequests
                .FirstOrDefaultAsync(x => x.Id == id);


        if (request is null)
        {
            return NotFound();
        }


        request.Priority = dto.Priority;

        request.AssignedTo = dto.AssignedTo;

        request.InternalNote = dto.InternalNote;


        await _dbContext.SaveChangesAsync();


        return Ok(new
        {
            message = "CRM updated successfully."
        });
    }


    // =========================================================
    // SERVER-SIDE PRICE CALCULATION
    // =========================================================

    private static PricingCalculationResult? CalculatePricing(
        PricingPackage package,
        string paymentMode)
    {
        if (package.CommitmentMonths < 0)
            return null;

        try
        {
            var result = PricingCalculator.Calculate(package, paymentMode);
            return result.PackagePrice > 0 ? result : null;
        }
        catch (InvalidOperationException)
        {
            return null;
        }
    }


    // =========================================================
    // BUILD TRUSTED ANSWERS
    // =========================================================

    private static List<StoreQuestionAnswer> BuildTrustedAnswers(
        CreateStoreRequestDto request,
        StoreRequest storeRequest)
    {
        var answers = new List<StoreQuestionAnswer>();


        void Add(string question, string answer)
        {
            answers.Add(new StoreQuestionAnswer
            {
                StoreRequestId = storeRequest.Id,

                Question = question,

                Answer = answer
            });
        }


        string Money(decimal amount)
        {
            return
                $"{amount.ToString("0.##", CultureInfo.InvariantCulture)} " +
                storeRequest.PackageCurrency;
        }


        // =====================================================
        // TRUSTED PACKAGE INFORMATION
        // =====================================================

        Add(
            "Service Type",
            storeRequest.ServiceType);


        Add(
            "Package",
            storeRequest.PackageName);


        Add(
            "Package Id",
            storeRequest.PricingPackageId?.ToString() ?? "");


        Add(
            "Payment Mode",
            storeRequest.PaymentMode);


        Add(
            "Package Price",
            Money(storeRequest.PackagePrice));


        Add(
            "Setup Fee",
            Money(storeRequest.SetupFee));


        Add(
            "Monthly Price",
            Money(storeRequest.MonthlyPrice));


        Add(
            "Annual Price",
            Money(storeRequest.AnnualPrice));


        Add(
            "Commitment Months",
            storeRequest.CommitmentMonths.ToString());


        Add(
            "Free Trial Days",
            storeRequest.FreeTrialDays.ToString());


        Add(
            "First Payment",
            Money(storeRequest.FirstPaymentAmount));


        Add(
            "Budget",
            Money(storeRequest.PackagePrice));


        if (storeRequest.TotalCommitmentAmount.HasValue)
        {
            Add(
                "Total Commitment Amount",
                Money(storeRequest.TotalCommitmentAmount.Value));
        }


        if (storeRequest.PaymentMode == "OneTime" ||
            storeRequest.OriginalPackagePrice.HasValue)
        {
            Add(
                "Original Package Price",

                storeRequest.OriginalPackagePrice.HasValue
                    ? Money(storeRequest.OriginalPackagePrice.Value)
                    : "No original price");


            Add(
                "Discount",

                storeRequest.DiscountPercentage.HasValue
                    ? $"{storeRequest.DiscountPercentage.Value}%"
                    : "No discount");
        }


        if (storeRequest.OriginalSetupFee.HasValue)
        {
            Add("Original Setup Fee", Money(storeRequest.OriginalSetupFee.Value));
            Add("Setup Discount Amount", Money(storeRequest.SetupDiscountAmount));
        }

        if (storeRequest.OriginalFirstPaymentAmount.HasValue)
        {
            Add("Original First Payment", Money(storeRequest.OriginalFirstPaymentAmount.Value));
            Add("First Payment Discount Amount", Money(storeRequest.FirstPaymentDiscountAmount));
        }

        if (storeRequest.OriginalTotalCommitmentAmount.HasValue)
        {
            Add("Original Total Commitment Amount", Money(storeRequest.OriginalTotalCommitmentAmount.Value));
            Add("Total Commitment Discount Amount", Money(storeRequest.TotalCommitmentDiscountAmount ?? 0m));
        }


        // =====================================================
        // ALLOWED COMMON QUESTIONS
        // =====================================================

        var allowedQuestions =
            new HashSet<string>(
                StringComparer.OrdinalIgnoreCase)
            {
                "Languages",
                "Logo",
                "Colors",
                "Example Sites",
                "Design Style",
                "Launch Date",
                "Domain",
                "Website Language"
            };


        // =====================================================
        // SERVICE-SPECIFIC QUESTIONS
        // =====================================================

        switch (storeRequest.ServiceType)
        {
            case "Webshop":

                allowedQuestions.UnionWith(new[]
                {
                    "Product Count",
                    "Payment",
                    "Shipping",
                    "Accounts",
                    "Discount Codes"
                });

                break;


            case "Website":

                allowedQuestions.UnionWith(new[]
                {
                    "Page Count",
                    "Contact Form",
                    "SEO"
                });

                break;


            case "Restaurant":

                allowedQuestions.UnionWith(new[]
                {
                    "Restaurant Locations",
                    "Menu Item Count",
                    "Online Orders",
                    "Order Type",
                    "Payment",
                    "QR Menu"
                });

                break;


            case "Booking":

                allowedQuestions.UnionWith(new[]
                {
                    "Staff Count",
                    "Service Count",
                    "Booking Confirmation",
                    "Booking Reminders",
                    "Payment"
                });

                break;
        }


        // =====================================================
        // SAVE CUSTOMER ANSWERS
        // =====================================================

        var savedQuestions =
            new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);


        if (request.Answers is not null)
        {
            foreach (var answer in request.Answers)
            {
                if (answer is null ||
                    string.IsNullOrWhiteSpace(answer.Question))
                {
                    continue;
                }


                var question = answer.Question.Trim();


                if (!allowedQuestions.TryGetValue(
                        question,
                        out var canonicalQuestion))
                {
                    continue;
                }


                if (!savedQuestions.Add(canonicalQuestion))
                {
                    continue;
                }


                Add(
                    canonicalQuestion,
                    answer.Answer?.Trim() ?? "");
            }
        }


        return answers;
    }


    // =========================================================
    // NORMALIZE SERVICE TYPE
    // =========================================================

    private static string? NormalizeServiceType(
        string? serviceType)
    {
        return serviceType?
            .Trim()
            .ToLowerInvariant() switch
        {
            "website" => "Website",

            "restaurant" => "Restaurant",

            "booking" => "Booking",

            "webshop" => "Webshop",

            _ => null
        };
    }


    // =========================================================
    // NORMALIZE PAYMENT MODE
    // =========================================================

    private static string? NormalizePaymentMode(
        string? paymentMode)
    {
        return paymentMode?
            .Trim()
            .ToLowerInvariant() switch
        {
            "onetime" => "OneTime",

            "monthly" => "Monthly",

            "nosetup" => "NoSetup",

            "annual" => "Annual",

            _ => null
        };
    }


    // =========================================================
    // CRM DTO
    // =========================================================

    public class UpdateCrmDto
    {
        public string Priority { get; set; } = "";

        public string AssignedTo { get; set; } = "";

        public string InternalNote { get; set; } = "";
    }
}
