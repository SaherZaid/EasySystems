using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EasySystems.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPricingPromotions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "FirstPaymentDiscountAmount",
                table: "StoreRequests",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "IsPromotionApplied",
                table: "StoreRequests",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "OriginalAnnualPrice",
                table: "StoreRequests",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "OriginalFirstPaymentAmount",
                table: "StoreRequests",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "OriginalMonthlyPrice",
                table: "StoreRequests",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "OriginalSetupFee",
                table: "StoreRequests",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "OriginalTotalCommitmentAmount",
                table: "StoreRequests",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PackageDiscountAmount",
                table: "StoreRequests",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "PromotionEndsAtUtc",
                table: "StoreRequests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PromotionStartsAtUtc",
                table: "StoreRequests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "SetupDiscountAmount",
                table: "StoreRequests",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "SetupDiscountPercentage",
                table: "StoreRequests",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalCommitmentDiscountAmount",
                table: "StoreRequests",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsPromotionEnabled",
                table: "PricingPackages",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "PromotionEndsAtUtc",
                table: "PricingPackages",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PromotionStartsAtUtc",
                table: "PricingPackages",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PromotionalAnnualPrice",
                table: "PricingPackages",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PromotionalMonthlyPrice",
                table: "PricingPackages",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PromotionalMonthlyPriceWithoutSetup",
                table: "PricingPackages",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PromotionalPrice",
                table: "PricingPackages",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PromotionalSetupFee",
                table: "PricingPackages",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "PricingPackages",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "IsPromotionEnabled", "PromotionEndsAtUtc", "PromotionStartsAtUtc", "PromotionalAnnualPrice", "PromotionalMonthlyPrice", "PromotionalMonthlyPriceWithoutSetup", "PromotionalPrice", "PromotionalSetupFee" },
                values: new object[] { false, null, null, null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "PricingPackages",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "IsPromotionEnabled", "PromotionEndsAtUtc", "PromotionStartsAtUtc", "PromotionalAnnualPrice", "PromotionalMonthlyPrice", "PromotionalMonthlyPriceWithoutSetup", "PromotionalPrice", "PromotionalSetupFee" },
                values: new object[] { false, null, null, null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "PricingPackages",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "IsPromotionEnabled", "PromotionEndsAtUtc", "PromotionStartsAtUtc", "PromotionalAnnualPrice", "PromotionalMonthlyPrice", "PromotionalMonthlyPriceWithoutSetup", "PromotionalPrice", "PromotionalSetupFee" },
                values: new object[] { false, null, null, null, null, null, null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FirstPaymentDiscountAmount",
                table: "StoreRequests");

            migrationBuilder.DropColumn(
                name: "IsPromotionApplied",
                table: "StoreRequests");

            migrationBuilder.DropColumn(
                name: "OriginalAnnualPrice",
                table: "StoreRequests");

            migrationBuilder.DropColumn(
                name: "OriginalFirstPaymentAmount",
                table: "StoreRequests");

            migrationBuilder.DropColumn(
                name: "OriginalMonthlyPrice",
                table: "StoreRequests");

            migrationBuilder.DropColumn(
                name: "OriginalSetupFee",
                table: "StoreRequests");

            migrationBuilder.DropColumn(
                name: "OriginalTotalCommitmentAmount",
                table: "StoreRequests");

            migrationBuilder.DropColumn(
                name: "PackageDiscountAmount",
                table: "StoreRequests");

            migrationBuilder.DropColumn(
                name: "PromotionEndsAtUtc",
                table: "StoreRequests");

            migrationBuilder.DropColumn(
                name: "PromotionStartsAtUtc",
                table: "StoreRequests");

            migrationBuilder.DropColumn(
                name: "SetupDiscountAmount",
                table: "StoreRequests");

            migrationBuilder.DropColumn(
                name: "SetupDiscountPercentage",
                table: "StoreRequests");

            migrationBuilder.DropColumn(
                name: "TotalCommitmentDiscountAmount",
                table: "StoreRequests");

            migrationBuilder.DropColumn(
                name: "IsPromotionEnabled",
                table: "PricingPackages");

            migrationBuilder.DropColumn(
                name: "PromotionEndsAtUtc",
                table: "PricingPackages");

            migrationBuilder.DropColumn(
                name: "PromotionStartsAtUtc",
                table: "PricingPackages");

            migrationBuilder.DropColumn(
                name: "PromotionalAnnualPrice",
                table: "PricingPackages");

            migrationBuilder.DropColumn(
                name: "PromotionalMonthlyPrice",
                table: "PricingPackages");

            migrationBuilder.DropColumn(
                name: "PromotionalMonthlyPriceWithoutSetup",
                table: "PricingPackages");

            migrationBuilder.DropColumn(
                name: "PromotionalPrice",
                table: "PricingPackages");

            migrationBuilder.DropColumn(
                name: "PromotionalSetupFee",
                table: "PricingPackages");
        }
    }
}
