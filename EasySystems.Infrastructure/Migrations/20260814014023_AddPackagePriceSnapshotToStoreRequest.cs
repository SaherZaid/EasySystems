using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EasySystems.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPackagePriceSnapshotToStoreRequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DiscountPercentage",
                table: "StoreRequests",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "OriginalPackagePrice",
                table: "StoreRequests",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PackageCurrency",
                table: "StoreRequests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "PackagePrice",
                table: "StoreRequests",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DiscountPercentage",
                table: "StoreRequests");

            migrationBuilder.DropColumn(
                name: "OriginalPackagePrice",
                table: "StoreRequests");

            migrationBuilder.DropColumn(
                name: "PackageCurrency",
                table: "StoreRequests");

            migrationBuilder.DropColumn(
                name: "PackagePrice",
                table: "StoreRequests");
        }
    }
}
