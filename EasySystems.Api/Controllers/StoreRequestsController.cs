using System.Security.Claims;
using EasySystems.Api.Services;
using EasySystems.Application.Dtos;
using EasySystems.Domain.Entities;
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


    public StoreRequestsController(
        AppDbContext dbContext,
        EmailService emailService,
        IConfiguration configuration)
    {
        _dbContext =
            dbContext;

        _emailService =
            emailService;

        _configuration =
            configuration;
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


        if (!int.TryParse(
                userIdValue,
                out var userId))
        {
            return Unauthorized();
        }


        var user =
            await _dbContext.UserAccounts
                .FirstOrDefaultAsync(
                    x => x.Id == userId);


        if (user is null)
        {
            return Unauthorized();
        }


        // =====================================================
        // FIND PACKAGE
        // =====================================================

        PricingPackage? package =
            null;


        // الطريقة الأساسية الجديدة:
        // نبحث عن الباقة بالـ Id.
        if (request.PackageId.HasValue &&
            request.PackageId.Value > 0)
        {
            package =
                await _dbContext.PricingPackages
                    .FirstOrDefaultAsync(
                        x =>
                            x.Id ==
                            request.PackageId.Value &&
                            x.IsVisible);
        }


        // Fallback للطلبات القديمة فقط.
        if (package is null &&
            !string.IsNullOrWhiteSpace(
                request.PackageName))
        {
            package =
                await _dbContext.PricingPackages
                    .FirstOrDefaultAsync(
                        x =>
                            x.Name ==
                            request.PackageName &&
                            x.IsVisible);
        }


        if (package is null)
        {
            return BadRequest(
                "The selected package is no longer available.");
        }


        // =====================================================
        // CALCULATE DISCOUNT
        // =====================================================

        int? discountPercentage =
            null;


        if (package.OriginalPrice.HasValue &&
            package.OriginalPrice.Value >
            package.Price)
        {
            var discount =
                ((package.OriginalPrice.Value -
                  package.Price)
                 /
                 package.OriginalPrice.Value)
                * 100;


            discountPercentage =
                (int)Math.Round(
                    discount);
        }


        // =====================================================
        // CREATE REQUEST
        // =====================================================

        var storeRequest =
            new StoreRequest
            {
                UserAccountId =
                    userId,

                StoreName =
                    request.StoreName,

                BusinessType =
                    request.BusinessType,

                PricingPackageId =
                    package.Id,

                PackageName =
                    package.Name,

                PackagePrice =
                    package.Price,

                OriginalPackagePrice =
                    package.OriginalPrice,

                DiscountPercentage =
                    discountPercentage,

                PackageCurrency =
                    package.Currency,

                Notes =
                    request.Notes,

                Status =
                    "Pending",

                Priority =
                    package.Name.Equals(
                        "Premium",
                        StringComparison.OrdinalIgnoreCase)
                            ? "Hot Lead"
                            : "Medium"
            };


        _dbContext.StoreRequests.Add(
            storeRequest);


        await _dbContext.SaveChangesAsync();


        // =====================================================
        // SAVE QUESTIONS / ANSWERS
        // =====================================================

        foreach (var answer in request.Answers)
        {
            _dbContext.StoreQuestionAnswers.Add(
                new StoreQuestionAnswer
                {
                    StoreRequestId =
                        storeRequest.Id,

                    Question =
                        answer.Question,

                    Answer =
                        answer.Answer
                });
        }


        await _dbContext.SaveChangesAsync();


        // =====================================================
        // CLIENT NAME
        // =====================================================

        var clientName =
            $"{user.FirstName} {user.LastName}"
                .Trim();


        // =====================================================
        // EMAIL TO CLIENT
        // =====================================================

        await _emailService
            .SendProjectRequestConfirmationToClient(
                toEmail:
                    user.Email,

                clientName:
                    clientName,

                storeName:
                    storeRequest.StoreName,

                packageName:
                    storeRequest.PackageName,

                status:
                    storeRequest.Status);


        // =====================================================
        // EMAIL TO ADMIN
        // =====================================================

        await _emailService
            .SendNewProjectRequestToAdmin(
                adminEmail:
                    "rentconnectab@gmail.com",

                clientName:
                    clientName,

                clientEmail:
                    user.Email,

                clientPhone:
                    user.PhoneNumber,

                storeName:
                    storeRequest.StoreName,

                businessType:
                    storeRequest.BusinessType,

                packageName:
                    storeRequest.PackageName,

                notes:
                    storeRequest.Notes);


        // =====================================================
        // RESPONSE
        // =====================================================

        return Ok(
            new
            {
                message =
                    "Store request created successfully.",

                storeRequestId =
                    storeRequest.Id,

                packageId =
                    storeRequest.PricingPackageId,

                package =
                    storeRequest.PackageName,

                price =
                    storeRequest.PackagePrice,

                originalPrice =
                    storeRequest.OriginalPackagePrice,

                discountPercentage =
                    storeRequest.DiscountPercentage,

                currency =
                    storeRequest.PackageCurrency
            });
    }


    // =========================================================
    // GET ALL REQUESTS - ADMIN
    // =========================================================

    [Authorize(Roles = "Admin,SuperAdmin")]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var requests =
            await (
                from storeRequest
                    in _dbContext.StoreRequests

                join user
                    in _dbContext.UserAccounts

                on storeRequest.UserAccountId
                    equals user.Id

                orderby storeRequest.CreatedAtUtc
                    descending

                select new
                {
                    storeRequest.Id,

                    storeRequest.UserAccountId,

                    CustomerFullName =
                        user.FirstName +
                        " " +
                        user.LastName,

                    CustomerEmail =
                        user.Email,

                    CustomerPhoneNumber =
                        user.PhoneNumber,

                    storeRequest.StoreName,

                    storeRequest.BusinessType,

                    storeRequest.PricingPackageId,

                    storeRequest.PackageName,

                    PackageNameSv =
                        storeRequest.PricingPackageId.HasValue
                            ? _dbContext.PricingPackages
                                .Where(p =>
                                    p.Id ==
                                    storeRequest.PricingPackageId.Value)
                                .Select(p =>
                                    p.NameSv)
                                .FirstOrDefault()
                            : "",

                    PackageNameAr =
                        storeRequest.PricingPackageId.HasValue
                            ? _dbContext.PricingPackages
                                .Where(p =>
                                    p.Id ==
                                    storeRequest.PricingPackageId.Value)
                                .Select(p =>
                                    p.NameAr)
                                .FirstOrDefault()
                            : "",

                    storeRequest.PackagePrice,

                    storeRequest.OriginalPackagePrice,

                    storeRequest.DiscountPercentage,

                    storeRequest.PackageCurrency,

                    storeRequest.Priority,

                    storeRequest.AssignedTo,

                    storeRequest.InternalNote,

                    storeRequest.Notes,

                    storeRequest.Status,

                    storeRequest.CreatedAtUtc,

                    Answers =
                        _dbContext.StoreQuestionAnswers
                            .Where(
                                a =>
                                    a.StoreRequestId ==
                                    storeRequest.Id)
                            .Select(
                                a => new
                                {
                                    a.Question,
                                    a.Answer
                                })
                            .ToList()
                }
            )
            .ToListAsync();


        return Ok(
            requests);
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
        var allowedStatuses =
            new[]
            {
                "Pending",
                "In Review",
                "Approved",
                "In Progress",
                "Completed",
                "Rejected"
            };


        if (!allowedStatuses.Contains(
                request.Status))
        {
            return BadRequest(
                "Invalid status.");
        }


        var storeRequest =
            await _dbContext.StoreRequests
                .FirstOrDefaultAsync(
                    x => x.Id == id);


        if (storeRequest is null)
        {
            return NotFound(
                "Store request not found.");
        }


        var user =
            await _dbContext.UserAccounts
                .FirstOrDefaultAsync(
                    x =>
                        x.Id ==
                        storeRequest.UserAccountId);


        if (user is null)
        {
            return NotFound(
                "User not found.");
        }


        storeRequest.Status =
            request.Status;


        await _dbContext.SaveChangesAsync();


        var clientName =
            $"{user.FirstName} {user.LastName}"
                .Trim();


        await _emailService
            .SendProjectStatusUpdateToClient(
                toEmail:
                    user.Email,

                clientName:
                    clientName,

                storeName:
                    storeRequest.StoreName,

                status:
                    storeRequest.Status);


        return Ok(
            new
            {
                message =
                    "Status updated successfully.",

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


        if (!int.TryParse(
                userIdValue,
                out var userId))
        {
            return Unauthorized();
        }


        var requests =
            await _dbContext.StoreRequests
                .Where(
                    x =>
                        x.UserAccountId ==
                        userId)
                .OrderByDescending(
                    x =>
                        x.CreatedAtUtc)
                .Select(
                    x => new
                    {
                        x.Id,

                        x.StoreName,

                        x.BusinessType,

                        x.PricingPackageId,

                        x.PackageName,

                        PackageNameSv =
                            x.PricingPackageId.HasValue
                                ? _dbContext.PricingPackages
                                    .Where(
                                        p =>
                                            p.Id ==
                                            x.PricingPackageId.Value)
                                    .Select(
                                        p =>
                                            p.NameSv)
                                    .FirstOrDefault()
                                : "",

                        PackageNameAr =
                            x.PricingPackageId.HasValue
                                ? _dbContext.PricingPackages
                                    .Where(
                                        p =>
                                            p.Id ==
                                            x.PricingPackageId.Value)
                                    .Select(
                                        p =>
                                            p.NameAr)
                                    .FirstOrDefault()
                                : "",

                        x.PackagePrice,

                        x.OriginalPackagePrice,

                        x.DiscountPercentage,

                        x.PackageCurrency,

                        x.Status,

                        x.CreatedAtUtc
                    })
                .ToListAsync();


        return Ok(
            requests);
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
                .FirstOrDefaultAsync(
                    x =>
                        x.Id == id);


        if (request is null)
        {
            return NotFound();
        }


        request.Priority =
            dto.Priority;

        request.AssignedTo =
            dto.AssignedTo;

        request.InternalNote =
            dto.InternalNote;


        await _dbContext.SaveChangesAsync();


        return Ok(
            new
            {
                message =
                    "CRM updated successfully."
            });
    }


    // =========================================================
    // DTO
    // =========================================================

    public class UpdateCrmDto
    {
        public string Priority { get; set; } = "";

        public string AssignedTo { get; set; } = "";

        public string InternalNote { get; set; } = "";
    }
}