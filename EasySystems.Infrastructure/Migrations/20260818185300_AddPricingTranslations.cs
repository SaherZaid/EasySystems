using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EasySystems.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPricingTranslations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BadgeTextAr",
                table: "PricingPackages",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "BadgeTextSv",
                table: "PricingPackages",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ButtonTextAr",
                table: "PricingPackages",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ButtonTextSv",
                table: "PricingPackages",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DescriptionAr",
                table: "PricingPackages",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DescriptionSv",
                table: "PricingPackages",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "PricingPackages",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NameSv",
                table: "PricingPackages",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CompareLabelAr",
                table: "PricingPackageFeatures",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CompareLabelSv",
                table: "PricingPackageFeatures",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CompareValueAr",
                table: "PricingPackageFeatures",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CompareValueSv",
                table: "PricingPackageFeatures",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TextAr",
                table: "PricingPackageFeatures",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TextSv",
                table: "PricingPackageFeatures",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CompareLabelAr", "CompareLabelSv", "CompareValueAr", "CompareValueSv", "TextAr", "TextSv" },
                values: new object[] { "", "", "", "", "", "" });

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CompareLabelAr", "CompareLabelSv", "CompareValueAr", "CompareValueSv", "TextAr", "TextSv" },
                values: new object[] { "", "", "", "", "", "" });

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CompareLabelAr", "CompareLabelSv", "CompareValueAr", "CompareValueSv", "TextAr", "TextSv" },
                values: new object[] { "", "", "", "", "", "" });

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CompareLabelAr", "CompareLabelSv", "CompareValueAr", "CompareValueSv", "TextAr", "TextSv" },
                values: new object[] { "", "", "", "", "", "" });

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CompareLabelAr", "CompareLabelSv", "CompareValueAr", "CompareValueSv", "TextAr", "TextSv" },
                values: new object[] { "", "", "", "", "", "" });

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CompareLabelAr", "CompareLabelSv", "CompareValueAr", "CompareValueSv", "TextAr", "TextSv" },
                values: new object[] { "", "", "", "", "", "" });

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CompareLabelAr", "CompareLabelSv", "CompareValueAr", "CompareValueSv", "TextAr", "TextSv" },
                values: new object[] { "", "", "", "", "", "" });

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CompareLabelAr", "CompareLabelSv", "CompareValueAr", "CompareValueSv", "TextAr", "TextSv" },
                values: new object[] { "", "", "", "", "", "" });

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CompareLabelAr", "CompareLabelSv", "CompareValueAr", "CompareValueSv", "TextAr", "TextSv" },
                values: new object[] { "", "", "", "", "", "" });

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CompareLabelAr", "CompareLabelSv", "CompareValueAr", "CompareValueSv", "TextAr", "TextSv" },
                values: new object[] { "", "", "", "", "", "" });

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CompareLabelAr", "CompareLabelSv", "CompareValueAr", "CompareValueSv", "TextAr", "TextSv" },
                values: new object[] { "", "", "", "", "", "" });

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CompareLabelAr", "CompareLabelSv", "CompareValueAr", "CompareValueSv", "TextAr", "TextSv" },
                values: new object[] { "", "", "", "", "", "" });

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CompareLabelAr", "CompareLabelSv", "CompareValueAr", "CompareValueSv", "TextAr", "TextSv" },
                values: new object[] { "", "", "", "", "", "" });

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CompareLabelAr", "CompareLabelSv", "CompareValueAr", "CompareValueSv", "TextAr", "TextSv" },
                values: new object[] { "", "", "", "", "", "" });

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CompareLabelAr", "CompareLabelSv", "CompareValueAr", "CompareValueSv", "TextAr", "TextSv" },
                values: new object[] { "", "", "", "", "", "" });

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CompareLabelAr", "CompareLabelSv", "CompareValueAr", "CompareValueSv", "TextAr", "TextSv" },
                values: new object[] { "", "", "", "", "", "" });

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CompareLabelAr", "CompareLabelSv", "CompareValueAr", "CompareValueSv", "TextAr", "TextSv" },
                values: new object[] { "", "", "", "", "", "" });

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CompareLabelAr", "CompareLabelSv", "CompareValueAr", "CompareValueSv", "TextAr", "TextSv" },
                values: new object[] { "", "", "", "", "", "" });

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CompareLabelAr", "CompareLabelSv", "CompareValueAr", "CompareValueSv", "TextAr", "TextSv" },
                values: new object[] { "", "", "", "", "", "" });

            migrationBuilder.UpdateData(
                table: "PricingPackageFeatures",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CompareLabelAr", "CompareLabelSv", "CompareValueAr", "CompareValueSv", "TextAr", "TextSv" },
                values: new object[] { "", "", "", "", "", "" });

            migrationBuilder.UpdateData(
                table: "PricingPackages",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BadgeTextAr", "BadgeTextSv", "ButtonTextAr", "ButtonTextSv", "DescriptionAr", "DescriptionSv", "NameAr", "NameSv" },
                values: new object[] { "", "", "", "", "", "", "", "" });

            migrationBuilder.UpdateData(
                table: "PricingPackages",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BadgeTextAr", "BadgeTextSv", "ButtonTextAr", "ButtonTextSv", "DescriptionAr", "DescriptionSv", "NameAr", "NameSv" },
                values: new object[] { "", "", "", "", "", "", "", "" });

            migrationBuilder.UpdateData(
                table: "PricingPackages",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BadgeTextAr", "BadgeTextSv", "ButtonTextAr", "ButtonTextSv", "DescriptionAr", "DescriptionSv", "NameAr", "NameSv" },
                values: new object[] { "", "", "", "", "", "", "", "" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BadgeTextAr",
                table: "PricingPackages");

            migrationBuilder.DropColumn(
                name: "BadgeTextSv",
                table: "PricingPackages");

            migrationBuilder.DropColumn(
                name: "ButtonTextAr",
                table: "PricingPackages");

            migrationBuilder.DropColumn(
                name: "ButtonTextSv",
                table: "PricingPackages");

            migrationBuilder.DropColumn(
                name: "DescriptionAr",
                table: "PricingPackages");

            migrationBuilder.DropColumn(
                name: "DescriptionSv",
                table: "PricingPackages");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "PricingPackages");

            migrationBuilder.DropColumn(
                name: "NameSv",
                table: "PricingPackages");

            migrationBuilder.DropColumn(
                name: "CompareLabelAr",
                table: "PricingPackageFeatures");

            migrationBuilder.DropColumn(
                name: "CompareLabelSv",
                table: "PricingPackageFeatures");

            migrationBuilder.DropColumn(
                name: "CompareValueAr",
                table: "PricingPackageFeatures");

            migrationBuilder.DropColumn(
                name: "CompareValueSv",
                table: "PricingPackageFeatures");

            migrationBuilder.DropColumn(
                name: "TextAr",
                table: "PricingPackageFeatures");

            migrationBuilder.DropColumn(
                name: "TextSv",
                table: "PricingPackageFeatures");
        }
    }
}
