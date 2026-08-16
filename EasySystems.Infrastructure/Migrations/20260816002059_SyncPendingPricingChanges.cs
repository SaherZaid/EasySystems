using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EasySystems.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SyncPendingPricingChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CompareLabel",
                table: "PricingPackageFeatures",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CompareValue",
                table: "PricingPackageFeatures",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "ShowInComparison",
                table: "PricingPackageFeatures",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CompareLabel", "CompareValue", "ShowInComparison" },
                values: new object[] { "", "", true });

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CompareLabel", "CompareValue", "ShowInComparison" },
                values: new object[] { "", "", true });

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CompareLabel", "CompareValue", "ShowInComparison" },
                values: new object[] { "", "", true });

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CompareLabel", "CompareValue", "ShowInComparison" },
                values: new object[] { "", "", true });

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CompareLabel", "CompareValue", "ShowInComparison" },
                values: new object[] { "", "", true });

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CompareLabel", "CompareValue", "ShowInComparison" },
                values: new object[] { "", "", true });

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CompareLabel", "CompareValue", "ShowInComparison" },
                values: new object[] { "", "", true });

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CompareLabel", "CompareValue", "ShowInComparison" },
                values: new object[] { "", "", true });

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CompareLabel", "CompareValue", "ShowInComparison" },
                values: new object[] { "", "", true });

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CompareLabel", "CompareValue", "ShowInComparison" },
                values: new object[] { "", "", true });

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CompareLabel", "CompareValue", "ShowInComparison" },
                values: new object[] { "", "", true });

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CompareLabel", "CompareValue", "ShowInComparison" },
                values: new object[] { "", "", true });

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CompareLabel", "CompareValue", "ShowInComparison" },
                values: new object[] { "", "", true });

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CompareLabel", "CompareValue", "ShowInComparison" },
                values: new object[] { "", "", true });

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CompareLabel", "CompareValue", "ShowInComparison" },
                values: new object[] { "", "", true });

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CompareLabel", "CompareValue", "ShowInComparison" },
                values: new object[] { "", "", true });

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CompareLabel", "CompareValue", "ShowInComparison" },
                values: new object[] { "", "", true });

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CompareLabel", "CompareValue", "ShowInComparison" },
                values: new object[] { "", "", true });

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CompareLabel", "CompareValue", "ShowInComparison" },
                values: new object[] { "", "", true });

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CompareLabel", "CompareValue", "ShowInComparison" },
                values: new object[] { "", "", true });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CompareLabel",
                table: "PricingPackageFeatures");

            migrationBuilder.DropColumn(
                name: "CompareValue",
                table: "PricingPackageFeatures");

            migrationBuilder.DropColumn(
                name: "ShowInComparison",
                table: "PricingPackageFeatures");
        }
    }
}
