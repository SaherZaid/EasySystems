using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EasySystems.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddFlexibleServicePricing : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "AnnualPrice",
                table: "StoreRequests",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "CommitmentMonths",
                table: "StoreRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "FirstPaymentAmount",
                table: "StoreRequests",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "FreeTrialDays",
                table: "StoreRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "MonthlyPrice",
                table: "StoreRequests",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "PaymentMode",
                table: "StoreRequests",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ServiceType",
                table: "StoreRequests",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "SetupFee",
                table: "StoreRequests",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalCommitmentAmount",
                table: "StoreRequests",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "AllowAnnualPayment",
                table: "PricingPackages",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AllowMonthlyPayment",
                table: "PricingPackages",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AllowNoSetupFee",
                table: "PricingPackages",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "AnnualPrice",
                table: "PricingPackages",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "CommitmentMonths",
                table: "PricingPackages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "FreeTrialDays",
                table: "PricingPackages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "MonthlyPrice",
                table: "PricingPackages",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "MonthlyPriceWithoutSetup",
                table: "PricingPackages",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "ServiceType",
                table: "PricingPackages",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "SetupFee",
                table: "PricingPackages",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            // UPDATE DEFAULT PRICING PACKAGES

            migrationBuilder.UpdateData(
                table: "PricingPackages",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[]
                {
                    "AllowAnnualPayment",
                    "AllowMonthlyPayment",
                    "AllowNoSetupFee",
                    "AnnualPrice",
                    "CommitmentMonths",
                    "FreeTrialDays",
                    "MonthlyPrice",
                    "MonthlyPriceWithoutSetup",
                    "ServiceType",
                    "SetupFee"
                },
                values: new object[]
                {
                    false,
                    false,
                    false,
                    0m,
                    12,
                    0,
                    0m,
                    0m,
                    "Webshop",
                    0m
                });

            migrationBuilder.UpdateData(
                table: "PricingPackages",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[]
                {
                    "AllowAnnualPayment",
                    "AllowMonthlyPayment",
                    "AllowNoSetupFee",
                    "AnnualPrice",
                    "CommitmentMonths",
                    "FreeTrialDays",
                    "MonthlyPrice",
                    "MonthlyPriceWithoutSetup",
                    "ServiceType",
                    "SetupFee"
                },
                values: new object[]
                {
                    false,
                    false,
                    false,
                    0m,
                    12,
                    0,
                    0m,
                    0m,
                    "Webshop",
                    0m
                });

            migrationBuilder.UpdateData(
                table: "PricingPackages",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[]
                {
                    "AllowAnnualPayment",
                    "AllowMonthlyPayment",
                    "AllowNoSetupFee",
                    "AnnualPrice",
                    "CommitmentMonths",
                    "FreeTrialDays",
                    "MonthlyPrice",
                    "MonthlyPriceWithoutSetup",
                    "ServiceType",
                    "SetupFee"
                },
                values: new object[]
                {
                    false,
                    false,
                    false,
                    0m,
                    12,
                    0,
                    0m,
                    0m,
                    "Webshop",
                    0m
                });

            // PRESERVE EXISTING PRICING PACKAGES

            migrationBuilder.Sql(@"
                UPDATE [PricingPackages]
                SET
                    [ServiceType] = N'Webshop',
                    [CommitmentMonths] = 12
                WHERE [ServiceType] = N'';
            ");

            // PRESERVE EXISTING STORE REQUESTS

            migrationBuilder.Sql(@"
                UPDATE [StoreRequests]
                SET
                    [ServiceType] = N'Webshop',
                    [PaymentMode] = N'OneTime',
                    [FirstPaymentAmount] = [PackagePrice],
                    [SetupFee] = 0,
                    [MonthlyPrice] = 0,
                    [AnnualPrice] = 0,
                    [CommitmentMonths] = 0,
                    [FreeTrialDays] = 0,
                    [TotalCommitmentAmount] = NULL
                WHERE [PaymentMode] = N'';
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AnnualPrice",
                table: "StoreRequests");

            migrationBuilder.DropColumn(
                name: "CommitmentMonths",
                table: "StoreRequests");

            migrationBuilder.DropColumn(
                name: "FirstPaymentAmount",
                table: "StoreRequests");

            migrationBuilder.DropColumn(
                name: "FreeTrialDays",
                table: "StoreRequests");

            migrationBuilder.DropColumn(
                name: "MonthlyPrice",
                table: "StoreRequests");

            migrationBuilder.DropColumn(
                name: "PaymentMode",
                table: "StoreRequests");

            migrationBuilder.DropColumn(
                name: "ServiceType",
                table: "StoreRequests");

            migrationBuilder.DropColumn(
                name: "SetupFee",
                table: "StoreRequests");

            migrationBuilder.DropColumn(
                name: "TotalCommitmentAmount",
                table: "StoreRequests");

            migrationBuilder.DropColumn(
                name: "AllowAnnualPayment",
                table: "PricingPackages");

            migrationBuilder.DropColumn(
                name: "AllowMonthlyPayment",
                table: "PricingPackages");

            migrationBuilder.DropColumn(
                name: "AllowNoSetupFee",
                table: "PricingPackages");

            migrationBuilder.DropColumn(
                name: "AnnualPrice",
                table: "PricingPackages");

            migrationBuilder.DropColumn(
                name: "CommitmentMonths",
                table: "PricingPackages");

            migrationBuilder.DropColumn(
                name: "FreeTrialDays",
                table: "PricingPackages");

            migrationBuilder.DropColumn(
                name: "MonthlyPrice",
                table: "PricingPackages");

            migrationBuilder.DropColumn(
                name: "MonthlyPriceWithoutSetup",
                table: "PricingPackages");

            migrationBuilder.DropColumn(
                name: "ServiceType",
                table: "PricingPackages");

            migrationBuilder.DropColumn(
                name: "SetupFee",
                table: "PricingPackages");
        }
    }
}